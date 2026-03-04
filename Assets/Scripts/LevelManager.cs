using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public string nextSceneName = "02_Level2";

    private int bricksRemaining;

    void Start()
    {
        // Conta quantos objetos com script Brick existem na cena
        bricksRemaining = FindObjectsOfType<Brick>().Length;
        Debug.Log("Bricks no inicio: " + bricksRemaining);
    }

    public void BrickDestroyed()
    {
        bricksRemaining--;
        Debug.Log("Bricks restantes: " + bricksRemaining);

        if (bricksRemaining <= 0)
        {
            SceneManager.LoadScene(nextSceneName);
        }
    }
}