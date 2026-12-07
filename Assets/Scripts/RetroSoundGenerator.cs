using UnityEngine;

[RequireComponent(typeof(GameManager))]
public class RetroSoundGenerator : MonoBehaviour
{
    private const int SampleRate = 44100;

    void Awake()
    {
        GameManager gm = GetComponent<GameManager>();
        if (gm == null) return;

        // Génère et assigne automatiquement les clips s'ils ne sont pas déjà remplis
        if (gm.jumpClip == null) gm.jumpClip = CreateJumpClip();
        if (gm.crashClip == null) gm.crashClip = CreateCrashClip();
        if (gm.buttonClip == null) gm.buttonClip = CreateButtonClip();
    }

    // 1. Saut : balayage de fréquence montant ("boing" 8-bit)
    private AudioClip CreateJumpClip()
    {
        float duration = 0.12f;
        int sampleCount = Mathf.RoundToInt(SampleRate * duration);
        float[] samples = new float[sampleCount];

        float phase = 0f;
        for (int i = 0; i < sampleCount; i++)
        {
            float t = (float)i / sampleCount;
            float freq = Mathf.Lerp(260f, 680f, t * t); // Montée exponentielle
            phase += 2f * Mathf.PI * freq / SampleRate;

            // Onde carrée adoucie + enveloppe de décroissance
            float wave = Mathf.Sign(Mathf.Sin(phase)) * 0.6f + Mathf.Sin(phase) * 0.4f;
            float envelope = 1f - t;
            samples[i] = wave * envelope * 0.25f;
        }

        AudioClip clip = AudioClip.Create("SFX_Jump", sampleCount, 1, SampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    // 2. Impact voiture : bruit blanc filtré + chute de basse fréquences
    private AudioClip CreateCrashClip()
    {
        float duration = 0.35f;
        int sampleCount = Mathf.RoundToInt(SampleRate * duration);
        float[] samples = new float[sampleCount];

        System.Random rng = new System.Random();
        float phase = 0f;
        float lowPass = 0f;

        for (int i = 0; i < sampleCount; i++)
        {
            float t = (float)i / sampleCount;
            float freq = Mathf.Lerp(150f, 35f, t);
            phase += 2f * Mathf.PI * freq / SampleRate;

            float whiteNoise = (float)(rng.NextDouble() * 2.0 - 1.0);
            lowPass = Mathf.Lerp(lowPass, whiteNoise, 0.25f); // Écrête les aigus agressifs

            float subBass = Mathf.Sin(phase);
            float envelope = Mathf.Pow(1f - t, 1.5f);
            samples[i] = (lowPass * 0.7f + subBass * 0.5f) * envelope * 0.5f;
        }

        AudioClip clip = AudioClip.Create("SFX_Crash", sampleCount, 1, SampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    // 3. Clic bouton UI : bip court et sec à double tonalité
    private AudioClip CreateButtonClip()
    {
        float duration = 0.07f;
        int sampleCount = Mathf.RoundToInt(SampleRate * duration);
        float[] samples = new float[sampleCount];

        float phase = 0f;
        for (int i = 0; i < sampleCount; i++)
        {
            float t = (float)i / sampleCount;
            float freq = t < 0.5f ? 520f : 780f; // Saut d'octave/quinte à mi-parcours
            phase += 2f * Mathf.PI * freq / SampleRate;

            float envelope = 1f - t;
            samples[i] = Mathf.Sin(phase) * envelope * 0.3f;
        }

        AudioClip clip = AudioClip.Create("SFX_Button", sampleCount, 1, SampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}