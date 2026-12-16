using UnityEngine;

public class KameraPrvaSoba : MonoBehaviour
{
    [SerializeField] Transform pratiIgracaZ;
    [SerializeField] private float xOs;
    [SerializeField] private float yOs;
    [SerializeField] private float zOsRazmak;
    

    public void Update()
    {
        transform.position = new Vector3(xOs,yOs, pratiIgracaZ.position.z-zOsRazmak);
    }
}
