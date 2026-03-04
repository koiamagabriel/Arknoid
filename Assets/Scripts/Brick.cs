using UnityEngine;

public class Brick : MonoBehaviour
{
    [Header("PowerUp Drop")]
    public GameObject[] powerUpPrefabs;     // prefabs dos powerups
    [Range(0f, 1f)] public float powerUpChance = 0.25f; // 25% de chance
    public bool forceDrop = false;          // para testar (deixa false depois)

    private LevelManager levelManager;

    void Start()
    {
        levelManager = FindFirstObjectByType<LevelManager>();
        // Se sua versão não aceitar essa linha, troque por:
        // levelManager = FindObjectOfType<LevelManager>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // só quebra se foi a bola
        if (!collision.gameObject.CompareTag("Ball")) return;

        // chance de dropar powerup
        bool drop = forceDrop || (Random.value < powerUpChance);
        if (drop && powerUpPrefabs != null && powerUpPrefabs.Length > 0)
        {
            int i = Random.Range(0, powerUpPrefabs.Length);
            Instantiate(powerUpPrefabs[i], transform.position, Quaternion.identity);
        }

        // avisa o LevelManager que um bloco foi destruído
        if (levelManager != null)
            levelManager.BrickDestroyed();

        Destroy(gameObject);
    }
}