using UnityEngine;
using UnityEngine.InputSystem;
public class InputExample : MonoBehaviour
{
    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            Debug.Log("Hai premuto SPAZIO");
        }
    }
}