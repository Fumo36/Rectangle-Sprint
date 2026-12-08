using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class GameController : MonoBehaviour
{
    Vector2 startPos;
    public SpriteRenderer playerSpriteRenderer;
    AudioManager audioManager;
    Rigidbody2D playerRb;
    [SerializeField] private GameObject vfx1;

    private void Awake()
    {
        playerRb = GetComponent<Rigidbody2D>();
        audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
    }
    private void Start()
    {
        startPos = transform.position;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Obstacle"))
        {
            Die();
            GameObject particleA = Instantiate(vfx1, playerRb.transform.position, Quaternion.identity);
            particleA.SetActive(true);

            Destroy(particleA, 1f);
        }
    }


    private void Die()
    {
        StartCoroutine(Respawn(0.5f));
        playerSpriteRenderer.enabled = false;
        playerRb.simulated = false;
        audioManager.PlaySFX(audioManager.death);
    }

    private IEnumerator Respawn(float duration)
    {
        playerRb.simulated = false;
        transform.localScale = new Vector3(0, 0, 0);
        playerRb.linearVelocity = new Vector2(0, 0);
        yield return new WaitForSeconds(duration);
        transform.position = startPos;
        transform.localScale = new Vector3(1, 1, 1);
        playerRb.simulated = true;
        playerSpriteRenderer.enabled = true;
    }
}
