using UnityEngine;
using System.Collections;

public class MovingPlatform : MonoBehaviour
{
    [Range(0, 10)]
    public float speed;
    Vector3 targetPos;
    public GameObject path;
    public Transform[] pathPoints;
    int pointIndex;
    int pointCount;
    int direction = 1;
    MovementController movementController;

    private void Awake()
    {
        movementController = FindAnyObjectByType<MovementController>();
        pathPoints = new Transform[path.transform.childCount];
        for (int i = 0; i < path.transform.childCount; i++)
        {
            pathPoints[i] = path.transform.GetChild(i);
        }
    }

   private void Start()
    {
        pointIndex = 0;
        targetPos = pathPoints[pointIndex].position;
        pointCount = pathPoints.Length;

    }

   private void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, targetPos, speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, targetPos) < 0.1f)
        {
           NextPoint();
        }
    }

    private void NextPoint()
    {
        pointIndex += direction;

        if (pointIndex >= pointCount)
        {
            pointIndex = pointCount - 1;
            direction = -1;
        }
        else if (pointIndex < 0)
        {
            pointIndex = 0;
            direction = 1;
        }

        targetPos = pathPoints[pointIndex].position;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.transform.SetParent(transform);
            Debug.Log("Player is on the platform");
            movementController.holdForce = 11.5f;
            Rigidbody2D playerRb = collision.gameObject.GetComponent<Rigidbody2D>();
            playerRb.interpolation = RigidbodyInterpolation2D.None;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.transform.SetParent(null);
            StartCoroutine(ResetHoldForce());
            Rigidbody2D playerRb = collision.gameObject.GetComponent<Rigidbody2D>();
            playerRb.interpolation = RigidbodyInterpolation2D.Interpolate;
        }
    }

    private IEnumerator ResetHoldForce()
    {
        yield return new WaitForSeconds(0.2f);
        movementController.holdForce = 9.5f;
    }
}
