using UnityEngine;

public class EnemyMovement2 : MonoBehaviour
{
    public float speed = 2f;
    public float spread = 3f;


    private Vector3 startPos;


    void Start()
    {
        startPos = transform.position;

    }

    void Update()
    {
        float x = Mathf.Sin(Time.time * speed) * spread;
        float z = Mathf.Cos(Time.time * speed) * spread * 0.5f;
        float y = Mathf.Cos(Time.time * speed) * spread;
        transform.position = startPos + new Vector3(0, y, 0);
        transform.Rotate(0, speed * Time.deltaTime * 90f, 180f);

    }
}