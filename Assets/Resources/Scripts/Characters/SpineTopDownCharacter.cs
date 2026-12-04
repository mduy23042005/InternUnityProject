using UnityEngine;
using UnityEngine.Rendering;
using Spine;
using Spine.Unity;

[RequireComponent(typeof(Rigidbody2D))]
public class SpineTopDownCharacter : MonoBehaviour
{
    [Header("Spine")]
    public SkeletonAnimation spine;

    [Header("Movement")]
    public float moveSpeed = 3f;
    public float runSpeed = 5f;
    public bool useRunWithShift = true;
    public bool flipLeftRight = true;
    public bool allowMovementDuringActions = false;

    [Header("Animation")]
    public string idleAnimation = "";
    public string idleAlternative = "";
    public string walkAnimation = "";
    public string runAnimation = "";

    [Header("Combat")]
    public string attackAnimation = "";
    public string attackAlternative = "";
    public string skillAnimation = "";
    public string blockAnimation = "";
    public string parryAnimation = "";
    public string dodgeAnimation = "";
    public string hurtAnimation = "";
    public string dieAnimation = "";

    [Header("Mage Flight")]
    public string flyPrepareAnimation = "";
    public string flyingAnimation = "";

    [Header("Settings")]
    public float mixDuration = 0.15f;

    private Rigidbody2D rb;
    private SortingGroup sortingGroup;

    private Vector2 moveInput;
    private string currentAnimation = "";

    private bool isBusy;
    private bool isBlocking;
    private bool isDead;
    private bool isFlying;
    private int facingDirection = 1;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sortingGroup = GetComponent<SortingGroup>();

        if (spine == null)
            spine = GetComponent<SkeletonAnimation>();

        if (rb != null)
        {
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
        }
    }

    void Start()
    {
        Play(idleAnimation, true);
    }

    void Update()
    {
        if (isDead || spine == null)
            return;

        ReadMovement();
        ReadCombatInput();

        UpdateLocomotion();
        UpdateSorting();
    }

    void FixedUpdate()
    {
        if (rb == null)
            return;

        bool canMove =
            !isDead && (!isBusy || allowMovementDuringActions);

        if (!canMove)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        float speed = moveSpeed;

        if (useRunWithShift && Input.GetKey(KeyCode.LeftShift))
            speed = runSpeed;

        rb.linearVelocity = moveInput * speed;
    }

    void ReadMovement()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");

        moveInput = new Vector2(x, y).normalized;

        if (flipLeftRight && x != 0)
        {
            facingDirection = x > 0 ? 1 : -1;

            Vector3 scale = transform.localScale;
            scale.x = Mathf.Abs(scale.x) * facingDirection;
            transform.localScale = scale;
        }
    }

    void ReadCombatInput()
    {
        // Attack
        if (Input.GetKeyDown(KeyCode.J))
        {
            PlayAction(attackAnimation);
        }

        // Skill
        if (Input.GetKeyDown(KeyCode.K))
        {
            PlayAction(skillAnimation);
        }

        // Block: hold Q
        if (Input.GetKeyDown(KeyCode.Q))
            SetBlock(true);

        if (Input.GetKeyUp(KeyCode.Q))
            SetBlock(false);

        // Parry
        if (Input.GetKeyDown(KeyCode.E))
            PlayAction(parryAnimation);

        // Dodge
        if (Input.GetKeyDown(KeyCode.Space))
            PlayAction(dodgeAnimation);

        // Test Hurt
        if (Input.GetKeyDown(KeyCode.U))
            PlayHurt();

        // Test Die
        if (Input.GetKeyDown(KeyCode.I))
            PlayDie();

        // Mage flight
        if (Input.GetKeyDown(KeyCode.L) &&
            !string.IsNullOrEmpty(flyingAnimation))
        {
            ToggleFlight();
        }
    }

    void UpdateLocomotion()
    {
        if (isBusy || isBlocking || isDead || isFlying)
            return;

        if (moveInput.sqrMagnitude < 0.01f)
        {
            Play(idleAnimation, true);
            return;
        }

        bool running =
            useRunWithShift &&
            Input.GetKey(KeyCode.LeftShift);

        string targetAnimation = running
            ? runAnimation
            : walkAnimation;

        if (string.IsNullOrEmpty(targetAnimation))
            targetAnimation = runAnimation;

        Play(targetAnimation, true);
    }
    public void Play(string animationName, bool loop)
    {
        if (string.IsNullOrEmpty(animationName) || spine == null)
            return;

        if (currentAnimation == animationName)
            return;

        if (spine.Skeleton.Data.FindAnimation(animationName) == null)
        {
            Debug.LogWarning(
                name + ": Animation not found: " + animationName
            );
            return;
        }

        currentAnimation = animationName;

        TrackEntry entry =
            spine.AnimationState.SetAnimation(0, animationName, loop);

        entry.MixDuration = mixDuration;
    }

    public void PlayAction(string animationName)
    {
        if (isDead || isBusy || isBlocking ||
            string.IsNullOrEmpty(animationName))
            return;

        if (spine.Skeleton.Data.FindAnimation(animationName) == null)
        {
            Debug.LogWarning(
                name + ": Action animation not found: " + animationName
            );
            return;
        }

        isBusy = true;
        currentAnimation = animationName;

        TrackEntry entry =
            spine.AnimationState.SetAnimation(0, animationName, false);

        entry.MixDuration = mixDuration;
        entry.Complete += OnActionComplete;
    }

    void OnActionComplete(TrackEntry entry)
    {
        entry.Complete -= OnActionComplete;

        isBusy = false;
        currentAnimation = "";
    }

    public void SetBlock(bool active)
    {
        if (isDead || isBusy)
            return;

        if (active)
        {
            if (string.IsNullOrEmpty(blockAnimation))
                return;

            isBlocking = true;
            currentAnimation = "";

            Play(blockAnimation, true);
        }
        else
        {
            isBlocking = false;
            currentAnimation = "";
        }
    }

    public void PlayHurt()
    {
        PlayAction(hurtAnimation);
    }

    public void PlayDie()
    {
        if (isDead || string.IsNullOrEmpty(dieAnimation))
            return;

        isDead = true;
        isBusy = true;
        isBlocking = false;

        Play(dieAnimation, false);
    }

    public void ToggleFlight()
    {
        if (isBusy || isDead)
            return;

        if (isFlying)
        {
            isFlying = false;
            currentAnimation = "";
            return;
        }

        if (string.IsNullOrEmpty(flyingAnimation))
            return;

        isFlying = true;

        if (!string.IsNullOrEmpty(flyPrepareAnimation) &&
            spine.Skeleton.Data.FindAnimation(flyPrepareAnimation) != null)
        {
            // Set the next animation before playing the preparation.
            currentAnimation = flyingAnimation;

            TrackEntry prepare = spine.AnimationState.SetAnimation(
                0, flyPrepareAnimation, false
            );

            prepare.MixDuration = mixDuration;

            TrackEntry flying = spine.AnimationState.AddAnimation(
                0, flyingAnimation, true, 0f
            );

            flying.MixDuration = mixDuration;
        }
        else
        {
            currentAnimation = "";
            Play(flyingAnimation, true);
        }
    }

    void UpdateSorting()
    {
        if (sortingGroup != null)
        {
            sortingGroup.sortingOrder =
                -Mathf.RoundToInt(transform.position.y * 100f);
        }
    }

    public void ResetCharacter()
    {
        isBusy = false;
        isBlocking = false;
        isDead = false;
        isFlying = false;
        currentAnimation = "";

        if (rb != null)
            rb.linearVelocity = Vector2.zero;

        Play(idleAnimation, true);
    }
}