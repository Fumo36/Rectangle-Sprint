using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelMenu : MonoBehaviour
{
    public void Menu()
    {
        SceneManager.LoadSceneAsync("Menu");
    }

    public void OpenLevel(int levelId)
    {
        SceneManager.LoadScene(levelId);
        Debug.Log("load lv:" + levelId);
        BGmusic.instance.GetComponent<AudioSource>().Play(); 
    }

}
