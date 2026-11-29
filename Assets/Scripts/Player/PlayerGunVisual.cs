using UnityEngine;
using static Direction;

public class PlayerGunVisual : MonoBehaviour
{
    private PlayerShoot _playerShoot;
    private SpriteRenderer _spriteRenderer;
    private float _shootAngle;
    private Direction _gunOrientation = Right;
    
    private const float GUN_ORIENTATION_DEADZONE = 10f;
    private const float SPRITE_OFFSET = 0.6f;

    private const float GUN_RECOIL_MAX_DEGREES = 40;
    private const float GUN_RECOIL_SPEED = 10f;
    private const float GUN_RECOIL_TIMER_MAX = 0.3f;
    private float _gunRecoilTimer = GUN_RECOIL_TIMER_MAX;
    private const float E = 2.718f;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _playerShoot = GetComponentInParent<PlayerShoot>();
    }

    private void Update()
    {
        if (PauseManager.IsPaused) return;

        _shootAngle = _playerShoot.GetShootAngle();

        if (_shootAngle <= 90 - GUN_ORIENTATION_DEADZONE && _shootAngle >= -(90 - GUN_ORIENTATION_DEADZONE) && _gunOrientation == Left) {
            transform.localPosition = new Vector2(SPRITE_OFFSET, 0);
            transform.localScale = new Vector3(1, 1 ,1);
            _gunOrientation = Right;
        }
        else if (_shootAngle >= 90 + GUN_ORIENTATION_DEADZONE || _shootAngle <= -(90 + GUN_ORIENTATION_DEADZONE) && _gunOrientation == Right) {
            transform.localPosition = new Vector2(-SPRITE_OFFSET, 0);
            transform.localScale = new Vector3(1, -1 ,1);
            _gunOrientation = Left;
        }

        float _gunRecoil = 0;

        if (_gunRecoilTimer < GUN_RECOIL_TIMER_MAX) {
            _gunRecoil = GetGunRecoilOffsetFromTime(_gunRecoilTimer);
            if (_gunOrientation == Left) _gunRecoil = -_gunRecoil;

            _gunRecoilTimer += Time.deltaTime;
        }

        transform.rotation = Quaternion.Euler(0, 0, _shootAngle + _gunRecoil);
    }

    public void StartGunRecoil()
    {
        _gunRecoilTimer = 0;
    }

    private float GetGunRecoilOffsetFromTime(float t)
    {
        t *= 10f;
        return (GUN_RECOIL_MAX_DEGREES / 0.42888f) * t * Mathf.Pow(E, -Mathf.Pow(t, 2));
    }
}
