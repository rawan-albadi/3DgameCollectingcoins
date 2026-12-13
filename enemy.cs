using UnityEngine;

public class enemy : MonoBehaviour
{
    public float speed = 1f;
    public float sightRange;
    public float detectionRange;
    public Rigidbody rb;
    public GameObject target;
    private bool seePlayer;


    public int damage;
    public float KOTime;
    private bool CanAttack;
    void Update()
    {
        if (!seePlayer)
        {
            Collider[] hitColliders = Physics.OverlapSphere(transform.position, detectionRange);
            foreach (var hitCollider in hitColliders)
            {
                if (hitCollider.CompareTag("Player"))
                {
                    target = hitCollider.gameObject;
                    seePlayer = true;
                    break; // Exit loop once the player is detected
                }
            }
        }
        else
        {
            Vector3 direction = target.transform.position - transform.position;
            float distance = direction.magnitude;

            if (distance < sightRange)
            {
                // Ensure the enemy only follows if the player is within sight range
                if (Physics.Raycast(transform.position, direction.normalized, out RaycastHit hit, sightRange))
                {
                    if (hit.collider.CompareTag("Player"))
                    {
                        // Move enemy towards the player
                        Vector3 moveDirection = direction.normalized * speed * Time.deltaTime;
                        rb.MovePosition(transform.position + moveDirection);
                    }
                    else
                    {
                        seePlayer = false; // Player is occluded
                    }
                }
            }
            else
            {
                seePlayer = false; // Player is out of range
            }
        }
    }
    private void OnCollisionEnter(Collision collision)
    { 
        if (collision.collider.CompareTag("Player")) // Use CompareTag for better performance
        {
            playerHealth playerHealth = collision.collider.gameObject.GetComponent<playerHealth>();
            if (playerHealth != null) // Check if Health component exists
            {
                playerHealth.takeDamage(damage); // Ensure this method name is correct
           }
           else
           {
                Debug.LogError("Health component not found on Player!");
           }

            //Uncomment this if you want to end the game
            // Safe navigation if GameManager might be null
           // FindObjectOfType<GameManager>()?.EndGame();
        }
    }
}
