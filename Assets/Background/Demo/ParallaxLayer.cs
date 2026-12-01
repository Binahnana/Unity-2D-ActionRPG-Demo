// 极简视差层：按 factor 跟随相机做反向偏移。factor 越小越远、动得越慢。
// 挂在背景 SpriteRenderer 物体上即可；不需要就整层删掉，不影响地形。
using UnityEngine;

public class ParallaxLayer : MonoBehaviour
{
    public float factor = 0.3f;
    [Tooltip("相对相机的基准偏移，保持初始构图")]
    public Vector3 baseOffset;

    Transform _t;
    Camera _cam;

    void Awake()
    {
        _t = transform;
        baseOffset = _t.localPosition;
    }

    void LateUpdate()
    {
        if (_cam == null) _cam = Camera.main;
        if (_cam == null) return;

        Vector3 camPos = _cam.transform.position;
        _t.position = new Vector3(
            camPos.x * factor + baseOffset.x,
            camPos.y * factor + baseOffset.y,
            _t.position.z);
    }
}
