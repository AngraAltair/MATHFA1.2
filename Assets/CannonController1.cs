using UnityEngine;

public class CannonController1 : MonoBehaviour
{
    public GameObject projectilePrefab;
    public Transform projectileSpawnPoint;
    public float launchAcceleration = 10f;
    public float initialVelocity = 5f;

    AudioManager AudioManager;

    private void Awake()
    {
        AudioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
    }


    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            FireProjectile();
        }
    }

    void FireProjectile()
    {
        GameObject projectile = Instantiate(projectilePrefab, projectileSpawnPoint.position, projectileSpawnPoint.rotation);

        Rigidbody rb = projectile.GetComponent<Rigidbody>();

        if (rb != null)
        {
            float time = 1f;
            Vector3 launchForce = (0.5f * launchAcceleration * time * time + initialVelocity * time) * projectileSpawnPoint.forward;
            AudioManager.PlaySFX(AudioManager.shooot);
            Debug.Log("Launching the projectile with force: " + launchForce);

            rb.AddForce(launchForce, ForceMode.Impulse);
        }
    }
}
