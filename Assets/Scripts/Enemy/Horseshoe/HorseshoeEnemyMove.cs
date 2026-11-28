using UnityEngine;

public class HorseshoeEnemyMove : EnemyMove
{
    public bool IsLunging = false;
    private float _lungeSpeed;
    private const float LUNGE_INITIAL_SPEED = 0f;
    private const float LUNGE_ACCELERATION = 0.7f;
    private const float LUNGE_TERMINAL_SPEED = 32f;
    private const float LUNGE_RECHARGE_MOVE_SPEED_MULTIPLIER = 0.1f;
    private Vector2 _lungeVector;
    private float _moveSpeedMultiplier;

    private void OnEnable()
    {
        ResetMoveSpeedMultiplier();
    }

    protected override void Update()
    {
        base.Update();
        _path.maxSpeed *= _moveSpeedMultiplier;
    }

    protected override void ManageKnockbackStun()
    {
        base.ManageKnockbackStun();
        if (IsLunging) _path.canMove = false;
    }

    public override void TakeKnockback(Vector2 dir, float magnitude)
    {
        if (IsLunging) return;
        base.TakeKnockback(dir, magnitude);
    }

    protected override void ControlMovement()
    {
        base.ControlMovement();
    }

    protected override void FixedUpdate()
    {
        base.FixedUpdate();
        if (IsLunging && !_enemyBase.IsDead)
        {
            _rigidbody.linearVelocity += _lungeVector * _lungeSpeed;
            _lungeSpeed = Mathf.MoveTowards(_lungeSpeed, LUNGE_TERMINAL_SPEED, LUNGE_ACCELERATION);
        }
    }

    public void StartLunge(Vector2 direction)
    {
        IsLunging = true;
        _lungeVector = direction.normalized;
        _lungeSpeed = LUNGE_INITIAL_SPEED;
    }

    private void EndLunge()
    {
        IsLunging = false;
        _moveSpeedMultiplier = LUNGE_RECHARGE_MOVE_SPEED_MULTIPLIER;
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.tag == "Wall" && IsLunging)
        {
            EndLunge();
            Screenshake.Instance.Shake(_lungeSpeed / 25f);
        }
        else if (other.gameObject.tag == "Enemy")
        {
            if (IsLunging)
            {
                Vector2 knockbackVector = other.transform.position - transform.position;
                other.gameObject.GetComponent<EnemyMove>().TakeKnockback(knockbackVector, Mathf.Min(15, _lungeSpeed * 5));
                if (_lungeSpeed > 5) other.gameObject.GetComponent<EnemyHealth>().TakeDamage(_lungeSpeed / 4f);
            }
        }
    }

    protected override void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "Player")
        {
            if (PlayerParry.IsParrying && IsLunging)
            {
                EndLunge();
                _enemyBase.GetComponent<EnemyHealth>().TakeDamage(8);
                TakeKnockback(-_lungeVector, _lungeSpeed);
                PlayerManager.Instance.Parry.SuccessfulParry();
            }
            else PlayerManager.Instance.Health.TakeEnemyDamage(gameObject, _stats.CollisionDamage);
        }
    }

    public void ResetMoveSpeedMultiplier() {_moveSpeedMultiplier = 1;}
}
