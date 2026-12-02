using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerControls : MonoBehaviour
{
    // Variables and Classes
    public float speed = 4f;
    public float downhillSpeed = 6f;

    public float pushOffVelocity = 6f;
    public float pushFriction = 4f;
    private float currentPushSpeed = 0f;

    public bool inputEnabled = true;
    public bool hasStarted = false;
    public AudioSource sfx;
    public AudioClip bonk;
    public AudioClip whoosh;
    private Animator animator;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        sfx = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if (inputEnabled == false)
        {
            rb.linearVelocity = new Vector2(0, 0);
            return;
        }

        //If the player has not started moving
        if (!hasStarted)
        {
            //If the player presses the down arrow or S key, the bool changes to true
            //This prevents this loop of code from running during the next frame
            //This results in the player movement beginning
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
            {
                hasStarted = true;
            }
            //If the player does not push the down arrow or S key, the player remains still
            //The "return" keyword here short-circuits all of the remaining code in the
            //Update() function, resulting in no player movement this frame
            else
            {
                return;
            }
        }

        bool isPushing = false;

        float xInput = 0;
        float yInput = 0;
        if (Keyboard.current != null)
        {
            if (Keyboard.current.rightArrowKey.isPressed || Keyboard.current.dKey.isPressed)
            {
                xInput += speed;
            }
            if (Keyboard.current.leftArrowKey.isPressed || Keyboard.current.aKey.isPressed)
            {
                xInput -= speed;
            }

            if (Keyboard.current.upArrowKey.isPressed || Keyboard.current.wKey.isPressed)
            {
                yInput += speed;
            }
            if (Keyboard.current.downArrowKey.isPressed || Keyboard.current.sKey.isPressed)
            {
                currentPushSpeed = pushOffVelocity;
                isPushing = true;
            }
        }

        if (currentPushSpeed > 0)
        {
            currentPushSpeed -= pushFriction * Time.deltaTime;
        }

        animator.SetBool("Pushing", isPushing);

        rb.linearVelocity = new Vector2(xInput, yInput - downhillSpeed - currentPushSpeed);

        if (!sfx.isPlaying && isPushing)
        {
            sfx.PlayOneShot(whoosh);
        }

        if (Keyboard.current.rKey.isPressed)
        {
            Invoke("RestartScene", 0f);
        }

    }
    //Plays bonk sound when the skier collides with an object
    private void OnCollisionEnter2D(Collision2D collision)
    {
        sfx.PlayOneShot(bonk);
    }
    void RestartScene()
    {
        // Restart the game based on current scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}

