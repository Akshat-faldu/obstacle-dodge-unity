 using UnityEngine;

public class mover : MonoBehaviour
{   
    [SerializeField] float movespeed = 10f;
    void Start()
    {
        PrintInstructions();
    } 
     void Update()
    {
        MovePlayer();
    }
    void PrintInstructions() 
    {
        Debug.Log("Welcome to the game");
        Debug.Log("Move using arrow keys or wasd");
        Debug.Log("Don't bump into walls");
    }

    void MovePlayer()
    {
        float xValue = Input.GetAxis("Horizontal") * Time.deltaTime * movespeed;
        float yValue = 0f;
        float zValue = Input.GetAxis("Vertical") * Time.deltaTime * movespeed;
        transform.Translate(xValue , yValue, zValue);   

    }
}
