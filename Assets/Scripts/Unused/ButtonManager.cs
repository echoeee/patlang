using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonManager : MonoBehaviour
{   
    public void changeToMenu()
    {
        SceneManager.LoadSceneAsync("Menu");
    }

    public void changeToGame()
    {
        SceneManager.LoadSceneAsync("Game");
    }

    public void changeToOptions()
    {
        SceneManager.LoadSceneAsync("Options", LoadSceneMode.Additive);
    }
}
