using UnityEngine;

class FastEnemy : BaseEnemy
{
    private void Awake()
    {
        GetComponent<SpriteRenderer>().color = Color.red;
        gravityScale = 2f;
    }
}
