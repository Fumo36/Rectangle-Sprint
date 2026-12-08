using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BGmusic : MonoBehaviour
{
    public static BGmusic instance;
    [SerializeField] AudioSource bgm;
    public AudioClip background;

    void Update()
    {
        if (SceneManager.GetActiveScene().name == "Menu")
        {
            bgm.Stop();
        }
    }
 
    void Awake()
    {
        bgm.clip = background;
        bgm.Play();

        if (instance != null)
            Destroy(gameObject);
        else
        {
            instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
    }
}