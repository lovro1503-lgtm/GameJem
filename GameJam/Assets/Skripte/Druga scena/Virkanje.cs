using System.Collections;
using UnityEngine;

/// <summary>
/// "Virkanje" iza vrata: svakih nekoliko sekundi objekt se glatko zarotira po Z osi
/// od jednog kuta do drugog, kratko zastane i vrati se natrag. X i Y rotacija ostaju iste.
/// </summary>
public class Virkanje : MonoBehaviour
{
    [Tooltip("Kut (Z) kad je skriven.")]
    [SerializeField] private float pocetniKut = 15f;
    [Tooltip("Kut (Z) kad viri.")]
    [SerializeField] private float krajnjiKut = 30f;
    [Tooltip("Svakih koliko sekundi krene virkati.")]
    [SerializeField] private float interval = 2f;
    [Tooltip("Koliko sekundi traje naginjanje van (i isto toliko natrag).")]
    [SerializeField] private float trajanjePomaka = 0.35f;
    [Tooltip("Koliko sekundi ostane vani prije nego se vrati.")]
    [SerializeField] private float zadrzavanje = 0.4f;

    private void OnEnable()
    {
        PostaviKut(pocetniKut);
        StartCoroutine(Virkaj());
    }

    private IEnumerator Virkaj()
    {
        while (true)
        {
            // Ostatak intervala čeka skriven, tako da jedan ciklus traje točno 'interval' sekundi.
            float cekanje = Mathf.Max(0f, interval - (2f * trajanjePomaka + zadrzavanje));
            yield return new WaitForSeconds(cekanje);

            yield return Rotiraj(pocetniKut, krajnjiKut);
            yield return new WaitForSeconds(zadrzavanje);
            yield return Rotiraj(krajnjiKut, pocetniKut);
        }
    }

    private IEnumerator Rotiraj(float od, float doKuta)
    {
        for (float t = 0f; t < trajanjePomaka; t += Time.deltaTime)
        {
            PostaviKut(Mathf.Lerp(od, doKuta, Mathf.SmoothStep(0f, 1f, t / trajanjePomaka)));
            yield return null;
        }
        PostaviKut(doKuta);
    }

    private void PostaviKut(float z)
    {
        Vector3 e = transform.localEulerAngles;
        transform.localEulerAngles = new Vector3(e.x, e.y, z);
    }
}
