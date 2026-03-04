using UnityEngine;
using UnityEngine.SceneManagement;

public class IntroManager : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            SceneManager.LoadScene("01_Level1");
        }
    }

    void OnGUI()
    {
        // Título
        GUIStyle title = new GUIStyle(GUI.skin.label);
        title.fontSize = 40;
        title.alignment = TextAnchor.MiddleCenter;

        // Texto normal
        GUIStyle text = new GUIStyle(GUI.skin.label);
        text.fontSize = 18;
        text.alignment = TextAnchor.MiddleCenter;

        // Texto pequeno
        GUIStyle small = new GUIStyle(GUI.skin.label);
        small.fontSize = 16;
        small.alignment = TextAnchor.MiddleCenter;

        float centerX = Screen.width;
        
        GUI.Label(new Rect(0, 60, centerX, 60), "ARKANOID", title);

        GUI.Label(new Rect(0, 140, centerX, 30), "Controles:", text);
        GUI.Label(new Rect(0, 175, centerX, 30), "Mover Paddle: A / D  ou  \u2190 / \u2192", text);
        GUI.Label(new Rect(0, 210, centerX, 30), "Lançar Bola: ESPAÇO", text);

        GUI.Label(new Rect(0, 270, centerX, 40),
            "Dica: Ao destruir um bloco, pode cair um Power-Up surpresa!",
            small
        );

        GUI.Label(new Rect(0, 340, centerX, 40),
            "Pressione ESPAÇO ou clique para começar",
            text
        );
    }
}