using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
public class TomislavCinematik : MonoBehaviour
{
    [SerializeField] private PMDrugiDio igrac;
    [SerializeField] private Transform kamera;
    [SerializeField] private Transform kameraPozicija;
    [SerializeField] private Transform tomislav;
    [SerializeField] private AudioSource audioIzvor;
    [SerializeField] private GameObject tomislavObjekt;
    [SerializeField] private AudioClip zvuk;
    [SerializeField] private GameObject panel;
    [SerializeField] private float brzinaKamere = 1.5f;

    private bool pokrenuto;

    private void OnTriggerEnter(Collider other)
    {
        if (pokrenuto || other.gameObject != igrac.gameObject)
            return;

        pokrenuto = true;
        StartCoroutine(Cinematik());
    }

    private IEnumerator Cinematik()
    {
        igrac.canMove = false;
        igrac.enabled = false;

        tomislavObjekt.SetActive(true);
        Vector3 pocetnaPozicija = kamera.position;
        Quaternion pocetnaRotacija = kamera.rotation;
        Quaternion ciljRotacija = Quaternion.LookRotation(tomislav.position - kameraPozicija.position);

        float t = 0f;
        while (t < 1f)
        {
            t = Mathf.Min(t + brzinaKamere * Time.deltaTime, 1f);
            kamera.position = Vector3.Lerp(pocetnaPozicija, kameraPozicija.position, t);
            kamera.rotation = Quaternion.Slerp(pocetnaRotacija, ciljRotacija, t);
            yield return null;
        }

        if (zvuk != null)
        {
            audioIzvor.PlayOneShot(zvuk);
            yield return new WaitForSeconds(zvuk.length);
        }
        
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        SceneManager.LoadScene(3);
    }
}
