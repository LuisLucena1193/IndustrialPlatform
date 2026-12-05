using UnityEngine;
using UnityEngine.Events;

public class MovingObject : MonoBehaviour
{
    public float speed = 2f;

    public Transform startPoint;
    public Transform endPoint;

    public bool loop = false;

    public UnityEvent onCycleComplete;

    private bool isMoving = false;
    private bool goingToEnd = true;
    private Vector3 startPosition;
    private Vector3 endPosition;

    void Start()
    {
        startPosition = transform.position;
        endPosition = startPosition + (endPoint.position - startPoint.position);
    }

    void Update()
    {
        if (!isMoving) return;

        Vector3 target = goingToEnd ? endPosition : startPosition;
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);

        if (transform.position != target) return;

        if (goingToEnd)
        {
            goingToEnd = false;
            return;
        }

        goingToEnd = true;
        if (!loop)
        {
            isMoving = false;
            onCycleComplete?.Invoke();
        }
    }

    public void startMoving()
    {
        isMoving = true;
    }
}
