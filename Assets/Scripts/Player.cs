using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    [SerializeField] float moveSpeed;
    Rigidbody2D rb;

    [SerializeField] InputSys inputSys;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public DodgerAttributes playerStats;

    [SerializeField] TextMeshProUGUI healthText;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        playerStats = new DodgerAttributes(0, 4, 4);
        UpdateHealthText(playerStats.getHealth());
    }

    // Update is called once per frame
    void Update()
    {
        int moveDir = 0;

        Vector2 screenPos;

        if (inputSys.IsPressing(out screenPos)) //out returns a function, in addtition, to what it will normally output. In this case it also outputs the screen position.
        {
            Vector3 touchPos = Camera.main.ScreenToWorldPoint
                (new Vector3(screenPos.x, screenPos.y, 0f));

            if(touchPos.x < 0)
            {
                moveDir = -1;
            }
            else
            {
                moveDir = 1;
            }
        }
        Vector3 viewportPos = Camera.main.WorldToViewportPoint(rb.position);

        if ((viewportPos.x <= 0f && moveDir < 0) || (viewportPos.x >= 1 && moveDir > 0))
        {
            moveDir = 0;

        }

        rb.linearVelocityX = moveDir * moveSpeed;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            playerStats.changeHealth(-1);
            UpdateHealthText(playerStats.getHealth());
            if (playerStats.getHealth() <= 0)
            {
                SceneManager.LoadScene(0);
            }
        }
    }
    void UpdateHealthText(int health)
    {
        healthText.text = health.ToString() + " Hp";
    }
}
