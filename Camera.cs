using UnityEngine;

public class CameraScroll : MonoBehaviour
{
    public Player player;
    public float scrollSpeed = 5f;

    void Start()
    {
        
    }

    void Update()
    {
        if (player.gameOver)
        {
            return;
        }

        transform.position += Vector3.right * scrollSpeed * player.SpeedMultiplier * Time.deltaTime;
    }
}
