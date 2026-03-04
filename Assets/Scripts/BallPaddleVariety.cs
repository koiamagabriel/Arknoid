using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class BallPaddleVariety : MonoBehaviour
{
    public int hitsPerChange = 4;

    // Quanto a bola pode "virar" quando bater 4x no paddle
    public float minAngle = 15f;
    public float maxAngle = 40f;

    // Evita ficar "quase reta" (muito vertical)
    public float minAbsX = 1.5f;

    private Rigidbody2D rb;
    private int paddleHits = 0;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.collider.CompareTag("Paddle")) return;

        paddleHits++;

        if (paddleHits % hitsPerChange != 0) return;

        Vector2 v = rb.linearVelocity;
        float speed = v.magnitude;

        // Se por algum motivo estiver parado, não tenta ajustar
        if (speed < 0.1f) return;

        // Escolhe um ângulo aleatório (pra esquerda ou direita)
        float angle = Random.Range(minAngle, maxAngle);
        if (Random.value < 0.5f) angle = -angle;

        // Rotaciona a velocidade mantendo o módulo
        Vector2 newV = Rotate(v, angle).normalized * speed;

        // Garante que não fique "reta demais"
        if (Mathf.Abs(newV.x) < minAbsX)
        {
            newV.x = Mathf.Sign(newV.x == 0 ? Random.Range(-1f, 1f) : newV.x) * minAbsX;
            newV = newV.normalized * speed;
        }

        rb.linearVelocity = newV;
        rb.WakeUp();
    }

    Vector2 Rotate(Vector2 v, float degrees)
    {
        float rad = degrees * Mathf.Deg2Rad;
        float cos = Mathf.Cos(rad);
        float sin = Mathf.Sin(rad);
        return new Vector2(v.x * cos - v.y * sin, v.x * sin + v.y * cos);
    }
}