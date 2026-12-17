using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

namespace Demo.Core
{
    /// <summary>
    /// 通用 JSON 本地存档读写工具（纯基础设施层，放在 Demo.Core，不依赖任何业务类）。
    /// 核心设计亮点（中小厂面试高频加分点）：
    /// 1. 原子写入（Atomic Write）：先写 .tmp 临时文件 -> 旧正式档备份为 .bak -> .tmp 转正为正式档，杜绝写一半断电/闪退导致坏档；
    /// 2. 损坏自愈读取（Backup Fallback）：主存档丢失或 JSON 解析损坏时，自动尝试从 .bak 备份档恢复；
    /// 3. 统一 UTF-8 编码：避免不同操作系统默认代码页差异导致中文任务名乱码。
    /// </summary>
    public static class JsonSaveSystem
    {
        public const string TempExtension = ".tmp";
        public const string BackupExtension = ".bak";

        /// <summary>
        /// 判断是否存在可用存档（主存档或 .bak 备份任意一个存在即视为可继续游戏）。
        /// </summary>
        public static bool Exists(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath)) return false;
            return File.Exists(filePath) || File.Exists(filePath + BackupExtension);
        }

        /// <summary>
        /// 原子安全保存：将数据序列化为格式化 JSON 并安全落盘（留给你亲手完成核心 4 步！）。
        /// </summary>
        public static bool SaveAtomic<T>(string filePath, T data) where T : class
        {
            if (string.IsNullOrWhiteSpace(filePath) || data == null)
            {
                Debug.LogError("[JsonSaveSystem] 存档路径或数据对象为空，保存中止。");
                return false;
            }

            string tempPath = filePath + TempExtension;
            string backupPath = filePath + BackupExtension;

            try
            {
                string dir = Path.GetDirectoryName(filePath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }

          
                string json = JsonUtility.ToJson(data, true);
                if (string.IsNullOrEmpty(json)) return false;
                File.WriteAllText(tempPath, json,Encoding.UTF8);
                if(File.Exists(filePath))
                {
                    File.Copy(filePath, backupPath, true);
                    File.Delete(filePath);
                   
                }
                File.Move(tempPath, filePath);
                return true;
            }
            catch (Exception ex)
            {
                Debug.LogError($"[JsonSaveSystem] 原子写入存档失败：{ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 安全读取存档：优先读主存档；若主存档缺失或损坏，自动回退读取 .bak 备份档并自愈恢复。
        /// </summary>
        public static bool TryLoad<T>(string filePath, out T data) where T : class
        {
            data = null;
            if (string.IsNullOrWhiteSpace(filePath)) return false;

            if (TryReadSingleFile(filePath, out data))
            {
                return true;
            }

            string backupPath = filePath + BackupExtension;
            if (File.Exists(backupPath) && TryReadSingleFile(backupPath, out data))
            {
                Debug.LogWarning($"[JsonSaveSystem] 主存档不可用，已自动从备份档恢复：{backupPath}");
                try
                {
                    File.Copy(backupPath, filePath, true);
                }
                catch (Exception copyEx)
                {
                    Debug.LogWarning($"[JsonSaveSystem] 备份档回写主存档失败（不影响本次读档）：{copyEx.Message}");
                }
                return true;
            }

            return false;
        }

        /// <summary>
        /// 删除存档（连同 .tmp 和 .bak 一并清理）。
        /// </summary>
        public static void Delete(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath)) return;

            TryDeleteFile(filePath);
            TryDeleteFile(filePath + TempExtension);
            TryDeleteFile(filePath + BackupExtension);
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
            catch (Exception ex)
            {
                Debug.LogWarning($"[JsonSaveSystem] 解析存档文件失败 ({path})：{ex.Message}");
                result = null;
                return false;
            }
        }

        private static void TryDeleteFile(string path)
        {
            try
            {
                if (File.Exists(path)) File.Delete(path);
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[JsonSaveSystem] 删除文件失败 ({path})：{ex.Message}");
            }
        }
    }
}
