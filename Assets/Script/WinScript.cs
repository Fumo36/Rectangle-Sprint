using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
public class WinScript : MonoBehaviour
{
    [SerializeField] GameObject win;

    void OnTriggerEnter2D(Collider2D collision)
    {
        
        if (collision.CompareTag("Player"))
        {
            win.SetActive(true);
            
            Time.timeScale = 0f;
        }
    }
    public void MenuReturn()
    {
        SceneManager.LoadScene(0);
        Time.timeScale = 1f;
    }

    public void Retry()
    {
        SceneManager.LoadScene(1);
        Time.timeScale = 1f;
    }
}
