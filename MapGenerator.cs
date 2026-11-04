using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Timeline;

public class MapGenerator : MonoBehaviour
{
    public GameObject prevCeiling;
    public GameObject prevFloor;
    public GameObject ceiling;
    public GameObject floor;

    public GameObject player;

    public GameObject obstacle1;
    public GameObject obstacle2;
    public GameObject obstacle3;
    public GameObject obstacle4;

    public GameObject obstaclePrefab;
    public GameObject plantPrefab;

    public GameObject potionPrefab;

    public GameObject logPrefab;

    public GameObject prevBackground;
    public GameObject background;

    public GameObject batPrefab;

    public GameObject slimePrefab;

    public float minObstacleY;
    public float maxObstacleY;

    public float minObstacleSpace;
    public float maxObstacleSpace;

    public float minObstacleScaleY;
    public float maxObstacleScaleY;

    public float plantChance = 0.4f;

    public float potionYMargin = 1f;
    public float potionChance = 0.5f;

    public float batChance = 0.3f;
    public float batTopMargin = 1.5f;

    public float slimeChance = 0.3f;
    public float slimeMargin = 2f;

    public float firstObstacleDistance = 50f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        obstacle1 = GenerateObstacle(player.transform.position.x + firstObstacleDistance);
        obstacle2 = GenerateObstacle(obstacle1.transform.position.x);
        obstacle3 = GenerateObstacle(obstacle2.transform.position.x);
        obstacle4 = GenerateObstacle(obstacle3.transform.position.x);

        SpawnPotionBetween(obstacle3, obstacle4);
        SpawnBatBetween(obstacle2, obstacle3);
        SpawnSlimeBetween(obstacle3, obstacle4);
    }

    GameObject GenerateObstacle(float referenceX)
    {
        GameObject prefab;
        if (!LogExists())
        {
            prefab = logPrefab;
        }
        else
        {
            prefab = Random.value < plantChance ? plantPrefab : obstaclePrefab;
        }

        GameObject obstacle = GameObject.Instantiate(prefab);
        SetTransform(obstacle, referenceX);
        return obstacle;
    }

    bool LogExists()
    {
        GameObject[] all = { obstacle1, obstacle2, obstacle3, obstacle4 };
        foreach (GameObject o in all)
        {
            if (o != null && o.GetComponent<ObstacleBob>() != null)
            {
                return true;
            }
        }
        return false;
    }

    void SetTransform(GameObject obstacle, float referenceX)
    {
        float x = referenceX + Random.Range(minObstacleSpace, maxObstacleSpace);

        float floorTop = floor.GetComponent<SpriteRenderer>().bounds.max.y;
        float ceilingBottom = ceiling.GetComponent<SpriteRenderer>().bounds.min.y;

        if (obstacle.TryGetComponent(out FirePlant plant))
        {
            obstacle.transform.position = new Vector3(x, 0f, 0f);
            plant.Init(player.transform, floorTop, true);
            return;
        }

        if (obstacle.TryGetComponent(out ObstacleBob bob))
        {
            float height = obstacle.GetComponent<SpriteRenderer>().bounds.size.y;
            float margin = bob.bobAmount + 0.2f;
            float minY = floorTop + height / 2f + margin;
            float maxY = ceilingBottom - height / 2f - margin;
            float y = maxY > minY ? Random.Range(minY, maxY) : (floorTop + ceilingBottom) / 2f;

            obstacle.transform.position = new Vector3(x, y, 0f);
            bob.Init(y);
            return;
        }

        SpriteRenderer sr = obstacle.GetComponent<SpriteRenderer>();
        float baseHeight = sr.sprite.bounds.size.y;
        float groundHeight = Random.Range(minObstacleScaleY, maxObstacleScaleY);
        obstacle.transform.localScale = new Vector3(obstacle.transform.localScale.x, groundHeight / baseHeight, obstacle.transform.localScale.z);
        obstacle.transform.position = new Vector3(x, floorTop + groundHeight / 2f, 0f);
    }

    // Update is called once per frame
    void Update()
    {
        Camera cam = Camera.main;
        float camLeft = cam.transform.position.x - cam.orthographicSize * cam.aspect;

        float width = floor.GetComponent<SpriteRenderer>().bounds.size.x;
        float backRightEdge = prevFloor.transform.position.x + width / 2f;

        if (camLeft > backRightEdge) {
            prevFloor.transform.position = new Vector3(floor.transform.position.x + width, prevFloor.transform.position.y, 0);
            prevCeiling.transform.position = new Vector3(ceiling.transform.position.x + width, prevCeiling.transform.position.y, 0);

            (floor, prevFloor) = (prevFloor, floor);
            (ceiling, prevCeiling) = (prevCeiling, ceiling);
        }

        float bgWidth = background.GetComponent<SpriteRenderer>().bounds.size.x;
        float backBGRightEdge = prevBackground.transform.position.x + width / 2f;

        if (camLeft > backBGRightEdge)
        {
            prevBackground.transform.position = new Vector3(background.transform.position.x + bgWidth + 25f, prevBackground.transform.position.y, 0);

            (background, prevBackground) = (prevBackground, background);
        }

        if (player.transform.position.x > obstacle2.transform.position.x)
        {
            GameObject old = obstacle1;
            obstacle1 = obstacle2;
            obstacle2 = obstacle3;
            obstacle3 = obstacle4;
            Destroy(old);
            obstacle4 = GenerateObstacle(obstacle3.transform.position.x);
            SpawnPotionBetween(obstacle3, obstacle4);
            SpawnBatBetween(obstacle2, obstacle3);
            SpawnSlimeBetween(obstacle3, obstacle4);
        }
    }

    void SpawnPotionBetween(GameObject a, GameObject b)
    {
        if (Random.value > potionChance) return;

        float midX = (a.transform.position.x + b.transform.position.x) / 2f;

        float floorTop = floor.GetComponent<SpriteRenderer>().bounds.max.y;
        float ceilingBottom = ceiling.GetComponent<SpriteRenderer>().bounds.min.y;
        float y = Random.Range(floorTop + potionYMargin, ceilingBottom - potionYMargin);

        GameObject potion = Instantiate(potionPrefab);
        potion.GetComponent<Potion>().Init(midX, y);
    }

    void SpawnBatBetween(GameObject a, GameObject b)
    {
        if (Random.value > batChance) return;

        float midX = (a.transform.position.x + b.transform.position.x) / 2f;
        float ceilingBottom = ceiling.GetComponent<SpriteRenderer>().bounds.min.y;
        float y = ceilingBottom - batTopMargin;

        GameObject bat = Instantiate(batPrefab);
        bat.GetComponent<Bat>().Init(midX + 3f, y);
    }

    void SpawnSlimeBetween(GameObject a, GameObject b)
    {
        if (Random.value > slimeChance) return;

        float leftX = a.transform.position.x + slimeMargin;
        float rightX = b.transform.position.x - slimeMargin;

        GameObject slime = Instantiate(slimePrefab);
        slime.GetComponent<Slime>().Init(leftX, rightX);
    }
}
