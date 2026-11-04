using UnityEngine;

public class ObstacleBob : MonoBehaviour
{
    public float bobAmount = 0.5f;
    public float bobSpeed = 2f;

    float baseY;
    float phase;

    public void Init(float y)
    {
        baseY = y;
        phase = Random.value * Mathf.PI * 2f;
    }

    void Update()
    {
        float y = baseY + Mathf.Sin(Time.time * bobSpeed + phase) * bobAmount;
        transform.position = new Vector3(transform.position.x, y, 0f);
    }
}