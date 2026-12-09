using UnityEngine;
using UnityEngine.UI;

/// <summary>Plays the looping ambience and a click sound for every UI button.</summary>
public class UiAudio : MonoBehaviour
{
    public static UiAudio Instance;

    public AudioClip Music;
    public AudioClip Click;

    public AudioSource MusicSource;

    private AudioSource sfx;

    private void Awake()
    {
        Instance = this;

        if (Music != null)
        {
            MusicSource = gameObject.AddComponent<AudioSource>();
            MusicSource.clip = Music;
            MusicSource.loop = true;
            MusicSource.playOnAwake = false;
            MusicSource.spatialBlend = 0f;
            MusicSource.volume = PlayerPrefs.GetFloat("Settings.Music", 0.6f);
        }

        sfx = gameObject.AddComponent<AudioSource>();
        sfx.playOnAwake = false;
        sfx.spatialBlend = 0f;
        sfx.volume = 1f;
    }

    private void Start()
    {
        if (MusicSource != null && MusicSource.clip != null) MusicSource.Play();

        foreach (var button in FindObjectsByType<Button>(FindObjectsInactive.Include))
        {
            button.onClick.AddListener(PlayClick);
        }
    }

    public void PlayClick()
    {
        if (sfx != null && Click != null) sfx.PlayOneShot(Click);
    }
}
