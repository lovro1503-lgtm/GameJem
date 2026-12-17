using UnityEngine;
using UnityEngine.SceneManagement;


public class GlavniMeni : MonoBehaviour
{
    private void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void PocniIgru()
    {
        SKretanjePrva.preskociUvod = false;
        SceneManager.LoadScene(1);
    }
}
