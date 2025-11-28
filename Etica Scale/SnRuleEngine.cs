using System;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Etica_Scale
{
    /// <summary>
    /// 負責處理 SN 相關的純邏輯：解析、生產日期、格式檢查、掃碼修正…等。
    /// 完全不存取 UI、檔案、DataGridView。
    /// </summary>
    public static class SnRuleEngine
    {
        /// <summary>
        /// 條碼格式假設：
        /// 9856791080-000000000000000-0-20LE0BW1002-07082025-E10000005
        /// [3] 最後一碼：運輸別 (1/2)
        /// [4] DDMMYYYY：生產日期
        /// </summary>
        public static bool TryParseSnInfo(
            string sn,
            out DateTime prodDate,
            out char shipCode,
            out string errorMsg)
        {
            prodDate = DateTime.MinValue;
            shipCode = '\0';
            errorMsg = null;

            if (string.IsNullOrWhiteSpace(sn))
            {
                errorMsg = "序號不可為空白。";
                return false;
            }

            var parts = sn.Split('-');
            if (parts.Length < 5)
            {
                errorMsg = "序號格式不完整(段數不足)。";
                return false;
            }

            // 運輸別碼 = 第4段最後一碼
            string shipSegment = parts[3];
            if (string.IsNullOrEmpty(shipSegment))
            {
                errorMsg = "運輸別欄位異常。";
                return false;
            }
            shipCode = shipSegment[shipSegment.Length - 1];

            // 生產日期 = 第5段 (DDMMYYYY)
            string dateSegment = parts[4];
            if (dateSegment.Length != 8)
            {
                errorMsg = "生產日期欄位長度錯誤。";
                return false;
            }

            string dd = dateSegment.Substring(0, 2);
            string mm = dateSegment.Substring(2, 2);
            string yyyy = dateSegment.Substring(4, 4);

            if (!int.TryParse(dd, out int day) ||
                !int.TryParse(mm, out int month) ||
                !int.TryParse(yyyy, out int year))
            {
                errorMsg = "生產日期欄位格式錯誤(非數字)。";
                return false;
            }

            try
            {
                prodDate = new DateTime(year, month, day);
            }
            catch
            {
                errorMsg = "生產日期不是有效的日曆日期。";
                return false;
            }

            return true;
        }

        /// <summary>
        /// 檢查 newProdDate 是否在 baseProdDate ± allowedDays 之內。
        /// </summary>
        public static bool IsProdDateWithinRange(
            DateTime baseProdDate,
            DateTime newProdDate,
            int allowedDays,
            out string errorMsg)
        {
            errorMsg = null;
            double diffDaysAbs = Math.Abs((newProdDate - baseProdDate).TotalDays);
            if (diffDaysAbs > allowedDays)
            {
                errorMsg =
                    "生產日期超出允許範圍。\n" +
                    $"第一筆：{baseProdDate:yyyy-MM-dd}\n" +
                    $"本筆：{newProdDate:yyyy-MM-dd}\n" +
                    $"允許差距：±{allowedDays}天";
                return false;
            }
            return true;
        }

        /// <summary>
        /// SN 格式檢查：允許掃碼前後有雜訊，會先抽出核心 SN 再比對 pattern。
        /// </summary>
        public static bool IsValidSerialNumber(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return false;

            string s = ExtractSerialCore(input);

            string pattern =
                @"^[A-Za-z0-9]{10}-" +
                @"[A-Za-z0-9]{15}-" +
                @"[A-Za-z0-9]{1}-" +
                @"[A-Za-z0-9]{11}-" +
                @"[A-Za-z0-9]{8}-" +
                @"[A-Za-z0-9]{9}$";

            return Regex.IsMatch(s, pattern);
        }

        /// <summary>
        /// 修正「雙重掃碼」(AABBCC → ABC)。
        /// </summary>
        public static string FixDoubleScanIfNeeded(string s)
        {
            if (string.IsNullOrEmpty(s)) return s;

            if (s.Length % 2 == 0)
            {
                bool looksDoubled = true;
                for (int i = 0; i < s.Length; i += 2)
                {
                    if (s[i] != s[i + 1])
                    {
                        looksDoubled = false;
                        break;
                    }
                }

                if (looksDoubled)
                {
                    var sb = new StringBuilder(s.Length / 2);
                    for (int i = 0; i < s.Length; i += 2)
                        sb.Append(s[i]);
                    return sb.ToString();
                }
            }

            return s;
        }

        /// <summary>
        /// 從掃碼字串中抽出真正的 SN 主體。
        /// </summary>
        public static string ExtractSerialCore(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return input;

            string s = RemoveWeirdSpaces(input).Trim();

            // 嘗試在整串字元中找到符合 6 段格式的序號
            var m = Regex.Match(
                s,
                @"[A-Za-z0-9]{10}-" +
                @"[A-Za-z0-9]{15}-" +
                @"[A-Za-z0-9]{1}-" +
                @"[A-Za-z0-9]{11}-" +
                @"[A-Za-z0-9]{8}-" +
                @"[A-Za-z0-9]{9}"
            );

            return m.Success ? m.Value : s;
        }

        /// <summary>
        /// 移除所有奇怪空白、控制碼、zero-width…等字元。
        /// </summary>
        private static string RemoveWeirdSpaces(string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;

            return new string(input.Where(ch =>
                !char.IsControl(ch) &&               // 控制碼
                ch != '\u00A0' &&                    // non-breaking space
                ch != '\u2000' && ch != '\u2001' &&
                ch != '\u2002' && ch != '\u2003' &&
                ch != '\u2004' && ch != '\u2005' &&
                ch != '\u2006' && ch != '\u2007' &&
                ch != '\u2008' && ch != '\u2009' &&
                ch != '\u200A' &&                   // 各種 thin space
                ch != '\u200B' &&                   // zero-width space
                ch != '\uFEFF'                      // BOM
            ).ToArray());
        }
    }
}
