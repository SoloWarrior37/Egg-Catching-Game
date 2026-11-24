using UnityEngine;

public class BasketLogic : MonoBehaviour
{
    //set up variables
    public float moveSpeed = 5f;
    private Rigidbody2D rb;

    void Start()
    {
        //referencing the rigidbody attatched to the basket
        rb = GetComponent<Rigidbody2D>();
    }

    //movement
    void Update()
    {
        //Initialising horizontal movement to 0
        float moveInput = 0f;

        //checking if the A key is pressed
        if(Input.GetKey(KeyCode.A))
        {
            //sets movement to left
            moveInput = -1f;
        }

        //checks if 'D' is pressed
        else if (Input.GetKey(KeyCode.D))
        {
            moveInput = 1f; //move right
        }

        //Creates a new volecity vector based on the input and speed
        Vector2 newVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);

        //assigning the velocity to our rigidbody for movement
        rb.linearVelocity = newVelocity;
    }
}
