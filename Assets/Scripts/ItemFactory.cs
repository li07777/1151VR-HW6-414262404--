
using UnityEngine;

public class ItemFactory : MonoBehaviour
{
    [Header("物品 Prefab")]
    public GameObject applePrefab;
    public GameObject bombPrefab;

    [Header("產生參數")]
    [Min(0.1f)]
    public float interval = 1.5f;

    [Min(0.1f)]
    public float speed = 2.5f;

    [Range(0f, 1f)]
    public float bombRate = 0.2f;

    [Header("九宮格設定")]
    public float cellSize = 1f;
    public float spawnHeight = 4f;

    [Header("遊戲管理")]
    public GameDirector director;

    private float timer = 0f;
    private bool isSpawning = true;

    void Start()
    {
        if (director == null)
        {
            director =
                FindFirstObjectByType<GameDirector>();
        }
    }

    void Update()
    {
        if (!isSpawning)
        {
            return;
        }

        if (director != null && !director.IsPlaying)
        {
            return;
        }

        timer += Time.deltaTime;

        if (timer >= interval)
        {
            timer -= interval;
            SpawnItem();
        }
    }

    void SpawnItem()
    {
        if (applePrefab == null || bombPrefab == null)
        {
            Debug.LogWarning(
                "Factory 尚未設定 Apple 或 Bomb Prefab！"
            );
            return;
        }

        int gridX = Random.Range(-1, 2);
        int gridZ = Random.Range(-1, 2);

        Vector3 spawnPosition = new Vector3(
            gridX * cellSize,
            spawnHeight,
            gridZ * cellSize
        );

        bool isBomb = Random.value < bombRate;

        GameObject selectedPrefab =
            isBomb ? bombPrefab : applePrefab;

        GameObject item = Instantiate(
            selectedPrefab,
            spawnPosition,
            selectedPrefab.transform.rotation
        );

        ItemController controller =
            item.GetComponent<ItemController>();

        if (controller != null)
        {
            controller.dropSpeed = speed;
        }
        else
        {
            Debug.LogWarning(
                "產生的物品沒有 ItemController！"
            );
        }

        Debug.Log(
            "產生：" + (isBomb ? "Bomb" : "Apple")
            + " 位置：" + spawnPosition
        );
    }

    public void SetParameters(
        float newInterval,
        float newSpeed,
        float newBombRate)
    {
        interval = Mathf.Max(0.1f, newInterval);
        speed = Mathf.Max(0.1f, newSpeed);
        bombRate = Mathf.Clamp01(newBombRate);
    }

    public void StopFactory()
    {
        isSpawning = false;
    }

    public void StartFactory()
    {
        timer = 0f;
        isSpawning = true;
    }
}
