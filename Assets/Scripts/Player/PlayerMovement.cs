using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private Vector2 _move, _moveAnim;
    private string _dirPriority = "hor";
    private Vector2 _dir = Vector2.right;
    
    private PlayerBaseStats _stats;

    private float _speed;

    private Rigidbody2D _rigidbody;
    public static bool InCombat = false;

    private Animator _animator;
    private SpriteRenderer _sr;

    private float _parryImpactFrameTimer = 0;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        _sr = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        _stats = PlayerManager.Instance.Stats;
    }

    private void OnEnable()
    {
        WarpPortal.OnWarpToNextFloor += MoveToSpawn;
    }

    private void OnDisable()
    {
        WarpPortal.OnWarpToNextFloor -= MoveToSpawn;
    }

    private void MoveToSpawn() {transform.position = Vector2.zero;}

    public void Move(InputAction.CallbackContext context)
    {
        _move = context.ReadValue<Vector2>().normalized;
    }

    public void StartParryImpactFrameTimer(float timerMax)
    {
        _parryImpactFrameTimer = timerMax;
    }

    private void Animate()
    {
        _moveAnim = _move;
        if (_moveAnim == Vector2.right || _moveAnim == Vector2.left) _dirPriority = "hor";
        else if (_moveAnim == Vector2.up || _moveAnim == Vector2.down) _dirPriority = "ver";

        if (_dirPriority == "hor") _moveAnim.y = 0;
        else if (_dirPriority == "ver") _moveAnim.x = 0;

        if (_moveAnim != Vector2.zero) _dir = _moveAnim;
        _sr.flipX = _dir.x < 0;

        _animator.SetFloat("MoveX", _moveAnim.x);
        _animator.SetFloat("MoveY", _moveAnim.y);
        _animator.SetFloat("IdleX", _dir.x);
        _animator.SetFloat("IdleY", _dir.y);
        _animator.SetFloat("Velocity", _move.magnitude);
    }

    private void FixedUpdate()
    {
        _rigidbody.linearVelocity = _move * _speed;
        if (WarpPortal.IsWarping || DealerShopManager.Instance.IsOpen) {
            _rigidbody.linearVelocity = Vector2.zero;
            _animator.SetFloat("Velocity", 0);
        }
        else Animate();
    }

    private void Update()
    {
        _speed = InCombat ? _stats.MovementSpeed : _stats.MovementSpeed * 2;
        if (PlayerMelee.IsMeleeing) _speed /= 2;
        // if (PlayerParry.IsParrying) _speed *= 0.7f;

        if (_parryImpactFrameTimer > 0) {
            _parryImpactFrameTimer -= Time.deltaTime;
            _speed = 0;
        }
    }

    // DEBUG ONLY
    public void Debug(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            _stats.MovementSpeed = 15f;
        }
    }
}
