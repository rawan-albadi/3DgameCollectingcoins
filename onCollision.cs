using UnityEngine;


public class onCollision : MonoBehaviour
{

    void OnCollisionEnter()
    {

        //Debug.Log("hit something");
        //FindObjectOfType<GameManager>().EndGame();
    }
    private void OnTriggerEnter(Collider other)
    {
        // Check if the object that collided with the player has the "Enemy" tag
        if (other.CompareTag("Enemy"))
        {
            //FindObjectOfType<GameManager>().EndGame();

        }
    }
}
