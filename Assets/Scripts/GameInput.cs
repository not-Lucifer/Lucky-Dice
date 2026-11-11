using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameInput : MonoBehaviour
{
    public static GameInput Instance { get; private set; }

    public event EventHandler OnAttackAction;
    public event EventHandler OnRollAction;
    public event EventHandler OnShopAction;
    public event EventHandler OnPauseAction;

    private PlayerInputAction playerInputAction;

    private void Awake()
    {
        if (Instance != null)
        {
            Debug.LogError("There is more than one GameInput instance");
        }
        Instance = this;

        playerInputAction = new PlayerInputAction(); //the C# class Unity generates from PlayerInputAction.inputactions
        playerInputAction.Player.Enable(); //an action map does nothing until it is enabled

        playerInputAction.Player.Attack.performed += Attack_performed;
        playerInputAction.Player.Roll.performed += Roll_performed;
        playerInputAction.Player.Shop.performed += Shop_performed;
        playerInputAction.Player.Pause.performed += Pause_performed;
    }

    private void OnDestroy()
    {
        //unsubscribe and dispose, otherwise the old input object keeps firing after the scene reloads
        playerInputAction.Player.Attack.performed -= Attack_performed;
        playerInputAction.Player.Roll.performed -= Roll_performed;
        playerInputAction.Player.Shop.performed -= Shop_performed;
        playerInputAction.Player.Pause.performed -= Pause_performed;

        playerInputAction.Dispose();
    }

    private void Attack_performed(InputAction.CallbackContext obj)
    {
        OnAttackAction?.Invoke(this, EventArgs.Empty);
    }

    private void Roll_performed(InputAction.CallbackContext obj)
    {
        OnRollAction?.Invoke(this, EventArgs.Empty);
    }

    private void Shop_performed(InputAction.CallbackContext obj)
    {
        OnShopAction?.Invoke(this, EventArgs.Empty);
    }

    private void Pause_performed(InputAction.CallbackContext obj)
    {
        OnPauseAction?.Invoke(this, EventArgs.Empty);
    }

    public Vector2 GetMovementVectorNormalized()
    {
        Vector2 inputVector = playerInputAction.Player.Move.ReadValue<Vector2>();

        inputVector = inputVector.normalized; //so moving diagonally is not faster than moving straight

        return inputVector;
    }

    public Vector2 GetAimScreenPosition()
    {
        //mouse position in screen pixels, the Player converts it to a world position
        return playerInputAction.Player.Aim.ReadValue<Vector2>();
    }
}
