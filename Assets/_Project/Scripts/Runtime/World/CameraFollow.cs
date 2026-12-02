using UnityEngine;

namespace Demo
{
    public class CameraFollow : MonoBehaviour
    {
        public Transform background;
        private Vector3 lastpos;
        public Vector3 offsetspeed;
        void Start()
        {
            lastpos = background.position;
        }

        // Update is called once per frame
        void Update()
        {
            Vector3 delta = transform.position - lastpos;
            Vector3 offset = new Vector3(delta.x * offsetspeed.x, delta.y * offsetspeed.y, 0);
            background.position += offset;
            lastpos = transform.position;
        }
    }
}
