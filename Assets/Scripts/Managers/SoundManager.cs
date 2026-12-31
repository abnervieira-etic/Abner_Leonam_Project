using System.Collections.Generic;
using UnityEngine;

public enum SoundId
{
    FootKick,
    Goal,
    Whistle,
    ModifierActivate,
    Jump
}

public class SoundManager : MonoBehaviour
{
    [System.Serializable]
    public class SoundData
    {
        public SoundId id;
        public AudioClip[] clips;                    
        [Range(0f, 1f)] public float volume = 1f;
        [Range(0f, 0.3f)] public float pitchVariation = 0.05f;
    }
    public static SoundManager Instance { get; private set; }

    // ------------------------------------------------------------------
    //  Configuração (Inspector)
    // ------------------------------------------------------------------
    [Header("Pool de SFX")]
    [SerializeField] private int sfxPoolSize = 6;

    [Header("Sons (cadastre aqui)")]
    [SerializeField] private SoundData[] sfxEntries;

    [Header("Música")]
    [SerializeField] private AudioSource musicSource;

    [Header("Volumes globais")]
    [Range(0f, 1f)][SerializeField] private float masterSfxVolume = 1f;
    [Range(0f, 1f)][SerializeField] private float masterMusicVolume = 1f;

    // ------------------------------------------------------------------
    //  Estado interno
    // ------------------------------------------------------------------
    private Dictionary<SoundId, SoundData> sfxDict;
    private List<AudioSource> sfxPool;
    private int poolCursor;

    // ------------------------------------------------------------------
    //  Ciclo de vida
    // ------------------------------------------------------------------
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);    // já existe outro SoundManager na cena
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        BuildSfxDict();
        BuildSfxPool();
    }

    void BuildSfxDict()
    {
        sfxDict = new Dictionary<SoundId, SoundData>();
        foreach (var entry in sfxEntries)
        {
            if (entry == null || entry.clips == null || entry.clips.Length == 0) continue;
            if (sfxDict.ContainsKey(entry.id))
            {
                Debug.LogWarning($"SoundManager: SoundId '{entry.id}' duplicado. Ignorado.");
                continue;
            }
            sfxDict[entry.id] = entry;
        }
    }

    void BuildSfxPool()
    {
        sfxPool = new List<AudioSource>(sfxPoolSize);
        for (int i = 0; i < sfxPoolSize; i++)
        {
            var go = new GameObject($"SFX_{i}");
            go.transform.SetParent(transform);
            var src = go.AddComponent<AudioSource>();
            src.playOnAwake = false;
            src.spatialBlend = 0f;   // 2D
            sfxPool.Add(src);
        }
    }

    // ------------------------------------------------------------------
    //  API pública (é isso que os outros scripts chamam)
    // ------------------------------------------------------------------

    /// <summary>Toca um som de efeito. volumeScale vai de 0 a ~1.5 (ex: força do impacto).</summary>
    public void Play(SoundId id, float volumeScale = 1f)
    {
        if (!sfxDict.TryGetValue(id, out var data))
        {
            Debug.LogWarning($"SoundManager: SoundId '{id}' não registrado.");
            return;
        }

        var clip = data.clips[Random.Range(0, data.clips.Length)];
        var src = GetFreeSource();

        src.Stop();                                              // garante pitch/volume limpos
        src.pitch = 1f + Random.Range(-data.pitchVariation, data.pitchVariation);
        src.volume = data.volume * masterSfxVolume * volumeScale;
        src.clip = clip;
        src.Play();
    }

    /// <summary>Toca música em loop (ou não) com crossfade simples.</summary>
    public void PlayMusic(AudioClip clip, bool loop = true)
    {
        if (musicSource == null) { Debug.LogWarning("SoundManager: musicSource não configurado."); return; }
        musicSource.clip = clip;
        musicSource.loop = loop;
        musicSource.volume = masterMusicVolume;
        musicSource.Play();
    }

    public void StopMusic()
    {
        if (musicSource != null) musicSource.Stop();
    }

    public void SetSfxVolume(float v)
    {
        masterSfxVolume = Mathf.Clamp01(v);
    }

    public void SetMusicVolume(float v)
    {
        masterMusicVolume = Mathf.Clamp01(v);
        if (musicSource != null) musicSource.volume = masterMusicVolume;
    }

    // ------------------------------------------------------------------
    //  Interno: pega uma fonte livre (ou reaproveita a mais antiga)
    // ------------------------------------------------------------------
    AudioSource GetFreeSource()
    {
        for (int i = 0; i < sfxPool.Count; i++)
        {
            int idx = (poolCursor + i) % sfxPool.Count;
            if (!sfxPool[idx].isPlaying)
            {
                poolCursor = (idx + 1) % sfxPool.Count;
                return sfxPool[idx];
            }
        }
        // Todas tocando (raro com pool 8): interrompe a mais antiga
        var src = sfxPool[poolCursor];
        poolCursor = (poolCursor + 1) % sfxPool.Count;
        return src;
    }
}