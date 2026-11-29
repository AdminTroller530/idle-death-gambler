using FMODUnity;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerParry : MonoBehaviour
{
    private Animator _animator;
    private ParticleSystem _parryParticles;
    
    private float _parryTimerMax = 0.25f; // how long the parry state stays effective
    private float _parryTimer = 0;
    private float _parryCooldownMax; // how long before player can parry again after a parry ends
    private float _parryCooldown = 0;

    public static bool IsParrying = false;
    private bool _wasParrySuccessful = false; //successful parry = can parry again immediately

    public const float PARRY_IMPACT_FRAME_TIMER_MAX = 0.08f;

    [SerializeField] private EventReference _parrySound;

    void Awake()
    {
        _animator = GetComponent<Animator>();
        _parryParticles = GetComponent<ParticleSystem>();
    }

    void Start()
    {
        _parryCooldownMax = PlayerManager.Instance.BaseStats.ParryCooldown;
    }

    void Update()
    {
        if (_parryTimer > 0)
        {
            _parryTimer -= Time.deltaTime;
        }
        else
        {
            if (_parryCooldown > 0) _parryCooldown -= Time.deltaTime;
            else _parryCooldown = 0;
            _parryTimer = 0;
            IsParrying = false;
        }

        _animator.SetBool("IsParrying", IsParrying);
    }

    public void SuccessfulParry()
    {
        Screenshake.Instance.Shake(0.6f);
        PlayerManager.Instance.Movement.StartParryImpactFrameTimer(PARRY_IMPACT_FRAME_TIMER_MAX);
        AudioController.Instance.PlayOneShot(_parrySound, PlayerManager.Instance.Transform.position);
        _wasParrySuccessful = true;
    }

    public void Parry(InputAction.CallbackContext context)
    {
        if (context.started && ((_parryCooldown <= 0 && !IsParrying) || _wasParrySuccessful))
        {
            IsParrying = true;
            _wasParrySuccessful = false;
            _parryTimer = _parryTimerMax;
            _parryCooldown = _parryCooldownMax;
            _parryParticles.Play();
        }
    }
}
