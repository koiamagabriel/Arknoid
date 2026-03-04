using UnityEngine;

public enum PowerUpType
{
    ExpandPaddle,
    MultiBall,
    SlowBall
}

public class PowerUp : MonoBehaviour
{
    public PowerUpType type;
    public float fallSpeed = 3.5f;
    public float destroyY = -6.5f;

    void Update()
    {
        transform.position += Vector3.down * fallSpeed * Time.deltaTime;
        if (transform.position.y < destroyY) Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Paddle")) return;

        PaddlePowerUps p = other.GetComponent<PaddlePowerUps>();
        if (p != null) p.Apply(type);

        Destroy(gameObject);
    }
}