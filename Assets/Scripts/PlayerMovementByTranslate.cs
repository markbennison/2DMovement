using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput))]
public class PlayerMovementByTranslate : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float rotateSpeed = 500f;

    PlayerInput playerInput;
    InputAction moveAction;

    void OnEnable()
    {
        playerInput = GetComponent<PlayerInput>();
        var map = playerInput.currentActionMap;

        moveAction = map.FindAction("Move", true);
    }

    void Start()
    {
        Cursor.visible = false;
    }

    void Update()
    {
        //Locomotion();
        LocomotionRotate();
    }

    void Locomotion()
    {
        Vector3 move = moveAction.ReadValue<Vector2>() * moveSpeed * Time.deltaTime;
        transform.Translate(move);
    }

    void LocomotionRotate()
    {
        Vector3 move = moveAction.ReadValue<Vector2>() * Time.deltaTime;
        transform.Translate(move.y * moveSpeed, 0f, 0f);
        transform.Rotate(Vector3.back, move.x * rotateSpeed);
    }
}