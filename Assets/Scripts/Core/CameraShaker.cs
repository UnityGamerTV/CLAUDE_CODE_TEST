using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraShaker : Singleton<CameraShaker>
{
    [SerializeField] private float _shakeDuration  = 0.15f;
    [SerializeField] private float _shakeMagnitude = 0.1f;

    private Coroutine _shakeCoroutine;

    public void ShakeOnce()
    {
        if (_shakeCoroutine != null) StopCoroutine(_shakeCoroutine);
        _shakeCoroutine = StartCoroutine(ShakeRoutine());
    }

    private IEnumerator ShakeRoutine()
    {
        Vector3 origin  = transform.localPosition;
        float   elapsed = 0f;

        while (elapsed < _shakeDuration)
        {
            float t = 1f - elapsed / _shakeDuration;
            transform.localPosition = origin
                + (Vector3)(Random.insideUnitCircle * _shakeMagnitude * t);
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        transform.localPosition = origin;
        _shakeCoroutine = null;
    }
}
