using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameInput : MonoBehaviour
{
    public static GameInput Instance { get; private set; }

    public event EventHandler OnRollAction;
    public event EventHandler OnShopAction;
    public event EventHandler OnJackpotAction;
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

        playerInputAction.Player.Roll.performed += Roll_performed;
        playerInputAction.Player.Shop.performed += Shop_performed;
        playerInputAction.Player.Jackpot.performed += Jackpot_performed;
        playerInputAction.Player.Pause.performed += Pause_performed;
    }

    private void OnDestroy()
    {
        //unsubscribe and dispose, otherwise the old input object keeps firing after the scene reloads
        playerInputAction.Player.Roll.performed -= Roll_performed;
        playerInputAction.Player.Shop.performed -= Shop_performed;
        playerInputAction.Player.Jackpot.performed -= Jackpot_performed;
        playerInputAction.Player.Pause.performed -= Pause_performed;

        playerInputAction.Player.Disable(); //Unity logs a leak error if an enabled action map is thrown away
        playerInputAction.Dispose();
    }

    private void Roll_performed(InputAction.CallbackContext obj)
    {
        OnRollAction?.Invoke(this, EventArgs.Empty);
    }

    private void Shop_performed(InputAction.CallbackContext obj)
    {
        OnShopAction?.Invoke(this, EventArgs.Empty);
    }

    private void Jackpot_performed(InputAction.CallbackContext obj)
    {
        OnJackpotAction?.Invoke(this, EventArgs.Empty);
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

    public bool IsAttackPressed()
    {
        //true for as long as the button is held down. An event would only fire once per click, and shooting is hold-to-fire
        return playerInputAction.Player.Attack.IsPressed();
    }
}
