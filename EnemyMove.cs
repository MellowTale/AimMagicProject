using UnityEngine;
using UnityEngine.UIElements;
using static UnityEngine.UI.Image;

public class Move : MonoBehaviour
{
    [SerializeField] private float _moveSpeed;
    [SerializeField] private float _gravity;

    private Rigidbody2D _rb;
    private Collider2D _col;

    private float _vy;
    private bool _isGrounded;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        _col = GetComponent<Collider2D>();
        _isGrounded = false;
        _vy = 0;
    }

    // Update is called once per frame
    void Update()
    {
        _Move();
    }

    private void FixedUpdate()
    {
        Vector2 left = new Vector2(transform.position.x - _col.bounds.extents.x, transform.position.y - _col.bounds.extents.y);
        Vector2 right = new Vector2(transform.position.x + _col.bounds.extents.x, transform.position.y - _col.bounds.extents.y);
        RaycastHit2D hitL = Physics2D.Raycast(left, Vector2.down, Mathf.Abs(_vy) * Time.fixedDeltaTime, LayerMask.GetMask("Floor"));
        RaycastHit2D hitR = Physics2D.Raycast(right, Vector2.down, Mathf.Abs(_vy) * Time.fixedDeltaTime, LayerMask.GetMask("Floor"));

        if ((hitL.collider != null || hitR.collider != null) && (!_isGrounded))
        {
            _vy = 0;
            _rb.MovePosition(new Vector2(_rb.position.x, _rb.position.y - Mathf.Min(hitL.distance, hitR.distance)));
            _isGrounded = true;
        }
        else if(hitL.collider == null && hitR.collider == null)
        {
            _isGrounded = false;
        }

        if (!_isGrounded)
        {
            _vy -= _gravity * Time.fixedDeltaTime;
        }
        _vy = Mathf.Clamp(_vy, -20f, 999f);
        _rb.linearVelocityY = _vy;
    }

    private void _Move()
    {
        _rb.linearVelocity = new Vector2(Vector2.left.x * _moveSpeed, _rb.linearVelocity.y);
    }


    //private void OnCollisionEnter2D(Collision2D collision)
    //{
    //    if (collision.gameObject.tag == "Floor")
    //    {
    //        _rb.linearVelocityY = 0;
    //        _vy = 0;
    //        _isGrounded = true;
    //    }
    //}

    //private void OnCollisionStay2D(Collision2D collision)
    //{
    //    if(collision.gameObject.tag == "Floor"){
    //        Vector3 current = new Vector3(transform.position.x, transform.position.y + transform.lossyScale.y / 2, transform.position.z);
    //        Vector3 target = new Vector3(transform.position.x, collision.gameObject.transform.position.y + collision.gameObject.transform.lossyScale.y, transform.position.z);
    //        transform.position = Vector3.MoveTowards(current, target, target.y - current.y);
    //        _isGrounded = true;
    //    }
    //}

    //private void OnCollisionExit2D(Collision2D collision)
    //{
    //    if(collision.gameObject.tag == "Floor")
    //    {
    //        _isGrounded = false;
    //    }
    //}
}
