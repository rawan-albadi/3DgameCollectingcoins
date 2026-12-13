using UnityEngine;

public class playerHealth : MonoBehaviour
{
    public int health;
    public healthmanager ch;
    public CoinManager cm;
    
    void Start()
    {
        ch.healthcount = health;
    }

    void Update()
    {
        // Update logic if necessary
    }

    public void takeDamage(int amount)
    {
        ch.healthcount -= amount;
        if (ch.healthcount <= 0) // Use <= to handle negative health
        {
            Debug.Log("die");
            GameManager gameManager = FindObjectOfType<GameManager>();

            if (gameManager != null)
            {
                gameManager.EndGame();
            }
            else
            {
                Debug.LogError("GameManager not found!");
            }
        }
    }

    public void OnTriggerEnter(Collider other)
    {
        GameManager gameManager = FindObjectOfType<GameManager>();
        if (other.gameObject.CompareTag("coin"))
        {
            Destroy(other.gameObject);
            cm.coincount += 1;


        }
        if (cm.coincount == 20) {
            gameManager.WinGame();
        }
    }
}
