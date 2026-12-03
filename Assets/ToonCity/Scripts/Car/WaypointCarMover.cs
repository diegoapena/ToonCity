using UnityEngine;

public class WaypointCarMover : MonoBehaviour
{
    [SerializeField] private Vector3 startPoint;
    [SerializeField] private Vector3 endPoint;
    [SerializeField, Min(0.1f)] private float speed = 7f;
    [SerializeField] private bool startMovingTowardEnd = true;

    private bool towardEnd;

    private void Start()
    {
        towardEnd = startMovingTowardEnd;
    }

    private void Update()
    {
        Vector3 target = towardEnd ? endPoint : startPoint;
        Vector3 next = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
        Vector3 direction = next - transform.position;
        if (direction.sqrMagnitude > 0.0001f)
            transform.rotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
        transform.position = next;
        if ((transform.position - target).sqrMagnitude < 0.01f)
            towardEnd = !towardEnd;
    }

    public void Configure(Vector3 start, Vector3 end, float moveSpeed, bool towardEndInitially)
    {
        startPoint = start;
        endPoint = end;
        speed = Mathf.Max(0.1f, moveSpeed);
        startMovingTowardEnd = towardEndInitially;
        towardEnd = towardEndInitially;
    }
}
