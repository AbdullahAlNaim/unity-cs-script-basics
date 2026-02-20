using UnityEngine;

public class FlyAtPlayer : MonoBehaviour
{
    [SerializeField] Transform player;
    [SerializeField] float speed = 20f;
    Vector3 playerPosition;

    void Awake()
    {
        gameObject.SetActive(false);
    }
    
    void Start()
    {
        playerPosition = player.transform.position;
    }

    void Update()
    {
        // MoveTowards(current, target, maxDistanceDelta)
        MoveToPlayer();
        DestroyWhenReached();
    }

    void MoveToPlayer()
    {
        transform.position = Vector3.MoveTowards(transform.position, playerPosition, speed * Time.deltaTime);
    }

    void DestroyWhenReached()
    {
        if (transform.position == playerPosition)
        {
            Destroy(gameObject);
        }
    }
}
