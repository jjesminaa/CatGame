using UnityEngine;

public class Slime : MonoBehaviour
{
    public float walkSpeed = 1.5f;

    float minX;
    float maxX;
    int dir = 1;
    SpriteRenderer sr;

    public void Init(float leftX, float rightX)
    {
        sr = GetComponent<SpriteRenderer>();
        minX = leftX;
        maxX = rightX;

        if (maxX < minX)
        {
            float mid = (minX + maxX) / 2f;
            minX = mid;
            maxX = mid;
        }

        float x = Random.Range(minX, maxX);
        transform.position = new Vector3(x, transform.position.y, 0f);

        dir = Random.value < 0.5f ? 1 : -1;
        sr.flipX = dir < 0;
    }

    void Update()
    {
        float x = transform.position.x + dir * walkSpeed * Time.deltaTime;

        if (x > maxX)
        {
            x = maxX;
            dir = -1;
            sr.flipX = true;
        }
        else if (x < minX)
        {
            x = minX;
            dir = 1;
            sr.flipX = false;
        }

        transform.position = new Vector3(x, transform.position.y, 0f);

        if (Camera.main != null)
        {
            float camLeft = Camera.main.transform.position.x - Camera.main.orthographicSize * Camera.main.aspect;
            if (transform.position.x < camLeft - 5f)
            {
                Destroy(gameObject);
            }
        }
    }
}
