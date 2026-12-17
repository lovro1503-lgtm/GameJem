using System;
using TMPro;
using UnityEngine;

public class ColektabelPrvaSoba : MonoBehaviour
{
    [SerializeField] private TMP_Text Counter;
    public int counter;
    [SerializeField] int kolikoZaSkupit;

    // Static = vrijednost ostaje i kad se učita druga scena (koristi je StvaranjeDobrih).
    public static int skupljeno;
    public static int ukupnoZaSkupit;

    void Start()
    {
        skupljeno = counter;
        ukupnoZaSkupit = kolikoZaSkupit;
        Counter.text = $"Skupi znanje i vještine za srušiti vlast \n Skupio si {counter} / {kolikoZaSkupit} stvari";
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("ZaSkupit"))
        {
            counter++;
            skupljeno = counter;
            Counter.text = $"Skupi znanje i vještine za srušiti vlast \nSkupio si {counter} / {kolikoZaSkupit} stvari";
            Destroy(other.gameObject);
        }
    }
}
