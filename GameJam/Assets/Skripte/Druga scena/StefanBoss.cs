using UnityEngine;
using System.Collections;
using TMPro;
using UnityEngine.SceneManagement;

public class StefanBoss : MonoBehaviour
{
    [SerializeField] private int maksZivota = 5;
    [SerializeField] private float vrijemeZaPobjedu = 30f;
    [SerializeField] private GameObject hud;
    [SerializeField] private TextMeshProUGUI hudTekst;
    [SerializeField] private GameObject[] oblaciciDmg;
    [SerializeField] private GameObject[] oblaciciHeal;
    [SerializeField] private float trajanjeOblacica = 2f;
    [Header("Pobjeda")]
    [SerializeField] private MonoBehaviour spawner;
    [SerializeField] private GameObject traka;
    [SerializeField] private PMDrugiDio igrac;
    [SerializeField] private GameObject ZaCinematik;
    [SerializeField] private GameObject tablica;
    [Header("Poraz")]
    [SerializeField] private GameObject porazPanel;
    [SerializeField] private UnityEngine.UI.Button gumbPrvaSoba;
    [SerializeField] private UnityEngine.UI.Button gumbPonovno;
    [SerializeField] private GameObject rukice;

    [Header("Zvukovi")]
    [SerializeField] private AudioSource audioIzvor;
    [SerializeField] private AudioClip[] zvukoviDmg;
    [SerializeField] private AudioClip[] zvukoviHeal;
    [SerializeField] private GameObject zvukic;
    
    private int zivoti;
    private float preostaloVrijeme;
    private Coroutine aktivniOblacic;
    private bool gotovo;

    private void Awake()
    {
        if (porazPanel != null) porazPanel.SetActive(false);
        if (gumbPrvaSoba != null) gumbPrvaSoba.onClick.AddListener(VratiSeUPrvuSobu);
        if (gumbPonovno != null) gumbPonovno.onClick.AddListener(ProbajPonovno);
    }

    private void Start()
    {
        zivoti = maksZivota;
        preostaloVrijeme = vrijemeZaPobjedu;

        SakrijOblacice();
        hud.SetActive(true);
        OsvjeziHud();
        zvukic.SetActive(true);
        StartCoroutine(Odbrojavanje());
    }
    
    private void PustiNasumicniZvuk(AudioClip[] niz)
    {
        if (niz.Length == 0)
            return;

        audioIzvor.PlayOneShot(niz[Random.Range(0, niz.Length)]);
    }

    public void DmgStefan()
    {
        if (zivoti <= 0 || gotovo)
            return;

        zivoti--;
        OsvjeziHud();
        //PrikaziOblacic(oblaciciDmg);
        PustiNasumicniZvuk(zvukoviDmg);

        if (zivoti == 0)
            Pobjeda();
    }

    public void HealSTefan()
    {
        if (zivoti <= 0 || gotovo)
            return;

        zivoti = Mathf.Min(zivoti + 1, maksZivota);
        OsvjeziHud();
        //PrikaziOblacic(oblaciciHeal);
        PustiNasumicniZvuk(zvukoviHeal);
    }

    private IEnumerator Odbrojavanje()
    {
        while (preostaloVrijeme > 0f && zivoti > 0)
        {
            preostaloVrijeme -= Time.deltaTime;
            OsvjeziHud();
            yield return null;
        }

        if (zivoti > 0)
            Poraz();
    }

    private void Poraz()
    {
        gotovo = true;

        // Nema panela -> ponašaj se kao prije (ponovno učitaj scenu).
        if (porazPanel == null)
        {
            ProbajPonovno();
            return;
        }
        
        hud.SetActive(false);
        spawner.enabled = false;
        igrac.canMove = false;
        igrac.enabled = false; // da se kamera ne okreće dok biraš

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        porazPanel.SetActive(true);
    }

    public void VratiSeUPrvuSobu()
    {
        SKretanjePrva.preskociUvod = true;
        SceneManager.LoadScene(1);
    }

    public void ProbajPonovno()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void OsvjeziHud()
    {
        int sekunde = Mathf.CeilToInt(Mathf.Max(preostaloVrijeme, 0f));
        hudTekst.text = $"Životi: {zivoti}\nVrijeme: {sekunde}";
    }

    private void PrikaziOblacic(GameObject[] niz)
    {
        if (niz.Length == 0)
            return;

        SakrijOblacice();

        GameObject oblacic = niz[Random.Range(0, niz.Length)];
        oblacic.SetActive(true);

        if (aktivniOblacic != null)
            StopCoroutine(aktivniOblacic);

        aktivniOblacic = StartCoroutine(SakrijNakon(oblacic));
    }

    private IEnumerator SakrijNakon(GameObject oblacic)
    {
        yield return new WaitForSeconds(trajanjeOblacica);
        oblacic.SetActive(false);
    }

    private void SakrijOblacice()
    {
        foreach (GameObject oblacic in oblaciciDmg)
            oblacic.SetActive(false);

        foreach (GameObject oblacic in oblaciciHeal)
            oblacic.SetActive(false);
    }
    
    private void Pobjeda()
    {
        tablica.SetActive(true);
        rukice.SetActive(false);
        hud.SetActive(false);
        spawner.enabled = false;
        if (spawner is StvaranjeDobrih stvaranje) stvaranje.UnistiSveProjektile();
        traka.SetActive(false);
        igrac.canMove = true;
        ZaCinematik.SetActive(true);
        transform.Rotate(90f, 0f, 0f);
    }
}
