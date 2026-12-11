using UnityEngine;
public class Player_mouvement : MonoBehaviour
{
    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer sprite;
    private AudioSource audioSource;
    [SerializeField] private float speed = 7f;
    [SerializeField] private float jumpForce = 14f;
    [SerializeField] private AudioClip jumpSound;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb=GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetButtonDown("Jump"))
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x , jumpForce);
            if (audioSource != null && jumpSound != null)
            {
                audioSource.PlayOneShot(jumpSound);
            }
        }
        float dirX = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(dirX * speed, rb.linearVelocity.y);

        if (dirX > 0f){
            anim.SetBool("isRunning", true);
            sprite.flipX = false;
        }

        else if (dirX < 0f){

            anim.SetBool("isRunning", true);
            sprite.flipX = true;
        }
        else
        { 
        anim.SetBool("isRunning", false);


            }
        } 
}




