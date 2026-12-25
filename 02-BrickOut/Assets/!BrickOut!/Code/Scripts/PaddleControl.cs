using UnityEngine;
using UnityEngine.InputSystem;
public class PaddleControl : MonoBehaviour
{
    [SerializeField] private float speed = 14f;
    [SerializeField] private float mouseSens = 0.02f;
    [SerializeField] private SpriteRenderer paddleRenderer;
    [SerializeField] private SpriteRenderer wallRenderer;
    private float xMax;

    void Start()
    {
        paddleRenderer = GetComponent<SpriteRenderer>();
        float wallInner = Mathf.Abs(wallRenderer.transform.position.x) - wallRenderer.size.x / 2f;
        xMax = wallInner - paddleRenderer.size.x / 2f;
    }
    void Update()
    {
        float posX = 0;
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
        {
            posX--;
        }
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
        {
            posX++;
        }

        Vector3 pos = transform.position;
        pos.x += posX * speed * Time.deltaTime;
        pos.x += Mouse.current.delta.ReadValue().x * mouseSens;
        pos.x = Mathf.Clamp(pos.x, -xMax, xMax);
        transform.position = pos;

    }
}