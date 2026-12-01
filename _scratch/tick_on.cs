UnityEngine.Application.runInBackground = true;
UnityEditor.EditorApplication.isPaused = false;
UnityEditor.EditorApplication.LockReloadAssemblies();
UnityEditor.EditorApplication.UnlockReloadAssemblies();
return "isPlaying=" + UnityEditor.EditorApplication.isPlaying + " isPaused=" + UnityEditor.EditorApplication.isPaused +
       " runInBackground=" + UnityEngine.Application.runInBackground + " frameCount=" + UnityEngine.Time.frameCount + " t=" + UnityEngine.Time.time.ToString("0.000");