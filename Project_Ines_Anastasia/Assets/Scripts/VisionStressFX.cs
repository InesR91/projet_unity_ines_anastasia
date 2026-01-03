using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class VisionStressFX : MonoBehaviour
{
    [Header("References")]
    public PostProcessVolume volume;
    public Transform cameraTransform;

    [Header("Fade")]
    public float fadeIn = 0.2f;
    public float fadeOut = 0.35f;

    [Range(0f, 1f)] public float maxTrouble = 1f;

    DepthOfField dof;
    ChromaticAberration ca;
    Grain grain;
    Vignette vignette;
    ColorGrading cg;

    // Base values (your warm look)
    float baseTemp;
    float baseSat;
    float baseContrast;
    float baseVignette;

    float current;
    float target;

    Vector3 baseLocalPos;
    Quaternion baseLocalRot;

    [Header("DOF (Gaussian)")]
    public float dofFocusNormal = 12f;
    public float dofFocusStressed = 1.4f;
    public float dofApertureNormal = 16f;
    public float dofApertureStressed = 4.8f;
    public float dofFocalLenNormal = 25f;
    public float dofFocalLenStressed = 70f;

    [Header("Stress Boost (during choice)")]
    public float vignetteAdd = 0.25f;   // ajoute à ta vignette de base
    public float grainMax = 0.35f;
    public float chromaMax = 0.14f;

    [Header("Cold shift ONLY during choice")]
    public float coldTempDelta = -25f;   // enlève de la chaleur pendant le choix seulement
    public float satDelta = -12f;
    public float contrastDelta = +12f;

    [Header("Disorientation")]
    public float swayPosition = 0.05f;
    public float swayRotation = 2.0f;
    public float swaySpeed = 3.0f;

    void Awake()
    {
        if (!cameraTransform) cameraTransform = transform;

        baseLocalPos = cameraTransform.localPosition;
        baseLocalRot = cameraTransform.localRotation;

        if (volume != null && volume.profile != null)
        {
            volume.profile.TryGetSettings(out dof);
            volume.profile.TryGetSettings(out ca);
            volume.profile.TryGetSettings(out grain);
            volume.profile.TryGetSettings(out vignette);
            volume.profile.TryGetSettings(out cg);
        }

        // Save your current "warm look" as baseline
        if (cg != null)
        {
            baseTemp = cg.temperature.value;
            baseSat = cg.saturation.value;
            baseContrast = cg.contrast.value;
            cg.enabled.value = true;
        }

        if (vignette != null)
        {
            baseVignette = vignette.intensity.value;
            vignette.enabled.value = true;
        }

        current = 0f;
        target = 0f;

        Apply(0f);
        ResetCameraPose();
    }

    void Update()
    {
        float speed = (target > current)
            ? (1f / Mathf.Max(0.0001f, fadeIn))
            : (1f / Mathf.Max(0.0001f, fadeOut));

        current = Mathf.MoveTowards(current, target, Time.deltaTime * speed);

        float t = Mathf.Clamp01(current) * Mathf.Clamp01(maxTrouble);

        Apply(t);
        ApplySway(t);
    }

    public void StartStress(float intensity = 1f) => target = Mathf.Clamp01(intensity);
    public void StopStress() => target = 0f;

    void Apply(float t)
    {
        bool active = t > 0.01f;

        // DOF / CA / Grain only during choice
        if (dof != null)
        {
            dof.enabled.value = active;
            if (active)
            {
                dof.focusDistance.value = Mathf.Lerp(dofFocusNormal, dofFocusStressed, t);
                dof.aperture.value      = Mathf.Lerp(dofApertureNormal, dofApertureStressed, t);
                dof.focalLength.value   = Mathf.Lerp(dofFocalLenNormal, dofFocalLenStressed, t);
            }
        }

        if (ca != null)
        {
            ca.enabled.value = active;
            if (active) ca.intensity.value = Mathf.Lerp(0f, chromaMax, t);
        }

        if (grain != null)
        {
            grain.enabled.value = active;
            if (active) grain.intensity.value = Mathf.Lerp(0f, grainMax, t);
        }

        // Vignette: base + extra during stress
        if (vignette != null)
        {
            vignette.enabled.value = true;
            vignette.intensity.value = Mathf.Clamp01(baseVignette + vignetteAdd * t);
            vignette.smoothness.value = 0.85f;
        }

        // Color grading: keep your warm baseline, shift colder only during stress
        if (cg != null)
        {
            cg.enabled.value = true;
            cg.temperature.value = baseTemp + coldTempDelta * t;
            cg.saturation.value  = baseSat + satDelta * t;
            cg.contrast.value    = baseContrast + contrastDelta * t;
        }

        if (!active)
            ResetCameraPose();
    }

    void ApplySway(float t)
    {
        if (t <= 0.01f) return;

        float time = Time.time;

        Vector3 posOffset = new Vector3(
            Mathf.Sin(time * (swaySpeed * 1.4f)) * swayPosition * t,
            Mathf.Sin(time * (swaySpeed * 0.9f)) * swayPosition * 0.6f * t,
            0f
        );

        float wobble = Mathf.Sin(time * swaySpeed) * t;

        Vector3 rotEuler = new Vector3(
            wobble * swayRotation * 0.6f,
            Mathf.Cos(time * (swaySpeed * 0.8f)) * swayRotation * 0.4f * t,
            wobble * swayRotation * t
        );

        cameraTransform.localPosition = baseLocalPos + posOffset;
        cameraTransform.localRotation = baseLocalRot * Quaternion.Euler(rotEuler);
    }

    void ResetCameraPose()
    {
        cameraTransform.localPosition = baseLocalPos;
        cameraTransform.localRotation = baseLocalRot;
    }
}
