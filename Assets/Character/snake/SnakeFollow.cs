using UnityEngine;

public class SnakeFollow : MonoBehaviour
{
    public Transform target;     // drag the Player here
    public float speed = 3f;
    public float stopDistance = 1.5f;

    void Update()
    {
        if (target == null) return;

        Vector3 lookPos = target.position;
        lookPos.y = transform.position.y;   // stay upright
        transform.LookAt(lookPos);

        if (Vector3.Distance(transform.position, target.position) > stopDistance)
        {
            transform.position = Vector3.MoveTowards(
                transform.position, target.position, speed * Time.deltaTime);
        }
    }
}