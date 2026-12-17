using System.Collections;
using UnityEngine;

public class TomislavSprite : MonoBehaviour
{
    [Tooltip("SpriteRenderer kojem se mijenja slika. Ako je prazno, uzima onaj na ovom objektu.")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [Tooltip("Sprite koji se prikaže kad se objekt upali.")]
    [SerializeField] private Sprite pocetniSprite;
    [Tooltip("Sprite u koji se promijeni.")]
    [SerializeField] private Sprite drugiSprite;
    [Tooltip("Koliko sekundi nakon paljenja se sprite promijeni.")]
    [SerializeField] private float cekanje = 0.5f;
    [Tooltip("Uključi ako se sprajtovi trebaju stalno izmjenjivati (npr. usta otvori/zatvori).")]
    [SerializeField] private bool izmjenjujStalno;
    [Tooltip("Ako se izmjenjuje stalno: koliko sekundi traje svaki sprite.")]
    [SerializeField] private float trajanjeSpritea = 0.25f;

    private void Awake()
    {
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        if (pocetniSprite == null && spriteRenderer != null) pocetniSprite = spriteRenderer.sprite;
    }

    private void OnEnable()
    {
        if (spriteRenderer == null || drugiSprite == null) return;
        spriteRenderer.sprite = pocetniSprite;
        StartCoroutine(Zamijeni());
    }

    private IEnumerator Zamijeni()
    {
        yield return new WaitForSeconds(cekanje);
        spriteRenderer.sprite = drugiSprite;

        while (izmjenjujStalno)
        {
            yield return new WaitForSeconds(trajanjeSpritea);
            spriteRenderer.sprite = spriteRenderer.sprite == drugiSprite ? pocetniSprite : drugiSprite;
        }
    }
}
