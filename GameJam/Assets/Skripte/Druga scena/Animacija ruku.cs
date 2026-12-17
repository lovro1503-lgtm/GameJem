using System.Collections;
using UnityEngine;

public class Animacijaruku : MonoBehaviour
{
    [SerializeField] private GameObject ugasi;
    [SerializeField] private GameObject upali;
    [SerializeField] private float normalnaX = 4.45f;
    [SerializeField] private float rastegnutaX = 6f;
    [SerializeField] private float trajanje = 0.5f;

    public void Zamijeni()
    {
        StartCoroutine(ZamijeniRutina());
    }

    private IEnumerator ZamijeniRutina()
    {
        ugasi.SetActive(false);
        upali.SetActive(true);

        float polovica = trajanje / 2f;
        yield return Razvuci(upali.transform, normalnaX, rastegnutaX, polovica);
        yield return Razvuci(upali.transform, rastegnutaX, normalnaX, polovica);
        
        ugasi.SetActive(true);
        upali.SetActive(false);
    }

    private IEnumerator Razvuci(Transform t, float odX, float doX, float trajanjeFaze)
    {
        float vrijeme = 0f;

        while (vrijeme < trajanjeFaze)
        {
            vrijeme += Time.deltaTime;
            float x = Mathf.Lerp(odX, doX, vrijeme / trajanjeFaze);
            t.localScale = new Vector3(x, t.localScale.y, t.localScale.z);
            yield return null;
        }

        t.localScale = new Vector3(doX, t.localScale.y, t.localScale.z);
    }
}
