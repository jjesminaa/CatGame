using UnityEngine;

public class Bat : MonoBehaviour
{
    public float bobAmount = 0.4f;
    public float bobSpeed = 2.5f;
    public float flapSpeed = 12f;
    public float flapAmount = 0.15f;

    float startY;
    float phase;
    Vector3 baseScale;

    public void Init(float x, float y)
    {
        transform.position = new Vector3(x, y, 0f);
        startY = y;
        phase = Random.value * Mathf.PI * 2f;
        baseScale = transform.localScale;
        Destroy(gameObject, 30f);
    }

    void Update()
    {
        float y = startY + Mathf.Sin(Time.time * bobSpeed + phase) * bobAmount;
        transform.position = new Vector3(transform.position.x, y, 0f);

        float flap = 1f + Mathf.Sin(Time.time * flapSpeed) * flapAmount;
        transform.localScale = new Vector3(baseScale.x, baseScale.y * flap, baseScale.z);
    }
}
