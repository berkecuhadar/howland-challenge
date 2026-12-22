using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    private Vector3 initPos;
    Coroutine shake_;
    void Awake()
    {
        initPos = transform.position;
    }
    public void Shake()
    {
        if (shake_ != null)
        {
            StopCoroutine(shake_);
        }
        shake_ = StartCoroutine(Shaking());
    }
    private IEnumerator Shaking()
    {
        const float duration = 0.15f;
        for (float time = 0f; time < duration; time += Time.deltaTime)
        {
            transform.position = initPos + (Vector3)(Random.insideUnitCircle * 0.1f);
            yield return null;
        }
        transform.position = initPos;
    }
}