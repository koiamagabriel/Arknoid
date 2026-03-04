using UnityEngine;

public class BallController : MonoBehaviour
{
    public Transform paddle;
    public float launchSpeed = 10f;

    // desvio aleatório no lançamento
    public float randomXMin = -2f;
    public float randomXMax = 2f;

    private Rigidbody2D rb;
    private bool launched = false;
    private Vector3 offset;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        // Evita “dormir” e ficar parado no ar (especialmente em multi-ball)
        rb.sleepMode = RigidbodySleepMode2D.NeverSleep;

        if (paddle == null)
        {
            GameObject p = GameObject.Find("Paddle");
            if (p != null) paddle = p.transform;
        }
    }

    void Start()
    {
        // Só gruda no paddle e zera velocidade se AINDA NÃO foi lançado
        if (!launched)
        {
            if (paddle != null)
                offset = transform.position - paddle.position;

            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.WakeUp();
        }
    }

    void Update()
    {
        if (!launched && paddle != null)
        {
            // bola segue o paddle antes do lançamento
            transform.position = paddle.position + offset;

            if (Input.GetKeyDown(KeyCode.Space))
            {
                launched = true;

                float x = Random.Range(randomXMin, randomXMax);
                rb.linearVelocity = new Vector2(x, launchSpeed);
                rb.angularVelocity = 0f;

                rb.sleepMode = RigidbodySleepMode2D.NeverSleep;
                rb.WakeUp();
            }
        }
    }

    // Usado pelo MultiBall para a bola nova já nascer “ativa”
    public void ForceLaunch(Vector2 velocity)
    {
        launched = true;

        rb.linearVelocity = velocity;
        rb.angularVelocity = 0f;

        rb.sleepMode = RigidbodySleepMode2D.NeverSleep;
        rb.WakeUp();
    }
}