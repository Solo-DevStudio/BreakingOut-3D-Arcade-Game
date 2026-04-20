using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicManager : MonoBehaviour
{
    // This ensures only ONE MusicManager ever exists in your game
    public static MusicManager instance;

    public AudioSource audioSource;

    [Header("Music Tracks")]
    [Tooltip("Slot 0 = Main Menu, Slot 1 = Level 1, Slot 2 = Level 2, etc.")]
    // This list will directly match your File > Build Settings numbers!
    public AudioClip[] sceneMusic;

    void Awake()
    {
        // If a MusicManager already exists from a previous level, destroy this duplicate!
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        // Otherwise, make this the official MusicManager and tell Unity NEVER to destroy it
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // Tell the script to listen for when a new level finishes loading
    void OnEnable() { SceneManager.sceneLoaded += OnSceneLoaded; }
    void OnDisable() { SceneManager.sceneLoaded -= OnSceneLoaded; }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Check if we have a song assigned for this specific scene number
        if (scene.buildIndex < sceneMusic.Length)
        {
            AudioClip trackToPlay = sceneMusic[scene.buildIndex];

            // If we found a track, AND it's not already playing, play it!
            if (trackToPlay != null && audioSource.clip != trackToPlay)
            {
                audioSource.clip = trackToPlay;
                audioSource.Play();
            }
        }
    }
}