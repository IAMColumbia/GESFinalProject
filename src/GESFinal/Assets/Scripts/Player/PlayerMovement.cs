using UnityEngine;
/* Note: animations are called via the controller for both the character and capsule using animator null checks
 */

namespace Greed.Player
{
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(PlayerInputs))]
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 2.0f; // in m/s
        [SerializeField] private float sprintSpeed = 5.335f; // in m/s
        [SerializeField] private float speedChangeRate = 10.0f; // acceleration & deceleration

        [Space(10)]

        [SerializeField] private float jumpHeight = 2.2f;
        [SerializeField] private float gravity = -25.0f;

        [Space(10)]

        [SerializeField] private LayerMask groundLayers;
        public bool isGrounded { get; private set; }
        private float groundedOffset = -0.14f; // in case of uneven terrain/ground
        private float groundedRadius = 0.28f; // radius for grounded check, matching radius of controller


        // player
        private float speed;
        private float animationBlend;
        private float verticalVelocity;
        private const float terminalVelocity = -53.0f;
        private Vector3 lastMoveDirection;
        private const float JumpTimeout = 0.20f;
        private const float FallTimeout = 0.15f; // time required to pass before entering the fall state. Useful for walking down stairs

        // timeout deltatime
        private float jumpTimeoutDelta;
        private float fallTimeoutDelta;

        // animation IDs
        private int animIDSpeed;
        private int animIDGrounded;
        private int animIDJump;
        private int animIDFreeFall;
        private int animIDMotionSpeed;

        // sound
        [SerializeField] private AudioClip landingAudioClip;
        [SerializeField] private AudioClip[] footstepAudioClips; // currently game has 10 footstep sounds
        [Range(0, 1)] public float footstepAudioVolume = 0.5f;

        private Animator animator;
        private CharacterController controller;
        private PlayerInputs input;
        private bool hasAnimator;

        private void Awake()
        {
            animator = GetComponent<Animator>();
            hasAnimator = animator != null;

            controller = GetComponent<CharacterController>();
            input = GetComponent<PlayerInputs>();
        }

        private void Start()
        {
            AssignAnimationIDs();

            jumpTimeoutDelta = JumpTimeout;
            fallTimeoutDelta = FallTimeout;
        }

        private void Update()
        {
            GroundedCheck();
            JumpAndGravity();
            Move();
        }

        private void AssignAnimationIDs()
        {
            animIDSpeed = Animator.StringToHash("Speed");
            animIDGrounded = Animator.StringToHash("Grounded");
            animIDJump = Animator.StringToHash("Jump");
            animIDFreeFall = Animator.StringToHash("FreeFall");
            animIDMotionSpeed = Animator.StringToHash("MotionSpeed");
        }

        //private void GroundedCheck()
        //{
        //    Vector3 spherePosition = new Vector3(transform.position.x, transform.position.y - groundedOffset,
        //        transform.position.z);
        //    isGrounded = Physics.CheckSphere(spherePosition, groundedRadius, groundLayers,
        //        QueryTriggerInteraction.Ignore);

        //    if (hasAnimator)
        //    {
        //        animator.SetBool(animIDGrounded, isGrounded);
        //    }
        //} keeping for cleanup later

        private void GroundedCheck()
        {
            isGrounded = controller.isGrounded;

            if (hasAnimator)
            {
                animator.SetBool(animIDGrounded, isGrounded);
            }
        }

        private void Move()
        {
            float targetSpeed = input.SprintInput ? sprintSpeed : moveSpeed;

            float inputMagnitude = Mathf.Clamp01(input.MoveInput.magnitude);

            if (inputMagnitude == 0f) { targetSpeed = 0f; input.ClearSprintInput(); }

            float currentHorizontalSpeed = new Vector3(
                controller.velocity.x,
                0f,
                controller.velocity.z
            ).magnitude;

            float targetMoveSpeed = targetSpeed * inputMagnitude;

            float speedOffset = 0.1f;

            if (currentHorizontalSpeed < targetMoveSpeed - speedOffset ||
                currentHorizontalSpeed > targetMoveSpeed + speedOffset)
            {
                speed = Mathf.Lerp(
                    currentHorizontalSpeed,
                    targetMoveSpeed,
                    Time.deltaTime * speedChangeRate
                );
            }
            else { speed = targetMoveSpeed; }

            Vector3 moveDirection = new Vector3(
                input.MoveInput.x,
                0f,
                input.MoveInput.y
            ).normalized;

            if (inputMagnitude > 0f) { lastMoveDirection = moveDirection; } // remembers the last direction so we can decelerate after input stops


            animationBlend = Mathf.Lerp(
                animationBlend,
                targetMoveSpeed,
                Time.deltaTime * speedChangeRate
            );

            if (animationBlend < 0.01f) { animationBlend = 0f; }

            controller.Move(
                lastMoveDirection * (speed * Time.deltaTime) +
                Vector3.up * (verticalVelocity * Time.deltaTime)
            );

            if (hasAnimator)
            {
                animator.SetFloat(animIDSpeed, animationBlend);
                animator.SetFloat(animIDMotionSpeed, inputMagnitude);
            }
        }


        private void JumpAndGravity()
        {
            if (isGrounded)
            {
                fallTimeoutDelta = FallTimeout;

                if (hasAnimator)
                {
                    animator.SetBool(animIDJump, false);
                    animator.SetBool(animIDFreeFall, false);
                }

                // stop our velocity dropping infinitely when grounded
                if (verticalVelocity < 0.0f)
                {
                    verticalVelocity = -2f;
                }

                if (input.JumpInput && jumpTimeoutDelta <= 0.0f)
                {
                    verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);

                    input.ClearJumpInput();

                    if (hasAnimator)
                    {
                        animator.SetBool(animIDJump, true);
                    }
                }

                if (jumpTimeoutDelta >= 0.0f)
                {
                    jumpTimeoutDelta -= Time.deltaTime;
                }
            }
            else
            {
                jumpTimeoutDelta = JumpTimeout;

                input.ClearJumpInput();

                if (fallTimeoutDelta >= 0.0f)
                {
                    fallTimeoutDelta -= Time.deltaTime;
                }
                else if (hasAnimator)
                {
                    animator.SetBool(animIDFreeFall, true);
                }
            }

            // apply gravity over time if above terminal (multiply by delta time twice to linearly speed up over time)
            if (verticalVelocity > terminalVelocity)
            {
                verticalVelocity += gravity * Time.deltaTime;
            }
        }

        private void OnDrawGizmosSelected()
        {
            Color transparentGreen = new Color(0.0f, 1.0f, 0.0f, 0.35f);
            Color transparentRed = new Color(1.0f, 0.0f, 0.0f, 0.35f);

            if (isGrounded) Gizmos.color = transparentGreen;
            else Gizmos.color = transparentRed;

            // when selected, draws a gizmo in the position of, and matching radius of, the grounded collider
            Gizmos.DrawSphere(
                new Vector3(transform.position.x, transform.position.y - groundedOffset, transform.position.z),
                groundedRadius);
        }

        private void OnFootstep(AnimationEvent animationEvent)
        {
            if (animationEvent.animatorClipInfo.weight > 0.5f)
            {
                if (footstepAudioClips.Length > 0)
                {
                    var index = Random.Range(0, footstepAudioClips.Length);
                    AudioSource.PlayClipAtPoint(footstepAudioClips[index], transform.TransformPoint(controller.center), footstepAudioVolume);
                }
            }
        }

        private void OnLand(AnimationEvent animationEvent)
        {
            if (animationEvent.animatorClipInfo.weight > 0.5f &&
                landingAudioClip != null)
            {
                AudioSource.PlayClipAtPoint(
                    landingAudioClip,
                    transform.TransformPoint(controller.center),
                    footstepAudioVolume
                );
            }
        }
    }
}