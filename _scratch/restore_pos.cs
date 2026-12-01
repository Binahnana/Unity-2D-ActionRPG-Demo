var go = GameObject.Find("Player");
var rb = go.GetComponent<Rigidbody2D>();
rb.linearVelocity = Vector2.zero;
go.transform.position = new Vector3(-28.41f, -1.32f, 0f);
rb.position = new Vector2(-28.41f, -1.32f);
Physics2D.SyncTransforms();
UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
var col = go.GetComponent<Collider2D>();
return "transform=" + go.transform.position + " rb=" + rb.position + " 碰撞盒y=[" + col.bounds.min.y.ToString("0.00") + ".." + col.bounds.max.y.ToString("0.00") + "] vel=" + rb.linearVelocity;