using UnityEngine;
using System.Collections;
using TMPro;

public class SKretanjePrva : MonoBehaviour
{
    [System.Serializable]
    private struct Tocka
    {
        public Vector2 pozicija;
        public bool okreniNakon;
        public AudioClip zvukNakon;
    }
    [SerializeField] private float izlazakTrajanje = 3f;
    [SerializeField] private float pauza = 2f;
    [SerializeField] private float brzina = 2f;
    [SerializeField] private AudioSource audioIzvor;
    [SerializeField] private Tocka[] tocke =
    {
        new Tocka { pozicija = new Vector2(-1.5f, -3.8f) },
        new Tocka { pozicija = new Vector2(1.5f, -3.8f) },
        new Tocka { pozicija = new Vector2(0f, -3.8f), okreniNakon = true },
        new Tocka { pozicija = new Vector2(0f, -8f), okreniNakon = true },
        new Tocka { pozicija = new Vector2(-1.5f, -8f) },
        new Tocka { pozicija = new Vector2(1.5f, -8f) },
    };

    [SerializeField] private Canvas skupljeniObjekti;
    [SerializeField] private MonoBehaviour pMov;
    [SerializeField] private GameObject zaSkupit;
    [SerializeField] private GameObject zvukic;

    // Postavlja StefanBoss kad se igrač nakon poraza vrati u prvu sobu: uvod se tada preskače.
    public static bool preskociUvod;

    // Projekt ima isključen Domain Reload, pa static treba ručno resetirati na svakom pokretanju igre.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetirajStatic() => preskociUvod = false;

    private void Awake()
    {
        if (audioIzvor == null)
            audioIzvor = GetComponent<AudioSource>();
    }

    private void Start()
    {
        if (preskociUvod)
        {
            skupljeniObjekti.enabled = true;
            pMov.enabled = true;
            Destroy(gameObject);
            return;
        }
        StartCoroutine(Kreni());
    }

    private IEnumerator Kreni()
    {
        pMov.enabled = false;
        
        foreach (Tocka tocka in tocke)
        {
            Vector3 cilj = new Vector3(tocka.pozicija.x, transform.position.y, tocka.pozicija.y);

            while (Vector3.Distance(transform.position, cilj) > 0.001f)
            {
                transform.position = Vector3.MoveTowards(transform.position, cilj, brzina * Time.deltaTime);
                yield return null;
            }

            if (tocka.okreniNakon)
                transform.Rotate(0f, 180f, 0f);

            if (tocka.zvukNakon != null)
            {
                audioIzvor.PlayOneShot(tocka.zvukNakon);
            }
            yield return new WaitForSeconds(pauza);
        }
        
        float vrijeme = 0f;
        while (vrijeme < izlazakTrajanje)
        {
            transform.position += Vector3.right * brzina * Time.deltaTime;
            vrijeme += Time.deltaTime;
            yield return null;
        }
        zvukic.SetActive(true);
        zaSkupit.SetActive(true);
        skupljeniObjekti.enabled = true;
        pMov.enabled = true;
        Destroy(gameObject);
        
    }
}
