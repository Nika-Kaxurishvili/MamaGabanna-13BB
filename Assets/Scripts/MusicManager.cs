using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class MusicManager : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip[] tracks;
    public Text trackNameText;

    // სპეციალური მუსიკა
    public AudioClip specialTrack;

    private int currentTrack = -1;
    private Coroutine playRoutine;

    // ამოწმებს, უკრავს თუ არა სპეციალური მუსიკა
    private bool playingSpecialTrack = false;

    void Start()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        audioSource.loop = false;

        StartRandomTrack();
    }

    void StartRandomTrack()
    {
        if (playRoutine != null)
            StopCoroutine(playRoutine);

        playingSpecialTrack = false;

        playRoutine = StartCoroutine(PlayTrackRoutine());
    }

    IEnumerator PlayTrackRoutine()
    {
        if (tracks.Length == 0)
            yield break;

        int newTrack;

        do
        {
            newTrack = Random.Range(0, tracks.Length);
        }
        while (newTrack == currentTrack && tracks.Length > 1);

        currentTrack = newTrack;

        audioSource.Stop();

        audioSource.clip = tracks[currentTrack];
        audioSource.time = 0f;
        audioSource.Play();

        // მუსიკის სახელის ჩვენება UI-ზე
        if (trackNameText != null)
            trackNameText.text = tracks[currentTrack].name;

        yield return new WaitForSeconds(audioSource.clip.length);

        StartRandomTrack();
    }

    // =========================================================
    // SPECIAL MUSIC
    // =========================================================

    public void PlaySpecialTrack()
    {
        // თუ სპეციალური მუსიკა არ არის მითითებული
        if (specialTrack == null)
            return;

        // თუ უკვე უკრავს სპეციალური მუსიკა,
        // თავიდან აღარ დაიწყოს
        if (playingSpecialTrack)
            return;

        if (playRoutine != null)
            StopCoroutine(playRoutine);

        playRoutine = StartCoroutine(PlaySpecialTrackRoutine());
    }

    IEnumerator PlaySpecialTrackRoutine()
    {
        playingSpecialTrack = true;

        audioSource.Stop();

        audioSource.clip = specialTrack;
        audioSource.time = 0f;
        audioSource.Play();

        // სპეციალური მუსიკის სახელის ჩვენება
        if (trackNameText != null)
            trackNameText.text = specialTrack.name;

        // დაველოდოთ მუსიკის დასრულებას
        yield return new WaitForSeconds(specialTrack.length);

        // სპეციალური მუსიკა დასრულდა
        playingSpecialTrack = false;

        // ისევ ჩვეულებრივ მუსიკაზე დაბრუნება
        StartRandomTrack();
    }

    // =========================================================
    // NEXT TRACK BUTTON
    // =========================================================

    public void NextTrack()
    {
        // თუ სპეციალური მუსიკა უკრავს,
        // Next Track-მა არ უნდა გააფუჭოს ის
        if (playingSpecialTrack)
            return;

        StartRandomTrack();
    }
}