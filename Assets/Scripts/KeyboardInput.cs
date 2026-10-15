using UnityEngine;
using UnityEngine.InputSystem;

public class KeyboardInput : MonoBehaviour
{
    public Corgi Corgi;
    public PoopPlacer PoopPlacer;
    
    public void Update()
    {
        // Gets the buttons pressed
        Keyboard keyboard = Keyboard.current;

        if (keyboard.wKey.isPressed)
        {
            // Move the corgi up
            Corgi.MoveManually(Vector2.up);
        }
        if (keyboard.aKey.isPressed)
        {
            // Move the corgi left
            Corgi.MoveManually(Vector2.left);
        }
        if (keyboard.sKey.isPressed)
        {
            // Move the corgi down
            Corgi.MoveManually(Vector2.down);
        }
        if (keyboard.dKey.isPressed)
        {
            // Move the corgi right
            Corgi.MoveManually(Vector2.right);
        }

        if (keyboard.spaceKey.wasPressedThisFrame)
        {
            PoopPlacer.Place(Corgi.GetPosition());
        }
    }
}
