using UnityEngine;
using UnityEngine.Rendering;

abstract class BaseEnemy : MonoBehaviour
{
    Rigidbody2D rb;
    protected float gravityScale = 1f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = gravityScale;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 viewportPos = Camera.main.WorldToViewportPoint(transform.position);

        if (viewportPos.y < 0f)
        {
            Destroy(gameObject);
        }
    }
}
