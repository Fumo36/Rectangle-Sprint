using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class MovingObstacle : MonoBehaviour
{
    [Range(0, 10)]
    public float speed;
    Vector3 targetPos;
    public GameObject path;
    public Transform[] pathPoints;
    int pointIndex;
    int pointCount;
    int direction = 1;
    [Range(0, 5)]
    public float waitTime;
    float speedMultiplier = 1;
    
    private void Awake()
    {
        pathPoints = new Transform[path.transform.childCount];
        for(int i = 0; i < path.transform.childCount; i++)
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
        var step = speed * speedMultiplier * Time.deltaTime;
        transform.position = Vector3.MoveTowards(transform.position, targetPos, step);

        if (Vector3.Distance(transform.position, targetPos) < 0.1f)
        {
            NextPoint();
        }
    }

    private void NextPoint()
    {
        pointIndex += direction;
        if ( pointIndex >= pointCount)
        {
            pointIndex = pointCount - 1;
            direction = -1;
        }
        if (pointIndex < 0)
        {
            pointIndex = 0;
            direction = 1;
        }
        targetPos = pathPoints[pointIndex].position;
        StartCoroutine(Wait());
    }

    IEnumerator Wait()
    {
        speedMultiplier = 0;
        yield return new WaitForSeconds(waitTime);
        speedMultiplier = 1;
    }
}
