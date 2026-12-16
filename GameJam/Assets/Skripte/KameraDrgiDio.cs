using UnityEngine;

public class KameraDrgiDio : MonoBehaviour
{

    [SerializeField] GameObject igrac;
    
    void Start()
    {
        transform.rotation = Quaternion.Euler(0,0,0);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = igrac.transform.position+new Vector3(0, 0, 0.5f);
    }
}
