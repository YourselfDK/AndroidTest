using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public GameObject[] brickPref = new GameObject[2];

    [SerializeField] float spawnRate;

    bool gameStarted = false;

    private Player player;

    Vector2 screenPos;

    [SerializeField] TextMeshProUGUI scoreText;

    private void Start()
    {
        player = FindFirstObjectByType<Player>();
    }

    void SpawnEnemy()
    {
        float randomX = Random.Range(0f, 1f);

        Vector2 viewPortPos = new Vector2(randomX, 1f);

        Vector2 worldPos = Camera.main.ViewportToWorldPoint(viewPortPos);

        int randomIndex = Random.Range(0, brickPref.Length);
        Instantiate(brickPref[randomIndex], worldPos, Quaternion.identity);

        player.playerStats.changeScore(1);

        UpdateScoreText(player.playerStats.getScore());
    }
    void StartSpawning()
    {
        InvokeRepeating("SpawnEnemy", 0.5f, spawnRate);
    }

    private void Update()
    {
        if(transform.GetComponent<InputSys>().IsPressing(out screenPos) && !gameStarted)
        {
            StartSpawning();
            gameStarted = true;
        }

        Debug.Log("Current Score:" + player.playerStats.getScore());
        Debug.Log("Current Health:" + player.playerStats.getHealth());

    }

    void UpdateScoreText(int score)
    {
        scoreText.text = score.ToString();
    }
}
