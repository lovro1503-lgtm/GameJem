using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovment : MonoBehaviour
{
    [SerializeField] Transform player;
    
    
    [SerializeField] float speed=5;
    [SerializeField] float brzinaOkretanja =250;

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current[Key.W].isPressed)
        {
            player.Translate(Vector3.forward * speed * Time.deltaTime);
        }
        if (Keyboard.current[Key.S].isPressed)
        {
            player.Translate(Vector3.back * speed * Time.deltaTime);
        }
        if (Keyboard.current[Key.A].isPressed)
        {
            player.Rotate(Vector3.down * brzinaOkretanja*Time.deltaTime);
        }
        if (Keyboard.current[Key.D].isPressed)
        {
            player.Rotate(Vector3.up * brzinaOkretanja * Time.deltaTime);
        }
    }
}
