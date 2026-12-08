using UnityEngine;

public class Hide_Mouse : MonoBehaviour
{
void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
