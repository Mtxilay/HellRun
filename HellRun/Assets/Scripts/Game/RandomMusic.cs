using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class RandomMusic : MonoBehaviour
{
    [SerializeField] private string musicFolder = "Music";

    private IEnumerator Start()
    {
        var songs = Resources.LoadAll<AudioClip>(musicFolder);
        if (songs.Length == 0) yield break;
        var source = GetComponent<AudioSource>();
        source.loop = false;
        int previous = -1;
        while (true)
        {
            bool skipPrevious = previous >= 0 && songs.Length > 1;
            int index = Random.Range(0, songs.Length - (skipPrevious ? 1 : 0));
            if (skipPrevious && index >= previous) index++;
            previous = index;
            source.clip = songs[index];
            source.volume = Services.Settings.MusicVolume;
            source.Play();
            yield return new WaitWhile(() => source.isPlaying || Time.timeScale == 0);
        }
    }
}
