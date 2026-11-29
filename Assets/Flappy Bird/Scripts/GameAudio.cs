using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public sealed class GameAudio : MonoBehaviour
{
    [SerializeField] private AudioSource source;
    [SerializeField] private AudioClip flap;
    [SerializeField] private AudioClip score;
    [SerializeField] private AudioClip hit;

    public void PlayFlap() => source.PlayOneShot(flap, .55f);
    public void PlayScore() => source.PlayOneShot(score, .7f);
    public void PlayHit() => source.PlayOneShot(hit, .8f);
}
