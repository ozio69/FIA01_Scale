using System;
using System.Text.RegularExpressions;

namespace Etica_Scale
{
    /// <summary>
    /// 箱號規則：固定大寫 'S' 開頭，後接 9 碼純數字（共 10 碼），例如 S426054001
    /// 僅負責純邏輯，不存取 UI 控制項。
    /// </summary>
    public static class CartonRule
    {
        public const int ExpectedLength = 10;
        public const string Example = "S426054001";

        /// <summary>
        /// 長度是否為 10 碼（已 Trim）。
        /// </summary>
        public static bool IsLengthValid(string carton)
        {
            if (string.IsNullOrWhiteSpace(carton)) return false;
            return carton.Trim().Length == ExpectedLength;
        }

        /// <summary>
        /// 嚴格檢查格式：固定大寫 'S' 起頭，整體為 10 碼，且後 9 碼為純數字（會同時檢查長度）。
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

            // 必須以大寫 S 開頭
            if (s[0] != 'S')
            {
                errorMsg = "箱號必須以大寫 'S' 開頭。";
                return false;
            }

            // 後 9 碼必須為數字
            if (!Regex.IsMatch(s, @"^S\d{9}$"))
            {
                errorMsg = "箱號格式錯誤：應為 'S' 後接 9 碼純數字。";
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
                    errorMsg = "箱號格式需為 S 開頭，後接 9 碼純數字。";
                return false;
            }

            return true;
        }

        /// <summary>
        /// 新格式為固定 S 開頭 + 9 碼數字，不包含可解析的日期資訊，故此方法回傳失敗。
        /// 如需從此箱號取得其他資訊，請提供新的編碼規則或擴充要求。
        /// </summary>
        public static bool TryParseCartonDate(string carton, out DateTime date, out string errorMsg)
        {
            date = DateTime.MinValue;
            errorMsg = "新的箱號格式為 S 開頭 + 9 碼純數字，不包含可解析的日期。";
            return false;
        }
    }
}
