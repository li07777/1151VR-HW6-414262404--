
using UnityEngine;
using TMPro;

public class GameDirector : MonoBehaviour
{
    [Header("UI 文字")]
    public TMP_Text scoreText;
    public TMP_Text timerText;
    public TMP_Text gameOverText;

    [Header("遊戲設定")]
    [Min(1f)]
    public float gameDuration = 60f;

    [Header("Factory")]
    public ItemFactory itemFactory;

    [Header("難度設定（剩餘時間比例）")]
    [Range(0f, 1f)]
    public float stage2Threshold = 0.75f;

    [Range(0f, 1f)]
    public float stage3Threshold = 0.50f;

    [Range(0f, 1f)]
    public float finalStageThreshold = 0.1667f;

    [Header("第一階段")]
    public float stage1Interval = 1.5f;
    public float stage1Speed = 2.5f;

    [Range(0f, 1f)]
    public float stage1BombRate = 0.20f;

    [Header("第二階段")]
    public float stage2Interval = 1.0f;
    public float stage2Speed = 3.5f;

    [Range(0f, 1f)]
    public float stage2BombRate = 0.35f;

    [Header("第三階段")]
    public float stage3Interval = 0.7f;
    public float stage3Speed = 4.5f;

    [Range(0f, 1f)]
    public float stage3BombRate = 0.50f;

    [Header("最後階段")]
    public float finalInterval = 0.8f;
    public float finalSpeed = 3.5f;

    [Range(0f, 1f)]
    public float finalBombRate = 0.30f;

    private int score = 0;
    private float remainingTime;
    private bool isPlaying = true;
    private int currentStage = -1;

    public bool IsPlaying
    {
        get { return isPlaying; }
    }

    void Awake()
    {
        if (itemFactory == null)
        {
            itemFactory =
                FindFirstObjectByType<ItemFactory>();
        }
    }

    void Start()
    {
        remainingTime = gameDuration;
        score = 0;
        isPlaying = true;

        if (gameOverText != null)
        {
            gameOverText.gameObject.SetActive(false);
        }

        UpdateDifficulty();
        UpdateUI();
    }

    void Update()
    {
        if (!isPlaying)
        {
            return;
        }

        remainingTime -= Time.deltaTime;

        if (remainingTime <= 0f)
        {
            remainingTime = 0f;
            EndGame();
        }
        else
        {
            UpdateDifficulty();
        }

        UpdateUI();
    }

    void UpdateDifficulty()
    {
        if (itemFactory == null)
        {
            return;
        }

        float timeRatio =
            remainingTime / gameDuration;

        int newStage;

        if (timeRatio > stage2Threshold)
        {
            newStage = 1;
        }
        else if (timeRatio > stage3Threshold)
        {
            newStage = 2;
        }
        else if (timeRatio > finalStageThreshold)
        {
            newStage = 3;
        }
        else
        {
            newStage = 4;
        }

        if (newStage == currentStage)
        {
            return;
        }

        currentStage = newStage;

        switch (currentStage)
        {
            case 1:
                itemFactory.SetParameters(
                    stage1Interval,
                    stage1Speed,
                    stage1BombRate
                );
                break;

            case 2:
                itemFactory.SetParameters(
                    stage2Interval,
                    stage2Speed,
                    stage2BombRate
                );
                break;

            case 3:
                itemFactory.SetParameters(
                    stage3Interval,
                    stage3Speed,
                    stage3BombRate
                );
                break;

            case 4:
                itemFactory.SetParameters(
                    finalInterval,
                    finalSpeed,
                    finalBombRate
                );
                break;
        }

        Debug.Log(
            "進入第 " + currentStage +
            " 階段！剩餘時間：" +
            remainingTime.ToString("F1")
        );
    }

    public void GetApple()
    {
        if (!isPlaying)
        {
            return;
        }

        score += 100;
        UpdateUI();

        Debug.Log("接住蘋果！分數：" + score);
    }

    public void GetBomb()
    {
        if (!isPlaying)
        {
            return;
        }

        score /= 2;
        UpdateUI();

        Debug.Log("接住炸彈！分數：" + score);
    }

    void UpdateUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }

        if (timerText != null)
        {
            timerText.text =
                "Time: " +
                Mathf.CeilToInt(remainingTime);
        }
    }

    void EndGame()
    {
        if (!isPlaying)
        {
            return;
        }

        isPlaying = false;

        if (itemFactory != null)
        {
            itemFactory.StopFactory();
        }

        if (gameOverText != null)
        {
            gameOverText.gameObject.SetActive(true);

            gameOverText.text =
                "TIME UP!\nFinal Score: " + score;
        }

        Debug.Log(
            "遊戲結束！最終分數：" + score
        );
    }
}
