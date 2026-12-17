using System;
using System.IO;
using System.Text;
using UnityEngine;

namespace Demo.Core
{
    // JSON 原子写入存档工具：.tmp 临时落盘 -> 旧档备份 .bak -> File.Move 转正，读档损坏自动回退 .bak 自愈
    public static class JsonSaveSystem
    {
        public const string TempExtension = ".tmp";
        public const string BackupExtension = ".bak";

        public static bool Exists(string filePath) =>
            !string.IsNullOrWhiteSpace(filePath) &&
            (File.Exists(filePath) || File.Exists(filePath + BackupExtension));

        public static bool SaveAtomic<T>(string filePath, T data) where T : class
        {
            if (string.IsNullOrWhiteSpace(filePath) || data == null) return false;
            string tempPath = filePath + TempExtension;
            string backupPath = filePath + BackupExtension;

            try
            {
                string dir = Path.GetDirectoryName(filePath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);

                string json = JsonUtility.ToJson(data, true);
                if (string.IsNullOrEmpty(json)) return false;

                File.WriteAllText(tempPath, json, Encoding.UTF8);
                if (File.Exists(filePath))
                {
                    File.Copy(filePath, backupPath, true);
                    File.Delete(filePath);
                }
                File.Move(tempPath, filePath);
                return true;
            }
            catch (Exception ex)
            {
                Debug.LogError($"[JsonSaveSystem] SaveAtomic failed: {ex.Message}");
                return false;
            }
        }

        public static bool TryLoad<T>(string filePath, out T data) where T : class
        {
            data = null;
            if (string.IsNullOrWhiteSpace(filePath)) return false;
            if (TryReadSingleFile(filePath, out data)) return true;

            string backupPath = filePath + BackupExtension;
            if (!File.Exists(backupPath) || !TryReadSingleFile(backupPath, out data)) return false;

            Debug.LogWarning($"[JsonSaveSystem] 主存档损坏，已自动从备份恢复：{backupPath}");
            try { File.Copy(backupPath, filePath, true); } catch { /* ignore */ }
            return true;
        }

        public static void Delete(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath)) return;
            TryDelete(filePath);
            TryDelete(filePath + TempExtension);
            TryDelete(filePath + BackupExtension);
        }

        private static bool TryReadSingleFile<T>(string path, out T result) where T : class
        {
            result = null;
            if (!File.Exists(path)) return false;
            try
            {
                string json = File.ReadAllText(path, Encoding.UTF8);
                if (string.IsNullOrWhiteSpace(json)) return false;
                result = JsonUtility.FromJson<T>(json);
                return result != null;
            }
            catch
            {
                result = null;
                return false;
            }
        }

        private static void TryDelete(string path)
        {
            try { if (File.Exists(path)) File.Delete(path); } catch { /* ignore */ }
        }
    }
}
