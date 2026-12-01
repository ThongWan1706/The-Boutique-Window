using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class MoveSound : MonoBehaviour
{
    [Header("Sound")]
    [Tooltip("The sound that plays when the item is touched.")]
    public AudioClip pickUpSound;

    [Tooltip("How loud the sound is (0 = silent, 1 = full).")]
    public float volume = 1f;

    [Tooltip("Tick to stop the sound as soon as the player lets go.")]
    public bool stopSoundWhenReleased = true;

    [Header("Music Notes")]
    [Tooltip("The music-note particle effect. You can drag the prefab straight from the Project window.")]
    public ParticleSystem musicNoteVFX;

    [Tooltip("Where the notes appear, compared to the item (Y 0.5 = a bit above it).")]
    public Vector3 vfxOffset = new Vector3(0f, 0.5f, 0f);
    public int notesAtStart = 3;
    public bool stopVFXWhenReleased = true;
    public float vfxDuration = 2f;
    public bool clearNotesWhenReleased = true;
    public bool scaleNotesWithShop = true;

    XRGrabInteractable grabInteractable;
    AudioSource speaker;
    Coroutine notesTimer;

    void Awake()
    {
        grabInteractable = GetComponentInChildren<XRGrabInteractable>();

        SetUpSpeaker();
        SetUpMusicNotes();
    }

    void SetUpSpeaker()
    {
        // Add a speaker to the item so the sound comes from where the item is
        speaker = gameObject.AddComponent<AudioSource>();
        speaker.playOnAwake = false;
        speaker.spatialBlend = 1f;   // 1 = 3D sound
        speaker.volume = volume;
    }

    void SetUpMusicNotes()
    {
        if (musicNoteVFX == null)
            return;

        // If the effect was dragged in from the Project window, make a copy and stick it to this item
        bool isFromProjectWindow = !musicNoteVFX.gameObject.scene.IsValid();
        if (isFromProjectWindow)
        {
            musicNoteVFX = Instantiate(musicNoteVFX, transform);
            musicNoteVFX.transform.localPosition = vfxOffset;
        }

        // Let the notes follow the size of the shop
        if (scaleNotesWithShop)
        {
            var settings = musicNoteVFX.main;
            settings.scalingMode = ParticleSystemScalingMode.Hierarchy;
        }

        // Don't show any notes when the item first appears
        HideNotesNow();
    }

    void OnEnable()
    {
        if (grabInteractable != null)
        {
            grabInteractable.selectEntered.AddListener(OnGrabbed);
            grabInteractable.selectExited.AddListener(OnLetGo);
        }
    }

    void OnDisable()
    {
        if (grabInteractable != null)
        {
            grabInteractable.selectEntered.RemoveListener(OnGrabbed);
            grabInteractable.selectExited.RemoveListener(OnLetGo);
        }
    }

    void OnGrabbed(SelectEnterEventArgs args) { PlayPickUpEffects(); }
    void OnLetGo(SelectExitEventArgs args)    { PlayReleaseEffects(); }

    // When the player touched the item
    public void PlayPickUpEffects()
    {
        Debug.Log($"[MoveSound] '{name}' touched. Sound: {(pickUpSound != null ? pickUpSound.name : "NONE")}, VFX: {(musicNoteVFX != null ? musicNoteVFX.name : "NONE")}");

        PlaySound();
        StartNotes();
    }

    // The player let go of the item
    public void PlayReleaseEffects()
    {
        if (stopSoundWhenReleased)
            speaker.Stop();

        if (stopVFXWhenReleased)
            StopNotes();
    }

    // For the prefab sounds
    void PlaySound()
    {
        if (pickUpSound == null)
            return;

        speaker.Stop();
        speaker.PlayOneShot(pickUpSound);
    }

    // For the VFXs
    void StartNotes()
    {
        if (musicNoteVFX == null)
            return;

        StopNotesTimer();

        // Start fresh, then pop some notes out straight away so there's no waiting
        HideNotesNow();
        musicNoteVFX.Play(true);
        if (notesAtStart > 0)
            musicNoteVFX.Emit(notesAtStart);

        // If notes don't stop on release, stop them after 'Vfx Duration' seconds instead
        if (!stopVFXWhenReleased)
            notesTimer = StartCoroutine(StopNotesAfterDelay());
    }

    IEnumerator StopNotesAfterDelay()
    {
        yield return new WaitForSeconds(vfxDuration);
        StopNotes();
    }

    void StopNotes()
    {
        if (musicNoteVFX == null)
            return;

        StopNotesTimer();

        if (clearNotesWhenReleased)
            HideNotesNow();
        else
            musicNoteVFX.Stop(true, ParticleSystemStopBehavior.StopEmitting);
    }

    void HideNotesNow()
    {
        musicNoteVFX.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }

    void StopNotesTimer()
    {
        if (notesTimer != null)
        {
            StopCoroutine(notesTimer);
            notesTimer = null;
        }
    }
}
       