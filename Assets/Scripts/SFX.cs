using UnityEngine;

public static class SFX
{
    public static void Play(string clipName)
    {
        AudioClip clip = Resources.Load<AudioClip>(clipName);

        if (clip == null)
        {
            return;
        }

        AudioSource.PlayClipAtPoint(clip, Camera.main.transform.position);
    }
}