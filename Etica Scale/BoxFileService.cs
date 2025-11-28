using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Etica_Scale
{
    /// <summary>
    /// 與「箱號秤重站」相關的檔案存取邏輯：
    /// - 將掃碼明細 + 秤重結果寫入每日 txt
    /// - 檢查 txt 是否已存在某 SN
    /// - 計算今日已完成箱數
    /// - 在 C:\shopfloor 中查詢重複 SN
    /// 不處理任何 UI 互動，只接收參數、回傳結果。
    /// </summary>
    public static class BoxFileService
    {
        /// <summary>
        /// 同一行程內共用檔案鎖，避免多執行緒同時讀寫。
        /// </summary>
        private static readonly object _fileLock = new object();

        /// <summary>
        /// 將 DataGridView 中的 Map 資料列 + 最後一行 Result 追加到
        /// saveFolder\yyyyMMdd.txt 檔案中。
        /// </summary>
        public static void SaveDataGridAndResult(
            string saveFolder,
            DataGridView grid,
            int snColumnIndex,
            string woNum,
            string cartonNum,
            string maxWeight,
            string minWeight,
            string currentWeightText)
        {
            if (string.IsNullOrWhiteSpace(saveFolder))
                throw new ArgumentException("SavePath 不可為空白。", nameof(saveFolder));

            if (grid == null)
                throw new ArgumentNullException(nameof(grid));

            string fileName = DateTime.Now.ToString("yyyyMMdd") + ".txt";
            string filePath = Path.Combine(saveFolder, fileName);

            try
            {
                var csvContent = new StringBuilder();

                // Map 明細
                foreach (DataGridViewRow row in grid.Rows)
                {
                    object dgvSnValue = row.Cells[snColumnIndex].Value;
                    if (dgvSnValue != null)
                    {
                        var rowData = new StringBuilder();
                        rowData.Append("Map");
                        foreach (DataGridViewCell cell in row.Cells)
                        {
                            rowData.Append(",");
                            rowData.Append(cell.Value);
                        }
                        csvContent.AppendLine(rowData.ToString());
                    }
                }

                // OK / NG 結果行
                string result;
                if (float.TryParse(currentWeightText, out var w) &&
                    float.TryParse(minWeight, out var min) &&
                    float.TryParse(maxWeight, out var max) &&
                    w >= min && w <= max)
                {
                    result = "OK";
                }
                else
                {
                    result = "NG";
                }

                string currentDateTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
                csvContent.AppendLine(
                    $"Result,{currentDateTime},{woNum},{cartonNum},{maxWeight},{minWeight},{currentWeightText},{result}");

                lock (_fileLock)
                {
                    Directory.CreateDirectory(saveFolder);
                    File.AppendAllText(filePath, csvContent.ToString(), Encoding.UTF8);
                }
            }
            catch (Exception ex)
            {
                // 這裡仍用 MessageBox 提示，跟原本行為一致
                MessageBox.Show($"Error saving DataGridView to CSV: {ex.Message}");
            }
        }

        /// <summary>
        /// 檢查指定 txt 檔案中是否已有某 SN
        /// （假設格式為 Map,DateTime,WoNum,SN,Carton,... → SN 在欄位 3）。
        /// </summary>
        public static bool CsvContainsValue(string filePath, string valueToCheck)
        {
            if (!File.Exists(filePath))
                return false;

            try
            {
                string[] lines;
                lock (_fileLock)
                {
                    lines = File.ReadAllLines(filePath, Encoding.UTF8);
                }

                foreach (string line in lines)
                {
                    string[] fields = line.Split(',');
                    if (fields.Length > 3 && fields[3].Trim() == valueToCheck)
                        return true;
                }
            }
            catch
            {
                // 讀檔失敗一律視為「未找到」，避免中斷線上流程
            }

            return false;
        }

        /// <summary>
        /// 回傳今日已完成的箱數：
        /// 根據 saveFolder\yyyyMMdd.txt 中的 Result 行，
        /// 以 Carton 欄位 (index 3) 的不同值計算數量。
        /// </summary>
        public static int GetTodayScanCount(string saveFolder)
        {
            if (string.IsNullOrWhiteSpace(saveFolder))
                return 0;

            string fileName = DateTime.Now.ToString("yyyyMMdd") + ".txt";
            string filePath = Path.Combine(saveFolder, fileName);

            if (!File.Exists(filePath))
                return 0;

            try
            {
                var cartonNumbers = new HashSet<string>();
                string[] lines;
                lock (_fileLock)
                {
                    lines = File.ReadAllLines(filePath, Encoding.UTF8);
                }

                foreach (string line in lines)
                {
                    string[] fields = line.Split(',');
                    if (fields.Length > 3 && fields[0] == "Result")
                    {
                        cartonNumbers.Add(fields[3].Trim());
                    }
                }

                return cartonNumbers.Count;
            }
            catch
            {
                return 0;
            }
        }

        /// <summary>
        /// 在指定資料夾 (預設 C:\shopfloor) 的所有 .txt 檔中，
        /// 根據「日期 + 流水碼」比對是否已存在相同 SN。
        /// 比對 key = parts[4] + "-" + parts[5]。
        /// </summary>
        public static bool CheckShopfloorForDuplicateSN(
            string sn,
            out string foundFile,
            out string foundCarton,
            string folder = @"C:\shopfloor")
        {
            foundFile = null;
            foundCarton = null;

            if (string.IsNullOrWhiteSpace(folder) || !Directory.Exists(folder))
                return false;

            string snTrim = (sn ?? string.Empty).Trim();
            string[] parts = snTrim.Split('-');
            if (parts.Length < 6)
                return false;

            string scanDate = parts[4].Trim();
            string scanSeq = parts[5].Trim();
            string scanKey = $"{scanDate}-{scanSeq}";

            foreach (var file in Directory.GetFiles(folder, "*.txt"))
            {
                string[] lines;
                try
                {
                    lines = File.ReadAllLines(file, Encoding.UTF8);
                }
                catch
                {
                    continue;
                }

                foreach (string line in lines)
                {
                    if (!line.StartsWith("Map", StringComparison.OrdinalIgnoreCase))
                        continue;

                    var fields = line.Split(',');
                    if (fields.Length < 5)
                        continue;

                    string mapSN = (fields[3] ?? string.Empty).Trim();
                    string[] mapParts = mapSN.Split('-');
                    if (mapParts.Length < 6)
                        continue;

                    string mapDate = mapParts[4].Trim();
                    string mapSeq = mapParts[5].Trim();
                    string mapKey = $"{mapDate}-{mapSeq}";

                    if (string.Equals(mapKey, scanKey, StringComparison.OrdinalIgnoreCase))
                    {
                        foundFile = Path.GetFileName(file);
                        foundCarton = (fields[4] ?? string.Empty).Trim();
                        return true;
                    }
                }
            }

            return false;
        }
    }
}
