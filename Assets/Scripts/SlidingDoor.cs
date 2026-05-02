using UnityEngine;

public class SlidingDoor : MonoBehaviour
{
    public Vector3 openPosition;   
    public float speed = 2f;

    private Vector3 closedPosition;
    private bool isOpen = false;
    private bool isMoving = false;

    void Start()
    {
        closedPosition = transform.position;
    }

    void Update()
    {
        if (isMoving)
        {
            Vector3 target = isOpen ? openPosition : closedPosition;

            transform.position = Vector3.MoveTowards(
                transform.position,
                target,
                speed * Time.deltaTime
            );

            if (Vector3.Distance(transform.position, target) < 0.01f)
            {
                transform.position = target;
                isMoving = false;
            }
        }
    }

    void OnMouseDown()
    {
        isOpen = !isOpen;
        isMoving = true;
    }
}