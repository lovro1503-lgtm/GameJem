using UnityEngine;
using UnityEngine.SceneManagement;

public class End : MonoBehaviour
{
    public void Izadji()
    {
            Application.Quit();
    }

    public void GlavniMeni()
    {
        SceneManager.LoadScene(0);
    }
}
