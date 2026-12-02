using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameEvents : MonoBehaviour
{	public Vector2 MoveInput { get; private set; }
	public event Action JumpPressed;
	public event Action CrouchPressed;
	public event Action SprintPressed;
	public event Action DiePressed;

	public InputAction moveAction;
	public InputAction jumpAction;

	private void OnEnable()
	{
		moveAction.performed += OnMove;
		moveAction.canceled += OnMove;
		jumpAction.performed += OnJump;
	}
    private void OnDisable()
    {
        moveAction.performed -= OnMove;
		moveAction.canceled -= OnMove;
		jumpAction.performed -= OnJump;
    }

    private void OnMove(InputAction.CallbackContext context)
	{
		MoveInput = context.ReadValue<Vector2>();
	}
	private void OnJump(InputAction.CallbackContext context)
	{
		JumpPressed?.Invoke();
	}
	private void OnSprint(InputAction.CallbackContext context)
	{

	}
	private void OnDie(InputAction.CallbackContext context)
	{
		DiePressed?.Invoke();
	}

}
