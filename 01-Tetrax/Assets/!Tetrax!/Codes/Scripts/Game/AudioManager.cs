using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [SerializeField] private AudioSource music;
    [SerializeField] private AudioSource sfx;
    [SerializeField] private AudioClip[] clips;
    [SerializeField] private AudioMixer mixer;
    [SerializeField] private string sfxVolume = "sfxVolume";
    [SerializeField] private string musicVolume = "musicVolume";
    [SerializeField] private float sfxVol = -12;
    [SerializeField] private float musicVol = -20;
    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    private void Start()
    {
        ToggleSfx(PlayerPrefs.GetInt("SfxMuted", 0) == 1);
        ToggleMusic(PlayerPrefs.GetInt("MusicMuted", 0) == 1);
    }
    public void PlaySFX(int i)
    {
        sfx.PlayOneShot(clips[i]);
    }
    public void ToggleSfx(bool v)
    {
        PlayerPrefs.SetInt("SfxMuted", v ? 1 : 0);
        if(v)
        {
            mixer.SetFloat(sfxVolume,-80);
        }
        else
        {
            mixer.SetFloat(sfxVolume,sfxVol);
        }
    }
    public void ToggleMusic(bool v)
    {
        PlayerPrefs.SetInt("MusicMuted", v ? 1 : 0);
        if(v)
        {
            mixer.SetFloat(musicVolume,-80);
        }
        else
        {
            mixer.SetFloat(musicVolume,musicVol);
        }
    }

}