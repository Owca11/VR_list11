using UnityEngine;
using UnityEngine.InputSystem;

public class ColorChanger : MonoBehaviour
{
    [Header("Input")]
    public InputActionReference primaryButtonAction;

    [Header("Target")]
    public Renderer targetRenderer;

    public Color normalColor = Color.white;
    public Color pressedColor = Color.red;

    private void OnEnable()
    {
        primaryButtonAction.action.Enable();
        primaryButtonAction.action.performed += OnPrimaryButton;
        primaryButtonAction.action.canceled += OnPrimaryButtonReleased;
    }

    private void OnDisable()
    {
        primaryButtonAction.action.performed -= OnPrimaryButton;
        primaryButtonAction.action.canceled -= OnPrimaryButtonReleased;
        primaryButtonAction.action.Disable();
    }

    private void OnPrimaryButton(InputAction.CallbackContext ctx)
    {
        targetRenderer.material.color = pressedColor;
    }

    private void OnPrimaryButtonReleased(InputAction.CallbackContext ctx)
    {
        targetRenderer.material.color = normalColor;
    }
}