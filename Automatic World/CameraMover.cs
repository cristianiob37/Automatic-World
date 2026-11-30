using UnityEngine;
using UnityEngine.InputSystem;
public class CameraMover : MonoBehaviour
{
    //velocita della camera
    public float speed = 5f;

    // rotazione verticale e orizzontale irl
    private float rotationX = 0f;
    private float rotationY = 0f;
    void Update()
    {
        if (Keyboard.current == null)
        {
            return;
        }
        Vector3 direction = Vector3.zero;
        if (Keyboard.current.wKey.isPressed)
        {
            direction += Vector3.forward;
        }
        if (Keyboard.current.sKey.isPressed)
        {
            direction += Vector3.back;
        }
        if (Keyboard.current.aKey.isPressed)
        {
            direction += Vector3.left;
        }
        if (Keyboard.current.dKey.isPressed)
        {
            direction += Vector3.right;
        }
        if (Keyboard.current.spaceKey.isPressed)
        {
            direction += Vector3.up;
        }
        if (Keyboard.current.shiftKey.isPressed)
        {
            direction += Vector3.down;
        }
        if (Mouse.current.rightButton.isPressed)
        {
            float mouseX = Input.GetAxis("Mouse X") * 5f;
            float mouseY = Input.GetAxis("Mouse Y") * 5f;

            rotationY += mouseX;
            rotationX -= mouseY;

            //limita rotazione per non capovolgere telecamera
            rotationX = Mathf.Clamp(rotationX, -90f, 90f);

            //ruota in base ai due assi dati
            transform.rotation = Quaternion.Euler(rotationX, rotationY, 0f);
        }
        //ora tiene conto di dove sta guardando la telecamera per muovere
        Vector3 moveDirection =
            transform.forward * direction.z +
            transform.right * direction.x +
            Vector3.up * direction.y;
        //nuovo movimento con direzione normalizzata
        transform.position += moveDirection.normalized * speed * Time.deltaTime;
    }
}