using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Setting : MonoBehaviour
{
    public GameObject container;
    AudioManager audioManager;

    public void Open()
    {
        container.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Menu()
    {
        SceneManager.LoadSceneAsync("Menu");
        Time.timeScale = 1f;

    }

    public void CloseSetting(){
        container.SetActive(false);
        Time.timeScale = 1f;
    }
}

