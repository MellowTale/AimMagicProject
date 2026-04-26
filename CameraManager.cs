using UnityEngine;

public class CameraManager : MonoBehaviour
{
    [SerializeField] private float _cameraOffset;
    private Player _player;
    private Vector3 _initPos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _player = FindAnyObjectByType<Player>();
        _initPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        _FollowPlayer();
    }

    private void _FollowPlayer()
    {
        float x = _player.transform.position.x;
        x = Mathf.Clamp(x + _cameraOffset, Mathf.NegativeInfinity, Mathf.Infinity);
        //x = Mathf.Clamp(x + _cameraOffset, _initPos.x, Mathf.Infinity);
        transform.position = new Vector3(x, transform.position.y, transform.position.z);
    }
}
