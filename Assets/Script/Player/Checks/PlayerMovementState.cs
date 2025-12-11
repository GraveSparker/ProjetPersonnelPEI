using UnityEngine;

public class PlayerMovementState : MonoBehaviour
{
    public enum MoveState
    {
        Idle,
        Run,
        Jump,
        Fall,
        Attack,
        Hurt,
        Death
    }

    public MoveState CurrentMoveState { get; private set; }

    [Header("References")]
    [SerializeField] private Animator animator;
    [SerializeField] private Rigidbody2D rigidBody;

    [Header("Movement Settings")]
    [SerializeField] private float runThreshold = 0.4f;  // Minimum x velocity to consider running
    [SerializeField] private float idleDelay = 0.15f;    // Delay before switching to idle

    private float idleDelayTimer = 0f;

    private void Update()
    {
        Vector2 vel = rigidBody.linearVelocity;

        // Clamp tiny velocities to zero
        if (Mathf.Abs(vel.x) < 0.05f) vel.x = 0f;
        if (Mathf.Abs(vel.y) < 0.05f) vel.y = 0f;

        float moveX = Mathf.Abs(vel.x);

        // -------------------- PRIORITY STATES --------------------
        if (CurrentMoveState == MoveState.Death)
        {
            SetAnimatorBools(death: true);
            return;
        }

        if (CurrentMoveState == MoveState.Hurt)
        {
            SetAnimatorBools(hurt: true);
            return;
        }

        if (CurrentMoveState == MoveState.Attack)
        {
            SetAnimatorBools(attack: true);
            return;
        }

        // -------------------- MOVEMENT STATES --------------------
        if (vel.y > 0.1f)
        {
            SetMoveState(MoveState.Jump);
        }
        else if (vel.y < -0.1f)
        {
            SetMoveState(MoveState.Fall);
        }
        else if (moveX > runThreshold)
        {
            idleDelayTimer = idleDelay;
            SetMoveState(MoveState.Run);
        }
        else
        {
            // Player slowing down -> apply delay before idle
            idleDelayTimer -= Time.deltaTime;
            if (idleDelayTimer <= 0f)
            {
                SetMoveState(MoveState.Idle);
            }
        }
    }

    public void SetMoveState(MoveState moveState)
    {
        if (moveState == CurrentMoveState) return;

        Debug.Log($"[PlayerMovementState] {CurrentMoveState} -> {moveState}");
        CurrentMoveState = moveState;

        // Update Animator parameters
        switch (moveState)
        {
            case MoveState.Idle:
                SetAnimatorBools(idle: true);
                break;
            case MoveState.Run:
                SetAnimatorBools(run: true);
                break;
            case MoveState.Jump:
                SetAnimatorBools(jump: true);
                break;
            case MoveState.Fall:
                SetAnimatorBools(fall: true);
                break;
            case MoveState.Attack:
                SetAnimatorBools(attack: true);
                break;
            case MoveState.Hurt:
                SetAnimatorBools(hurt: true);
                break;
            case MoveState.Death:
                SetAnimatorBools(death: true);
                break;
        }
    }

    /// <summary>
    /// Sets the Animator booleans. Only one state should be active at a time.
    /// </summary>
    private void SetAnimatorBools(
        bool idle = false,
        bool run = false,
        bool jump = false,
        bool fall = false,
        bool attack = false,
        bool hurt = false,
        bool death = false)
    {
        animator.SetBool("IsIdle", idle);
        animator.SetBool("IsRunning", run);
        animator.SetBool("IsJumping", jump);
        animator.SetBool("IsFalling", fall);
        animator.SetBool("IsAttacking", attack);
        animator.SetBool("IsHurt", hurt);
        animator.SetBool("IsDead", death);

        Debug.Log($"[Animator] Idle:{idle} Run:{run} Jump:{jump} Fall:{fall} Attack:{attack} Hurt:{hurt} Death:{death}");
    }
}
