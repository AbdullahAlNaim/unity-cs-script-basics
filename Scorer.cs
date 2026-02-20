using UnityEngine;

public class Scorer : MonoBehaviour
{
    int hitNum = 0;
    private void OnCollisionEnter(Collision other)
    {
        if (gameObject.tag == "Hit")
        {
            hitNum++;
            Debug.Log("You've bumped into a thing this many Times: " + hitNum);
        }
        
    }
}
