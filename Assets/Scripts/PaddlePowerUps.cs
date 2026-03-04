using System.Collections;
using UnityEngine;

public class PaddlePowerUps : MonoBehaviour
{
    [Header("Expand Paddle")]
    public float expandMultiplier = 1.6f;
    public float expandDuration = 8f;

    [Header("Slow Ball (temporario)")]
    public float slowMultiplier = 0.7f;
    public float slowDuration = 5f;

    [Header("MultiBall")]
    public int extraBalls = 2;
    public float angleSpread = 20f;

    // quão longe as bolas novas nascem
    public float spawnRadius = 0.9f;

    // usado para checar se o local de spawn está livre
    public float overlapCheckRadius = 0.20f;

    // se a bola base estiver quase parada, usamos isso
    public float minBallSpeed = 10f;

    private Vector3 originalScale;
    private Coroutine expandRoutine;
    private Coroutine slowRoutine;

    void Start()
    {
        originalScale = transform.localScale;
    }

    public void Apply(PowerUpType type)
    {
        switch (type)
        {
            case PowerUpType.ExpandPaddle:
                ApplyExpand();
                break;

            case PowerUpType.SlowBall:
                ApplySlow();
                break;

            case PowerUpType.MultiBall:
                ApplyMultiBall();
                break;
        }
    }

    // --------------------
    // EXPAND
    // --------------------
    void ApplyExpand()
    {
        if (expandRoutine != null) StopCoroutine(expandRoutine);
        expandRoutine = StartCoroutine(ExpandTemporarily());
    }

    IEnumerator ExpandTemporarily()
    {
        transform.localScale = new Vector3(
            originalScale.x * expandMultiplier,
            originalScale.y,
            originalScale.z
        );

        yield return new WaitForSeconds(expandDuration);

        transform.localScale = originalScale;
        expandRoutine = null;
    }

    // --------------------
    // SLOW (5s)
    // --------------------
    void ApplySlow()
    {
        if (slowRoutine != null) StopCoroutine(slowRoutine);
        slowRoutine = StartCoroutine(SlowTemporarily());
    }

    IEnumerator SlowTemporarily()
    {
        ApplyMultiplierToAllBalls(slowMultiplier);
        yield return new WaitForSeconds(slowDuration);

        float undo = (slowMultiplier != 0f) ? (1f / slowMultiplier) : 1f;
        ApplyMultiplierToAllBalls(undo);

        slowRoutine = null;
    }

    void ApplyMultiplierToAllBalls(float mult)
    {
        GameObject[] balls = GameObject.FindGameObjectsWithTag("Ball");
        foreach (GameObject b in balls)
        {
            Rigidbody2D rb = b.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = rb.linearVelocity * mult;
                rb.sleepMode = RigidbodySleepMode2D.NeverSleep;
                rb.WakeUp();
            }
        }
    }

    // --------------------
    // MULTIBALL (corrigido)
    // --------------------
    void ApplyMultiBall()
    {
        GameObject[] balls = GameObject.FindGameObjectsWithTag("Ball");
        if (balls.Length == 0) return;

        GameObject baseBall = balls[0];
        Rigidbody2D baseRb = baseBall.GetComponent<Rigidbody2D>();

        Vector2 baseVel = Vector2.up * minBallSpeed;
        if (baseRb != null && baseRb.linearVelocity.magnitude > 0.1f)
            baseVel = baseRb.linearVelocity;

        if (baseVel.magnitude < minBallSpeed)
            baseVel = baseVel.normalized * minBallSpeed;

        Collider2D baseCol = baseBall.GetComponent<Collider2D>();

        for (int i = 0; i < extraBalls; i++)
        {
            // 1) spawn em um ponto que não esteja sobrepondo outro collider
            Vector3 spawnPos = FindSafeSpawnPosition(baseBall.transform.position, spawnRadius);

            GameObject newBall = Instantiate(baseBall, spawnPos, Quaternion.identity);

            // 2) velocidade com spread
            float ang = (i % 2 == 0) ? angleSpread : -angleSpread;
            Vector2 newVel = Rotate(baseVel, ang);

            // 3) força lançar (não gruda no paddle)
            BallController bc = newBall.GetComponent<BallController>();
            if (bc != null) bc.ForceLaunch(newVel);

            // 4) garantia no rigidbody + never sleep
            Rigidbody2D rb = newBall.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = newVel;
                rb.angularVelocity = 0f;
                rb.sleepMode = RigidbodySleepMode2D.NeverSleep;
                rb.WakeUp();
            }

            // 5) evita travar na bola base no instante do spawn
            Collider2D newCol = newBall.GetComponent<Collider2D>();
            if (baseCol != null && newCol != null)
            {
                Physics2D.IgnoreCollision(baseCol, newCol, true);
                StartCoroutine(ReenableCollision(baseCol, newCol, 0.2f));
            }

            // 6) “chute” extra no próximo passo de física (resolve casos raros)
            StartCoroutine(KickNextPhysicsStep(newBall, newVel));
        }
    }

    Vector3 FindSafeSpawnPosition(Vector3 center, float radius)
    {
        for (int t = 0; t < 20; t++)
        {
            Vector2 dir = Random.insideUnitCircle.normalized;
            Vector3 pos = center + (Vector3)(dir * radius);

            Collider2D hit = Physics2D.OverlapCircle(pos, overlapCheckRadius);
            if (hit == null) return pos;
        }

        // fallback
        return center + new Vector3(0.8f, 0.6f, 0f);
    }

    IEnumerator ReenableCollision(Collider2D a, Collider2D b, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (a != null && b != null)
            Physics2D.IgnoreCollision(a, b, false);
    }

    IEnumerator KickNextPhysicsStep(GameObject ball, Vector2 vel)
    {
        yield return new WaitForFixedUpdate();
        if (ball == null) yield break;

        Rigidbody2D rb = ball.GetComponent<Rigidbody2D>();
        if (rb == null) yield break;

        rb.sleepMode = RigidbodySleepMode2D.NeverSleep;
        rb.WakeUp();

        if (rb.linearVelocity.magnitude < 0.1f)
            rb.linearVelocity = vel;
    }

    Vector2 Rotate(Vector2 v, float degrees)
    {
        float rad = degrees * Mathf.Deg2Rad;
        float cos = Mathf.Cos(rad);
        float sin = Mathf.Sin(rad);
        return new Vector2(v.x * cos - v.y * sin, v.x * sin + v.y * cos);
    }
}