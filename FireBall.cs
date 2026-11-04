using UnityEngine;

public class Fireball : MonoBehaviour
{
    public float speed = 6f;
    public float lifetime = 4f;

    int dir;

    public void Init(int direction)
    {
        dir = direction;
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        transform.position += Vector3.up * dir * speed * Time.deltaTime;
    }
}