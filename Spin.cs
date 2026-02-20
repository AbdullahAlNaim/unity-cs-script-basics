using UnityEngine;

public class Spin : MonoBehaviour
{
    [SerializeField] float xSpinSpeed = 0f;
    [SerializeField] float ySpinSpeed = 1f;
    [SerializeField] float zSpinSpeed = 0f;
    void Start()
    {
        
    }

    void Update()
    {
        transform.Rotate(xSpinSpeed, ySpinSpeed, zSpinSpeed);
    }
}
