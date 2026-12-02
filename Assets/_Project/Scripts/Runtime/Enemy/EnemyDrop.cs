using UnityEngine;

namespace Demo
{
    public class EnemyDrop : MonoBehaviour
    {

        public Rigidbody2D rb;
        public Vector2 force = new Vector2(0,100);
        private void Start()
        {
            force.x = Random.Range(-100, 100);
                rb.AddForce(force);
        }
    }
}
