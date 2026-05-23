using System.IO;

namespace Game.Data // Game.Data 数据命名空间
{
    /// <summary>
    /// 本地存储辅助（Local storage helper）
    /// </summary>
    public static class LocalStorage // LocalStorage 本地存储
    {
        public static void Write(string path, string content) // Write 写入文件
        {
            var dir = Path.GetDirectoryName(path);
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            File.WriteAllText(path, content);
        }

        public static string Read(string path) // Read 读取文件
        {
            if (!File.Exists(path)) return null;
            return File.ReadAllText(path);
        }
    }
}
