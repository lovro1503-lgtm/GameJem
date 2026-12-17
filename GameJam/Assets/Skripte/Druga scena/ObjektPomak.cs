using UnityEngine;

public class ObjektPomak : MonoBehaviour
{
    [SerializeField] private Vector3 tockaA=new Vector3(16,0.9f,-4.63f);
    [SerializeField] private Vector3 tockaB=new Vector3(5,0.9f,-4.63f);
    [SerializeField] private float brzina = 2f;
    [SerializeField] private float cekanjeNaKraju = 1f;

    private Rigidbody rb;
    private Vector3 cilj;
    private float cekanje;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (rb != null)
            rb.isKinematic = true;

        transform.position = tockaA;
        cilj = tockaB;
    }

    private void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, cilj, brzina * Time.deltaTime);

        if (Vector3.Distance(transform.position, cilj) > 0.001f)
            return;

        if (cilj == tockaB)
        {
            Destroy(gameObject);
            return;
        }

        cekanje += Time.deltaTime;
        if (cekanje < cekanjeNaKraju)
            return;

        cekanje = 0f;
        cilj = cilj == tockaA ? tockaB : tockaA;
    }

    public void Lansiraj(Vector3 smjer, float snaga)
    {
        enabled = false;

        if (rb == null)
            return;

        rb.isKinematic = false;
        rb.AddForce(smjer.normalized * snaga, ForceMode.Impulse);
    }
}
