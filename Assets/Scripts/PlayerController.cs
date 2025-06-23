using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed;
    [SerializeField] private float gravityAmount;
    [SerializeField] private float rotateSpeed;
    [SerializeField] private Transform playerModel;
    [SerializeField] private Animator animator;

    private bool canMove = true;
    private CharacterController characterController;

    //Keybinds
    private KeyCode rightKey;
    private KeyCode leftKey;
    private KeyCode upKey;
    private KeyCode downKey;

    private Vector3 inputDirection;
    private float gravity;
    private PlayerUI ui;
    private float currentSpeed;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
    }

    public void Initialize(KeyCode rk, KeyCode lk, KeyCode uk, KeyCode dk, PlayerUI ui)
    {
        rightKey = rk;
        leftKey = lk;
        upKey = uk;
        downKey = dk;
        this.ui = ui;
        currentSpeed = moveSpeed;
    }

    public void CanMove(bool val)
    { canMove = val; }

    public void CanMove(bool val, bool disableCharacterController)
    { canMove = val;
      characterController.enabled = !disableCharacterController; }

    public PlayerUI GetUI() 
    { return ui; }

    private void Update()
    {
        HandleAnimation();

        if (canMove)
        {
            HandleControls();
            HandleRotation();
            HandleGravity();
            characterController.Move(inputDirection * (currentSpeed * Time.deltaTime));
        }
        else
        {
            inputDirection = Vector3.zero;
        }
    }

    private void HandleGravity()
    {
        if (characterController.isGrounded)
            gravity = 0;
        else
            gravity += gravityAmount * Time.deltaTime;
        characterController.Move(Vector3.up * gravity * Time.deltaTime);
    }

    private void HandleControls()
    {
        HandleAxisInput(ref inputDirection.x, rightKey, leftKey);
        HandleAxisInput(ref inputDirection.z, upKey, downKey);
        inputDirection.Normalize();
    }

    private void HandleAxisInput(ref float axisValue, KeyCode positiveKey, KeyCode negativeKey)
    {
        if (Input.GetKeyDown(positiveKey))
            axisValue = 1;
        if (Input.GetKeyDown(negativeKey))
            axisValue = -1;

        if (Input.GetKeyUp(positiveKey) && axisValue > 0)
            axisValue = Input.GetKey(negativeKey) ? -1 : 0;
        if (Input.GetKeyUp(negativeKey) && axisValue < 0)
            axisValue = Input.GetKey(positiveKey) ? 1 : 0;
    }

    private void HandleRotation()
    {
        if (inputDirection.magnitude <= 0) return;

        playerModel.rotation = Quaternion.Slerp(playerModel.rotation, Quaternion.LookRotation(inputDirection), Time.deltaTime * rotateSpeed);
    }

    private void HandleAnimation()
    {
        if (inputDirection.magnitude > 0)
            animator.SetBool("Moving", true);
        else
            animator.SetBool("Moving", false);
    }

    public void ChangeSpeed(float speed, float time)
    {
        currentSpeed = speed;
        Invoke(nameof(ResetSpeed), time);
    }

    private void ResetSpeed()
    {
        currentSpeed = moveSpeed;
    }
}
