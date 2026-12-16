using UnityEngine;
using UnityEngine.InputSystem;

public class PMDrugiDio : MonoBehaviour
{
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float rotationXSpeed = 5f;
    [SerializeField] float rotationYSpeed;
    [SerializeField] private GameObject camera;
    Vector2 move;
    Vector2 look;
    public bool canMove=true;
    
    public void OnMove(InputAction.CallbackContext context)
    {
            move = context.ReadValue<Vector2>();
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        look = context.ReadValue<Vector2>();
    }

    private void Awake()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void Update()
    {
        if (canMove)
        {
            Vector3 direction = new Vector3(move.x, 0, move.y);
            transform.Translate(direction * moveSpeed *  Time.deltaTime);
        }
        
        transform.Rotate(0, look.x * rotationXSpeed * Time.deltaTime, 0);

        rotationYSpeed -= look.y * rotationXSpeed * Time.deltaTime;
        rotationYSpeed = Mathf.Clamp(rotationYSpeed, -90, 90);

        camera.transform.localRotation = Quaternion.Euler(rotationYSpeed, 0, 0);
    }
}
