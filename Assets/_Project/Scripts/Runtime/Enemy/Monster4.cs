using UnityEngine;

namespace Demo
{
    public class Monster4 : EnemyController
    {
        private SpriteRenderer _spriteRenderer;

        private Transform CurrentWaypoint => IsRight ? right : left;

        protected override void Awake()
        {
            base.Awake();
            _spriteRenderer = GetComponent<SpriteRenderer>();
        }

        public override bool HasReachedPatrolPoint()
        {
            Transform wp = CurrentWaypoint;
            if (wp == null) return false;
            return Vector2.Distance(transform.position, wp.position) <= 0.25f;
        }

        public override bool IsInAttackRange(Transform target)
        {
            if (target == null) return false;
            float dx = Mathf.Abs(target.position.x - transform.position.x);
            float dy = Mathf.Abs((target.position.y + 0.6f) - transform.position.y);
            return dx <= Attacklength && dy <= 1.4f;
        }

        protected override void FixedUpdate()
        {
            if (rb == null || IsInKnockback) return;

            if (!CanMove)
            {
                rb.linearVelocity = Vector2.zero;
                return;
            }

            if (currentState == EnemyState.Move)
            {
                Transform wp = CurrentWaypoint;
                if (wp == null)
                {
                    rb.linearVelocity = Vector2.zero;
                    return;
                }

                Vector2 delta = (Vector2)wp.position - (Vector2)transform.position;
                if (delta.sqrMagnitude <= 0.01f)
                {
                    rb.linearVelocity = Vector2.zero;
                    return;
                }

                // 只翻转贴图朝向，不改 IsRight，避免左右路径点放反时巡逻目标索引死锁
                if (Mathf.Abs(delta.x) > 0.05f && _spriteRenderer != null)
                {
                    bool toRight = delta.x > 0f;
                    _spriteRenderer.flipX = spriteFacesLeft ? toRight : !toRight;
                }

                rb.linearVelocity = delta.normalized * speed;
            }
            else if (currentState == EnemyState.Pursuit && PlayerTarget != null)
            {
                Vector2 targetPos = (Vector2)PlayerTarget.position + Vector2.up * 0.6f;
                Vector2 delta = targetPos - (Vector2)transform.position;
                if (delta.sqrMagnitude > 0.04f)
                    rb.linearVelocity = delta.normalized * speed;
                else
                    rb.linearVelocity = Vector2.zero;
            }
            else
            {
                rb.linearVelocity = Vector2.zero;
            }
        }

        private void OnDrawGizmos()
        {
            if (left == null || right == null) return;
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(left.position, right.position);
            Gizmos.DrawSphere(left.position, 0.2f);
            Gizmos.DrawSphere(right.position, 0.2f);
        }
    }
}
