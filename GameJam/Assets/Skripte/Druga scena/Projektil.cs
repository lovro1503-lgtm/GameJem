using UnityEngine;

public class Projektil : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        GameObject cilj = collision.gameObject;

        if (cilj.CompareTag("Unisti"))
        {
            Destroy(gameObject);
            return;
        }

        if (cilj.CompareTag("StefanBoss"))
        {
            if (gameObject.CompareTag("DobarModel"))
            {
                //zovi funkciju sa sefana za dmg
                cilj.GetComponent<StefanBoss>().DmgStefan();
                Destroy(gameObject);
                
            }
            else if (gameObject.CompareTag("LosModel"))
            {
                //zovi funkciju za heal stefana
                cilj.GetComponent<StefanBoss>().HealSTefan();
                Destroy(gameObject);
            }

        }
    }
}
