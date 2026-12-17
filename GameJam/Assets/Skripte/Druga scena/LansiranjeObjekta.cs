using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;


public class LansiranjeObjekta : MonoBehaviour
{
    [SerializeField] private Transform kamera;
    [SerializeField] private float snaga = 10f;
    [SerializeField] private GameObject skriptaZaRuke;

    private Collider zona;

    private void Awake()
    {
        zona = GetComponent<Collider>();
    }

    private void Update()
    {
        if (Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame)
            return;
        
        skriptaZaRuke.GetComponent<Animacijaruku>().Zamijeni();
        Collider[] pogodeni = Physics.OverlapBox(zona.bounds.center, zona.bounds.extents, zona.transform.rotation);

        foreach (Collider pogodak in pogodeni)
        {
            ObjektPomak objekt = pogodak.GetComponent<ObjektPomak>();
            if (objekt != null)
            {
                objekt.Lansiraj(kamera.forward, snaga);
                objekt.GetComponent<Projektil>().enabled = true;
                return;
            }
        }
    }
}
