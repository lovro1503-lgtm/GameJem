using UnityEngine;

/// <summary>
/// Univerzalni audio player: kad se objekt upali, pusti zadani clip u petlji.
/// Kad se objekt ugasi, glazba stane.
/// </summary>
public class GlazbaPlayer : MonoBehaviour
{
    [Tooltip("AudioSource koji pušta glazbu. Ako je prazno, uzima (ili doda) onaj na ovom objektu.")]
    [SerializeField] private AudioSource audioIzvor;
    [Tooltip("Glazba/zvuk koji se pušta.")]
    [SerializeField] private AudioClip clip;
    [Tooltip("Glasnoća (0 = tiho, 1 = najglasnije).")]
    [Range(0f, 1f)]
    [SerializeField] private float glasnoca = 0.5f;
    [Tooltip("Ponavljaj u krug.")]
    [SerializeField] private bool loop = true;

    private void Awake()
    {
        if (audioIzvor == null) audioIzvor = GetComponent<AudioSource>();
        if (audioIzvor == null) audioIzvor = gameObject.AddComponent<AudioSource>();
        audioIzvor.playOnAwake = false;
    }

    private void OnEnable()
    {
        if (clip == null) return;
        audioIzvor.clip = clip;
        audioIzvor.loop = loop;
        audioIzvor.volume = glasnoca;
        audioIzvor.Play();
    }

    private void OnDisable()
    {
        if (audioIzvor != null) audioIzvor.Stop();
    }

    /// <summary>Promijeni glasnoću i dok glazba svira (npr. iz drugih skripti ili UI slidera).</summary>
    public void PostaviGlasnocu(float novaGlasnoca)
    {
        glasnoca = Mathf.Clamp01(novaGlasnoca);
        if (audioIzvor != null) audioIzvor.volume = glasnoca;
    }
}
