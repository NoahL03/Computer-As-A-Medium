using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed;
    private float speedX = 0f;
    private float speedY = 0f;
    public Rigidbody2D rb;
    public SpriteRenderer playerSprite;
    public Sprite upSprite;
    public Sprite downSprite;
    public Sprite leftSprite;
    public Sprite rightSprite;
    public Transform weapon;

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
        if (Keyboard.current.aKey.isPressed)
        {
            speedX = -moveSpeed;
            playerSprite.sprite = leftSprite;
            weapon.localRotation = Quaternion.Euler(0, 0, 180);
        }
        else if (Keyboard.current.dKey.isPressed)
        {
            speedX = moveSpeed;
            playerSprite.sprite = rightSprite;
            weapon.localRotation = Quaternion.Euler(0, 0, 0);
        }
        else
        {
            speedX = 0;
        }

        // Vertical Movement
        if (Keyboard.current.wKey.isPressed)
        {
            speedY = moveSpeed;
            playerSprite.sprite = upSprite;
            weapon.localRotation = Quaternion.Euler(0, 0, 90);
        }
        else if (Keyboard.current.sKey.isPressed)
        {
            speedY = -moveSpeed;
            playerSprite.sprite = downSprite;
            weapon.localRotation = Quaternion.Euler(0, 0, -90);
        }
        else
        {
            speedY = 0;
        }

        rb.linearVelocity = new Vector2(speedX, speedY);
    }
}
