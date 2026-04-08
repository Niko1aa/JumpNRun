using UnityEngine;

public class PlatformMovement : MonoBehaviour
{
    [SerializeField] private float platformSpeed = 1f;
    [SerializeField] private Vector3 start;
    [SerializeField] private Vector3 end;

    private Vector3 lastPosition;
    private Vector3 velocity;

    public Vector3 GetVelocity()
    {
        return velocity;
    }

    void Start()
    {
        lastPosition = transform.position;
    }

    void FixedUpdate()
    {
        float t = Mathf.PingPong(Time.time * platformSpeed, 1.0f);
        Vector3 newPosition = Vector3.Lerp(start, end, t);

        velocity = (newPosition - lastPosition) / Time.fixedDeltaTime;

        transform.position = newPosition;
        lastPosition = newPosition;
    }
}