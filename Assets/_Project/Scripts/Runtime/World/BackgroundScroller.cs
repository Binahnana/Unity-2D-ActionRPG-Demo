using UnityEngine;

namespace Demo
{
    public class BackgroundScroller : MonoBehaviour
    {
        public GameObject camera;
        public float Mapwidth;
        public int MapNum;
        private float totalwidth;
        void Start()
        {
            Mapwidth = GetComponent<SpriteRenderer>().bounds.size.x;
            totalwidth = Mapwidth * MapNum;
        }


        void Update()
        {
            Vector3 tempposition =transform.position;
            if(camera.transform.position.x > transform.position.x +totalwidth/2)
            {
                tempposition.x +=totalwidth;
                transform.position = tempposition;
            } else if (camera.transform.position.x < transform.position.x - totalwidth / 2)
                {
                    tempposition.x -= totalwidth;
                    transform.position = tempposition;
                }

        }
    }
}
