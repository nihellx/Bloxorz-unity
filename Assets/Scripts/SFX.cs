using System.Collections.Generic;
using UnityEngine;

public static class SFX
{
    private static Dictionary<string, AudioSource> sources = new Dictionary<string, AudioSource>();
    private static Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();

    public static void Play(string clipName, float volume = 1f, float maxDuration = 0f)
    {
        AudioClip clip = GetClip(clipName);

        if (clip == null)
        {
            return;
        }

        AudioSource source = GetSource(clipName);

        source.Stop();
        source.clip = clip;
        source.volume = volume;
        source.pitch = 1.5f + Random.Range(-0.05f, 0.05f);

        if (maxDuration > 0f)
        {
            double startTime = AudioSettings.dspTime;

            source.PlayScheduled(startTime);
            source.SetScheduledEndTime(startTime + maxDuration);
        }
        else
        {
            source.Play();
        }
    }

    private static AudioClip GetClip(string clipName)
    {
        AudioClip clip;

        if (!clips.TryGetValue(clipName, out clip))
        {
            clip = Resources.Load<AudioClip>(clipName);
            clips[clipName] = clip;
        }

        return clip;
    }

    private static AudioSource GetSource(string clipName)
    {
        AudioSource source;

        if (sources.TryGetValue(clipName, out source) && source != null)
        {
            return source;
        }

        GameObject holder = new GameObject("SFX " + clipName);
        Object.DontDestroyOnLoad(holder);

        source = holder.AddComponent<AudioSource>();
        sources[clipName] = source;

        return source;
    }
}