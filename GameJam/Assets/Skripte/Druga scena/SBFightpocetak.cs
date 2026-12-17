using System;
using UnityEngine;

public class SBFightpocetak : MonoBehaviour
{

    [SerializeField] private GameObject Traka;
    [SerializeField] private GameObject igrac;
    [SerializeField] private GameObject camera;
    [SerializeField] private Vector3 pozicijaIgraca;
    [SerializeField] private GameObject spawner;
    [SerializeField] private GameObject Stefan;
    
    private void OnTriggerEnter(Collider other)
    {
        igrac.GetComponent<PMDrugiDio>().canMove = false;
        Traka.SetActive(true);
        igrac.transform.position =  pozicijaIgraca;
        spawner.GetComponent<StvaranjeDobrih>().StartCoroutine("spawnerCoroutine");
        Stefan.GetComponent<StefanBoss>().enabled = true;
        
        Destroy(gameObject);


    }
}
