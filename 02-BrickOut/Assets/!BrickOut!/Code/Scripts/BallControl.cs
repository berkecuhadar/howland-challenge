using UnityEngine;
using UnityEngine.InputSystem;

public class BallControl : MonoBehaviour
{
    [SerializeField] private PaddleControl paddle;
    [SerializeField] private float speed = 7f;
    [SerializeField] private Vector3 offset = new(0, 0.19f, 0);
    private Vector3 dir = Vector3.zero;
    private bool isFlying = false;

    void Update()
    {
        if (!isFlying)
        {
            transform.position = paddle.transform.position + offset;

            if (Keyboard.current.spaceKey.wasPressedThisFrame || Mouse.current.leftButton.wasPressedThisFrame)
            {
                dir = Quaternion.Euler(0, 0, -30f) * Vector2.up;
                isFlying = true;
            }
            return;
        }

        float step = speed * Time.deltaTime;
        RaycastHit2D hit = Physics2D.CircleCast(transform.position, 0.15f, dir, step);

        if (hit)
        {
            transform.position = hit.centroid + hit.normal * 0.01f;
            dir = Vector2.Reflect(dir, hit.normal);
        }
        else
        {
            transform.position += step * dir;
        }

        if (transform.position.y < -5.2f) isFlying = false;
    }

}