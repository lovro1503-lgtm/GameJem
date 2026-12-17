using UnityEngine;

/// <summary>
/// Vrti kameru (ili bilo koji objekt) oko jedne točke po jednoj osi, preko Transform.RotateAround.
/// Stavi je na kameru i u 'tocka' povuci objekt oko kojeg se vrti (npr. sredinu tvojih modela).
/// </summary>
public class RotacijaKamere : MonoBehaviour
{
    [Tooltip("Oko čega se kamera vrti. Ako je prazno, vrti se oko (0, 0, 0).")]
    [SerializeField] private Transform tocka;
    [Tooltip("Os rotacije. (0, 1, 0) = vrti se vodoravno u krug.")]
    [SerializeField] private Vector3 os = Vector3.up;
    [Tooltip("Brzina u stupnjevima po sekundi. Negativno = na drugu stranu.")]
    [SerializeField] private float brzina = 10f;

    private void Update()
    {
        Vector3 centar = tocka != null ? tocka.position : Vector3.zero;
        transform.RotateAround(centar, os, brzina * Time.deltaTime);
    }
}
