using UnityEngine;

public class Mover : MonoBehaviour
{
    [SerializeField] float speed = 2f;
    void Start()
    {
        
    }

    void Update()
    {
        MovePlayer();   
    }

    void MovePlayer()
    {
        float xValue = Input.GetAxis("Horizontal") * speed * Time.deltaTime;
        float yValue = 0;
        float zValue = Input.GetAxis("Vertical") * speed * Time.deltaTime;

        transform.Translate(xValue, yValue, zValue);
    }
}
