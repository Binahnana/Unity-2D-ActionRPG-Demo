var cam = Camera.main;
if (cam == null) return "NO CAMERA";
cam.transform.position = new Vector3(-38.70f, 1.60f, -10f);
cam.orthographicSize = 8.8f;
UnityEditor.EditorUtility.SetDirty(cam);
return "camera -> " + cam.transform.position + " size=" + cam.orthographicSize + " (未保存场景)";