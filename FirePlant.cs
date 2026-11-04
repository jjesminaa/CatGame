using UnityEngine;

public class FirePlant : MonoBehaviour
{
    public float restHeight = 2f;
    public float triggerDistance = 8f;
    public float fireInterval = 1.5f;
    public GameObject fireballPrefab;
    public AudioClip fireSound;
    public float fireVolume = 0.6f;
    AudioSource audioSource;

    Transform player;
    float anchorY;
    int dir;
    bool triggered;
    float fireTimer;

    public void Init(Transform playerTransform, float anchor, bool onFloor)
    {
        audioSource = GetComponent<AudioSource>();
        player = playerTransform;
        anchorY = anchor;
        dir = onFloor ? 1 : -1;
        triggered = false;
        fireTimer = 0f;

        float baseHeight = GetComponent<SpriteRenderer>().sprite.bounds.size.y;
        Vector3 s = transform.localScale;
        transform.localScale = new Vector3(s.x, restHeight / baseHeight, s.z);
        transform.position = new Vector3(transform.position.x, anchorY + dir * restHeight / 2f, 0f);
    }

    void Update()
    {
        if (player == null) return;

        if (!triggered && transform.position.x - player.position.x < triggerDistance)
        {
            triggered = true;
        }

        if (!triggered) return;

        fireTimer -= Time.deltaTime;
        if (fireTimer <= 0f)
        {
            Fire();
            fireTimer = fireInterval;
        }
    }

    void Fire()
    {
        Vector3 spawn = new Vector3(transform.position.x, anchorY + dir * restHeight, 0f);
        GameObject ball = Instantiate(fireballPrefab, spawn, Quaternion.identity);
        ball.GetComponent<Fireball>().Init(dir);
        audioSource.PlayOneShot(fireSound, fireVolume);
    }
}