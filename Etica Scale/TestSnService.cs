using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Etica_Scale
{
    /// <summary>
    /// 負責管理「測試樣品序號」清單：
    /// - 從指定檔案載入 SN 清單
    /// - 監看檔案變動自動重新載入
    /// - 提供 IsTestSampleSn 判斷
    /// 不碰 UI 控制項。
    /// </summary>
    public sealed class TestSnService : IDisposable
    {
        private readonly string _path;
        private readonly HashSet<string> _testSn =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        private FileSystemWatcher _watcher;

        public TestSnService(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                throw new ArgumentException("測試樣品清單路徑不可為空白。", nameof(path));

            _path = path;

            Load();
            SetupWatcher();
        }

        /// <summary>
        /// 檢查指定 SN 是否為測試樣品。
        /// </summary>
        public bool IsTestSampleSn(string sn)
        {
            if (string.IsNullOrWhiteSpace(sn))
                return false;

            return _testSn.Contains(sn.Trim());
        }

        /// <summary>
        /// 從檔案載入 SN 清單。
        /// </summary>
        private void Load()
        {
            _testSn.Clear();

            if (!File.Exists(_path))
                return;

            string[] lines;
            try
            {
                lines = File.ReadAllLines(_path, Encoding.UTF8);
            }
            catch
            {
                // 讀檔失敗就維持目前內容
                return;
            }

            foreach (var line in lines)
            {
                var s = line.Trim();
                if (s.Length == 0) continue;
                if (s.StartsWith("#")) continue; // 支援註解行

                _testSn.Add(s);
            }
        }

        /// <summary>
        /// 建立 FileSystemWatcher，檔案變動時自動重新載入。
        /// </summary>
        private void SetupWatcher()
        {
            try
            {
                var dir = Path.GetDirectoryName(_path);
                var name = Path.GetFileName(_path);

                if (string.IsNullOrWhiteSpace(dir) || !Directory.Exists(dir))
                    return;

                _watcher = new FileSystemWatcher(dir, name)
                {
                    NotifyFilter =
                        NotifyFilters.LastWrite |
                        NotifyFilters.Size |
                        NotifyFilters.FileName
                };

                _watcher.Changed += (s, e) => SafeReload();
                _watcher.Created += (s, e) => SafeReload();
                _watcher.Renamed += (s, e) => SafeReload();

                _watcher.EnableRaisingEvents = true;
            }
            catch
            {
                // watcher 建立失敗不影響主流程，只是無法熱更新
            }
        }

        private void SafeReload()
        {
            try
            {
                // 避免檔案仍被佔用，稍微延遲
                System.Threading.Thread.Sleep(50);
                Load();
            }
            catch
            {
                // 失敗就維持舊資料
            }
        }

        public void Dispose()
        {
            if (_watcher != null)
            {
                try
                {
                    _watcher.EnableRaisingEvents = false;
                    _watcher.Dispose();
                }
                catch
                {
                    // ignore
                }
                _watcher = null;
            }
        }
    }
}
