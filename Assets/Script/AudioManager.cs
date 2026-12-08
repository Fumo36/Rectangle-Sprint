using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    [Header("Audio Sources")]
    [SerializeField] AudioSource SFXSource;

    [Header("Audio Clips")]
    public AudioClip death;
    public AudioClip jump;
    public AudioClip levelComplete;
    public AudioClip teleportIn;
    public AudioClip teleportOut;

    /*void Update()
    {
        if(SceneManager.GetActiveScene().buildIndex == 0)
        {
            StopBGM();
        }
    }
    private void Start()
    {
        musicSource.clip = background;
        musicSource.Play();
    }*/

    public void PlaySFX(AudioClip clip)
    {
        SFXSource.PlayOneShot(clip);
    }

   /* public void StopBGM()
    {
        musicSource.Stop();
    }*/

}
