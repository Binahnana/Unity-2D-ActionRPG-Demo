using UnityEngine;
namespace Demo
{
    public class BackgroundScroller : MonoBehaviour
    {
        public new GameObject camera;
        public float Mapwidth;
        public int MapNum;
        private float totalwidth;
        private void Start()
        {
            Mapwidth = GetComponent<SpriteRenderer>().bounds.size.x;
            totalwidth = Mapwidth * MapNum;
        }
        private void Update()
        {
            Vector3 pos = transform.position;
            float camX = camera.transform.position.x;
            if (camX > pos.x + totalwidth / 2f) pos.x += totalwidth;
            else if (camX < pos.x - totalwidth / 2f) pos.x -= totalwidth;
            else return;
            transform.position = pos;
        }
    }
}
