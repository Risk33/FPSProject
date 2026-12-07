using System.Collections;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager _Inst {  get; private set; }

    private void Awake()
    {
        _Inst = this;
    }

    public void PlaySfx(AudioClip clip, float volume = 1)
    {
        StartCoroutine(CRTPlaySFX(clip, volume));
    }

    IEnumerator CRTPlaySFX(AudioClip clip, float volume = 1)
    {
        AudioSource src = gameObject.AddComponent<AudioSource>();

        src.clip = clip;
        src.volume = volume;
        src.Play();
        
        yield return new WaitForSeconds(clip.length * 2f);
    }
}
