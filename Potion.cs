using UnityEngine;

public class Potion : MonoBehaviour
{
    public float bobAmount = 0.3f;
    public float bobSpeed = 2f;

    public AudioClip pickupSound;
    public AudioClip zoomSound;
    public float pickupVolume = 1f;
    public float zoomVolume = 1f;

    float startY;

    public void Init(float x, float y)
    {
        transform.position = new Vector3(x, y, 0f);
        startY = y;
        Destroy(gameObject, 30f);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float y = startY + Mathf.Sin(Time.time * bobSpeed) * bobAmount;
        transform.position = new Vector3(transform.position.x, y, 0f);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Player p = other.GetComponent<Player>();
        if (p == null) return;

        p.StartSpeedBoost();

        AudioSource.PlayClipAtPoint(pickupSound, Camera.main.transform.position, pickupVolume);
        AudioSource.PlayClipAtPoint(zoomSound, Camera.main.transform.position, zoomVolume);

        Destroy(gameObject);
    }
}
