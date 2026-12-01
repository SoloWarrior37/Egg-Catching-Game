using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    //the score for the current session
    public int score = 0;
    //max time the game can play for
    public float endGameTimerMax = 60f;
    //current time remaining
    public float endGameTimerCurrent;

    //max & min time between eggs
    public float eggTimerMax = 5f;
    public float eggTimerMin = 2f;

    //the current time between eggs
    public float eggTimerCurrent;

    //Array of different eggs to spawn from
    public GameObject[] theEggs;

    //min & max boundaries for X spawn
    private float minX, maxX;

    //position to spawn on the Y axis for the eggs
    private float spawnY;

    //text holders for the score and timer
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI timerText;
    
    void Start()
    {
        //calc min & max X bounds using camera
        //vals represent botton L and R of screen
        Vector3 leftBound = Camera.main.ViewportToWorldPoint(new Vector3(0, 0, 0));
        Vector3 rightBound = Camera.main.ViewportToWorldPoint(new Vector3(1, 0, 0));

        //gets the upper bounds of the camera
        Vector3 topBound = Camera.main.ViewportToWorldPoint(new Vector3(0, 1, 0));

        //assigns min and max X to the respective x values derived from the camera
        minX = leftBound.x;
        maxX = rightBound.x;

        //assign our Y spawn point
        spawnY = topBound.y;

        //sets our eggtimer to min possible spaw time to start
        eggTimerCurrent = eggTimerMax;

        //sets endGameTimer to start pos
        endGameTimerCurrent = endGameTimerMax;
    }

    void Update()
    {
        //reduces our timers
        eggTimerCurrent -= Time.deltaTime;
        endGameTimerCurrent -= Time.deltaTime;

        //checks if its time to spawn egg
        if(eggTimerCurrent <= 0)
        {
            spawnEgg();
        }

        if(endGameTimerCurrent <= 0)
        {
            SceneManager.LoadScene(0);
        }

        //updating the current value of the scoreText
        scoreText.text = "Score: " + score;

        //updating the current value of the timer Text. We convert it to string & format it to 2dp
        timerText.text = "Time Remaining: " + endGameTimerCurrent.ToString("F2");
    }


    //  It will need to reset the timer of the egg, so it doesn’t continually spawn.
    //  It will need a random location on the X axis.
    //  It will need to spawn a random egg.
    public void spawnEgg()
    {
        //resets egg timer to a point between max & min vals
        eggTimerCurrent = Random.Range(eggTimerMin, eggTimerMax);

        //sets a random range in X axis
        float randomX = Random.Range(minX, maxX);

        //creates a point for the egg to span at
        Vector3 spawnPosition = new Vector3(randomX, spawnY, 0);

        //spawn random egg between max & min egg ranges
        Instantiate(theEggs[Random.Range(0, theEggs.Length)], spawnPosition, Quaternion.identity);
    }
}
