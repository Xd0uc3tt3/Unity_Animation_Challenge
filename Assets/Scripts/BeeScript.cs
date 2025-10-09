using UnityEngine;

public class BobbingMotion : MonoBehaviour
{
    public float amplitude = 0.25f;
    public float speed = 2f;

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        transform.position = startPos + Vector3.up * Mathf.Sin(Time.time * speed) * amplitude;
    }
}

