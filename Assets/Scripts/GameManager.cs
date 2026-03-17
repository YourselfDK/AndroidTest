using UnityEngine;
using TMPro;
using NUnit.Framework;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public GameObject[] brickPref = new GameObject[2];

    //public static List<GameObject> aliveBricks = new List<GameObject>();

    public GameObject powerProjectile;

    [SerializeField] float spawnRate;

    bool gameStarted = false;

    private Player player;

    Vector2 screenPos;

    [SerializeField] TextMeshProUGUI scoreText;

    protected float pushForce = 50f;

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
    public void ActivatePowerProjectile()
    {
        Debug.Log("Projectile fired");
        Vector2 playerPos = player.transform.position;
        //powerProjectile = new GameObject();
        Instantiate(powerProjectile, playerPos, Quaternion.identity);
    }
    public void PushBrickUpward()
    {
        Debug.Log("Something happened");
       GameObject[] aliveBricks = GameObject.FindGameObjectsWithTag("Enemy");
        for (int i = 0; i < aliveBricks.Length; i++)
        {
            aliveBricks[i].GetComponent<Rigidbody2D>().AddForce(transform.up * pushForce, ForceMode2D.Impulse);
            //Add some random deviation to the direction they are pushed?
        }
    }
}
