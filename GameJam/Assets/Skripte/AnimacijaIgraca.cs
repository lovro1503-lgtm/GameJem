using UnityEngine;

/// <summary>
/// Šalje brzinu igrača u Animator (parametar "Speed"), pa Walking controller sam prelazi
/// iz idle u hod i natrag. Brzina se računa iz pomaka pozicije, pa radi s bilo kojim načinom kretanja.
/// Stavi je na objekt igrača (onaj koji se pomiče).
/// </summary>
public class AnimacijaIgraca : MonoBehaviour
{
    [Tooltip("Animator na modelu. Ako je prazno, traži se u djeci.")]
    [SerializeField] private Animator animator;
    [Tooltip("Ime float parametra u Animator Controlleru.")]
    [SerializeField] private string parametarBrzine = "Speed";
    [Tooltip("Koliko brzo se brzina 'smiri' (veće = brža reakcija, manje = glađe).")]
    [SerializeField] private float glatkoca = 10f;

    private int parametarHash;
    private Vector3 zadnjaPozicija;
    private float brzina;

    public float Brzina => brzina;

    private void Awake()
    {
        if (animator == null) animator = GetComponentInChildren<Animator>();
        parametarHash = Animator.StringToHash(parametarBrzine);
    }

    private void OnEnable()
    {
        zadnjaPozicija = transform.position;
        brzina = 0f;
    }

    private void Update()
    {
        if (animator == null || Time.deltaTime <= 0f) return;

        // Samo vodoravni pomak (skakanje/padanje ne pokreće hod).
        Vector3 pomak = transform.position - zadnjaPozicija;
        pomak.y = 0f;
        zadnjaPozicija = transform.position;

        float trenutna = pomak.magnitude / Time.deltaTime;
        brzina = Mathf.Lerp(brzina, trenutna, 1f - Mathf.Exp(-glatkoca * Time.deltaTime));
        animator.SetFloat(parametarHash, brzina);
    }
}
