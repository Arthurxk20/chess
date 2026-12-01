using UnityEngine;
public class scriptlmenu : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void changeScene(string jeu_noir)
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(jeu_noir);
    }
    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Quit");
    }
}
