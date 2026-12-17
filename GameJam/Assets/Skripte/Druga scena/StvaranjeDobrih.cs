using System;
using System.Collections.Generic;
using UnityEngine;
using System.Collections;
using Random = UnityEngine.Random;

public class StvaranjeDobrih : MonoBehaviour
{
    [SerializeField] private GameObject[] PrefabSpawnera;
    [SerializeField] float vrijemeSpawna;
    [SerializeField] Vector3 pozicijaSpawner= new Vector3(16, 0.9f, -4.63f);

    [Header("Šansa za dobar model")]
    [Tooltip("Šansa (0-1) za DobarModel ako u prvoj sobi nisi skupio ništa.")]
    [SerializeField, Range(0f, 1f)] float sansaDobrogMin = 0.2f;
    [Tooltip("Šansa (0-1) za DobarModel ako si skupio sve stvari.")]
    [SerializeField, Range(0f, 1f)] float sansaDobrogMax = 0.9f;

    private readonly List<GameObject> dobriModeli = new List<GameObject>();
    private readonly List<GameObject> losiModeli = new List<GameObject>();

    private void Awake()
    {
        foreach (GameObject prefab in PrefabSpawnera)
        {
            if (prefab == null) continue;
            if (prefab.CompareTag("DobarModel")) dobriModeli.Add(prefab);
            else if (prefab.CompareTag("LosModel")) losiModeli.Add(prefab);
        }
    }

    // Što si više skupio u prvoj sobi, to je veća šansa za dobar model.
    private float SansaDobrog()
    {
        if (ColektabelPrvaSoba.ukupnoZaSkupit <= 0) return sansaDobrogMin;
        float skupljeno01 = Mathf.Clamp01((float)ColektabelPrvaSoba.skupljeno / ColektabelPrvaSoba.ukupnoZaSkupit);
        return Mathf.Lerp(sansaDobrogMin, sansaDobrogMax, skupljeno01);
    }

    private GameObject OdaberiModel()
    {
        List<GameObject> lista = Random.value < SansaDobrog() ? dobriModeli : losiModeli;
        // Ako jedna lista nema prefaba (npr. krivi tag), uzmi bilo koji kao prije.
        if (lista.Count == 0) return PrefabSpawnera[Random.Range(0, PrefabSpawnera.Length)];
        return lista[Random.Range(0, lista.Count)];
    }

    public IEnumerator spawnerCoroutine(){
        while (true)
        {
            GameObject model = OdaberiModel();
            stvoreni.Add(Instantiate(model,pozicijaSpawner,model.transform.rotation));
            yield return new WaitForSeconds(vrijemeSpawna);
        }
    }

    // Svi objekti koje je spawner stvorio (već uništeni postaju null i preskaču se).
    private readonly List<GameObject> stvoreni = new List<GameObject>();

    /// <summary>Uništi sve projektile koje je spawner stvorio (npr. kad pobijediš Stefana).</summary>
    public void UnistiSveProjektile()
    {
        foreach (GameObject objekt in stvoreni)
            if (objekt != null) Destroy(objekt);
        stvoreni.Clear();
    }

    private void OnDisable()
    {
        StopAllCoroutines();
    }
}
