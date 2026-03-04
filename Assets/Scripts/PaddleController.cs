using UnityEngine;

public class PaddleController : MonoBehaviour
{
    public float speed = 12f;
    public float xMin = -7f;
    public float xMax = 7f;

    void Update()
    {
        float move = Input.GetAxisRaw("Horizontal"); // A/D ou setas
        Vector3 pos = transform.position;
        pos.x += move * speed * Time.deltaTime;
        pos.x = Mathf.Clamp(pos.x, xMin, xMax);
        transform.position = pos;
    }
}