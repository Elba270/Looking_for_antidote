using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    public GameObject creditsImage; 

    public void OnStartClick()
    {
        SceneManager.LoadScene("Level01");
    }

    public void OnExitclick()
    {
        UnityEditor.EditorApplication.isPlaying = false;
        Application.Quit();
    }

    public void OnCreditsClick()
    {
        creditsImage.SetActive(true); 
    }
    public void BackToMenu()
    {
        creditsImage.SetActive(false);
    }
}