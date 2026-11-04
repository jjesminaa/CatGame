using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    Rigidbody2D body;

    public bool gameOver = false;

    public float riseSpeed = 6f;
    public float riseAcceleration = 25f;
    public float maxFallSpeed = 8f;
    public float gravity = 1f;
    public float crashGravity = 3f;

    public float invincibleDuration = 3f;
    public float blinkInterval = 0.2f;

    public float speedBoostMultiplier = 1.5f;
    public float speedBoostDuration = 5f;

    public float launchRiseSpeed = 3f;

    bool hasBeenHit;

    float invincibleTimer;

    float boostTimer;
    float currentMultiplier = 1f;

    float launchTimer;

    SpriteRenderer[] renderers;

    public Transform broom;
    public Transform cat;

    public float broomSpinSpeed = 300f;

    public float launchDuration = 1f;
    public float launchSpeedMultiplier = 3f;

    public AudioSource audioSource;
    public AudioClip firstHitSound;
    public AudioClip hitSound;
    public AudioClip meowSound;

    public float firstHitVolume = 1f;
    public float hitVolume = 1f;
    public float meowVolume = 1f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        body = GetComponent<Rigidbody2D>();
        body.gravityScale = gravity;

        renderers = GetComponentsInChildren<SpriteRenderer>();
    }

    void SetVisible(bool visible)
    {
        foreach (SpriteRenderer r in renderers)
        {
            r.enabled = visible;
        }
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (gameOver)
        {
            return;
        }

        body.gravityScale = gravity * (launchTimer > 0f ? 1f : SpeedMultiplier);

        float vy = body.linearVelocity.y;

        float currentRise = launchTimer > 0f ? launchRiseSpeed : riseSpeed;

        if (Input.GetMouseButton(0) || launchTimer > 0f)
        {
            vy = Mathf.MoveTowards(vy, currentRise * SpeedMultiplier, riseAcceleration * SpeedMultiplier * Time.fixedDeltaTime);
        }

        vy = Mathf.Max(vy, -maxFallSpeed * SpeedMultiplier);
        body.linearVelocity = new Vector2(body.linearVelocity.x, vy);
    }

    void Update()
    {
        if (invincibleTimer > 0f)
        {
            invincibleTimer -= Time.deltaTime;
            SetVisible(Mathf.FloorToInt(Time.time / blinkInterval) % 2 == 0);

            if (invincibleTimer <= 0f)
            {
                SetVisible(true);
            }
        }

        if (boostTimer > 0f && !gameOver)
        {
            boostTimer -= Time.deltaTime;
        }

        float target = boostTimer > 0f ? speedBoostMultiplier : 1f;
        currentMultiplier = Mathf.MoveTowards(currentMultiplier, target, 2f * Time.deltaTime);

        if (launchTimer > 0f && !gameOver)
        {
            launchTimer -= Time.deltaTime;
        }
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (gameOver || !collider.CompareTag("Obstacle"))
        {
            return;
        }

        if (invincibleTimer > 0f)
        {
            return;
        }

        if (!hasBeenHit)
        {
            hasBeenHit = true;
            invincibleTimer = invincibleDuration;
            audioSource.PlayOneShot(firstHitSound, firstHitVolume);
            return;
        }

        gameOver = true;

        audioSource.PlayOneShot(hitSound, hitVolume);
        audioSource.PlayOneShot(meowSound, meowVolume);

        SetVisible(true);

        body.bodyType = RigidbodyType2D.Dynamic;
        body.gravityScale = crashGravity;
        body.linearVelocity = new Vector2(0f, 2f);
        body.angularVelocity = 200f;

        broom.SetParent(null);
        Rigidbody2D broomBody = broom.gameObject.AddComponent<Rigidbody2D>();
        broomBody.gravityScale = crashGravity;
        broomBody.linearVelocity = new Vector2(3f, 4f);
        broomBody.angularVelocity = broomSpinSpeed;

        Destroy(broom.gameObject, 5f);
    }

    public float SpeedMultiplier
    {
        get
        {
            float m = boostTimer > 0f ? speedBoostMultiplier : 1f;
            if (launchTimer > 0f)
            {
                m = Mathf.Max(m, Mathf.Lerp(1f, launchSpeedMultiplier, launchTimer / launchDuration));
            }
            return m;
        }
    }

    public void StartSpeedBoost()
    {
        boostTimer = speedBoostDuration;
    }

    public void Launch()
    {
        launchTimer = launchDuration;
    }
}
