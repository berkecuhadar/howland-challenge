using UnityEngine;

public class BreathText : MonoBehaviour
{
    [SerializeField] private float speed = 3f;
    [SerializeField] private float minScale = 0.95f;
    [SerializeField] private float maxScale = 1.05f;

    void Update()
    {
        var a = (Mathf.Sin(Time.unscaledTime * speed) + 1f) * 0.5f;
        var b = Mathf.Lerp(minScale, maxScale, a);
        transform.localScale = Vector3.one * b;
    }
}