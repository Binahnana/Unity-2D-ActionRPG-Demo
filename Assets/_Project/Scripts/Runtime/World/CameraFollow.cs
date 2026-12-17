using UnityEngine;
namespace Demo
{
    public class CameraFollow : MonoBehaviour
    {
        public Transform background;
        public Vector3 offsetspeed;
        private Vector3 lastpos;
        private void Start() => lastpos = background.position;
        private void Update()
        {
            Vector3 delta = transform.position - lastpos;
            background.position += new Vector3(delta.x * offsetspeed.x, delta.y * offsetspeed.y, 0f);
            lastpos = transform.position;
        }
    }
}
