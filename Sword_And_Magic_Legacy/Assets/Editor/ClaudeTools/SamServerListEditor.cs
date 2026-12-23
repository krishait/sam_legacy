// Claude: SAM server list editor (Assets/Resources/ServerList/jymf.txt).
// Menu: Tools > Server List Editor.
// Columns (tab separated): 0 row id, 1 name, 2 server (cluster) id, 3 origin id, 4 zone id, 5 zone name,
// 6 cross-server, 7 hidden, 8 state (0 normal, 1 hot, 2 maintenance), 9 new, 10 recommended, 11 address, 12 ports,
// 13 access code hash (optional, SHA-256 hex, see UEServerMan.HashAccessCode).
// Keeps the two header lines byte-for-byte. Signs the list on save with the private key
// ClaudeCLI/keys/serverlist_private.txt (RSA, SHA-256, PKCS#1 v1.5, base64 after the signature mark); the client
// checks it with Resources/ServerList/serverlist_key.txt (UESignature.VerifyServerListFile).
// Writes UTF-8 without BOM, keeps the file's line ending.
// Backs the file up to ClaudeCLI/code_backup/server_list_<date>/ before every save.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace SamTools
{
    public class SamServerListEditor : EditorWindow
    {
        const string SIGNATURE_MARK = "-----BEGIN ELEMENT SIGNATURE-----\n";
        const string PREF_EXPORT_PATH = "SamServerListEditor.ExportPath";
        const string PREF_FILE_PATH = "SamServerListEditor.FilePath";
        const string PREF_MAINT_GROUPS = "SamServerListEditor.MaintGroups";
        const string MAINT_SUFFIX = "_maint";
        const int KEY_BITS = 2048;
        static readonly UTF8Encoding Utf8NoBom = new UTF8Encoding(false);
        static readonly string[] StateNames = { "0 - Звичайний", "1 - Гарячий", "2 - Техобслуговування" };

        class Row
        {
            public string rowId = "";
            public string name = "";
            public int serverId;
            public int origId;
            public int zoneId;
            public string zoneName = "";
            public bool cross;
            public bool hidden;
            public int state;
            public bool isNew;
            public bool recommend;
            public string address = "";
            public string ports = "";
            public string accessHash = "";
            public int sourceCols = 13;
            public string[] extra = new string[0];   // unknown columns after 14 (kept as is)

            public Row Clone()
            {
                var r = (Row)MemberwiseClone();
                r.extra = (string[])extra.Clone();
                return r;
            }
        }

        string mPath;
        string mHeader1 = "";
        string mHeader2 = "";
        string mNewLine = "\n";
        string mSignature;          // text after the signature mark (null = file had none)
        bool mHadBom;
        bool mOldFormat;            // 11/12 column rows: shown read-only
        string mLoadError;
        string mSigStatus = "";
        bool mSigValid;
        bool mDirty;

        readonly List<Row> mRows = new List<Row>();
        int mSelected = -1;
        Vector2 mListScroll;
        Vector2 mDetailScroll;
        Vector2 mCheckScroll;
        string mNewCode = "";
        List<string> mProblems = new List<string>();
        Action mDeferred;

        [MenuItem("Tools/Server List Editor", false, 12)]
        public static void Open()
        {
            var w = GetWindow<SamServerListEditor>(false, "Server List", true);
            w.minSize = new Vector2(760, 420);
            w.Show();
        }

        static string DefaultPath
        {
            get { return Path.Combine(Application.dataPath, "Resources/ServerList/jymf.txt"); }
        }

        void OnEnable()
        {
            mPath = EditorPrefs.GetString(PREF_FILE_PATH, DefaultPath);
            if (!File.Exists(mPath)) mPath = DefaultPath;
            Load(mPath);
        }

        // ------------------------------------------------------------------ load / save
        void Load(string path)
        {
            mRows.Clear();
            mLoadError = null;
            mSignature = null;
            mOldFormat = false;
            mDirty = false;
            mSelected = -1;
            mPath = path;
            if (!File.Exists(path)) { mLoadError = "Файл не знайдено: " + path; return; }
            byte[] bytes = File.ReadAllBytes(path);
            mHadBom = bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF;
            string text = Utf8NoBom.GetString(bytes, mHadBom ? 3 : 0, bytes.Length - (mHadBom ? 3 : 0));
            UpdateSignatureStatus(text);
            int sig = text.IndexOf(SIGNATURE_MARK, StringComparison.Ordinal);
            if (sig < 0)
            {
                // Signature mark with CRLF (file saved by a Windows editor): the game would not find it either.
                int sig2 = text.IndexOf("-----BEGIN ELEMENT SIGNATURE-----", StringComparison.Ordinal);
                if (sig2 >= 0)
                {
                    mSignature = text.Substring(sig2 + "-----BEGIN ELEMENT SIGNATURE-----".Length).TrimStart('\r', '\n');
                    text = text.Substring(0, sig2);
                }
            }
            else
            {
                mSignature = text.Substring(sig + SIGNATURE_MARK.Length);
                text = text.Substring(0, sig);
            }
            mNewLine = text.Contains("\r\n") ? "\r\n" : "\n";
            var lines = text.Split(new[] { mNewLine }, StringSplitOptions.None).ToList();
            while (lines.Count > 0 && lines[lines.Count - 1].Length == 0) lines.RemoveAt(lines.Count - 1);
            if (lines.Count < 2) { mLoadError = "У файлі немає двох рядків заголовка"; return; }
            mHeader1 = lines[0];
            mHeader2 = lines[1];
            for (int i = 2; i < lines.Count; i++)
            {
                if (lines[i].Trim().Length == 0) continue;
                string[] c = lines[i].Split('\t');
                if (c.Length < 13) { mOldFormat = true; mLoadError = "Рядок " + (i + 1) + " має " + c.Length + " колонок (редактор підтримує лише формат з 13+ колонками)"; mRows.Clear(); return; }
                var r = new Row();
                r.rowId = c[0];
                r.name = c[1];
                int.TryParse(c[2], out r.serverId);
                int.TryParse(c[3], out r.origId);
                int.TryParse(c[4], out r.zoneId);
                r.zoneName = c[5];
                r.cross = ParseBool(c[6]);
                r.hidden = ParseBool(c[7]);
                int.TryParse(c[8], out r.state);
                r.isNew = ParseBool(c[9]);
                r.recommend = ParseBool(c[10]);
                r.address = c[11];
                r.ports = c[12];
                r.accessHash = c.Length > 13 ? c[13].Trim().ToLowerInvariant() : "";
                r.extra = c.Length > 14 ? c.Skip(14).ToArray() : new string[0];
                r.sourceCols = c.Length;
                mRows.Add(r);
            }
            if (mRows.Count > 0) mSelected = 0;
            EditorPrefs.SetString(PREF_FILE_PATH, mPath);
            RunChecks();
        }

        static bool ParseBool(string s)
        {
            bool b;
            return bool.TryParse((s ?? "").Trim(), out b) && b;
        }

        static string B(bool b) { return b ? "True" : "False"; }

        // Zone names (column 6) that get the "maintenance" treatment in the <name>_maint.txt variant.
        static HashSet<string> MaintGroups()
        {
            var set = new HashSet<string>(StringComparer.Ordinal);
            foreach (var g in EditorPrefs.GetString(PREF_MAINT_GROUPS, "TEST").Split(','))
                if (g.Trim().Length > 0) set.Add(g.Trim());
            return set;
        }

        static string MaintVariantPath(string path)
        {
            string name = Path.GetFileNameWithoutExtension(path);
            if (name.EndsWith(MAINT_SUFFIX, StringComparison.Ordinal)) return null;
            return Path.Combine(Path.GetDirectoryName(path), name + MAINT_SUFFIX + Path.GetExtension(path));
        }

        // List text before the signature mark (this exact text is signed).
        // maintGroups != null: variant for players during maintenance (what jymf.php used to patch on the fly):
        // rows of these zones get state 2; their IP becomes 0.0.0.0 unless the row has an access code
        // (otherwise the code could unlock the server but the client would have no address to connect to).
        string BuildBody(HashSet<string> maintGroups = null)
        {
            var sb = new StringBuilder();
            sb.Append(mHeader1).Append(mNewLine);
            sb.Append(mHeader2).Append(mNewLine);
            foreach (var r in mRows)
            {
                int state = r.state;
                string address = r.address.Trim();
                if (maintGroups != null && r.rowId != "1" && maintGroups.Contains(r.zoneName.Trim()))
                {
                    state = 2;
                    if (string.IsNullOrEmpty(r.accessHash)) address = "0.0.0.0";
                }
                var c = new List<string>
                {
                    r.rowId, r.name, r.serverId.ToString(), r.origId.ToString(), r.zoneId.ToString(), r.zoneName,
                    B(r.cross), B(r.hidden), state.ToString(), B(r.isNew), B(r.recommend), address, r.ports.Replace(" ", "")
                };
                if (!string.IsNullOrEmpty(r.accessHash) || r.extra.Length > 0) c.Add(r.accessHash ?? "");
                c.AddRange(r.extra);
                sb.Append(string.Join("\t", c.ToArray())).Append(mNewLine);
            }
            return sb.ToString();
        }

        bool Save(string path, bool backup)
        {
            RunChecks();
            if (mProblems.Any(p => p.StartsWith("ПОМИЛКА")))
            {
                if (!EditorUtility.DisplayDialog("Server List", "Є помилки:\n\n" + string.Join("\n", mProblems.Where(p => p.StartsWith("ПОМИЛКА")).Take(12).ToArray()) + "\n\nВсе одно зберегти?", "Зберегти", "Скасувати"))
                    return false;
            }
            string bodyText = BuildBody();
            string privateKey = ReadKey(PrivateKeyPath);
            string signature;
            if (privateKey != null)
            {
                signature = Sign(bodyText, privateKey);
                if (signature == null)
                {
                    EditorUtility.DisplayDialog("Server List", "Не вдалося підписати список (див. Console). Файл не збережено.", "OK");
                    return false;
                }
            }
            else
            {
                if (!EditorUtility.DisplayDialog("Server List", "Немає приватного ключа:\n" + PrivateKeyPath + "\n\nНові клієнти не приймуть цей список з сайту (візьмуть вбудований). Створи ключі кнопкою «Ключі».\n\nЗберегти зі старим підписом?", "Зберегти", "Скасувати"))
                    return false;
                signature = string.IsNullOrEmpty(mSignature) ? Convert.ToBase64String(new byte[128]) : mSignature;
            }
            // The game cuts the list at "-----BEGIN ELEMENT SIGNATURE-----\n" (always LF).
            string fullText = bodyText + SIGNATURE_MARK + signature;
            if (backup) Backup(path);
            WriteList(path, fullText);
            // Signed variant for jymf.php to serve to non-admin players during maintenance.
            // The site must send files byte for byte: any change breaks the signature.
            string maintPath = MaintVariantPath(path);
            var groups = MaintGroups();
            if (privateKey != null && maintPath != null && groups.Count > 0)
            {
                string maintBody = BuildBody(groups);
                string maintSig = Sign(maintBody, privateKey);
                if (maintSig != null)
                {
                    if (backup && File.Exists(maintPath)) Backup(maintPath);
                    WriteList(maintPath, maintBody + SIGNATURE_MARK + maintSig);
                    Debug.Log("[Server List] saved maintenance variant " + maintPath + " (zones: " + string.Join(", ", groups.ToArray()) + ")");
                }
            }
            if (path.Replace('\\', '/').StartsWith(Application.dataPath.Replace('\\', '/')))
                AssetDatabase.Refresh();
            if (path == mPath)
            {
                mSignature = signature;
                UpdateSignatureStatus(fullText);
            }
            Debug.Log("[Server List] saved " + path + " (" + mRows.Count + " rows, " + (privateKey != null ? "signed" : "NOT signed") + ")");
            return true;
        }

        void WriteList(string path, string fullText)
        {
            byte[] body = Utf8NoBom.GetBytes(fullText);
            if (mHadBom) body = new byte[] { 0xEF, 0xBB, 0xBF }.Concat(body).ToArray();
            File.WriteAllBytes(path, body);
        }

        // ------------------------------------------------------------------ signature
        static string PublicKeyPath
        {
            get { return Path.Combine(Application.dataPath, "Resources/ServerList/serverlist_key.txt"); }
        }

        static string PrivateKeyPath
        {
            get { return Path.GetFullPath(Path.Combine(Application.dataPath, "../ClaudeCLI/keys/serverlist_private.txt")); }
        }

        // Key files: "<BitStrength>N</BitStrength><RSAKeyValue>...</RSAKeyValue>" (same layout as the old public.txt).
        static string ReadKey(string path)
        {
            if (!File.Exists(path)) return null;
            string key = File.ReadAllText(path, Encoding.UTF8);
            int start = key.IndexOf("<RSAKeyValue>", StringComparison.Ordinal);
            return start >= 0 ? key.Substring(start).Trim() : null;
        }

        static RSACryptoServiceProvider NewRsa()
        {
            var rsa = new RSACryptoServiceProvider();
            rsa.PersistKeyInCsp = false;
            return rsa;
        }

        static string Sign(string bodyText, string privateKeyXml)
        {
            try
            {
                using (var rsa = NewRsa())
                {
                    rsa.FromXmlString(privateKeyXml);
                    byte[] sig = rsa.SignData(Encoding.UTF8.GetBytes(bodyText), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
                    return Convert.ToBase64String(sig);
                }
            }
            catch (Exception ex)
            {
                Debug.LogError("[Server List] sign failed: " + ex);
                return null;
            }
        }

        // Same check as the client (UESignature.VerifyServerListFile).
        static bool Verify(string fullText, string publicKeyXml)
        {
            try
            {
                int num = fullText.IndexOf(SIGNATURE_MARK, StringComparison.Ordinal);
                if (num <= 0) return false;
                string body = fullText.Substring(0, num);
                byte[] sig = Convert.FromBase64String(fullText.Substring(num + SIGNATURE_MARK.Length).Trim());
                using (var rsa = NewRsa())
                {
                    rsa.FromXmlString(publicKeyXml);
                    return rsa.VerifyData(Encoding.UTF8.GetBytes(body), sig, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

        void UpdateSignatureStatus(string fullText)
        {
            string pub = ReadKey(PublicKeyPath);
            if (pub == null)
            {
                mSigValid = false;
                mSigStatus = "Підпис: немає ключа";
                return;
            }
            mSigValid = Verify(fullText, pub);
            mSigStatus = mSigValid ? "Підпис: дійсний" : "Підпис: НЕДІЙСНИЙ";
        }

        void KeysMenu()
        {
            bool hasPrivate = File.Exists(PrivateKeyPath);
            bool hasPublic = File.Exists(PublicKeyPath);
            if (hasPrivate && hasPublic)
            {
                string pub = ReadKey(PublicKeyPath);
                string priv = ReadKey(PrivateKeyPath);
                bool match = false;
                try
                {
                    using (var a = NewRsa())
                    using (var b = NewRsa())
                    {
                        a.FromXmlString(pub);
                        b.FromXmlString(priv);
                        match = a.ToXmlString(false) == b.ToXmlString(false);
                    }
                }
                catch (Exception) { }
                int choice = EditorUtility.DisplayDialogComplex("Server List - ключі",
                    "Приватний: " + PrivateKeyPath + "\nПублічний: " + PublicKeyPath + "\n\n" +
                    (match ? "Ключі відповідають один одному." : "УВАГА: публічний ключ не відповідає приватному!") +
                    "\n\nПриватний ключ не кладіть у Assets і нікому не передавайте; збережіть його копію. Нові ключі зроблять недійсними всі старі підписи і потребують нової збірки клієнта.",
                    "Показати папку", "Закрити", "Створити нові ключі");
                if (choice == 0) EditorUtility.RevealInFinder(PrivateKeyPath);
                if (choice != 2) return;
                if (!EditorUtility.DisplayDialog("Server List", "Точно створити нові ключі? Старий ключ буде збережено в бекап, але клієнти з новою збіркою прийматимуть лише списки, підписані новим.", "Створити", "Скасувати"))
                    return;
            }
            else if (hasPublic && !hasPrivate)
            {
                if (!EditorUtility.DisplayDialog("Server List", "Є публічний ключ, але немає приватного:\n" + PrivateKeyPath + "\n\nЯкщо приватний ключ є в іншому місці, поклади його туди. Інакше створи нову пару (потрібна нова збірка клієнта).", "Створити нову пару", "Скасувати"))
                    return;
            }
            else if (!EditorUtility.DisplayDialog("Server List", "Створити пару ключів для підпису списку серверів?\n\nПриватний: " + PrivateKeyPath + "\nПублічний (йде в збірку): " + PublicKeyPath, "Створити", "Скасувати"))
            {
                return;
            }
            GenerateKeys();
        }

        void GenerateKeys()
        {
            Backup(PrivateKeyPath);
            Backup(PublicKeyPath);
            using (var rsa = new RSACryptoServiceProvider(KEY_BITS))
            {
                rsa.PersistKeyInCsp = false;
                string prefix = "<BitStrength>" + KEY_BITS + "</BitStrength>";
                Directory.CreateDirectory(Path.GetDirectoryName(PrivateKeyPath));
                File.WriteAllText(PrivateKeyPath, prefix + rsa.ToXmlString(true), Utf8NoBom);
                File.WriteAllText(PublicKeyPath, prefix + rsa.ToXmlString(false), Utf8NoBom);
            }
            AssetDatabase.Refresh();
            Debug.Log("[Server List] new keys: " + PrivateKeyPath + " / " + PublicKeyPath);
            if (File.Exists(mPath)) UpdateSignatureStatus(File.ReadAllText(mPath, Encoding.UTF8));
            EditorUtility.DisplayDialog("Server List", "Ключі створено. Тепер натисни «Зберегти», щоб підписати список, і збережи копію приватного ключа в надійному місці.", "OK");
        }

        static void Backup(string path)
        {
            if (!File.Exists(path)) return;
            string dir = Path.GetFullPath(Path.Combine(Application.dataPath, "../ClaudeCLI/code_backup/server_list_" + DateTime.Now.ToString("yyyy-MM-dd")));
            Directory.CreateDirectory(dir);
            string dst = Path.Combine(dir, Path.GetFileNameWithoutExtension(path) + "_" + DateTime.Now.ToString("HHmmss") + Path.GetExtension(path));
            File.Copy(path, dst, true);
        }

        public static string HashAccessCode(string code)
        {
            if (code == null) return "";
            code = code.Trim();
            if (code.Length == 0) return "";
            using (var sha = SHA256.Create())
            {
                byte[] h = sha.ComputeHash(Encoding.UTF8.GetBytes(code));
                var sb = new StringBuilder(h.Length * 2);
                foreach (byte b in h) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        // ------------------------------------------------------------------ checks
        void RunChecks()
        {
            var p = new List<string>();
            var real = mRows.Where(r => r.serverId > 0).ToList();
            foreach (var g in real.GroupBy(r => r.serverId).Where(g => g.Count() > 1))
                p.Add("Увага: server id " + g.Key + " у кількох рядках (" + string.Join(", ", g.Select(r => r.name).ToArray()) + ") - гра вважає це злиттям серверів");
            foreach (var g in real.GroupBy(r => r.origId).Where(g => g.Count() > 1))
                p.Add("ПОМИЛКА: origin id " + g.Key + " у кількох рядках (" + string.Join(", ", g.Select(r => r.name).ToArray()) + ")");
            foreach (var g in mRows.GroupBy(r => r.rowId).Where(g => g.Count() > 1))
                p.Add("Увага: однаковий номер рядка " + g.Key);
            if (!mRows.Any(r => r.zoneId == 1))
                p.Add("ПОМИЛКА: немає зони 1 (рекомендована / Recent) - гра її очікує");
            foreach (var g in mRows.GroupBy(r => r.zoneId))
            {
                var names = g.Select(r => r.zoneName).Distinct().ToList();
                if (names.Count > 1) p.Add("Увага: зона " + g.Key + " має різні назви: " + string.Join(" / ", names.ToArray()) + " (гра бере першу)");
            }
            foreach (var r in real)
            {
                string who = "'" + r.name + "' (id " + r.serverId + ")";
                if (string.IsNullOrEmpty(r.name.Trim())) p.Add("ПОМИЛКА: сервер id " + r.serverId + " без назви");
                if (r.name.Contains("\t") || r.zoneName.Contains("\t")) p.Add("ПОМИЛКА: " + who + " табуляція в назві");
                if (string.IsNullOrEmpty(r.address.Trim())) p.Add("ПОМИЛКА: " + who + " без адреси");
                var ports = r.ports.Replace(" ", "").Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                int port;
                if (ports.Length == 0) p.Add("ПОМИЛКА: " + who + " без портів");
                else if (ports.Any(x => !int.TryParse(x, out port) || port <= 0 || port > 65535)) p.Add("ПОМИЛКА: " + who + " неправильний порт: " + r.ports);
                if (r.state < 0 || r.state > 2) p.Add("ПОМИЛКА: " + who + " стан " + r.state);
                if (!string.IsNullOrEmpty(r.accessHash) && (r.accessHash.Length != 64 || r.accessHash.Any(ch => !Uri.IsHexDigit(ch))))
                    p.Add("ПОМИЛКА: " + who + " хеш коду доступу не схожий на SHA-256");
                if (!string.IsNullOrEmpty(r.accessHash) && !r.cross && !r.hidden)
                    p.Add("Інфо: " + who + " видимий для всіх, код лише пускає під час техобслуговування");
                if (string.IsNullOrEmpty(r.accessHash) && (r.cross || r.hidden) && r.zoneId != 100 && r.zoneId != 200 && !r.zoneName.ToUpper().Contains("CROSS"))
                    p.Add("Інфо: " + who + " схований без коду - його ніхто не побачить");
            }
            mProblems = p;
        }

        // ------------------------------------------------------------------ GUI
        void OnGUI()
        {
            DrawToolbar();
            DrawMaintBar();
            if (mLoadError != null)
            {
                EditorGUILayout.HelpBox(mLoadError, MessageType.Error);
                RunDeferred();
                return;
            }
            EditorGUILayout.BeginHorizontal();
            DrawList();
            DrawDetail();
            EditorGUILayout.EndHorizontal();
            DrawChecks();
            RunDeferred();
        }

        void RunDeferred()
        {
            if (mDeferred != null && Event.current.type == EventType.Repaint)
            {
                var a = mDeferred;
                mDeferred = null;
                a();
                RunChecks();
                Repaint();
            }
        }

        void Defer(Action a)
        {
            mDeferred = a;
            Repaint();
        }

        void DrawToolbar()
        {
            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
            if (GUILayout.Button("Відкрити...", EditorStyles.toolbarButton, GUILayout.Width(80)))
            {
                string p = EditorUtility.OpenFilePanel("jymf.txt", Path.GetDirectoryName(mPath), "txt");
                if (!string.IsNullOrEmpty(p)) { Load(p); GUIUtility.ExitGUI(); }
            }
            if (GUILayout.Button("Перечитати", EditorStyles.toolbarButton, GUILayout.Width(80)))
            {
                if (!mDirty || EditorUtility.DisplayDialog("Server List", "Скинути незбережені зміни?", "Так", "Ні")) { Load(mPath); GUIUtility.ExitGUI(); }
            }
            GUI.enabled = mLoadError == null;
            if (GUILayout.Button(mDirty ? "Зберегти *" : "Зберегти", EditorStyles.toolbarButton, GUILayout.Width(80)))
            {
                if (Save(mPath, true)) mDirty = false;
                GUIUtility.ExitGUI();
            }
            if (GUILayout.Button("Експорт копії...", EditorStyles.toolbarButton, GUILayout.Width(110)))
            {
                string last = EditorPrefs.GetString(PREF_EXPORT_PATH, "");
                string dir = string.IsNullOrEmpty(last) ? Path.GetDirectoryName(mPath) : Path.GetDirectoryName(last);
                string name = string.IsNullOrEmpty(last) ? Path.GetFileName(mPath) : Path.GetFileName(last);
                string p = EditorUtility.SaveFilePanel("Зберегти копію списку серверів", dir, name, "txt");
                if (!string.IsNullOrEmpty(p))
                {
                    Save(p, true);
                    EditorPrefs.SetString(PREF_EXPORT_PATH, p);
                }
                GUIUtility.ExitGUI();
            }
            string lastExport = EditorPrefs.GetString(PREF_EXPORT_PATH, "");
            GUI.enabled = mLoadError == null && !string.IsNullOrEmpty(lastExport);
            if (GUILayout.Button(new GUIContent("Експорт у " + (string.IsNullOrEmpty(lastExport) ? "-" : Path.GetFileName(lastExport)), lastExport), EditorStyles.toolbarButton, GUILayout.Width(170)))
            {
                Save(lastExport, true);
                GUIUtility.ExitGUI();
            }
            GUI.enabled = true;
            if (GUILayout.Button("Ключі", EditorStyles.toolbarButton, GUILayout.Width(60)))
            {
                KeysMenu();
                GUIUtility.ExitGUI();
            }
            Color oldColor = GUI.contentColor;
            GUI.contentColor = mSigValid ? new Color(0.5f, 1f, 0.5f) : new Color(1f, 0.5f, 0.45f);
            GUILayout.Label(mDirty ? mSigStatus + " (підпишеться при збереженні)" : mSigStatus, EditorStyles.miniLabel);
            GUI.contentColor = oldColor;
            GUILayout.FlexibleSpace();
            GUILayout.Label(mPath, EditorStyles.miniLabel);
            EditorGUILayout.EndHorizontal();
        }

        void DrawMaintBar()
        {
            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
            GUILayout.Label(new GUIContent("Зони техробіт для " + MAINT_SUFFIX + ".txt:", "Через кому, як у колонці «Назва зони». При кожному збереженні поруч пишеться підписаний <назва>" + MAINT_SUFFIX + ".txt: ці зони отримують стан 2 і IP 0.0.0.0 (якщо в сервера нема коду доступу). jymf.php віддає його гравцям замість основного файла. Порожньо = не створювати."), EditorStyles.miniLabel, GUILayout.Width(190));
            string groups = EditorPrefs.GetString(PREF_MAINT_GROUPS, "TEST");
            string edited = EditorGUILayout.DelayedTextField(groups, EditorStyles.toolbarTextField, GUILayout.Width(220));
            if (edited != groups) EditorPrefs.SetString(PREF_MAINT_GROUPS, edited);
            GUILayout.FlexibleSpace();
            EditorGUILayout.EndHorizontal();
        }

        void DrawList()
        {
            EditorGUILayout.BeginVertical(GUILayout.Width(330));
            mListScroll = EditorGUILayout.BeginScrollView(mListScroll, GUILayout.ExpandHeight(true));
            int lastZone = int.MinValue;
            for (int i = 0; i < mRows.Count; i++)
            {
                var r = mRows[i];
                if (r.zoneId != lastZone)
                {
                    GUILayout.Label("Зона " + r.zoneId + ": " + r.zoneName, EditorStyles.boldLabel);
                    lastZone = r.zoneId;
                }
                string tags = "";
                if (r.state == 2) tags += " [ТО]";
                else if (r.state == 1) tags += " [HOT]";
                if (r.cross) tags += " [крос]";
                if (r.hidden) tags += " [схов]";
                if (!string.IsNullOrEmpty(r.accessHash)) tags += " [код]";
                if (r.isNew) tags += " [нов]";
                var style = new GUIStyle(i == mSelected ? EditorStyles.helpBox : EditorStyles.label) { richText = true };
                Color old = GUI.contentColor;
                if (r.state == 2) GUI.contentColor = new Color(1f, 0.55f, 0.45f);
                if (GUILayout.Button(r.rowId + ". " + r.name + "  (id " + r.serverId + ")" + tags, style))
                {
                    mSelected = i;
                    mNewCode = "";
                    GUI.FocusControl(null);
                    GUIUtility.ExitGUI();
                }
                GUI.contentColor = old;
            }
            EditorGUILayout.EndScrollView();
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("+ Новий")) Defer(AddRow);
            GUI.enabled = mSelected >= 0;
            if (GUILayout.Button("Копія")) Defer(DuplicateRow);
            if (GUILayout.Button("▲", GUILayout.Width(26))) Defer(() => MoveRow(-1));
            if (GUILayout.Button("▼", GUILayout.Width(26))) Defer(() => MoveRow(1));
            if (GUILayout.Button("Видалити"))
            {
                if (EditorUtility.DisplayDialog("Server List", "Видалити '" + mRows[mSelected].name + "'?", "Видалити", "Ні"))
                    Defer(DeleteRow);
            }
            GUI.enabled = true;
            EditorGUILayout.EndHorizontal();
            EditorGUILayout.EndVertical();
        }

        void DrawDetail()
        {
            EditorGUILayout.BeginVertical();
            mDetailScroll = EditorGUILayout.BeginScrollView(mDetailScroll);
            if (mSelected < 0 || mSelected >= mRows.Count)
            {
                GUILayout.Label("Вибери сервер ліворуч.");
                EditorGUILayout.EndScrollView();
                EditorGUILayout.EndVertical();
                return;
            }
            var r = mRows[mSelected];
            EditorGUI.BeginChangeCheck();
            EditorGUIUtility.labelWidth = 170;
            r.rowId = EditorGUILayout.TextField("Номер рядка", r.rowId);
            r.name = EditorGUILayout.TextField("Назва сервера", r.name);
            r.serverId = EditorGUILayout.IntField(new GUIContent("Server ID", "ID кластера. 0 = порожній рядок зони (сервер не створюється). Однаковий ID у кількох рядках = злиття."), r.serverId);
            r.origId = EditorGUILayout.IntField(new GUIContent("Origin ID", "Оригінальний ID сервера (по ньому гра запам'ятовує останні сервери)."), r.origId);
            r.zoneId = EditorGUILayout.IntField(new GUIContent("Зона ID", "1 = рекомендована/Recent (обов'язкова). Зони сортуються за ID."), r.zoneId);
            r.zoneName = EditorGUILayout.TextField("Назва зони", r.zoneName);
            EditorGUILayout.Space();
            r.state = EditorGUILayout.Popup("Стан", Mathf.Clamp(r.state, 0, 2), StateNames);
            if (r.state == 2)
                EditorGUILayout.HelpBox("Гравці не зможуть увійти. Пускає лише тих, хто ввів код доступу цього сервера.", MessageType.Warning);
            r.isNew = EditorGUILayout.Toggle("Новий сервер", r.isNew);
            r.recommend = EditorGUILayout.Toggle(new GUIContent("Рекомендований", "Показується в зоні 1."), r.recommend);
            r.cross = EditorGUILayout.Toggle(new GUIContent("Крос-сервер", "Не показується у списку (як CROSS 100/200)."), r.cross);
            r.hidden = EditorGUILayout.Toggle(new GUIContent("Схований", "Не показується у списку."), r.hidden);
            EditorGUILayout.Space();
            r.address = EditorGUILayout.TextField("Адреса (IP / домен)", r.address);
            r.ports = EditorGUILayout.TextField(new GUIContent("Порти", "Через кому, клієнт бере випадковий."), r.ports);
            EditorGUILayout.Space();
            GUILayout.Label("Код доступу", EditorStyles.boldLabel);
            bool hasCode = !string.IsNullOrEmpty(r.accessHash);
            EditorGUILayout.LabelField("Зараз", hasCode ? "є (" + r.accessHash.Substring(0, Math.Min(12, r.accessHash.Length)) + "...)" : "немає");
            if (hasCode)
            {
                EditorGUILayout.HelpBox((r.cross || r.hidden)
                    ? "Без коду сервер схований. Хто ввів код у вікні вибору сервера - бачить його і заходить навіть під час техобслуговування."
                    : "Сервер видимий усім; код лише дозволяє заходити під час техобслуговування.", MessageType.Info);
            }
            EditorGUILayout.BeginHorizontal();
            mNewCode = EditorGUILayout.TextField("Новий код", mNewCode);
            GUI.changed = false; // typing a code is not a change of the list until "Встановити"
            GUI.enabled = mNewCode.Trim().Length > 0;
            if (GUILayout.Button("Встановити", GUILayout.Width(90)))
            {
                r.accessHash = HashAccessCode(mNewCode);
                mNewCode = "";
                mDirty = true;
                RunChecks();
                GUI.FocusControl(null);
                GUIUtility.ExitGUI();
            }
            GUI.enabled = hasCode;
            if (GUILayout.Button("Прибрати", GUILayout.Width(80)))
            {
                r.accessHash = "";
                mDirty = true;
                RunChecks();
                GUIUtility.ExitGUI();
            }
            GUI.enabled = true;
            EditorGUILayout.EndHorizontal();
            EditorGUILayout.HelpBox("У файл пишеться лише SHA-256 хеш коду. Сам код запиши собі окремо: з файлу його не відновити. Однаковий код на кількох серверах відкриває їх усі разом.", MessageType.None);
            if (EditorGUI.EndChangeCheck())
            {
                // Changes can add/remove help boxes and check lines: restart the GUI pass so layout stays consistent.
                mDirty = true;
                RunChecks();
                GUIUtility.ExitGUI();
            }
            EditorGUIUtility.labelWidth = 0;
            EditorGUILayout.EndScrollView();
            EditorGUILayout.EndVertical();
        }

        void DrawChecks()
        {
            GUILayout.Label("Перевірка (" + mProblems.Count + ")", EditorStyles.boldLabel);
            mCheckScroll = EditorGUILayout.BeginScrollView(mCheckScroll, GUILayout.Height(110));
            if (mProblems.Count == 0) GUILayout.Label("Проблем немає.");
            foreach (var p in mProblems)
            {
                Color old = GUI.contentColor;
                if (p.StartsWith("ПОМИЛКА")) GUI.contentColor = new Color(1f, 0.45f, 0.4f);
                else if (p.StartsWith("Увага")) GUI.contentColor = new Color(1f, 0.85f, 0.3f);
                GUILayout.Label(p, EditorStyles.wordWrappedLabel);
                GUI.contentColor = old;
            }
            EditorGUILayout.EndScrollView();
        }

        // ------------------------------------------------------------------ row actions
        void AddRow()
        {
            int nextRowId = 1;
            int nextServerId = 1;
            int nextOrigId = 1;
            foreach (var x in mRows)
            {
                int n;
                if (int.TryParse(x.rowId, out n)) nextRowId = Math.Max(nextRowId, n + 1);
                if (x.serverId < 100) nextServerId = Math.Max(nextServerId, x.serverId + 1);
                if (x.origId < 100) nextOrigId = Math.Max(nextOrigId, x.origId + 1);
            }
            Row template = mSelected >= 0 && mSelected < mRows.Count ? mRows[mSelected] : null;
            var r = new Row
            {
                rowId = nextRowId.ToString(),
                name = "New server",
                serverId = nextServerId,
                origId = nextOrigId,
                zoneId = template != null ? template.zoneId : 2,
                zoneName = template != null ? template.zoneName : "NEW",
                address = template != null ? template.address : "",
                ports = template != null ? template.ports : "29000,29001,29002,29003,29004,29005"
            };
            int at = mSelected >= 0 ? mSelected + 1 : mRows.Count;
            mRows.Insert(at, r);
            mSelected = at;
            mDirty = true;
        }

        void DuplicateRow()
        {
            var s = mRows[mSelected];
            var r = s.Clone();
            int maxRow = 0;
            foreach (var x in mRows) { int n; if (int.TryParse(x.rowId, out n)) maxRow = Math.Max(maxRow, n); }
            r.rowId = (maxRow + 1).ToString();
            r.name = s.name + " copy";
            mRows.Insert(mSelected + 1, r);
            mSelected++;
            mDirty = true;
        }

        void MoveRow(int dir)
        {
            int to = mSelected + dir;
            if (to < 0 || to >= mRows.Count) return;
            var r = mRows[mSelected];
            mRows.RemoveAt(mSelected);
            mRows.Insert(to, r);
            mSelected = to;
            mDirty = true;
        }

        void DeleteRow()
        {
            if (mSelected < 0 || mSelected >= mRows.Count) return;
            mRows.RemoveAt(mSelected);
            if (mSelected >= mRows.Count) mSelected = mRows.Count - 1;
            mDirty = true;
        }
    }
}
