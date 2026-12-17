using System.Collections;
using UnityEngine;

public class SPrijeFighta : MonoBehaviour
{
    [SerializeField] private float duzina = 15f;
    [SerializeField] private float brzina = 3f;
    [SerializeField] private float kutZakretanja = 15f;
    [SerializeField] private float frekvencija = 4f;
    [SerializeField] private GameObject modelS;

    private void Start()
    {
        StartCoroutine(Hodaj());
    }

    private IEnumerator Hodaj()
    {
        Quaternion pocetnaRotacija = transform.rotation;
        Vector3 smjer = transform.forward;
        float prijedeno = 0f;
        float vrijeme = 0f;

        while (prijedeno <= duzina)
        {
            float korak = brzina * Time.deltaTime;
            transform.position += smjer * korak;
            prijedeno += korak;
            vrijeme += Time.deltaTime;

            float kut = Mathf.Sin(vrijeme * frekvencija) * kutZakretanja;
            transform.rotation = pocetnaRotacija * Quaternion.Euler(0f, 0f, kut);

            yield return null;
        }

        modelS.transform.Rotate(0f, 180, 0);
        transform.rotation = pocetnaRotacija;
    }
}
