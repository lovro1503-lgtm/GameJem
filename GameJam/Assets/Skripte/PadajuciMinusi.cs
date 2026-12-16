using UnityEngine;

public class PadajuciMinusi : MonoBehaviour
{
    [SerializeField] GameObject padajuciMinusi;


    public void SpawnanjeMinusa()
    {
        padajuciMinusi.SetActive(true);
    }
}
