using System;
using TMPro;
using UnityEngine;

public class ColektabelPrvaSoba : MonoBehaviour
{
    [SerializeField] private TMP_Text Counter;
    public int counter;
    [SerializeField] int kolikoZaSkupit;

    void Start()
    {
        Counter.text = $"Skupio si {counter} / {kolikoZaSkupit} stvari";
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("ZaSkupit"))
        {
            counter++;
            Counter.text = $"Skupio si {counter} / {kolikoZaSkupit} stvari";
            Destroy(other.gameObject);
        }
    }
}
