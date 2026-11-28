using UnityEngine;
using UnityEngine.InputSystem;

public class Player_Movement : MonoBehaviour
{
    public float moveSpeed;
    private float speedX = 0f;
    private float speedY = 0f;
    public Rigidbody2D rb;
    private Vector3 originalScale;
    public SpriteRenderer spriteRenderer;

    public Transform sword; //Variable for sword posistion 

    public Sprite beartop;
    public Sprite beardown;
    public Sprite bearleft;
    public Sprite bearight; //Variables for sprite renderer

    public Transform firePoint; //Variable for bullet spawn

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
    }

    // Update is called once per frame
    void Update()
    {
        Movement();
    }

    void Movement()
    {
        // Horizontal Movement
        // Sprite Renderer changes sprite for each direction
        //sword is used for the direction of the sword sprite, this keeps the collision and animation working.
        //firedPoint is to change the direction of the bullet spawn, this spawns the bullet in the direction player is facing.
        if (Keyboard.current.aKey.isPressed)
        {
            speedX = -moveSpeed;
            spriteRenderer.sprite = bearleft;
            sword.localScale = new Vector3( -1, 1, 1);
            sword.localPosition = new Vector3(0, 0, 0);
            sword.localRotation = Quaternion.Euler(0, 0, 0);
            firePoint.localRotation = Quaternion.Euler(0, 0, 90);
        }
        else if (Keyboard.current.dKey.isPressed)
        {
            speedX = moveSpeed;
            spriteRenderer.sprite = bearight;
            sword.localScale = new Vector3( 1, 1, 1);
            sword.localPosition = new Vector3(0, 0, 0);
            sword.localRotation = Quaternion.Euler(0, 0, 0);
            firePoint.localRotation = Quaternion.Euler(0, 0, -90);
        }
        else
        {
            speedX = 0;
        }
        //Vertical Movement
        // Sprite Renderer changes sprite for each direction
        //sword is used for the direction of the sword sprite, this keeps the collision and animation working.
        //firedPoint is to change the direction of the bullet spawn, this spawns the bullet in the direction player is facing.
        if (Keyboard.current.wKey.isPressed)
        {
            speedY = moveSpeed;
            spriteRenderer.sprite = beartop;
            sword.localScale = new Vector3( 1, 1, 1);
            sword.localPosition = new Vector3(-1, 0, 0);
            sword.localRotation = Quaternion.Euler(0, 0, 60f);
            firePoint.localRotation = Quaternion.Euler(0, 0, 0);
        }
        else if (Keyboard.current.sKey.isPressed)
        {
            speedY = -moveSpeed;
            spriteRenderer.sprite = beardown;
            sword.localScale = new Vector3(-1, -1, 1);
            sword.localPosition = new Vector3(1, 0, 0);
            sword.localRotation = Quaternion.Euler(0, 0, 60f);
            firePoint.localRotation = Quaternion.Euler(0, 0, -180);

        }
        else
        {
            speedY = 0;
        }
        rb.linearVelocity = new Vector2(speedX, speedY);
    }
   
}
