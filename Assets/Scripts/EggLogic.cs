using UnityEngine;

public class EggLogic : MonoBehaviour
{
    //public - can access in the inspector! 

    //how much score the egg awards
    public int score = 0;
    //how fast the egg will rotate
    public float rotationSpeed = 0;
    //how fast the egg will fall
    public float fallSpeed = 0f;

    
    void Start()
    {
        
    }

    void Update()
    {
        //move the egg DOWNWARDs on the Y-AXiS
        transform.position += Vector3.down * fallSpeed * Time.deltaTime;

        //rotates the egg around its z-axis
        transform.Rotate(0f, 0f, rotationSpeed * Time.deltaTime);
    }
}
