using UnityEngine;

public class WinterAmbience : MonoBehaviour
{
    public float volume = 0.12f;
    private AudioSource source;

    void Start()
    {
        int sampleRate = 22050;
        int length = sampleRate * 6;
        float[] samples = new float[length];
        float phaseA = 0f;
        float phaseB = 0f;
        for (int i = 0; i < length; i++)
        {
            float t = i / (float)sampleRate;
            phaseA += 2f * Mathf.PI * 55f / sampleRate;
            phaseB += 2f * Mathf.PI * 82.4f / sampleRate;
            float wind = (Mathf.PerlinNoise(t * 0.18f, 0.4f) - 0.5f) * 0.08f;
            float tone = Mathf.Sin(phaseA) * 0.025f + Mathf.Sin(phaseB) * 0.012f;
            float fade = Mathf.Min(1f, i / 500f, (length - i) / 500f);
            samples[i] = (wind + tone) * fade;
        }

        AudioClip clip = AudioClip.Create("Original Winter Room Ambience", length, 1, sampleRate, false);
        clip.SetData(samples, 0);
        source = gameObject.AddComponent<AudioSource>();
        source.clip = clip;
        source.loop = true;
        source.volume = PlayerPrefs.GetFloat("NYH_VOLUME", volume);
        source.spatialBlend = 0f;
        source.Play();
    }
}
