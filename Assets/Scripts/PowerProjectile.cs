using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class PowerProjectile : MonoBehaviour
{
    Rigidbody2D rb;
    [SerializeField] protected float gravityScale = -1.5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = gravityScale;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 viewportPos = Camera.main.WorldToViewportPoint(transform.position);

        if (viewportPos.y > 10f)
        {
            Destroy(gameObject);
        }
    }
}
