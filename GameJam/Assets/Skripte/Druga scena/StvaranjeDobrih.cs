using UnityEngine;
using System.Collections;
public class StvaranjeDobrih : MonoBehaviour
{
    [SerializeField] private GameObject[] PrefabSpawnera;
    [SerializeField] float vrijemeSpawna;
    [SerializeField] Vector3 pozicijaSpawner= new Vector3(16, 0.65f, -4.63f);
    
    public IEnumerator spawnerCoroutine(){
        while (true)
        {
            GameObject model =  PrefabSpawnera[Random.Range(0,PrefabSpawnera.Length)];
            Instantiate(model,pozicijaSpawner,model.transform.rotation);
            yield return new WaitForSeconds(vrijemeSpawna);
        }
    }
}
