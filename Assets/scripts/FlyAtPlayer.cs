using UnityEngine;

public class FlyAtPlayer : MonoBehaviour
{
    [SerializeField] float speed = 1f;
    [SerializeField] Transform player;
    Vector3 playerPosition;
    
    void Start()
    {
        playerPosition = player.transform.position;
    }

    void Awake()
    {
        gameObject.SetActive(false);
    }
    void Update()
    {   
        MoveToPlayer();   
        DestroyWhenReached(); 
    }

    void MoveToPlayer()
    {
        transform.position = Vector3.MoveTowards(transform.position, playerPosition, Time.deltaTime*speed);
    }

    void DestroyWhenReached()
    {
        if (transform.position == playerPosition)
        {
            Destroy(gameObject);
        }
    } 
}
