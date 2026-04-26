using System.Collections;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float _speed;
    [SerializeField] private float _duration;
    
    public float _coolTime;
    public float _recoilTime;
    public float _recoilPower;

    private Rigidbody2D _rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        StartCoroutine(_Continue());
    }

    // Update is called once per frame
    void Update()
    {
        _Move();
    }

    private void _Move()
    {
        _rb.linearVelocity = transform.up * _speed;
    }

    IEnumerator _Continue()
    {
        yield return new WaitForSeconds(_duration);
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Floor"/* || collision.gameObject.tag == "Player" */|| collision.gameObject.tag == "Enemy")
        {
            Destroy(gameObject);
        }
    }
}
