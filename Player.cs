using System.Collections;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.UIElements;
using System.Collections.Generic;

public class Player : MonoBehaviour
{
    [SerializeField] private float _moveSpeed;
    [SerializeField] private float _jumpSpeed;
    [SerializeField] private int _hpMax;
    [SerializeField] private int _staminaMax;
    [SerializeField] private int _staminaRecoverSpeed;
    [SerializeField] private UIDocument _playerUI;
    [SerializeField] private UIDocument _staminaUI;
    [SerializeField] private UIDocument _circleUI;
    [SerializeField] private UIDocument _indicatorUI;
    [SerializeField] private float _outerRadius = 120f;
    [SerializeField] private float _innerRadius = 50f;
    [SerializeField] private float _wheelDistance = 5f;
    [SerializeField] private float _knockCoolTime; //被弾によるコントロール不可時間の長さ
    [SerializeField] private float _flashTime;  //被弾による無敵時間の長さ
    [SerializeField] private float _flashSpeed; //点滅速度
    [SerializeField] private float _dashDistance; //ダッシュ距離
    [SerializeField] private float _dashSpeed; //ダッシュ速度
    [SerializeField, Header("Slash")] private float _slashRange = 1.36f;
    [SerializeField] private float _slashAngle = 110;
    [SerializeField] private GameObject _melee;
    [SerializeField, Header("Turret")] private int _turretMax;

    private Vector2 _inputDirection;
    private Rigidbody2D _rb;
    private Renderer _renderer;
    private GroundCheck _groundCheck;
    private VisualElement _hpBar;
    private VisualElement _staminaBarContainer;
    private VisualElement _staminaBar;
    private VisualElement _wheelMenuRoot;
    private WheelMenu _wheelMenu;
    private EventCallback<GeometryChangedEvent> _staminaColorCallback;
    private Color _staminaBarColor;
    private int _hp;
    private float _stamina;
    private GameObject _bulletA;
    private GameObject _bulletB;
    private List<GameObject> _bullet = new();
    private float _turretPlaceRange;
    private float _screenPlaceRange;
    private VisualElement _turretRangeUI;
    private Coroutine _inDeCoroutine;
    private Coroutine _dashCoroutine;
    private Coroutine _recoverCoroutine;
    private bool _isExhausted;
    private bool _toRight;      //右向き
    private bool _isDashed;     //ダッシュ中
    private bool _isFireable;   //射撃可能
    private bool _isKnocked;    //コントロール不可
    private bool _isDamaged;    //被弾による無敵

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        _renderer = GetComponent<Renderer>();
        _groundCheck = GetComponentInChildren<GroundCheck>();
        _hpBar = _playerUI.rootVisualElement.Q<VisualElement>("HPBar");

        _staminaBarContainer = _staminaUI.rootVisualElement.Q<VisualElement>("StaminaBarContainer");
        _staminaBar = _staminaBarContainer.Q<VisualElement>("StaminaBar");
        _staminaColorCallback = _ =>
        {
            _staminaBarColor = _staminaBar.resolvedStyle.unityBackgroundImageTintColor;
            _staminaBar.UnregisterCallback(_staminaColorCallback);
        };
        _staminaBar.RegisterCallback(_staminaColorCallback);

        _turretRangeUI = _indicatorUI.rootVisualElement.Q<VisualElement>("TurretRange");

        _WheelMenuStart();

        _hp = _hpMax;
        _stamina = _staminaMax;
        _isExhausted = false;
        _toRight = true;
        _isDashed = false;
        _isFireable = true;
        _isKnocked = false;
        _isDamaged = false;
    }

    // Update is called once per frame
    void Update()
    {
        _Move();
    }

    private void LateUpdate()
    {
        _VisibleStamina();
        _VisibleTurretPlaceRange();
    }

    private void _WheelMenuStart()
    {
        _bullet.Clear();
        _wheelMenuRoot = _circleUI.rootVisualElement.Q<VisualElement>("root");
        _wheelMenuRoot.style.display = DisplayStyle.None;
        _wheelMenu = new WheelMenu(6, _outerRadius, _innerRadius, _wheelDistance);
        _wheelMenuRoot.Add(_wheelMenu);
        _wheelMenuRoot.RegisterCallback<PointerMoveEvent>(evt =>
        {
            _wheelMenu.UpdateSelection(evt.localPosition);
        });
        _WheelMenuSet();
    }

    private void _WheelMenuSet()
    {
        _wheelMenu._elements[0].SetText("bullet1");
        _wheelMenu._elements[1].SetText("bullet2");
        _wheelMenu._elements[2].SetText("bullet3");
        _wheelMenu._elements[3].SetText("turret1");
        _bullet.Add(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/PlayerBullet.prefab"));
        _bullet.Add(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/eff_pfb_fire_001.prefab"));
        _bullet.Add(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/PlayerBullet 1.prefab"));
        _bullet.Add(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/PlayerTurret.prefab"));
        _turretPlaceRange = _bullet[3].GetComponent<Turret>().placeRange;
        Vector3 screenPos = Camera.main.WorldToScreenPoint(transform.position);
        Vector3 screenTargetPos = Camera.main.WorldToScreenPoint(transform.position + new Vector3(_turretPlaceRange, 0, 0));
        Vector3 distance = screenTargetPos - screenPos;
        _screenPlaceRange = distance.magnitude;
        _bulletA = _bullet[0];
        _bulletB = _bullet[1];
    }

    private void _Move()
    {
        if (_isKnocked) return;
        _rb.linearVelocity = new Vector2(_inputDirection.x * _moveSpeed, _rb.linearVelocity.y);
    }

    private void _HitEnemy(GameObject enemy)
    {
        if (_isDamaged) return;
        enemy.GetComponent<Deal>().PlayerDamage(this);
        if (_inDeCoroutine != null || _dashCoroutine != null)
        {
            if(_inDeCoroutine != null) StopCoroutine(_inDeCoroutine);
            if(_dashCoroutine != null) StopCoroutine(_dashCoroutine);
            _isDashed = false;
            _isKnocked = false;
            _isFireable = true;
            StartCoroutine(_StaminaAutoRecover());
        }
        _rb.linearVelocity = new Vector2(0, 0);
        _rb.AddForce(new Vector2(Mathf.Sign(transform.position.x - enemy.transform.position.x) * 1, 1) * _moveSpeed, ForceMode2D.Impulse);
        StartCoroutine(_Knock(_knockCoolTime));
        StartCoroutine(_Damage());
    }

    private void _VisibleStamina() //スタミナバーの可視化
    {
        if (_stamina >= _staminaMax)
        {
            _staminaBarContainer.style.display = DisplayStyle.None;
            return;
        } else
        {
            _staminaBarContainer.style.display = DisplayStyle.Flex;
        }
        Vector3 screenPos = Camera.main.WorldToScreenPoint(transform.position);
        _staminaBarContainer.style.left = screenPos.x - _staminaBarContainer.resolvedStyle.width / 2;
        _staminaBarContainer.style.top = Screen.height*(1-0.1f) - screenPos.y;
    }

    private void _VisibleTurretPlaceRange() //Turret設置可能範囲の表示
    {
        if (_turretRangeUI.resolvedStyle.display == DisplayStyle.None) return;
        Vector3 screenPos = Camera.main.WorldToScreenPoint(transform.position);
        _turretRangeUI.style.width = _screenPlaceRange * 2;
        _turretRangeUI.style.height = _screenPlaceRange * 2;
        _turretRangeUI.style.left = screenPos.x - _turretRangeUI.resolvedStyle.width / 2;
        _turretRangeUI.style.top = Screen.height - screenPos.y - _turretRangeUI.resolvedStyle.height / 2;
    }

    private Vector3 _GetMouseWorldPos() //カーソル位置に対応するワールド座標（z=0）を返す
    {
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = Camera.main.ScreenPointToRay(mousePos);
        Plane plane = new Plane(Vector3.forward, new Vector3(0, 0, transform.position.z));
        Vector3 targetPoint = transform.position;
        if (plane.Raycast(ray, out float distance))
        {
            targetPoint = ray.GetPoint(distance);
        }
        return targetPoint;
    }

    private bool _FindEnemyForSlash(float slashRange, float slashAngle) //周辺の敵の位置を把握。射程内なら近接攻撃を行うフラグ。
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(
            transform.position,
            slashRange,
            LayerMask.GetMask("Enemy")
        );

        Vector2 direction = _GetMouseWorldPos() - transform.position;
       
        foreach (var hit in hits)
        {
            Vector2 toEnemy = hit.transform.position - transform.position;
            toEnemy.x -= (_toRight ? 1 : -1) * 0.2f;
            float angle = Vector2.Angle(direction, toEnemy);
            if (angle > slashAngle * 0.5f) continue;
            if (toEnemy.magnitude <= slashRange + hit.transform.localScale.x / 2) return true;
        }
        return false;
    }

    private void _Slash(GameObject melee)   //近接攻撃演出の生成
    {
        StartCoroutine(_FireCoolManage(0.2f));
        Vector3 direction = _GetMouseWorldPos() - transform.position;
        direction.z = 0;
        direction.Normalize();
        float angleDeg = (Mathf.Atan2(direction.y, direction.x) - Mathf.PI / 2) * Mathf.Rad2Deg;
        Quaternion rotation = Quaternion.Euler(0, 0, angleDeg + _slashAngle * 0.5f);
        GameObject cloneMelee = Instantiate(melee, transform.position, rotation);
    }

    private void _Fire(GameObject bullet)   //弾丸（Prefab）の発射
    {
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = Camera.main.ScreenPointToRay(mousePos);
        Plane plane = new Plane(Vector3.forward, new Vector3(0, 0, transform.position.z));
        if (plane.Raycast(ray, out float distance))
        {
            Vector3 targetPoint = ray.GetPoint(distance);
            Vector3 direction = targetPoint - transform.position;
            direction.z = 0;
            if (direction.sqrMagnitude < 0.0001f) return;
            direction.Normalize();
            float angleRad = Mathf.Atan2(direction.y, direction.x) - Mathf.PI / 2;
            float angleDeg = angleRad * Mathf.Rad2Deg;
            Quaternion rotation = Quaternion.Euler(0f, 0f, angleDeg);
            Instantiate(bullet, transform.position, rotation);

            Bullet bulletClass = bullet.GetComponent<Bullet>();
            StartCoroutine(_FireCoolManage(bulletClass._coolTime));
            if (bulletClass._recoilTime == 0 && bulletClass._recoilPower == 0) return;
            Vector2 initVelocity = new Vector2(_rb.linearVelocityX, Mathf.Max(_rb.linearVelocityY, 0));
            _rb.linearVelocity = new Vector2((Mathf.Sin(angleRad) + Mathf.Clamp(_rb.linearVelocityX, -1, 1) / 2) * bulletClass._recoilPower, (-Mathf.Cos(angleRad) + Mathf.Sign(_rb.linearVelocityY)) * bulletClass._recoilPower);
            StartCoroutine(_Knock(bulletClass._recoilTime));
            StartCoroutine(_FireKnock(initVelocity));
        }
    }

    private void _Place(GameObject turret)  //turretの配置
    {
        GameObject[] existTurrets = GameObject.FindGameObjectsWithTag("Turret");
        if (existTurrets.Length >= _turretMax) return;
        Vector3 targetPoint = _GetMouseWorldPos();
        Vector3 direction = targetPoint - transform.position;
        direction.z = 0;
        if (direction.magnitude > _turretPlaceRange) return;
        Instantiate(turret, targetPoint, Quaternion.identity);
    }

    IEnumerator _Damage()   //被弾時の点滅演出
    {
        Color color = _renderer.material.color;
        _isDamaged = true;
        for (float i = 0; i < _flashTime; i += 2 * _flashSpeed)
        {
            yield return new WaitForSeconds(_flashSpeed);
            _renderer.material.color = new Color(color.r, color.g, color.b, 0.0f);
            yield return new WaitForSeconds(_flashSpeed);
            _renderer.material.color = new Color(color.r, color.g, color.b, 1.0f);
        }
        _isDamaged = false;
    }

    IEnumerator _Knock(float time)  //被弾時のノックバックのクールタイム管理
    {
        _isKnocked = true;
        yield return new WaitForSeconds(time);
        _isKnocked = false;
    }

    IEnumerator _FireCoolManage(float time)
    {
        _isFireable = false;
        {
            yield return new WaitForSeconds(time);
        }
        _isFireable = true;
    }

    IEnumerator _FireKnock(Vector2 initVelocity)
    {
        float pm = _rb.linearVelocityY;
        while (_isKnocked)
        {
            yield return null;
            if (_rb.linearVelocityY <= pm) _rb.linearVelocityY = pm;
        }
        _rb.linearVelocity = initVelocity;
    }

    IEnumerator _Dash()
    {
        if (_recoverCoroutine != null) StopCoroutine(_recoverCoroutine);
        if (_dashCoroutine != null) StopCoroutine(_dashCoroutine);
        _isDashed = true;
        _isKnocked = true;
        _isFireable = false;
        for (float i = 0; i < _dashDistance; i += _dashSpeed * Time.deltaTime)
        {
            _rb.linearVelocity = new Vector2((_toRight ? 1: -1)*_dashSpeed, 0);
            yield return null;
        }
        _isDashed = false;
        _isKnocked = false;
        _isFireable = true;
        StartCoroutine(_StaminaAutoRecover());
    }

    IEnumerator _StaminaAutoRecover()
    {
        yield return new WaitForSeconds(0.3f);
        if (_recoverCoroutine != null) StopCoroutine(_recoverCoroutine);
        _recoverCoroutine = StartCoroutine(_InDecrease(_staminaMax - _stamina, _staminaRecoverSpeed, true));
    }

    IEnumerator _InDecrease(float value, float deltaPerSec, bool pm)    //スタミナの増減
    {
        if (!pm && _stamina - value <= 0)
        {
            StartCoroutine(_Exhaust());
        }
        for (float i = 0; i < value && _stamina <= _staminaMax; i += deltaPerSec * Time.deltaTime)
        {
            yield return null;
            _stamina = Mathf.Max(_stamina + (pm ? 1 : -1) * deltaPerSec * Time.deltaTime, 0);
            float rate = _stamina / (float)_staminaMax;
            _staminaBar.style.width = new Length(100 * rate, LengthUnit.Percent);
            if (!_isExhausted)
            {
                if (rate >= 0.55)
                {
                    _staminaBar.style.unityBackgroundImageTintColor = _staminaBarColor;
                }
                else if (rate >= 0.2)
                {
                    _staminaBar.style.unityBackgroundImageTintColor = new Color(1f, 0.7f, 0f, 1f);
                }
                else
                {
                    _staminaBar.style.unityBackgroundImageTintColor = Color.red;
                }
            }
        }
        if(_stamina >= _staminaMax)
        {
            _stamina = _staminaMax;
            _isExhausted = false;
        }
    }

    IEnumerator _Exhaust()
    {
        _isExhausted = true;
        while (_isExhausted)
        {
            yield return new WaitForSeconds(_flashSpeed);
            _staminaBar.style.unityBackgroundImageTintColor = Color.orange;
            yield return new WaitForSeconds(_flashSpeed);
            _staminaBar.style.unityBackgroundImageTintColor = Color.red;
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Enemy")
        {
            _HitEnemy(collision.gameObject);
        }
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        _inputDirection = context.ReadValue<Vector2>();
        if (_isKnocked) return;
        if (_inputDirection.x > 0)
        {
            _toRight = true;
        }
        else if (_inputDirection.x < 0)
        {
            _toRight = false;
        }
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (!context.performed || !_groundCheck.isGrounded || _isKnocked) return;
        _rb.linearVelocityY = 0;
        _rb.AddForce(Vector2.up * _jumpSpeed, ForceMode2D.Impulse);
        //_isGrounded = false;
    }

    public void OnFire(InputAction.CallbackContext context)
    {
        if (!context.performed || !_isFireable) return;
        if(_FindEnemyForSlash(_slashRange, _slashAngle))
        {
            _Slash(_melee);
        }
        else
        {
            _Fire(_bulletA);
        }
    }

    public void OnFire2(InputAction.CallbackContext context)
    {
        if (_isFireable)
        {
            if (context.performed && _bulletB.tag == "Bullet") _Fire(_bulletB);
            if (_bulletB.tag == "Turret")
            {
                if(context.performed)
                {
                    //Vector2 mousePos = Mouse.current.position.ReadValue();
                    //_turretRangeUI.style.width = _screenPlaceRange;
                    //_turretRangeUI.style.height = _screenPlaceRange;
                    //_turretRangeUI.style.left = mousePos.x - _screenPlaceRange/2;
                    //_turretRangeUI.style.top = Screen.height - mousePos.y - _turretPlaceRange;
                    _turretRangeUI.style.display = DisplayStyle.Flex;
                }
                if (context.canceled)
                {
                    _turretRangeUI.style.display = DisplayStyle.None;
                    _Place(_bulletB);
                }
            }
        }
    }

    public void OnDash(InputAction.CallbackContext context)
    {
        if (!context.performed || _stamina <= 0 || _isExhausted || _isDashed) return;
        _inDeCoroutine = StartCoroutine(_InDecrease(60, 360, false));
        _dashCoroutine = StartCoroutine(_Dash());
    }

    public void OpenWheel(InputAction.CallbackContext context)  //ホイールメニューの表示非表示。選択項目に応じた処理。
    {
        if (context.performed)
        {
            Vector2 mousePos = Mouse.current.position.ReadValue();
            _wheelMenu.style.left = Mathf.Clamp(mousePos.x - _outerRadius - _wheelDistance, 0f, Screen.width - 2 * (_outerRadius + _wheelDistance));
            _wheelMenu.style.top = Mathf.Clamp(Screen.height - mousePos.y - _outerRadius - _wheelDistance, 0f, Screen.height - 2 * (_outerRadius + _wheelDistance));
            _wheelMenuRoot.style.display = DisplayStyle.Flex;
        } else
        {
            _wheelMenuRoot.style.display = DisplayStyle.None;
            int i = _wheelMenu._selectedIndex;
            if (_bullet.Count >= i + 1 && i >= 0) _bulletB = _bullet[i];
            //switch (_wheelMenu._selectedIndex)
            //{
            //    case 0:
            //        if (_bullet[0]) _bulletB = _bullet[0];
            //        break;
            //    case 1:
            //        _bulletB = _bullet[1];
            //        break;
            //    case 2:
            //        _bulletB = _bullet[2];
            //        break;
            //    case 3:
            //        _bulletB = _bullet[3];
            //        break;
            //    case 4:
            //        _bulletB = _bullet[4];
            //        break;
            //    case 5:
            //        _bulletB = _bullet[5];
            //        break;
            //    default:
            //        break;
            //}
            _wheelMenu.ResetMenuColor();
        }
    }

    public void Damage(int damage)  //ダメージ処理
    {
        _hp = Mathf.Max(_hp - damage, 0);
        _hpBar.style.width = new Length(100 * ((float)_hp / (float)_hpMax), LengthUnit.Percent);
        if (_hp <= 0)
        {
            Destroy(gameObject);
        }
    }
}
