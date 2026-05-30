using UnityEngine;
using System.Collections.Generic;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    const string SoundRoot = "Assets/Desert Shooter Bundle/Sounds/";

    [Header("Sound Clips")]
    [SerializeField] private AudioClip[] coinSounds;
    [SerializeField] private AudioClip[] errorSounds;
    [SerializeField] private AudioClip[] explosionSounds;
    [SerializeField] private AudioClip[] fallSounds;
    [SerializeField] private AudioClip[] hurtSounds;
    [SerializeField] private AudioClip[] jumpSounds;
    [SerializeField] private AudioClip[] loseSounds;
    [SerializeField] private AudioClip[] moveSounds;
    [SerializeField] private AudioClip[] selectSounds;
    [SerializeField] private AudioClip[] shootSounds;

    readonly Dictionary<string, AudioClip[]> soundDictionary = new Dictionary<string, AudioClip[]>();

    AudioSource audioSource;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.spatialBlend = 0f;

        soundDictionary["Coin"] = coinSounds;
        soundDictionary["Error"] = errorSounds;
        soundDictionary["Explosion"] = explosionSounds;
        soundDictionary["Fall"] = fallSounds;
        soundDictionary["Hurt"] = hurtSounds;
        soundDictionary["Jump"] = jumpSounds;
        soundDictionary["Lose"] = loseSounds;
        soundDictionary["Move"] = moveSounds;
        soundDictionary["Select"] = selectSounds;
        soundDictionary["Shoot"] = shootSounds;
    }

    public void PlaySound(string soundType, float volume = 1f, float pitch = 1f)
    {
        if (soundDictionary.TryGetValue(soundType, out var clips) && clips != null && clips.Length > 0)
        {
            var clip = clips[Random.Range(0, clips.Length)];
            if (clip != null)
            {
                audioSource.volume = volume;
                audioSource.pitch = pitch;
                audioSource.PlayOneShot(clip);
            }
        }
    }

    public void PlaySoundAtPosition(string soundType, Vector3 position, float volume = 1f, float pitch = 1f)
    {
        if (soundDictionary.TryGetValue(soundType, out var clips) && clips != null && clips.Length > 0)
        {
            var clip = clips[Random.Range(0, clips.Length)];
            if (clip != null)
            {
                AudioSource.PlayClipAtPoint(clip, position, volume);
            }
        }
    }
}
