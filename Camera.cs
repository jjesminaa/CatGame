using UnityEngine;

public class CameraScroll : MonoBehaviour
{
    public Player player;
    public float scrollSpeed = 5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (player.gameOver)
        {
            return;
        }

        transform.position += Vector3.right * scrollSpeed * player.SpeedMultiplier * Time.deltaTime;
    }
}
