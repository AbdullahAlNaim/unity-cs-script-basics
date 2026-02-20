using System;
using UnityEngine;

public class TriggerProjectile : MonoBehaviour
{
    [SerializeField] GameObject projectileOne;
    [SerializeField] GameObject projectileTwo;
    [SerializeField] GameObject projectileThree;
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            projectileOne.SetActive(true);
            projectileTwo.SetActive(true);
            projectileThree.SetActive(true);
            Destroy(gameObject);
        }
        
    }
}
