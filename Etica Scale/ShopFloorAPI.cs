using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace Etica_Scale
{
    /*用法範例
    try
    {
        var (ok, errors, _) = await ShopFloorAPI.ValidateSnWithApiAsync(textBoxSN.Text).ConfigureAwait(true);
        if (!ok)
        {
            string msg = "以下工站未通過：\n" +
                            string.Join("\n", errors.Select(s => "• " + s));
            MessageBox.Show(msg, "告警", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
    }
    catch (Exception ex)
    {
        MessageBox.Show(
            "查詢 API 發生錯誤：" + Environment.NewLine + ex.Message,
            "告警",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning
        );
        return;
            }
    */
    class ShopFloorAPI
    {
        private static readonly HttpClient _http = new HttpClient { Timeout = TimeSpan.FromSeconds(8) };
        private static string apiBase = "http://192.168.28.37:8800";

        // ==========================
        // ★ API 驗證邏輯
        // ==========================
        public static async Task<(bool ok, List<string> errors, Dictionary<string, string> snapshot)> ValidateSnWithApiAsync(string sn)
        {
            // 先以 sn[] 參數呼叫；不行再 fallback sn=
            string urlBracket = $"{apiBase}/api/finalresults/merge/ws?sn%5B%5D={Uri.EscapeDataString(sn)}";
            string urlPlain = $"{apiBase}/api/finalresults/merge/ws?sn={Uri.EscapeDataString(sn)}";

            JObject obj = await FetchOneObject(urlBracket);
            if (obj == null) obj = await FetchOneObject(urlPlain);
            if (obj == null) throw new Exception("API 回傳為空或非 JSON。");

            string pcba_Result = GetString(obj, "pcba_Result");
            string cell_Result = GetString(obj, "cell_Result");
            string ultrasonic_Result = GetString(obj, "ultrasonic_Result");
            string labpst_CellSN = GetString(obj, "labpst_CellSN");
            string labchk_Result = GetString(obj, "labchk_Result");
            string final_Result = GetString(obj, "final_Result");
            string pdwt_Result = GetString(obj, "pdwt_Result");
            //string gp12_Result = GetString(obj, "gp12_Result");
            string connins_Result = GetString(obj, "connins_Result");            

            var errors = new List<string>();
            if (!string.Equals(pcba_Result, "Pass", StringComparison.OrdinalIgnoreCase))
                errors.Add($"PCBA 測試 NG 或 未測試，測試結果為: {Fmt(pcba_Result)}");
            if (!string.Equals(cell_Result, "OK", StringComparison.OrdinalIgnoreCase))
                errors.Add($"電芯 測試 NG 或 未測試，測試結果為: {Fmt(cell_Result)}");
            if (!string.Equals(ultrasonic_Result, "OK", StringComparison.OrdinalIgnoreCase))
                errors.Add($"超音波 測試 NG 或 未測試，測試結果為: {Fmt(ultrasonic_Result)}");
            if (string.IsNullOrWhiteSpace(labpst_CellSN))
                errors.Add($"貼標機 測試 NG 或 未測試，測試結果為: {Fmt(labpst_CellSN)}");
            if (!string.Equals(labchk_Result, "OK", StringComparison.OrdinalIgnoreCase))
                errors.Add($"標籤檢查 測試 NG 或 未測試，測試結果為: {Fmt(labchk_Result)}");
            if (!string.Equals(final_Result, "OK", StringComparison.OrdinalIgnoreCase))
                errors.Add($"成品測試 測試 NG 或 未測試，測試結果為: {Fmt(final_Result)}");
            if (!string.Equals(pdwt_Result, "OK", StringComparison.OrdinalIgnoreCase))
                errors.Add($"單體秤重 測試 NG 或 未測試，測試結果為: {Fmt(pdwt_Result)}");
            //if (!string.Equals(gp12_Result, "Pass", StringComparison.OrdinalIgnoreCase))
            //    errors.Add($"GP12 測試 NG 或 未測試，測試結果為: {Fmt(gp12_Result)}");
            if (!string.Equals(connins_Result, "OK", StringComparison.OrdinalIgnoreCase))
                errors.Add($"連接器測試 NG 或 未測試，測試結果為: {Fmt(connins_Result)}");

            var snapshot = new Dictionary<string, string>
            {
                ["pcba_Result"] = pcba_Result,
                ["cell_Result"] = cell_Result,
                ["ultrasonic_Result"] = ultrasonic_Result,
                ["labpst_CellSN"] = labpst_CellSN,
                ["labchk_Result"] = labchk_Result,
                ["final_Result"] = final_Result,
                ["pdwt_Result"] = pdwt_Result,
                //["gp12_Result"] = gp12_Result,
                ["connins_Result"] = connins_Result
            };

            return (errors.Count == 0, errors, snapshot);
        }

        private static async Task<JObject> FetchOneObject(string url)
        {
            string body = await _http.GetStringAsync(url);
            string trimmed = body?.Trim();

            // 診斷檔：最後一次呼叫的 URL 與 JSON
            try
            {
                File.WriteAllText(
                    Path.Combine(System.Windows.Forms.Application.StartupPath, "api_last_url.txt"),
                    url,
                    Encoding.UTF8);

                File.WriteAllText(
                    Path.Combine(System.Windows.Forms.Application.StartupPath, "api_last_body.json"),
                    trimmed ?? string.Empty,
                    Encoding.UTF8);

            }
            catch { }

            if (string.IsNullOrEmpty(trimmed) || trimmed.StartsWith("<")) return null;

            JToken token = JToken.Parse(trimmed);
            if (token is JObject o) return o;
            if (token is JArray a && a.Count > 0 && a[0] is JObject o2) return o2;
            return null;
        }

        private static string GetString(JObject obj, string key)
        {
            var t = obj[key];
            return (t == null || t.Type == JTokenType.Null) ? null : t.ToString();
        }

        private static string Fmt(string v) => string.IsNullOrEmpty(v) ? "空字串/NULL" : v;
    }
}
