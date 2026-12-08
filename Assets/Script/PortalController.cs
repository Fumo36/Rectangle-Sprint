using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class TeleportController : MonoBehaviour
{
    public Transform teleportTarget;
    GameObject player;
    Animation anim;
    Rigidbody2D playerRb;
    AudioManager audioManager;

    private void Awake()
    {
        audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
        player = GameObject.FindGameObjectWithTag("Player");
        anim = player.GetComponent<Animation>();
        playerRb = player.GetComponent<Rigidbody2D>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if(Vector2.Distance(player.transform.position, transform.position) > 0.3f)
            {
                StartCoroutine(PortalIn());
            }
        }
    }
    IEnumerator PortalIn()
    {
        playerRb.simulated = false;
        audioManager.PlaySFX(audioManager.teleportIn);
        anim.Play("Portal In");
        StartCoroutine(MoveInPortal());
        yield return new WaitForSeconds(0.35f);
        player.transform.position = teleportTarget.position;
        playerRb.linearVelocity = Vector2.zero;
        audioManager.PlaySFX(audioManager.teleportOut);
        anim.Play("Portal Out");
        yield return new WaitForSeconds(0.35f);
        playerRb.simulated = true;
    }

    IEnumerator MoveInPortal()
    {
        float timer = 0;
        while (timer < 0.35f)
        {       
            player.transform.position = Vector2.MoveTowards(player.transform.position, transform.position, 3 * Time.deltaTime);
            yield return new WaitForEndOfFrame();
            timer += Time.deltaTime;
        }
    }
}
