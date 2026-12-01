using UnityEngine;

public class BasketLogic : MonoBehaviour
{
    //set up variables
    public float moveSpeed = 5f; //how fast the basket moves
    private Rigidbody2D rb; //holds the rigidbody
    private GameManager gameManager; //references the gM script

    void Start()
    {
        //referencing the rigidbody attatched to the basket
        rb = GetComponent<Rigidbody2D>();

        //Gets the gameManager script fromfrist object in the heirarchy with the gamecontroller tag
        gameManager = GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManager>();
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
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Egg")
        {
            Debug.Log("I have hit an egg");

            //this adds the score of the hit egg,to the score held in the gameManager
            gameManager.score += collision.GetComponent<EggLogic>().score;

            //Destroys the egg that hit the basket
            Destroy(collision.gameObject);
        }
    }
}
