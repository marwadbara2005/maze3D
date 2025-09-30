using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement2Players : MonoBehaviour
{
    [Header("Player Settings")]
    public float moveSpeed = 5f;
    public float gravity = -9.81f;

    [Header("Animator")]
    public Animator player1Animator; // Animator du Player1
    public Animator player2Animator; // Animator du Player2

    [Header("Player Transforms")]
    public Transform player1; // assigner Player1 dans Inspector
    public Transform player2; // assigner Player2 dans Inspector

    private CharacterController controller1;
    private CharacterController controller2;

    private Vector3 velocity1;
    private Vector3 velocity2;

    private Vector2 moveInput1;
    private Vector2 moveInput2;

    void Awake()
    {
        controller1 = player1.GetComponent<CharacterController>();
        controller2 = player2.GetComponent<CharacterController>();
    }

    void Start()
    {
        // Position initiale
        player1.position = new Vector3(0f, 1f, 0f);
        player2.position = new Vector3(2f, 1f, 0f);
    }

    // Input System Callbacks
    public void OnMovePlayer1(InputAction.CallbackContext context)
    {
        moveInput1 = context.ReadValue<Vector2>();
    }

    public void OnMovePlayer2(InputAction.CallbackContext context)
    {
        moveInput2 = context.ReadValue<Vector2>();
    }

    void Update()
    {
        MovePlayer(player1, controller1, moveInput1, ref velocity1, player1Animator);
        MovePlayer(player2, controller2, moveInput2, ref velocity2, player2Animator);
    }

    void MovePlayer(Transform player, CharacterController controller, Vector2 moveInput, ref Vector3 velocity, Animator animator)
    {
        // Mouvement horizontal relatif au monde
        Vector3 move = new Vector3(moveInput.x, 0f, moveInput.y);
        float currentSpeed = move.magnitude;

        // Rotation vers la direction du mouvement
        if (currentSpeed > 0.01f)
        {
            player.rotation = Quaternion.Slerp(
                player.rotation,
                Quaternion.LookRotation(move),
                10f * Time.deltaTime
            );
        }

        // Déplacement
        controller.Move(move.normalized * moveSpeed * Time.deltaTime);

        // Gravité
        if (!controller.isGrounded)
            velocity.y += gravity * Time.deltaTime;
        else
            velocity.y = -2f; // force pour rester collé au sol

        controller.Move(velocity * Time.deltaTime);

        // Animator
        if (animator != null && animator.runtimeAnimatorController != null)
        {
            animator.SetFloat("Speed", currentSpeed);
        }
    }
}
