using UnityEngine;
using UnityEngine.SceneManagement;

public class LoseManager : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            SceneManager.LoadScene("00_Intro");
        }
    }

    void OnGUI()
    {
        GUIStyle title = new GUIStyle(GUI.skin.label);
        title.fontSize = 32;
        title.alignment = TextAnchor.MiddleCenter;

        GUIStyle sub = new GUIStyle(GUI.skin.label);
        sub.fontSize = 18;
        sub.alignment = TextAnchor.MiddleCenter;

        GUI.Label(new Rect(0, 80, Screen.width, 60), "VOCE PERDEU!", title);
        GUI.Label(new Rect(0, 140, Screen.width, 40), "Pressione ESPACO ou clique para voltar", sub);
    }
}