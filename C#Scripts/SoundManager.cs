
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    // Update is called once per frame
    [SerializeField] public AudioSource musicSource;
    [SerializeField] public AudioSource SFXSource;
    public AudioClip background;
    public AudioClip gameOver;
    public AudioClip winSound;
    public AudioClip checkPoint;
    private static SoundManager instance;
     void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // survive scene changes
        }
        else
        {
            Destroy(gameObject); // destroy duplicates
        }
    }
    void Start()
    {
        musicSource.clip = background;
        musicSource.Play();
    }
    public void PlaySFX(AudioClip clip)
    {
        SFXSource.PlayOneShot(clip);
    }
}
