using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(AudioSource))]
public class PlayerMovementRigidbody : MonoBehaviour
{
    public float moveSpeed = 3f;
    public float rotationSpeed = 120f;
    public AudioClip footstepLoopClip; // le son de boucle

    private Animator animator;
    private Rigidbody rb;
    private AudioSource audioSource;

    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();

        rb.freezeRotation = true;

        // Préparer l'audio source pour la boucle
        audioSource.clip = footstepLoopClip;
        audioSource.loop = true;
        audioSource.playOnAwake = false;
    }

    void FixedUpdate()
    {
        float moveZ = Input.GetAxis("Vertical");
        float rotate = Input.GetAxis("Horizontal");

        // Rotation
        if (Mathf.Abs(rotate) > 0.1f)
        {
            transform.Rotate(Vector3.up * rotate * rotationSpeed * Time.fixedDeltaTime);
        }

        // Déplacement
        Vector3 moveDirection = transform.forward * moveZ;
        Vector3 velocity = moveDirection * moveSpeed;
        velocity.y = rb.velocity.y;
        rb.velocity = velocity;

        // Animation
        bool isWalking = Mathf.Abs(moveZ) > 0.1f;
        if (animator != null)
            animator.SetBool("isWalking", isWalking);

        // Gérer le son de pas en boucle
        if (isWalking)
        {
            if (!audioSource.isPlaying)
                audioSource.Play();
        }
        else
        {
            if (audioSource.isPlaying)
                audioSource.Stop();
        }
    }
}
