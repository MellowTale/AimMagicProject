using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class Turret : MonoBehaviour
{
    [SerializeField] private GameObject _bullet;
    [SerializeField] private int _hpMax;
    public float placeRange;

    private int _hp;
    private GameObject _closeEnemy;
    private bool _isFireable;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _hp = _hpMax;
        StartCoroutine(_FireCoolManage(1.0f));
        StartCoroutine(_DotDamaged(10, _hpMax));
    }

    // Update is called once per frame
    void Update()
    {
        _Search();
        _Fire(_bullet);
    }

    private void _Search()
    {
        if (gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            GameObject[] targets = GameObject.FindGameObjectsWithTag("Enemy");

            float closeDist = 10000;
            foreach (GameObject t in targets)
            {
                float tDist = Vector3.Distance(transform.position, t.transform.position);
                if (closeDist > tDist)
                {
                    closeDist = tDist;
                    _closeEnemy = t;
                }
            }
        }
    }

    private void _Fire(GameObject bullet)
    {
        if (!_isFireable || !_closeEnemy) return;
        Vector3 targetPoint = _closeEnemy.transform.position;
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
    }

    private void _Damaged(int damage)
    {
        _hp -= damage;
        if (_hp <= 0) Destroy(gameObject);
    }

    IEnumerator _FireCoolManage(float time)
    {
        _isFireable = false;
        {
            yield return new WaitForSeconds(time);
        }
        _isFireable = true;
    }

    IEnumerator _DotDamaged(float time, int damage)
    {
        for(float i = 0; i < damage; i++)
        {
            yield return new WaitForSeconds(time / damage);
            _Damaged(1);
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Floor")
        {
            Destroy(gameObject);
        }
    }
}
