using UnityEngine;

public class EnemyMovement4 : MonoBehaviour
{
    public float speed = 2f;
    public float spread = 3f;
    public float transformSpeed = 2f;
    public float transformStrength = 0.3f;

    private Vector3 startPos;
    private Vector3 baseScale;

    void Start()
    {
        startPos = transform.position;
        baseScale = transform.localScale;
    }

    void Update()
    {

        float x = Mathf.Sin(Time.time * speed) * spread;
        float z = Mathf.Cos(Time.time * speed) * spread * 0.5f;
        float y = Mathf.Cos(Time.time * speed) * spread;
        transform.position = startPos + new Vector3(1+x, y, z);
        transform.Rotate(speed * Time.deltaTime * 90f, speed * Time.deltaTime * 90f, speed * Time.deltaTime * 180f);

        float sx = 1 + Mathf.Sin(Time.time * transformSpeed) * transformStrength;
        float sy = 1 + Mathf.Sin(Time.time * transformSpeed) * transformStrength;
        float sz = 1 + Mathf.Sin(Time.time * transformSpeed) * transformStrength;

        transform.localScale = new Vector3(sx, sy, sz);
    }
}