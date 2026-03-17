using UnityEngine;

class SlowEnemy : BaseEnemy
{
    private void Awake()
    {
        GetComponent<SpriteRenderer>().color = Color.blue;
        gravityScale = 0.5f;
    }
}
