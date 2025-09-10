using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [SerializeField] private AudioSource SFXSource;

    public AudioClip shooot;
    public AudioClip breakk;

    private void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    public static void PlaySFX(AudioClip clip)
    {
        if (instance != null && clip != null)
        {
            instance.SFXSource.PlayOneShot(clip);
        }
    }
}
