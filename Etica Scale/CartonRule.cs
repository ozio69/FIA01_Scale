using System;
using System.Text.RegularExpressions;

namespace Etica_Scale
{
    /// <summary>
    /// 箱號規則：SEyyMDDxxx（共 10 碼）
    ///  - SE：固定前綴
    ///  - yy：西元年後兩碼
    ///  - M ：月份碼（1~9, A=10, B=11, C=12）
    ///  - DD：日期 01~31
    ///  - xxx：流水號，英數三碼
    /// 僅負責純邏輯，不存取 UI 控制項。
    /// </summary>
    public static class CartonRule
    {
        public const int ExpectedLength = 10;
        public const string Example = "SE25A16007";

        /// <summary>
        /// 長度是否為 10 碼（已 Trim）。
        /// </summary>
        public static bool IsLengthValid(string carton)
        {
            if (string.IsNullOrWhiteSpace(carton)) return false;
            return carton.Trim().Length == ExpectedLength;
        }

        /// <summary>
        /// 嚴格檢查 SEyyMDDxxx 規則（會同時檢查長度）。
        /// </summary>
        public static bool IsFormatValid(string carton, out string errorMsg)
        {
            errorMsg = null;

            if (string.IsNullOrWhiteSpace(carton))
            {
                errorMsg = "箱號不可為空白。";
                return false;
            }

            string s = carton.Trim();

            if (s.Length != ExpectedLength)
            {
                errorMsg = $"箱號需為 {ExpectedLength} 碼。";
                return false;
            }

            if (!s.StartsWith("SE", StringComparison.OrdinalIgnoreCase))
            {
                errorMsg = "箱號必須以「SE」開頭。";
                return false;
            }

            string yy = s.Substring(2, 2);
            string m = s.Substring(4, 1);
            string dd = s.Substring(5, 2);
            string seq = s.Substring(7, 3);

            if (!Regex.IsMatch(yy, @"^\d{2}$"))
            {
                errorMsg = "年份碼（第 3-4 碼）需為數字。";
                return false;
            }

            if (!Regex.IsMatch(m, @"^[1-9A-Ca-c]$"))
            {
                errorMsg = "月份碼（第 5 碼）需為 1~9 或 A~C。";
                return false;
            }

            if (!Regex.IsMatch(dd, @"^(0[1-9]|[12][0-9]|3[01])$"))
            {
                errorMsg = "日期（第 6-7 碼）不在 01~31 範圍內。";
                return false;
            }

            if (!Regex.IsMatch(seq, @"^[0-9A-Z]{3}$"))
            {
                errorMsg = "流水號（最後 3 碼）需為英數字。";
                return false;
            }

            return true;
        }

        /// <summary>
        /// 給「按下 Start 前」使用：同時檢查非空白、長度、格式。
        /// </summary>
        public static bool ValidateForStart(string carton, out string errorMsg)
        {
            errorMsg = null;

            if (string.IsNullOrWhiteSpace(carton))
            {
                errorMsg = "箱號不可為空！";
                return false;
            }

            string s = carton.Trim();

            if (s.Length != ExpectedLength)
            {
                errorMsg = $"箱號需為 {ExpectedLength} 碼。";
                return false;
            }

            if (!IsFormatValid(s, out errorMsg))
            {
                if (string.IsNullOrEmpty(errorMsg))
                    errorMsg = "箱號格式不符 SEyyMDDxxx 規則。";
                return false;
            }

            return true;
        }

        /// <summary>
        /// 從箱號解析出日期（以 20yy 為年份；M 支援 1~9,A,B,C → 1~12 月）。
        /// 目前尚未在主程式使用，先預留未來可能擴充。
        /// </summary>
        public static bool TryParseCartonDate(string carton, out DateTime date, out string errorMsg)
        {
            date = DateTime.MinValue;
            errorMsg = null;

            if (!IsFormatValid(carton, out errorMsg))
                return false;

            string s = carton.Trim();
            string yy = s.Substring(2, 2);
            string m = s.Substring(4, 1).ToUpperInvariant();
            string dd = s.Substring(5, 2);

            int year = 2000 + int.Parse(yy);

            int month;
            if (char.IsDigit(m[0]))
            {
                month = int.Parse(m);
            }
            else
            {
                // A=10, B=11, C=12
                month = 10 + (m[0] - 'A');
            }

            int day = int.Parse(dd);

            try
            {
                date = new DateTime(year, month, day);
                return true;
            }
            catch (Exception ex)
            {
                errorMsg = "箱號中的日期無效：" + ex.Message;
                return false;
            }
        }
    }
}
