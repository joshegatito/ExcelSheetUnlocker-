using System;
using System.IO;
using System.Net;
using System.Text;
using System.Security.Cryptography;

namespace ExcelUnlocker
{
    internal static class LicenseManager
    {
        private const string API_URL     = "https://script.google.com/macros/s/AKfycbwSfuWgImIpEe4oZSIUHMltZw-h1EUgFsK7ctn7ShwCnw7H-V1boHpiduaIUop8Jj2W/exec";
        private const string SECRET_SALT = "DownloaderCat@JosheGatito#2025";
        private const string KEY_PREFIX  = "DCAT";

        private static readonly string LicenseFile = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "ExcelUnlocker_License.json");

        // ── Estado actual ─────────────────────────────────────────────────────
        public static bool   IsPro        { get; private set; }
        public static string LicenseKey   { get; private set; } = "";
        public static string ClientName   { get; private set; } = "";
        public static string StatusText   { get; private set; } = "Free";

        // ── Machine ID ────────────────────────────────────────────────────────
        public static string MachineId()
        {
            string raw = Environment.MachineName
                       + Environment.GetEnvironmentVariable("PROCESSOR_IDENTIFIER")
                       + Environment.GetEnvironmentVariable("COMPUTERNAME");
            using var sha = SHA256.Create();
            byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));
            return BitConverter.ToString(hash).Replace("-", "").Substring(0, 32).ToLower();
        }

        // ── Hash de integridad local ──────────────────────────────────────────
        private static string HashData(string key, string type)
        {
            string raw = key.Trim().ToUpper() + type + SECRET_SALT + MachineId();
            using var sha = SHA256.Create();
            byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));
            return BitConverter.ToString(hash).Replace("-", "").ToLower();
        }

        // ── Cargar licencia local ─────────────────────────────────────────────
        public static void Load()
        {
            try
            {
                if (!File.Exists(LicenseFile)) { SetFree(); return; }

                string json = File.ReadAllText(LicenseFile, Encoding.UTF8);
                var data = SimpleJsonResult.Parse(json);

                string key  = data.GetString("key");
                string type = data.GetString("type");
                string hash = data.GetString("_hash");

                if (string.IsNullOrEmpty(key) || HashData(key, type) != hash)
                { SetFree(); return; }

                if (type != "PERM") { SetFree(); return; }

                IsPro      = true;
                LicenseKey = key;
                ClientName = data.GetString("client");
                StatusText = $"Pro — {ClientName}";
            }
            catch { SetFree(); }
        }

        // ── Verificar online al arrancar ──────────────────────────────────────
        public static void VerifyOnline()
        {
            if (!IsPro || string.IsNullOrEmpty(LicenseKey)) return;

            try
            {
                var resp = CallServer($"action=validate_license&key={Uri.EscapeDataString(LicenseKey)}&machine_id={MachineId()}");
                if (resp == null) return; // sin internet → beneficio de la duda

                bool valid = resp.GetBool("valid");
                if (!valid)
                {
                    Deactivate();
                }
            }
            catch { } // sin internet → mantener estado
        }

        // ── Activar licencia ──────────────────────────────────────────────────
        public static (bool ok, string msg) Activate(string key)
        {
            key = key.Trim().ToUpper();
            if (string.IsNullOrEmpty(key))
                return (false, Lang.LicErrEmpty);

            var parts = key.Split('-');
            if (parts.Length != 5 || parts[0] != KEY_PREFIX)
                return (false, Lang.LicErrFormat);

            SimpleJsonResult resp;
            try
            {
                resp = CallServer($"action=validate_license&key={Uri.EscapeDataString(key)}&machine_id={MachineId()}");
            }
            catch
            {
                return (false, Lang.LicErrNetwork);
            }

            if (resp == null)
                return (false, Lang.LicErrNetwork);

            if (!resp.GetBool("success") || !resp.GetBool("valid"))
                return (false, resp.GetString("error") is string e && !string.IsNullOrEmpty(e) ? e : resp.GetString("reason") ?? Lang.LicErrInvalid);

            string type = resp.GetString("type");
            if (type != "PERM")
                return (false, Lang.LicErrNotPerm);

            string client = resp.GetString("client") ?? "";

            // Guardar localmente
            var data = new SimpleJsonResult();
            data.Set("key",          key);
            data.Set("type",         "PERM");
            data.Set("client",       client);
            data.Set("activated_at", DateTime.Now.ToString("o"));
            data.Set("machine_id",   MachineId());
            data.Set("_hash",        HashData(key, "PERM"));
            File.WriteAllText(LicenseFile, data.ToJson(), Encoding.UTF8);

            IsPro      = true;
            LicenseKey = key;
            ClientName = client;
            StatusText = $"Pro — {client}";

            return (true, string.Format(Lang.LicActivated, client));
        }

        // ── Desactivar ────────────────────────────────────────────────────────
        public static void Deactivate()
        {
            SetFree();
            try { if (File.Exists(LicenseFile)) File.Delete(LicenseFile); }
            catch { }
        }

        private static void SetFree()
        {
            IsPro      = false;
            LicenseKey = "";
            ClientName = "";
            StatusText = "Free";
        }

        // ── HTTP simple sin dependencias externas ─────────────────────────────
        private static SimpleJsonResult CallServer(string queryString)
        {
            try
            {
                string url = API_URL + "?" + queryString;
                var req = (HttpWebRequest)WebRequest.Create(url);
                req.UserAgent = "ExcelUnlocker/1.1";
                req.Timeout   = 15000;
                req.AllowAutoRedirect = true;

                using var resp   = (HttpWebResponse)req.GetResponse();
                using var reader = new StreamReader(resp.GetResponseStream(), Encoding.UTF8);
                string json = reader.ReadToEnd();
                return SimpleJsonResult.Parse(json);
            }
            catch { return null; }
        }
    }

    // ── Parser JSON minimalista sin dependencias externas ─────────────────────
    internal class SimpleJsonResult
    {
        private System.Collections.Generic.Dictionary<string, string> _data
            = new System.Collections.Generic.Dictionary<string, string>();

        public static SimpleJsonResult Parse(string json)
        {
            var result = new SimpleJsonResult();
            if (string.IsNullOrWhiteSpace(json)) return result;

            json = json.Trim();
            if (json.StartsWith("{")) json = json.Substring(1);
            if (json.EndsWith("}"))   json = json.Substring(0, json.Length - 1);

            foreach (var pair in json.Split(','))
            {
                var kv = pair.Split(new char[]{':'}, 2);
                if (kv.Length != 2) continue;
                string k = kv[0].Trim().Trim('"');
                string v = kv[1].Trim().Trim('"');
                result._data[k] = v;
            }
            return result;
        }

        public string GetString(string key)
            => _data.TryGetValue(key, out var v) ? v : "";

        public bool GetBool(string key)
            => _data.TryGetValue(key, out var v) && (v == "true" || v == "1" || v == "True");

        public void Set(string key, string value)
            => _data[key] = value;

        public string ToJson()
        {
            var sb = new StringBuilder("{");
            bool first = true;
            foreach (var kv in _data)
            {
                if (!first) sb.Append(",");
                sb.Append($"\"{kv.Key}\":\"{kv.Value}\"");
                first = false;
            }
            sb.Append("}");
            return sb.ToString();
        }
    }
}
