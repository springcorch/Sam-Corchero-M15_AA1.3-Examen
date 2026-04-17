using UnityEngine;

public class InputManager : MonoBehaviour
{
    public static Input inputSystem;

    private void Start()
    {
        // Enable the new Input System: 
        inputSystem = new Input();
        inputSystem.Player.Enable();
    }
}
