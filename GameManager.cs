using UnityEngine;
using UnityEngine.SceneManagement;
public class GameManager : MonoBehaviour
{
    public void StartGame()
    {
       SceneManager.LoadSceneAsync("level1");
    }
    public void GameMenu() {
        
        SceneManager.LoadSceneAsync("Main Menu");
    }

    bool hasEnd = false;
    public void EndGame()
    {
        if (hasEnd == false)
        {
            hasEnd = true;
            Debug.Log("Game over");
            SceneManager.LoadSceneAsync("GameOver");

        }
    }
    
    public void GameQuit()
    {
        Application.Quit();
    }
    public void WinGame() {
        
        SceneManager.LoadSceneAsync("win");

    }
}
