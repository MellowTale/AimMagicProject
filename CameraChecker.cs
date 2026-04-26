using UnityEngine;

public class CameraChecker : MonoBehaviour
{
    //enum Mode
    //{
    //    None,
    //    Render,
    //    RenderOut,
    //}

    //private Mode _mode;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //_mode = Mode.None;
    }

    // Update is called once per frame
    void Update()
    {
        //_Dead();
    }

    private void OnBecameInvisible()
    {
        Destroy(gameObject);
    }

    //private void OnWillRenderObject()
    //{
    //    if(Camera.current.name == "Main Camera")
    //    {
    //        _mode = Mode.Render;
    //    }
    //}

    //private void _Dead()
    //{
    //    if(_mode == Mode.RenderOut)
    //    {
    //        Destroy(gameObject);
    //    }else if(_mode == Mode.Render){
    //        _mode = Mode.RenderOut;
    //    }
    //}
}
