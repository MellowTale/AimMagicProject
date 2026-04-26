using System;
using UnityEngine;
using System.Collections;

public class Deal : MonoBehaviour
{

    [SerializeField] private int _power;
    [SerializeField, Header("Enemy")] private int _hpMax;
    [SerializeField] private float _flashTime;  //被弾による無敵時間の長さ
    [SerializeField] private float _flashSpeed; //点滅速度

    private int _hp;
    private Renderer _renderer;
    private Color _originColor;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _hp = _hpMax;
        _renderer = GetComponent<Renderer>();
        if (_renderer) _originColor = _renderer.material.color;
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void _HitBullet(GameObject enemy)
    {
        enemy.GetComponent<Deal>().EnemyDamage(this);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Bullet")
        {
            _HitBullet(collision.gameObject);
        }
    }

    IEnumerator _Damage()
    {
        Color color = _renderer.material.color;
        for (float i = 0; i < _flashTime; i += 2 * _flashSpeed)
        {
            yield return new WaitForSeconds(_flashSpeed);
            _renderer.material.color = new Color(color.r, color.g, color.b, 0.0f);
            yield return new WaitForSeconds(_flashSpeed);
            _renderer.material.color = new Color(_originColor.r + (1-_originColor.r)*(1-(float)_hp/(float)_hpMax), color.g, color.b, 1.0f);
        }
        if (_hp <= 0)
        {
            Destroy(gameObject);
        }
    }

    public void Damage(int damage)
    {
        _hp = Mathf.Max(_hp - damage, 0);
        StartCoroutine(_Damage());
    }

    public void PlayerDamage(Player player)
    {
        player.Damage(_power);
    }
    public void EnemyDamage(Deal enemy)
    {
        enemy.Damage(_power);
    }
}
