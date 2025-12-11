using UnityEngine;
using UnityEngine.Audio;
//using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    public AudioMixer mixer;
    public AudioSource musicSource;

    public AudioClip mainMenuMusic;
    public AudioClip gameMusic;

    private void Awake()
    {
        // Singleton + Persist through scenes
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject); 
        }
    }
    public void PlayMenuMusic()
    {
        musicSource.clip = mainMenuMusic;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void PlayGameMusic()
    {
        musicSource.clip = gameMusic;
        musicSource.loop = true;
        musicSource.Play();
    }
}
