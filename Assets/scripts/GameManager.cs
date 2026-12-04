 using UnityEngine;
using UnityEngine.SceneManagement;
public class GameManager : MonoBehaviour
{
    private int lives;
    private int level;
    private int score;

    private void Start()
    {
        DontDestroyOnLoad(gameObject);
        NewGame();
    }

    private void NewGame()
    {
        lives = 3;
        score = 0;
    }

    private void loadLevel(int index)
    {
        level = index;

        SceneManager.LoadScene(level);
        
    }

    public void LevelComplete()
    {
        score += 1000;

        int nextLevel = level + 1;

        loadLevel(nextLevel);

        if (nextLevel < SceneManager.sceneCountInBuildSettings)
        {
            loadLevel(nextLevel);
        }else
        {
            loadLevel(1);
        }
    }

    public void LevelFailed()
    {
        lives--;

        if(lives <= 0)
        {
            NewGame();
        }
        else
        {
            loadLevel(level);
        }
    }
}
