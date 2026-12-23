// Claude: SAM event / reward editor (Welfare.txt, ActivityAwardTempl.txt, BatchAward.txt).
// Menu: Tools > Event & Reward Editor.
// Keeps the sheet line and all header rows byte-for-byte, writes UTF-8 without BOM and CRLF,
// backs every file up to ClaudeCLI/code_backup/event_editor_<date>/ before saving,
// and can export ActivityAwardTempl/BatchAward to the server tables act_templ.txt / act_award_templ.txt.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

namespace SamTools
{
    // ------------------------------------------------------------------ table file
    public class SamTabTable
    {
        public string path;
        public string fileName;
        public string sheetLine;
        public List<string> headerLines = new List<string>();
        public List<string[]> rows = new List<string[]>();
        public string[] colNames;
        public string[] colTypes;
        public string[] colComments;
        public int colCount;
        public bool trailingNewline;
        public bool hadBom;
        public bool dirty;
        public string loadError;
        public readonly Dictionary<int, int> idIndex = new Dictionary<int, int>();

        static readonly UTF8Encoding Utf8NoBom = new UTF8Encoding(false);

        public static SamTabTable Load(string path)
        {
            var t = new SamTabTable { path = path, fileName = Path.GetFileName(path) };
            if (!File.Exists(path)) { t.loadError = "Файл не знайдено: " + path; return t; }
            byte[] bytes = File.ReadAllBytes(path);
            t.hadBom = bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF;
            string text = Utf8NoBom.GetString(bytes, t.hadBom ? 3 : 0, bytes.Length - (t.hadBom ? 3 : 0));
            string nl = text.Contains("\r\n") ? "\r\n" : "\n";
            t.trailingNewline = text.EndsWith(nl);
            var lines = text.Split(new[] { nl }, StringSplitOptions.None).ToList();
            if (t.trailingNewline) lines.RemoveAt(lines.Count - 1);
            if (lines.Count == 0 || !lines[0].StartsWith("<")) { t.loadError = "Перший рядок має бути <Sheet1>"; return t; }
            t.sheetLine = lines[0];
            int i = 1;
            while (i < lines.Count && !IsDataLine(lines[i])) { t.headerLines.Add(lines[i]); i++; }
            for (; i < lines.Count; i++)
            {
                if (lines[i].Length == 0) continue;
                if (lines[i].StartsWith("<")) { t.loadError = "Кілька аркушів у файлі не підтримуються"; return t; }
                t.rows.Add(lines[i].Split('\t'));
            }
            t.colCount = t.rows.Count > 0 ? t.rows[0].Length : (t.headerLines.Count > 0 ? t.headerLines[0].Split('\t').Length : 0);
            foreach (var h in t.headerLines)
            {
                var c = h.Split('\t');
                if (c.Length > 1 && c[0] == "id" && Regex.IsMatch(c[1], "^[A-Za-z_0-9]+$")) t.colNames = c;
                else if (c.Length > 1 && Regex.IsMatch(c[0], "^(int|INT)$")) t.colTypes = c;
            }
            if (t.headerLines.Count > 0) t.colComments = t.headerLines[t.headerLines.Count - 1].Split('\t');
            t.RebuildIndex();
            return t;
        }

        static bool IsDataLine(string line)
        {
            int tab = line.IndexOf('\t');
            string first = tab >= 0 ? line.Substring(0, tab) : line;
            int dummy;
            return int.TryParse(first, out dummy);
        }

        public void RebuildIndex()
        {
            idIndex.Clear();
            for (int i = 0; i < rows.Count; i++)
            {
                int id;
                if (int.TryParse(rows[i][0], out id) && !idIndex.ContainsKey(id)) idIndex[id] = i;
            }
        }

        public string[] Get(int id)
        {
            int idx;
            return idIndex.TryGetValue(id, out idx) ? rows[idx] : null;
        }

        public string ColName(int c)
        {
            if (colNames != null && c < colNames.Length && !string.IsNullOrEmpty(colNames[c])) return colNames[c];
            return "col" + c;
        }

        public string ColComment(int c)
        {
            if (colComments != null && c < colComments.Length) return colComments[c].Replace("\\n", "\n");
            return "";
        }

        public int NextFreeId()
        {
            return idIndex.Count == 0 ? 1 : idIndex.Keys.Max() + 1;
        }

        public string Serialize()
        {
            var sb = new StringBuilder();
            sb.Append(sheetLine).Append("\r\n");
            foreach (var h in headerLines) sb.Append(h).Append("\r\n");
            for (int i = 0; i < rows.Count; i++)
            {
                sb.Append(string.Join("\t", rows[i]));
                if (i < rows.Count - 1 || trailingNewline) sb.Append("\r\n");
            }
            return sb.ToString();
        }

        public void Save()
        {
            SamEventEditor.Backup(path);
            File.WriteAllText(path, Serialize(), Utf8NoBom);
            dirty = false;
        }
    }

    // ------------------------------------------------------------------ language text file (id = text)
    public class SamLangFile
    {
        public string path;
        public List<string> lines = new List<string>();
        public Dictionary<uint, int> index = new Dictionary<uint, int>();
        public bool dirty;
        bool trailingNewline;
        bool hadBom;
        string lineEnding = "\r\n";
        static readonly UTF8Encoding Utf8NoBom = new UTF8Encoding(false);
        static readonly UTF8Encoding Utf8WithBom = new UTF8Encoding(true);

        public static SamLangFile Load(string path)
        {
            var f = new SamLangFile { path = path };
            if (!File.Exists(path)) return f;
            byte[] bytes = File.ReadAllBytes(path);
            f.hadBom = bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF;
            string text = Utf8NoBom.GetString(bytes, f.hadBom ? 3 : 0, bytes.Length - (f.hadBom ? 3 : 0));
            string nl = text.Contains("\r\n") ? "\r\n" : "\n";
            f.lineEnding = nl;
            f.trailingNewline = text.EndsWith(nl);
            f.lines = text.Split(new[] { nl }, StringSplitOptions.None).ToList();
            if (f.trailingNewline) f.lines.RemoveAt(f.lines.Count - 1);
            for (int i = 0; i < f.lines.Count; i++)
            {
                int eq = f.lines[i].IndexOf(" = ", StringComparison.Ordinal);
                uint id;
                if (eq > 0 && uint.TryParse(f.lines[i].Substring(0, eq), out id)) f.index[id] = i;
            }
            return f;
        }

        public bool Exists { get { return lines.Count > 0; } }

        public string Get(uint id)
        {
            int i;
            if (!index.TryGetValue(id, out i)) return null;
            int eq = lines[i].IndexOf(" = ", StringComparison.Ordinal);
            return lines[i].Substring(eq + 3);
        }

        public void Set(uint id, string text)
        {
            text = (text ?? "").Replace("\r", "").Replace("\n", "\\n");
            int i;
            if (index.TryGetValue(id, out i)) lines[i] = id + " = " + text;
            else { lines.Add(id + " = " + text); index[id] = lines.Count - 1; }
            dirty = true;
        }

        public uint MaxId() { return index.Count == 0 ? 0 : index.Keys.Max(); }

        // Claude: removes "id = text" lines for the given ids; returns how many lines were removed.
        public int Remove(HashSet<uint> ids)
        {
            if (ids == null || ids.Count == 0 || lines.Count == 0) return 0;
            var kept = new List<string>(lines.Count);
            int removed = 0;
            foreach (var l in lines)
            {
                int eq = l.IndexOf(" = ", StringComparison.Ordinal);
                uint id;
                if (eq > 0 && uint.TryParse(l.Substring(0, eq), out id) && ids.Contains(id)) { removed++; continue; }
                kept.Add(l);
            }
            if (removed == 0) return 0;
            lines = kept;
            index.Clear();
            for (int i = 0; i < lines.Count; i++)
            {
                int eq = lines[i].IndexOf(" = ", StringComparison.Ordinal);
                uint id;
                if (eq > 0 && uint.TryParse(lines[i].Substring(0, eq), out id)) index[id] = i;
            }
            dirty = true;
            return removed;
        }

        public void Save()
        {
            if (!dirty) return;
            SamEventEditor.Backup(path);
            var s = string.Join(lineEnding, lines) + (trailingNewline ? lineEnding : "");
            File.WriteAllText(path, s, hadBom ? Utf8WithBom : Utf8NoBom);
            dirty = false;
        }
    }

    // ------------------------------------------------------------------ window
    public class SamEventEditor : EditorWindow
    {
        enum Tab { Activities, Rewards, Welfare, Popups, NextWeek, Cleanup, Check }
        enum WeekScheduleMode { AutoFromSource, FullWeek, Day1Mon, Day2Tue, Day3Wed, Day4Thu, Day5Fri, Day6Sat, Day7Sun }

        // column indices
        const int A_NAME = 1, A_OPENTYPE = 7, A_BEGIN = 8, A_END = 9, A_DELAY = 10, A_PERIOD = 11, A_COND = 12, A_P1 = 13, A_P2 = 14, A_P3 = 15, A_LIST0 = 16, A_LISTN = 25;
        const int W_NAME = 1, W_SHOWTYPE = 6, W_TYPE = 7, W_TASK = 8, W_ACTIVE = 9, W_BG = 15, W_POP = 24, W_POPBG = 25, W_RESTRAINT = 27, W_CHILD = 29;
        const int B_NAME = 1, B_ICON = 2, B_FIRST = 3, B_SLOTS = 26, B_DESC = 81;
        const int P_TITLE = 1, P_BG = 2, P_DESC = 3, P_SHOWTIME = 4, P_TIMEDESC = 5, P_SHOWCOUNTDOWN = 6, P_COUNTDOWNDESC = 7;
        const int P_BEGIN = 8, P_END = 9, P_TIMETYPE = 10, P_DELAY = 11, P_PERIOD = 12, P_OPERATE = 13, P_LAYER = 14, P_PRIORITY = 15;
        const int P_TRIGGERTYPE = 16, P_TRIGGERPARAM = 17, P_LIMITTYPE = 18, P_LIMITPARAM = 19, P_LIMITTHRESHOLD = 20;
        const int SERVER_BATCH_COLS = 81;

        static readonly string[] Langs = { "en", "ru", "id", "th", "zhcn", "zhtw" };

        static readonly string[] CondNames =
        {
            "0 Нічого (компенсація всім)", "1 Перше поповнення", "2 Сумарне поповнення", "3 Разове поповнення (без ліміту)",
            "4 Сумарний вхід", "5 Купівля за RMB + сумарний вхід", "6 Купівля за CASH + сумарний вхід", "7 Вхід поспіль",
            "8 RMB + вхід поспіль", "9 CASH + вхід поспіль", "10 Кількість лотерей", "11 Купівля за RMB, одразу нагорода",
            "12 Щоденна нагорода (місячна/тижнева карта)", "13 Досягнення рівня", "14 RMB + досягнення рівня", "15 CASH + досягнення рівня",
            "16 Сумарні витрати", "17 Бойова сила", "18 Щомісячний вхід (sign-in)", "19 Накопичувальний sign-in",
            "20 Тренування маунта", "21 Тренування крил", "22 VIP-обмежений набір", "23 Скретч-лотерея",
            "24 Набір відкриття сервера", "25 Компенсація злиття серверів", "26 Карта: накопичувальний вхід", "27 Карта: ріст рівня",
            "28 Чорний кіт", "29 Повернення: прив'язка", "30 Повернення: прив'язаний", "31 Безперервне поповнення"
        };
        static readonly string[] OpenTypeNames = { "0 Без терміну", "1 Абсолютний час", "2 Від відкриття сервера", "3 Від створення персонажа", "4 Від злиття серверів" };
        static readonly string[] PushTriggerNames = { "0 При вході в гру", "1 Досягнення рівня (параметр = рівень)", "2 Виконання завдання (параметр = ID завдання)" };
        static readonly string[] PushLimitNames = { "0 Без обмежень", "1 Немає місячної картки", "2 Немає пожиттєвої картки", "3 Прив'язка до події (ActivityAwardTempl)" };
        static readonly string[] VisibleServerNames = { "0 Усі сервери", "1 Звичайні сервери", "2 Сервери повернення" };
        static readonly string[] VisibleRoleNames = { "0 Усі гравці", "1 Звичайні гравці", "2 Гравці, що повернулись" };
        static readonly string[] WelfareTypeNames = { "0 Активність (ActivityAwardTempl)", "1 Повернення слави", "2 Двотижневі завдання", "3 Викуп", "4 Подарункова карта", "5 Чудові події", "6 Колесо удачі", "7 Комбінована" };
        static readonly string[] ShowTypeNames = { "0 Звичайна", "1 Витрати", "2 Чудові події", "3 Підвкладка комбінованої" };
        static readonly string[] RestraintNames = { "0 Видно на всіх серверах", "1 Видно лише на server_ids", "2 Не видно на server_ids" };
        static readonly string[] ProfNames = { "0 Усі", "1 Воїн", "2 Мисливець", "3 Маг", "4 Танцівниця", "5 Рейнджер", "6 Асасин" };
        static readonly string[] ListLabels = { "Поріг", "BatchAward id", "Подвійно з VIP", "Подв. місячна карта", "Charge id", "Показ VIP", "Кількість", "Ціна", "Стара ціна", "Вага" };
        static readonly string[] WeekScheduleLabels = { "Авто (як у джерелі)", "Весь тиждень (7 дн.)", "День 1 (Пн)", "День 2 (Вт)", "День 3 (Ср)", "День 4 (Чт)", "День 5 (Пт)", "День 6 (Сб)", "День 7 (Нд)" };

        static readonly Dictionary<int, string> WelfareLabels = new Dictionary<int, string>
        {
            {1, "Назва (текст)"}, {2, "Заголовок 1 (текст)"}, {3, "Заголовок 2 (текст)"}, {4, "Іконка"}, {5, "Іконка 2"},
            {8, "Завдання / ReturnHonor id"}, {10, "Вікно нагород"}, {11, "Вікно купівлі"}, {12, "Анонс за (год)"},
            {13, "Опис 1 (текст)"}, {14, "Опис 2 (текст)"}, {15, "Фон"}, {16, "Посилання id"}, {17, "Пріоритет на головному"},
            {18, "Індекси нагород для показу"}, {19, "Стани нагород для показу"}, {20, "Опис 3 (текст)"}, {21, "Опис 4 (текст)"},
            {22, "Опис 5 (текст)"}, {23, "Сховати, коли все отримано (0/1)"}, {24, "Показати при вході (0/1)"}, {25, "Фон спливаючого вікна"},
            {26, "Порядок"}, {28, "server_ids"}, {29, "Дочірні welfare id"}
        };

        static readonly Dictionary<int, string> WelfareHints = new Dictionary<int, string>
        {
            {8, "Для типу 2 (двотижневі завдання) — id завдання; для типу 1 — id головного запису в ReturnHonor."},
            {12, "За скільки годин до старту показувати анонс."},
            {14, "Підказка, що покупка рахується у VIP."},
            {15, "Якщо в описі 2 є {0}, туди підставляється залишок часу."},
            {16, "-2 = купівля товару, -1 = немає."},
            {17, "0 = не показувати на головному екрані."},
            {18, "Після якого порогу більше не показувати на головному: -2 активність минула, -1 усі нагороди, інакше індекс нагороди; кілька — через кому."},
            {19, "0 не виконано, 1 виконано але не забрано, 2 забрано, 3 виконано незалежно від того, чи забрано; кілька — через кому."},
            {22, "Таймер / третій рядок заголовка списку."},
            {28, "id серверів через кому (для видимості 1 або 2)."},
            {29, "id дочірніх welfare через кому (для типу 7)."}
        };

        // state
        SamTabTable acts, batch, welfare, push;
        Dictionary<string, SamLangFile> langWelfare = new Dictionary<string, SamLangFile>();
        Dictionary<string, SamLangFile> langBatch = new Dictionary<string, SamLangFile>();
        Dictionary<string, SamLangFile> langText = new Dictionary<string, SamLangFile>();
        Tab tab;
        int langIdx;
        string search = "";
        int selActs = -1, selBatch = -1, selWelfare = -1, selPush = -1;
        Vector2 listScroll, detailScroll, checkScroll;
        int listFirst, listLast, batchSlotsShown = 1;
        List<string[]> layoutUsers = new List<string[]>();
        List<string[]> layoutPushUsers = new List<string[]>();
        bool showRaw;
        List<KeyValuePair<MessageType, string>> checkResults = new List<KeyValuePair<MessageType, string>>();
        string serverTabDir;

        // popup generator state
        int popupTargetActId;
        string popupCreateBgPath = "Interface&Atlas&Textures&Texture_Welfare&welfare_push_11";
        bool popupShowWelfareLogin = true;

        // next-week planner state
        string nextWeekMondayStr = "";
        string nextWeekTimeStr = "05:00:00";
        string nextWeekSearch = "";
        bool nextWeekNewestFirst = true;
        bool nextWeekOnlySelected;
        bool nextWeekCopyWelfare = true;
        bool nextWeekUpdateNames = true;
        readonly Dictionary<int, WeekScheduleMode> nextWeekSelected = new Dictionary<int, WeekScheduleMode>();
        Vector2 nextWeekListScroll, nextWeekPreviewScroll;
        int nextWeekFirst, nextWeekLast;
        List<int> nextWeekVisibleRows = new List<int>();
        List<int> nextWeekOrderedIds = new List<int>();
        string nextWeekStatusMsg = "";

        // expired cleanup state
        string cleanupCutoffStr = "";
        string cleanupSearch = "";
        bool cleanupRemoveWelfare = true;
        bool cleanupShowProtected;
        readonly List<int> cleanupCandidateIds = new List<int>();
        readonly HashSet<int> cleanupCheckedIds = new HashSet<int>();
        readonly Dictionary<int, string> cleanupProtectedReasons = new Dictionary<int, string>();
        readonly List<int> cleanupVisibleCandidateIds = new List<int>();
        readonly List<int> cleanupVisibleProtectedIds = new List<int>();
        Vector2 cleanupScroll;
        int cleanupFirst, cleanupLast;
        string cleanupStatusMsg = "";

        // unused BatchAward highlight / cleanup state
        // Claude: a BatchAward row counts as used when an ActivityAwardTempl reward list, ReturnHonor.txt award_id
        // or BuyBack.txt award_content_id_list points at it. The set is rebuilt at Layout so every event draws the same rows.
        readonly Dictionary<int, string> batchExtraRefs = new Dictionary<int, string>();
        readonly HashSet<int> batchUsedIds = new HashSet<int>();
        bool batchOnlyUnused;
        int batchUnusedTotal;
        static readonly Color UnusedBatchColor = new Color(0.95f, 0.45f, 0.1f, 0.30f);

        // duplicate id state (rebuilt at Layout for the table of the current tab)
        readonly HashSet<int> listDupIds = new HashSet<int>();
        bool selIdDuplicated;
        static readonly Color DupIdColor = new Color(0.9f, 0.1f, 0.1f, 0.45f);

        static List<int> DuplicateIds(SamTabTable t)
        {
            if (t == null || t.loadError != null) return new List<int>();
            return t.rows.GroupBy(r => ToInt(r[0])).Where(g => g.Count() > 1).Select(g => g.Key).OrderBy(x => x).ToList();
        }

        string UidataDir { get { return Application.dataPath + "/bundleresources/config/uidata/"; } }
        string LangDir { get { return Application.dataPath + "/bundleresources/config/language/"; } }
        string Lang { get { return Langs[Mathf.Clamp(langIdx, 0, Langs.Length - 1)]; } }

        [MenuItem("Tools/Event & Reward Editor", false, 11)]
        public static void Open()
        {
            var w = GetWindow<SamEventEditor>("Event & Reward Editor");
            w.minSize = new Vector2(1020, 520);
            w.Reload();
        }

        void OnEnable()
        {
            serverTabDir = EditorPrefs.GetString("SamEventEditor.serverTab",
                Path.GetFullPath(Path.Combine(Application.dataPath, "../../server/data/config/tab")));
            langIdx = EditorPrefs.GetInt("SamEventEditor.lang", 1);
            if (acts == null) Reload();
        }

        void Reload()
        {
            acts = SamTabTable.Load(UidataDir + "ActivityAwardTempl.txt");
            batch = SamTabTable.Load(UidataDir + "BatchAward.txt");
            welfare = SamTabTable.Load(UidataDir + "Welfare.txt");
            push = SamTabTable.Load(UidataDir + "PreviewPush.txt");
            LoadBatchExtraRefs();
            langWelfare.Clear();
            langBatch.Clear();
            langText.Clear();
            foreach (var l in Langs)
            {
                langWelfare[l] = SamLangFile.Load(LangDir + l + "_uidata_text_Welfare.txt");
                langBatch[l] = SamLangFile.Load(LangDir + l + "_uidata_text_BatchAward.txt");
                langText[l] = SamLangFile.Load(LangDir + l + "_uidata_text.txt");
            }
            selActs = selBatch = selWelfare = selPush = -1;
            if (acts.rows.Count > 0 && popupTargetActId <= 0) popupTargetActId = ToInt(acts.rows[acts.rows.Count - 1][0]);
            nextWeekSelected.Clear();
            nextWeekStatusMsg = "";
            if (string.IsNullOrEmpty(nextWeekMondayStr))
                nextWeekMondayStr = NextMonday(DateTime.Today).ToString("yyyy/MM/dd", System.Globalization.CultureInfo.InvariantCulture);
            cleanupCandidateIds.Clear();
            cleanupCheckedIds.Clear();
            cleanupProtectedReasons.Clear();
            cleanupStatusMsg = "";
            if (string.IsNullOrEmpty(cleanupCutoffStr))
                cleanupCutoffStr = DateTime.Today.AddDays(-30).ToString("yyyy/MM/dd", System.Globalization.CultureInfo.InvariantCulture);
        }

        bool AnyDirty
        {
            get
            {
                return (acts != null && acts.dirty) || (batch != null && batch.dirty) || (welfare != null && welfare.dirty)
                    || (push != null && push.dirty)
                    || langWelfare.Values.Any(f => f.dirty) || langBatch.Values.Any(f => f.dirty) || langText.Values.Any(f => f.dirty);
            }
        }

        // ------------------------------------------------------------ GUI
        void OnGUI()
        {
            if (acts == null) Reload();
            DrawToolbar();
            foreach (var t in new[] { acts, batch, welfare, push })
            {
                if (t.loadError != null) EditorGUILayout.HelpBox(t.fileName + ": " + t.loadError, MessageType.Error);
                else if (t.headerLines.Count != 4)
                    EditorGUILayout.HelpBox(t.fileName + ": після <Sheet1> має бути 4 рядки заголовка, а зараз " + t.headerLines.Count +
                        ". Гра пропустить перші " + (4 - t.headerLines.Count) + " рядки(ів) даних.", MessageType.Error);
            }

            if (tab == Tab.NextWeek) { DrawNextWeek(); return; }
            if (tab == Tab.Cleanup) { DrawCleanup(); return; }
            if (tab == Tab.Check) { DrawCheck(); return; }

            SamTabTable table = CurTable();
            if (table.loadError != null) return;

            EditorGUILayout.BeginHorizontal();
            DrawList(table);
            EditorGUILayout.BeginVertical();
            detailScroll = EditorGUILayout.BeginScrollView(detailScroll);
            if (tab == Tab.Popups) DrawPopupQuickCreate();
            int sel = CurSel();
            if (Event.current.type == EventType.Layout)
                selIdDuplicated = sel >= 0 && sel < table.rows.Count && listDupIds.Contains(ToInt(table.rows[sel][0]));
            if (selIdDuplicated)
                EditorGUILayout.HelpBox("id цього запису вже використовується іншим рядком. Гра бачить лише один із них — змініть id (вільний: " + table.NextFreeId() + ").", MessageType.Error);
            if (sel >= 0 && sel < table.rows.Count)
            {
                EditorGUI.BeginChangeCheck();
                if (tab == Tab.Activities) DrawActivity(table.rows[sel]);
                else if (tab == Tab.Rewards) DrawBatch(table.rows[sel]);
                else if (tab == Tab.Welfare) DrawWelfare(table.rows[sel]);
                else DrawPopup(table.rows[sel]);
                bool raw = EditorGUILayout.Foldout(showRaw, "Усі колонки (сирі значення)");
                if (raw != showRaw) { showRaw = raw; GUIUtility.ExitGUI(); }
                if (showRaw) DrawRaw(table, table.rows[sel]);
                if (EditorGUI.EndChangeCheck()) { table.dirty = true; table.RebuildIndex(); }
            }
            else EditorGUILayout.HelpBox("Виберіть запис зліва.", MessageType.Info);
            EditorGUILayout.EndScrollView();
            EditorGUILayout.EndVertical();
            EditorGUILayout.EndHorizontal();
        }

        void DrawToolbar()
        {
            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
            var newTab = (Tab)GUILayout.Toolbar((int)tab, new[] { "Активності", "Нагороди", "Welfare", "Спливаючі", "Наступний тиждень", "Очищення", "Перевірка" }, EditorStyles.toolbarButton, GUILayout.Width(720));
            if (newTab != tab) { tab = newTab; search = ""; GUI.FocusControl(null); GUIUtility.ExitGUI(); }
            GUILayout.FlexibleSpace();
            GUILayout.Label("Мова текстів", GUILayout.Width(80));
            int li = EditorGUILayout.Popup(langIdx, Langs, EditorStyles.toolbarPopup, GUILayout.Width(60));
            if (li != langIdx) { langIdx = li; EditorPrefs.SetInt("SamEventEditor.lang", li); }
            GUI.enabled = AnyDirty;
            if (GUILayout.Button("Зберегти", EditorStyles.toolbarButton, GUILayout.Width(80))) SaveAll();
            GUI.enabled = true;
            if (GUILayout.Button("Перечитати", EditorStyles.toolbarButton, GUILayout.Width(80)))
            {
                if (!AnyDirty || EditorUtility.DisplayDialog("Перечитати", "Незбережені зміни буде втрачено.", "Перечитати", "Скасувати")) Reload();
                GUIUtility.ExitGUI();
            }
            EditorGUILayout.EndHorizontal();
        }

        SamTabTable CurTable() { return tab == Tab.Activities ? acts : tab == Tab.Rewards ? batch : tab == Tab.Welfare ? welfare : push; }
        int CurSel() { return tab == Tab.Activities ? selActs : tab == Tab.Rewards ? selBatch : tab == Tab.Welfare ? selWelfare : selPush; }
        void SetSel(int v)
        {
            if (tab == Tab.Activities)
            {
                selActs = v;
                if (acts != null && v >= 0 && v < acts.rows.Count) popupTargetActId = ToInt(acts.rows[v][0]);
            }
            else if (tab == Tab.Rewards) selBatch = v;
            else if (tab == Tab.Welfare) selWelfare = v;
            else selPush = v;
            GUI.FocusControl(null);
        }

        string RowTitle(Tab t, string[] r)
        {
            if (t == Tab.Activities) return r[0] + "  " + r[A_NAME];
            if (t == Tab.Rewards) return r[0] + "  " + Text(langBatch, r[B_NAME]);
            if (t == Tab.Popups) return r[0] + "  " + Text(langText, r[P_TITLE]) + (ToInt(r[P_LIMITTYPE]) == 3 ? ("  [act:" + r[P_LIMITPARAM] + "]") : "");
            return r[0] + "  " + Text(langWelfare, r[W_NAME]) + "  [" + r[W_ACTIVE] + "]";
        }

        // ------------------------------------------------------------ unused BatchAward
        void LoadBatchExtraRefs()
        {
            batchExtraRefs.Clear();
            AddBatchRefsFromTable("ReturnHonor.txt", "award_id", 16);
            AddBatchRefsFromTable("BuyBack.txt", "award_content_id_list", 6);
        }

        void AddBatchRefsFromTable(string file, string colName, int fallbackCol)
        {
            string p = UidataDir + file;
            if (!File.Exists(p)) return;
            var t = SamTabTable.Load(p);
            if (t.loadError != null) return;
            int col = t.colNames != null ? Array.IndexOf(t.colNames, colName) : -1;
            if (col < 0) col = fallbackCol;
            foreach (var r in t.rows)
            {
                if (col >= r.Length) continue;
                foreach (var x in r[col].Split(','))
                {
                    int bid = ToInt(x.Trim());
                    if (bid <= 0) continue;
                    string why = file + " #" + r[0];
                    string prev;
                    batchExtraRefs[bid] = batchExtraRefs.TryGetValue(bid, out prev) ? prev + ", " + why : why;
                }
            }
        }

        void RebuildBatchUsage()
        {
            batchUsedIds.Clear();
            if (acts != null && acts.loadError == null)
                foreach (var a in acts.rows)
                    if (a.Length > A_LIST0 + 1)
                        foreach (var x in a[A_LIST0 + 1].Split(','))
                        {
                            int bid = ToInt(x.Trim());
                            if (bid > 0) batchUsedIds.Add(bid);
                        }
            foreach (int bid in batchExtraRefs.Keys) batchUsedIds.Add(bid);
            batchUnusedTotal = 0;
            if (batch != null && batch.loadError == null)
                foreach (var b in batch.rows)
                    if (!batchUsedIds.Contains(ToInt(b[0]))) batchUnusedTotal++;
        }

        bool IsBatchUnused(string[] r) { return !batchUsedIds.Contains(ToInt(r[0])); }

        void DeleteUnusedBatches(List<int> rowIdx, bool filtered)
        {
            if (rowIdx.Count == 0) return;
            var delIds = new HashSet<int>(rowIdx.Select(i => ToInt(batch.rows[i][0])));
            var delRows = new HashSet<int>(rowIdx);

            // name texts that nothing else keeps
            var keepText = new HashSet<uint>();
            var dropText = new HashSet<uint>();
            for (int i = 0; i < batch.rows.Count; i++)
            {
                uint tid;
                if (!uint.TryParse(batch.rows[i][B_NAME], out tid) || tid == 0) continue;
                if (delRows.Contains(i)) dropText.Add(tid); else keepText.Add(tid);
            }
            dropText.ExceptWith(keepText);

            var sample = delIds.OrderBy(x => x).Take(25).Select(x => x.ToString()).ToArray();
            string msg = "Видалити " + delIds.Count + " невикористаних наборів нагород з BatchAward.txt" +
                (filtered ? " (лише ті, що відповідають пошуку)" : "") + "?\n\n" +
                "id: " + string.Join(", ", sample) + (delIds.Count > sample.Length ? " …" : "") + "\n\n" +
                "Невикористаний = на нього не посилається жодна активність (ActivityAwardTempl), ReturnHonor.txt чи BuyBack.txt.\n" +
                "Тексти назв, які більше ніде не потрібні: " + dropText.Count + " (у " + string.Join("/", Langs) + "_uidata_text_BatchAward.txt).\n\n" +
                "Зміни потрапляють у файли лише після «Зберегти» (старі файли підуть у резервну копію).";
            int choice = EditorUtility.DisplayDialogComplex("Очистити невикористані нагороди", msg, "Видалити разом із текстами", "Скасувати", "Лише записи");
            if (choice == 1) return;
            bool withTexts = choice == 0;

            var kept = new List<string[]>(batch.rows.Count - delRows.Count);
            for (int i = 0; i < batch.rows.Count; i++)
                if (!delRows.Contains(i)) kept.Add(batch.rows[i]);
            batch.rows.Clear();
            batch.rows.AddRange(kept);
            batch.dirty = true;
            batch.RebuildIndex();
            selBatch = -1;
            listScroll.y = 0f;

            int textLines = 0;
            if (withTexts && dropText.Count > 0)
                foreach (var f in langBatch.Values) textLines += f.Remove(dropText);

            RebuildBatchUsage();
            Debug.Log("[SamEventEditor] Видалено невикористаних BatchAward: " + delIds.Count +
                (withTexts ? (", рядків текстів: " + textLines) : "") + ". id: " + string.Join(",", delIds.OrderBy(x => x).Select(x => x.ToString()).ToArray()));
            EditorUtility.DisplayDialog("Очищення нагород", "Видалено записів: " + delIds.Count +
                (withTexts ? ("\nВидалено рядків текстів: " + textLines) : "") +
                "\n\nНатисніть «Зберегти» у верхній панелі, а потім «Експортувати на сервер» на вкладці «Перевірка».", "OK");
        }

        void DrawList(SamTabTable table)
        {
            EditorGUILayout.BeginVertical(GUILayout.Width(300));
            search = EditorGUILayout.TextField(search, EditorStyles.toolbarSearchField);
            if (Event.current.type == EventType.Layout)
            {
                listDupIds.Clear();
                foreach (int d in DuplicateIds(table)) listDupIds.Add(d);
            }
            if (listDupIds.Count > 0)
                EditorGUILayout.HelpBox("Повторювані id: " + string.Join(", ", listDupIds.OrderBy(x => x).Take(15).Select(x => x.ToString()).ToArray()) +
                    (listDupIds.Count > 15 ? " …" : "") + ". Рядки підсвічено червоним.", MessageType.Error);
            bool rewards = tab == Tab.Rewards;
            if (rewards)
            {
                if (Event.current.type == EventType.Layout) RebuildBatchUsage();
                EditorGUILayout.BeginHorizontal();
                Rect sw = GUILayoutUtility.GetRect(12f, 12f, GUILayout.Width(12), GUILayout.Height(12));
                sw.y += 3f;
                EditorGUI.DrawRect(sw, new Color(UnusedBatchColor.r, UnusedBatchColor.g, UnusedBatchColor.b, 0.8f));
                bool only = EditorGUILayout.ToggleLeft(new GUIContent("Лише невикористані (" + batchUnusedTotal + ")",
                    "Помаранчеві рядки — набори, на які не посилається жодна активність (ActivityAwardTempl), ReturnHonor.txt чи BuyBack.txt."),
                    batchOnlyUnused);
                if (only != batchOnlyUnused) { batchOnlyUnused = only; listScroll.y = 0f; GUIUtility.ExitGUI(); }
                EditorGUILayout.EndHorizontal();
            }
            listScroll = EditorGUILayout.BeginScrollView(listScroll);
            int sel = CurSel();
            string s = search.Trim().ToLowerInvariant();
            var visible = new List<int>();
            var visibleUnused = new List<int>();
            for (int i = 0; i < table.rows.Count; i++)
            {
                if (s.Length != 0 && !RowTitle(tab, table.rows[i]).ToLowerInvariant().Contains(s)) continue;
                bool unused = rewards && IsBatchUnused(table.rows[i]);
                if (unused) visibleUnused.Add(i);
                if (rewards && batchOnlyUnused && !unused) continue;
                visible.Add(i);
            }
            const float rowH = 18f;
            if (Event.current.type == EventType.Layout)
            {
                // Claude: the visible range is fixed at Layout so Repaint draws exactly the same controls
                float viewH = Mathf.Max(100f, position.height - (rewards ? 150f : 110f) - (listDupIds.Count > 0 ? 40f : 0f));
                listScroll.y = Mathf.Clamp(listScroll.y, 0f, Mathf.Max(0f, visible.Count * rowH - viewH + 20f));
                listFirst = Mathf.Max(0, (int)(listScroll.y / rowH) - 2);
                listLast = Mathf.Min(visible.Count, listFirst + (int)(viewH / rowH) + 6);
            }
            int first = Mathf.Min(listFirst, visible.Count);
            int last = Mathf.Clamp(listLast, first, visible.Count);
            GUILayout.Space(first * rowH);
            for (int v = first; v < last; v++)
            {
                int i = visible[v];
                string title = RowTitle(tab, table.rows[i]);
                Rect r = GUILayoutUtility.GetRect(280f, rowH, GUILayout.Height(rowH));
                if (rewards && IsBatchUnused(table.rows[i])) EditorGUI.DrawRect(r, UnusedBatchColor);
                if (listDupIds.Contains(ToInt(table.rows[i][0]))) EditorGUI.DrawRect(r, DupIdColor);
                if (i == sel) EditorGUI.DrawRect(r, new Color(0.24f, 0.48f, 0.9f, 0.6f));
                if (GUI.Button(r, title, EditorStyles.label)) { SetSel(i); GUIUtility.ExitGUI(); }
            }
            GUILayout.Space((visible.Count - last) * rowH);
            EditorGUILayout.EndScrollView();
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Новий")) AddRow(table, null);
            GUI.enabled = sel >= 0 && sel < table.rows.Count;
            if (GUILayout.Button("Дублювати")) AddRow(table, table.rows[sel]);
            if (GUILayout.Button("Видалити"))
            {
                if (DeleteSelectedRow(table, sel)) GUIUtility.ExitGUI();
            }
            GUI.enabled = true;
            EditorGUILayout.EndHorizontal();
            if (rewards)
            {
                GUI.enabled = visibleUnused.Count > 0;
                if (GUILayout.Button(new GUIContent("Очистити невикористані (" + visibleUnused.Count + ")",
                    s.Length > 0 ? "Лише ті, що відповідають пошуку." : "Усі помаранчеві рядки.")))
                {
                    DeleteUnusedBatches(visibleUnused, s.Length > 0);
                    GUIUtility.ExitGUI();
                }
                GUI.enabled = true;
            }
            EditorGUILayout.EndVertical();
        }

        void AddRow(SamTabTable table, string[] source)
        {
            string[] r;
            if (source != null) r = (string[])source.Clone();
            else
            {
                r = new string[table.colCount];
                for (int c = 0; c < r.Length; c++)
                {
                    string type = table.colTypes != null && c < table.colTypes.Length ? table.colTypes[c].ToLowerInvariant() : "int";
                    r[c] = (type == "int" || type == "float") ? "0" : (table == acts ? "0" : "null");
                }
            }
            r[0] = table.NextFreeId().ToString();
            table.rows.Add(r);
            table.dirty = true;
            table.RebuildIndex();
            SetSel(table.rows.Count - 1);
            search = "";
            listScroll.y = table.rows.Count * 18f;
            GUIUtility.ExitGUI();
        }

        // ------------------------------------------------------------ field helpers
        static int ToInt(string s) { int v; return int.TryParse(s, out v) ? v : 0; }

        // Claude: a value that changes which controls are drawn must end the GUI pass right away,
        // otherwise the following controls no longer match the Layout pass ("Invalid GUILayout state").
        void CommitAndExit()
        {
            SamTabTable t = CurTable();
            t.dirty = true;
            t.RebuildIndex();
            GUIUtility.ExitGUI();
        }

        void IntField(string[] r, int c, string label, string tip = null)
        {
            r[c] = EditorGUILayout.IntField(new GUIContent(label, tip), ToInt(r[c])).ToString();
        }

        void StrField(string[] r, int c, string label, string tip = null)
        {
            r[c] = EditorGUILayout.TextField(new GUIContent(label, tip), r[c]).Replace("\t", " ");
        }

        void PopupField(string[] r, int c, string label, string[] names)
        {
            int v = ToInt(r[c]);
            if (v >= 0 && v < names.Length)
            {
                int nv = EditorGUILayout.Popup(label, v, names);
                if (nv != v) { r[c] = nv.ToString(); CommitAndExit(); }
            }
            else r[c] = EditorGUILayout.IntField(label + " (нестандартне)", v).ToString();
        }

        string Text(Dictionary<string, SamLangFile> files, string idStr)
        {
            uint id;
            if (!uint.TryParse(idStr, out id) || id == 0) return "";
            SamLangFile f;
            string t = files.TryGetValue(Lang, out f) ? f.Get(id) : null;
            if (t == null && files.TryGetValue("en", out f)) t = f.Get(id);
            return t ?? ("#" + id);
        }

        // stringID column: numeric id + editable text in the selected language
        void TextIdField(string[] r, int c, string label, Dictionary<string, SamLangFile> files)
        {
            EditorGUILayout.BeginHorizontal();
            uint id;
            bool has = uint.TryParse(r[c], out id) && id > 0;
            string idStr = EditorGUILayout.TextField(new GUIContent(label, "Номер тексту в " + Lang + "_uidata_text_*.txt"), r[c], GUILayout.Width(260));
            r[c] = idStr.Trim().Length == 0 ? "null" : idStr.Trim();
            SamLangFile f = files[Lang];
            if (has && f.Exists)
            {
                string cur = f.Get(id) ?? "";
                string nv = EditorGUILayout.TextField(cur.Replace("\\n", "\n"));
                if (nv != cur.Replace("\\n", "\n")) f.Set(id, nv);
            }
            else if (GUILayout.Button("Створити текст", GUILayout.Width(110)))
            {
                uint max = 0;
                foreach (var lf in files.Values) max = Math.Max(max, lf.MaxId());
                uint nid = max + 1;
                foreach (var lf in files.Values) if (lf.Exists) lf.Set(nid, "New text");
                r[c] = nid.ToString();
                GUI.changed = true;
            }
            EditorGUILayout.EndHorizontal();
        }

        void JumpButton(string label, Tab target, SamTabTable table, int id)
        {
            string[] row = id > 0 ? table.Get(id) : null;
            GUI.enabled = row != null;
            if (GUILayout.Button(row != null ? label : (id > 0 ? "немає " + id : "—"), GUILayout.Width(120)))
            {
                tab = target;
                search = "";
                SetSel(table.idIndex[id]);
                listScroll.y = Mathf.Max(0f, table.idIndex[id] * 18f - 100f);
                detailScroll = Vector2.zero;
                GUI.changed = false;
                GUIUtility.ExitGUI();
            }
            GUI.enabled = true;
        }

        void DrawRaw(SamTabTable table, string[] r)
        {
            EditorGUI.indentLevel++;
            for (int c = 1; c < r.Length; c++)
            {
                string tip = table.ColComment(c);
                r[c] = EditorGUILayout.TextField(new GUIContent(c + " " + table.ColName(c), tip), r[c]).Replace("\t", " ");
            }
            EditorGUI.indentLevel--;
        }

        // ------------------------------------------------------------ condition parameters
        // Claude: meaning of award_cond_param1..3 per condition, from the comment row of ActivityAwardTempl and the game code.
        class ParamSpec
        {
            public string label;
            public string hint;
            public int[] values;
            public string[] names;
            public ParamSpec(string label, string hint) { this.label = label; this.hint = hint; }
            public ParamSpec(string label, string hint, int[] values, string[] names) { this.label = label; this.hint = hint; this.values = values; this.names = names; }
        }

        static ParamSpec Unused() { return new ParamSpec("(не використовується)", "Для цієї умови параметр не потрібен, залиште 0.", new[] { 0 }, new[] { "0 не використовується" }); }
        static ParamSpec Loop() { return new ParamSpec("Повторення", "Що відбувається після останнього порогу.", new[] { 0, 1 }, new[] { "0 Один раз (без повторення)", "1 Повторюється по колу" }); }
        static ParamSpec Reset3() { return new ParamSpec("Скидання", "Коли лічильник обнуляється.", new[] { 0, 1, 2 }, new[] { "0 Не скидається", "1 Щодня", "2 Щотижня" }); }
        static ParamSpec Reset4() { return new ParamSpec("Скидання", "Коли лічильник обнуляється.", new[] { 0, 1, 2, 3 }, new[] { "0 Не скидається", "1 Щодня", "2 Щотижня", "3 Щомісяця" }); }
        static ParamSpec Rmb() { return new ParamSpec("Ціна (RMB)", "Ціна покупки в реальній валюті (RMB)."); }
        static ParamSpec Cash() { return new ParamSpec("Ціна (діаманти CASH)", "Скільки діамантів коштує покупка."); }
        static ParamSpec Mail() { return new ParamSpec("Шаблон листа id", "id шаблону листа, яким надсилається нагорода."); }
        static ParamSpec Free(string label, string hint) { return new ParamSpec(label, hint); }

        static ParamSpec[] SpecsFor(int cond)
        {
            switch (cond)
            {
                case 0: return new[] { Unused(), Unused(), Unused() };
                case 1: return new[] { new ParamSpec("Порівняння суми", "Як сума поповнення порівнюється з порогом.", new[] { 0, 1 }, new[] { "0 Більше або дорівнює", "1 Точно дорівнює" }), Mail(), Unused() };
                case 2: return new[] { Reset3(), Unused(), Unused() };
                case 3: return new[] { Unused(), Unused(), Unused() };
                case 4: return new[] { Loop(), Unused(), Unused() };
                case 5: return new[] { Loop(), Rmb(), Unused() };
                case 6: return new[] { Loop(), Cash(), Unused() };
                case 7: return new[] { Loop(), Unused(), Unused() };
                case 8: return new[] { Loop(), Rmb(), Unused() };
                case 9: return new[] { Loop(), Cash(), Unused() };
                case 10: return new[] { Reset3(), Unused(), Unused() };
                case 11: return new[] { new ParamSpec("Ліміт покупок", "Скільки разів можна купити.", new[] { 0, 1 }, new[] { "0 Один раз", "1 Без обмежень (нагорода листом)" }), Mail(), Unused() };
                case 12: return new[] { new ParamSpec("Тип карти", "Яка карта дає щоденну нагороду.", new[] { 0, 1, 2, 3, 4, 5 }, new[] { "0 Місячна", "1 Тижнева", "2 Срібна місячна", "3 Золота місячна", "4 Діамантова місячна", "5 Довічна" }), Unused(), Unused() };
                case 13: return new[] { Free("Наступна активність id", "Необов'язково: id активності-продовження. 0 = немає."), Unused(), Unused() };
                case 14: return new[] { Free("Параметр 1", "Зазвичай 0."), Rmb(), Unused() };
                case 15: return new[] { Free("Параметр 1", "Зазвичай 0."), Cash(), Unused() };
                case 18: return new[] { Free("Ціна дозапису (діаманти)", "Скільки діамантів коштує пропущений день."), Free("Активність накопичення id", "id активності накопичувального входу (кнопка → нижче). 0 = немає."), Free("Активність накопичення 2 id", "Друга активність накопичення. 0 = немає.") };
                case 20: return new[] { Reset3(), Unused(), Unused() };
                case 21: return new[] { Reset3(), Unused(), Unused() };
                case 22: return new[] { Reset4(), new ParamSpec("Валюта", "Чим можна платити.", new[] { 0, 1 }, new[] { "0 Золоті або сині діаманти", "1 Лише золоті діаманти" }), Unused() };
                case 23: return new[] { Reset4(), new ParamSpec("Валюта", "Чим можна платити.", new[] { 0, 1, 2, 3 }, new[] { "0 Золоті або сині діаманти", "1 Золоті діаманти", "2 Лише сині діаманти", "3 Предмет (id у параметрі 3)" }), Free("Предмет id", "Лише коли валюта = 3 (предмет).") };
                case 24: return new[] { Free("Рівень", "Рівень для набору викупу при відкритті сервера."), Unused(), Unused() };
                case 25: return new[] { Loop(), Unused(), Unused() };
                case 29: return new[] { Mail(), Unused(), Unused() };
                case 30: return new[] { Mail(), Unused(), Unused() };
                default: return new[] { Free("Параметр 1", "Значення для цієї умови не описане в таблиці."), Free("Параметр 2", ""), Free("Параметр 3", "") };
            }
        }

        void ParamField(string[] r, int c, int cond, int k)
        {
            ParamSpec sp = SpecsFor(cond)[k];
            int v = ToInt(r[c]);
            var gc = new GUIContent((k + 1) + ". " + sp.label, sp.hint);
            if (sp.values != null && Array.IndexOf(sp.values, v) >= 0)
            {
                int nv = EditorGUILayout.IntPopup(gc, v, sp.names.Select(n => new GUIContent(n)).ToArray(), sp.values);
                if (nv != v) { r[c] = nv.ToString(); CommitAndExit(); }
            }
            else if (sp.values != null)
                r[c] = EditorGUILayout.IntField(new GUIContent(gc.text + " (нестандартне: " + v + ")", sp.hint), v).ToString();
            else
                r[c] = EditorGUILayout.IntField(gc, v).ToString();
            EditorGUILayout.LabelField(" ", sp.hint ?? "", EditorStyles.miniLabel);
        }

        // ------------------------------------------------------------ activities
        void DrawActivity(string[] r)
        {
            EditorGUILayout.LabelField("Активність " + r[0], EditorStyles.boldLabel);
            IntField(r, 0, "id");
            StrField(r, A_NAME, "Назва (службова)");
            IntField(r, 2, "Версія (для сервера)");
            IntField(r, 3, "Попередня активність id");
            StrField(r, 4, "Невидима на серверах", "Список id серверів через кому, 0 = немає");
            PopupField(r, 5, "Видимість серверів", VisibleServerNames);
            PopupField(r, 6, "Видимість гравців", VisibleRoleNames);

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Час", EditorStyles.boldLabel);
            PopupField(r, A_OPENTYPE, "Тип часу", OpenTypeNames);
            int ot = ToInt(r[A_OPENTYPE]);
            if (ot == 1)
            {
                DateField(r, A_BEGIN, "Початок");
                DateField(r, A_END, "Кінець");
            }
            else
            {
                StrField(r, A_BEGIN, "Початок (сирий)");
                StrField(r, A_END, "Кінець (сирий)");
            }
            IntField(r, A_DELAY, "Затримка відкриття (год)");
            IntField(r, A_PERIOD, "Тривалість (год)", "Включно із затримкою; 0 = без обмеження");

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Умова видачі", EditorStyles.boldLabel);
            PopupField(r, A_COND, "Умова", CondNames);
            int condNow = ToInt(r[A_COND]);
            ParamField(r, A_P1, condNow, 0);
            ParamField(r, A_P2, condNow, 1);
            ParamField(r, A_P3, condNow, 2);
            int cond = ToInt(r[A_COND]);
            if (cond == 18)
            {
                EditorGUILayout.BeginHorizontal();
                GUILayout.Label("Sign-in: параметр 2/3 = id активностей накопичення");
                JumpButton("→ активність " + r[A_P2], Tab.Activities, acts, ToInt(r[A_P2]));
                JumpButton("→ активність " + r[A_P3], Tab.Activities, acts, ToInt(r[A_P3]));
                EditorGUILayout.EndHorizontal();
            }

            EditorGUILayout.Space();
            DrawTiers(r);

            EditorGUILayout.Space();
            int id = ToInt(r[0]);
            if (Event.current.type == EventType.Layout)
            {
                layoutUsers = welfare.rows.Where(w => ToInt(w[W_TYPE]) == 0 && ToInt(w[W_ACTIVE]) == id).ToList();
                layoutPushUsers = push != null && push.loadError == null
                    ? push.rows.Where(p => p.Length > P_LIMITPARAM && ToInt(p[P_LIMITTYPE]) == 3 && ToInt(p[P_LIMITPARAM]) == id).ToList()
                    : new List<string[]>();
            }
            var users = layoutUsers;
            EditorGUILayout.LabelField("Використовується у Welfare: " + (users.Count == 0 ? "ніде" : ""), EditorStyles.boldLabel);
            foreach (var w in users)
            {
                EditorGUILayout.BeginHorizontal();
                GUILayout.Label(RowTitle(Tab.Welfare, w));
                JumpButton("→ welfare " + w[0], Tab.Welfare, welfare, ToInt(w[0]));
                EditorGUILayout.EndHorizontal();
            }

            EditorGUILayout.Space();
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Спливаючі повідомлення (PreviewPush): " + (layoutPushUsers.Count == 0 ? "немає" : layoutPushUsers.Count.ToString()), EditorStyles.boldLabel);
            if (push != null && push.loadError == null && GUILayout.Button("Автостворити спливаюче (PreviewPush)", GUILayout.Width(250)))
            {
                int newId = CreatePushForActivity(r);
                tab = Tab.Popups;
                search = "";
                SetSel(push.idIndex[newId]);
                listScroll.y = Mathf.Max(0f, push.idIndex[newId] * 18f - 100f);
                detailScroll = Vector2.zero;
                GUIUtility.ExitGUI();
            }
            EditorGUILayout.EndHorizontal();
            foreach (var p in layoutPushUsers)
            {
                EditorGUILayout.BeginHorizontal();
                GUILayout.Label(RowTitle(Tab.Popups, p));
                JumpButton("→ popup " + p[0], Tab.Popups, push, ToInt(p[0]));
                EditorGUILayout.EndHorizontal();
            }
        }

        void DateField(string[] r, int c, string label)
        {
            EditorGUILayout.BeginHorizontal();
            r[c] = EditorGUILayout.TextField(new GUIContent(label, "Формат: 2026/11/04-05:00:00"), r[c]).Trim();
            DateTime dt;
            bool ok = DateTime.TryParseExact(r[c], new[] { "yyyy/MM/dd-HH:mm:ss", "yyyy/M/d-H:mm:ss" },
                System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out dt);
            GUILayout.Label(ok ? (dt < DateTime.Now && c == A_END ? "минуло" : "ок") : "невірний формат", GUILayout.Width(110));
            if (GUILayout.Button("+1 рік", GUILayout.Width(60)) && ok) { r[c] = dt.AddYears(1).ToString("yyyy/MM/dd-HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture); GUI.FocusControl(null); GUI.changed = true; }
            EditorGUILayout.EndHorizontal();
        }

        void DrawTiers(string[] r)
        {
            EditorGUILayout.LabelField("Пороги і нагороди", EditorStyles.boldLabel);
            var lists = new List<string>[10];
            for (int k = 0; k < 10; k++) lists[k] = r[A_LIST0 + k].Split(',').ToList();
            int n = lists[0].Count;
            var inTable = new bool[10];
            for (int k = 0; k < 10; k++) inTable[k] = lists[k].Count == n;

            EditorGUILayout.BeginHorizontal();
            GUILayout.Label("#", GUILayout.Width(24));
            for (int k = 0; k < 10; k++) if (inTable[k]) GUILayout.Label(new GUIContent(ListLabels[k], acts.ColName(A_LIST0 + k)), GUILayout.Width(k == 1 ? 150 : 75));
            EditorGUILayout.EndHorizontal();

            int removeAt = -1;
            for (int i = 0; i < n; i++)
            {
                EditorGUILayout.BeginHorizontal();
                GUILayout.Label((i + 1).ToString(), GUILayout.Width(24));
                for (int k = 0; k < 10; k++)
                {
                    if (!inTable[k]) continue;
                    if (k == 1)
                    {
                        lists[k][i] = EditorGUILayout.TextField(lists[k][i], GUILayout.Width(70)).Trim();
                        int bid = ToInt(lists[k][i]);
                        JumpButton("→ нагорода", Tab.Rewards, batch, bid);
                    }
                    else lists[k][i] = EditorGUILayout.TextField(lists[k][i], GUILayout.Width(75)).Trim();
                }
                if (GUILayout.Button("−", GUILayout.Width(22)) && n > 1) removeAt = i;
                EditorGUILayout.EndHorizontal();
            }
            bool structural = false;
            if (removeAt >= 0)
            {
                for (int k = 0; k < 10; k++) if (inTable[k]) lists[k].RemoveAt(removeAt);
                structural = true;
            }
            if (GUILayout.Button("+ поріг", GUILayout.Width(100)))
            {
                for (int k = 0; k < 10; k++) if (inTable[k]) lists[k].Add(k == 0 ? (ToInt(lists[0][lists[0].Count - 1]) + 1).ToString() : "0");
                structural = true;
            }
            if (structural)
            {
                for (int k = 0; k < 10; k++) if (inTable[k]) r[A_LIST0 + k] = string.Join(",", lists[k].ToArray());
                CommitAndExit();
            }
            for (int k = 0; k < 10; k++)
            {
                if (inTable[k]) r[A_LIST0 + k] = string.Join(",", lists[k].Select(x => x.Replace(",", "").Replace("\t", "")).ToArray());
                else StrField(r, A_LIST0 + k, ListLabels[k] + " (інша довжина, сирий список)");
            }
        }

        // ------------------------------------------------------------ batch award
        void DrawBatch(string[] r)
        {
            EditorGUILayout.LabelField("Набір нагород " + r[0], EditorStyles.boldLabel);
            IntField(r, 0, "id");
            TextIdField(r, B_NAME, "Назва (текст)", langBatch);
            IntField(r, B_ICON, "Іконка id");
            if (r.Length > B_DESC) StrField(r, B_DESC, "Примітка (лише клієнт)");

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Предмети (id: -3 досвід, -2 золото, -1 сині діаманти)", EditorStyles.boldLabel);
            EditorGUILayout.BeginHorizontal();
            GUILayout.Label("#", GUILayout.Width(24)); GUILayout.Label("Предмет id", GUILayout.Width(100));
            GUILayout.Label("Кількість", GUILayout.Width(100)); GUILayout.Label("Клас", GUILayout.Width(120));
            EditorGUILayout.EndHorizontal();
            if (Event.current.type == EventType.Layout)
            {
                int lastUsed = -1;
                for (int s = 0; s < B_SLOTS; s++) if (ToInt(r[B_FIRST + s * 3]) != 0) lastUsed = s;
                batchSlotsShown = Math.Min(lastUsed + 2, B_SLOTS);
            }
            for (int s = 0; s < batchSlotsShown; s++)
            {
                int c = B_FIRST + s * 3;
                EditorGUILayout.BeginHorizontal();
                GUILayout.Label((s + 1).ToString(), GUILayout.Width(24));
                r[c] = EditorGUILayout.IntField(ToInt(r[c]), GUILayout.Width(100)).ToString();
                r[c + 1] = EditorGUILayout.IntField(ToInt(r[c + 1]), GUILayout.Width(100)).ToString();
                int p = ToInt(r[c + 2]);
                r[c + 2] = (p >= 0 && p < ProfNames.Length ? EditorGUILayout.Popup(p, ProfNames, GUILayout.Width(120)) : EditorGUILayout.IntField(p, GUILayout.Width(120))).ToString();
                if (GUILayout.Button("−", GUILayout.Width(22)))
                {
                    // shift following slots up
                    for (int t = s; t < B_SLOTS - 1; t++)
                        for (int q = 0; q < 3; q++) r[B_FIRST + t * 3 + q] = r[B_FIRST + (t + 1) * 3 + q];
                    for (int q = 0; q < 3; q++) r[B_FIRST + (B_SLOTS - 1) * 3 + q] = "0";
                    CommitAndExit();
                }
                EditorGUILayout.EndHorizontal();
            }

            EditorGUILayout.Space();
            int id = ToInt(r[0]);
            if (Event.current.type == EventType.Layout)
                layoutUsers = acts.rows.Where(a => a[A_LIST0 + 1].Split(',').Any(x => ToInt(x) == id)).ToList();
            var users = layoutUsers;
            EditorGUILayout.LabelField("Використовується в активностях: " + (users.Count == 0 ? "ніде" : ""), EditorStyles.boldLabel);
            foreach (var a in users.Take(30))
            {
                EditorGUILayout.BeginHorizontal();
                GUILayout.Label(RowTitle(Tab.Activities, a));
                JumpButton("→ активність " + a[0], Tab.Activities, acts, ToInt(a[0]));
                EditorGUILayout.EndHorizontal();
            }
            if (users.Count > 30) GUILayout.Label("… і ще " + (users.Count - 30));
            string extra;
            if (batchExtraRefs.TryGetValue(id, out extra))
                EditorGUILayout.HelpBox("Також використовується: " + extra, MessageType.Info);
            else if (users.Count == 0)
                EditorGUILayout.HelpBox("Цей набір ніде не використовується (рядок підсвічено в списку).", MessageType.Warning);
        }

        // ------------------------------------------------------------ welfare
        void DrawWelfare(string[] r)
        {
            EditorGUILayout.LabelField("Welfare " + r[0], EditorStyles.boldLabel);
            IntField(r, 0, "id");
            PopupField(r, W_SHOWTYPE, "Тип показу", ShowTypeNames);
            PopupField(r, W_TYPE, "Тип welfare", WelfareTypeNames);
            EditorGUILayout.BeginHorizontal();
            IntField(r, W_ACTIVE, "Активність id", "Для типу 0 — id з ActivityAwardTempl; <0 — не пов'язано з активністю");
            JumpButton("→ активність", Tab.Activities, acts, ToInt(r[W_TYPE]) == 0 ? ToInt(r[W_ACTIVE]) : 0);
            EditorGUILayout.EndHorizontal();
            EditorGUILayout.LabelField(" ", ToInt(r[W_TYPE]) == 0 && ToInt(r[W_ACTIVE]) == 0 ? "Тип 0 з активністю 0: гра цей запис пропускає." : "", EditorStyles.miniBoldLabel);
            PopupField(r, W_RESTRAINT, "Видимість на серверах", RestraintNames);

            for (int c = 1; c < r.Length; c++)
            {
                if (c == W_SHOWTYPE || c == W_TYPE || c == W_ACTIVE || c == W_RESTRAINT) continue;
                string label;
                if (!WelfareLabels.TryGetValue(c, out label)) label = welfare.ColName(c);
                string hint;
                WelfareHints.TryGetValue(c, out hint);
                if (c == W_POP - 1 || c == W_POP) { PopupField(r, c, label, c == W_POP - 1 ? new[] { "0 Не ховати", "1 Сховати" } : new[] { "0 Не показувати", "1 Показати" }); continue; }
                string type = welfare.colTypes != null && c < welfare.colTypes.Length ? welfare.colTypes[c] : "";
                if (type == "stringID") TextIdField(r, c, label, langWelfare);
                else if (type == "int") IntField(r, c, label, hint);
                else StrField(r, c, label, hint);
                if (c == W_BG || c == W_POPBG) DrawTextureStatus(r[c], c == W_POPBG);
            }
        }

        // ------------------------------------------------------------ popups (PreviewPush.txt + Welfare login popups)
        string ResolveTextureDiskPath(string assetRef, string langPrefix)
        {
            if (string.IsNullOrEmpty(assetRef) || assetRef == "null" || assetRef == "0") return null;
            string rel = assetRef.Replace('&', '/');
            int slash = rel.LastIndexOf('/');
            if (slash < 0) return null;
            string dir = Path.Combine(Application.dataPath, "bundleresources/" + rel.Substring(0, slash)).ToLowerInvariant();
            string file = rel.Substring(slash + 1);
            if (!string.IsNullOrEmpty(langPrefix)) file = langPrefix + "_" + file;
            string png = Path.Combine(dir, file + ".png");
            return File.Exists(png) ? png : null;
        }

        void DrawTextureStatus(string texRef, bool expectWideBanner)
        {
            if (string.IsNullOrEmpty(texRef) || texRef == "null" || texRef == "0") return;
            string forLang = ResolveTextureDiskPath(texRef, Lang);
            string forBase = ResolveTextureDiskPath(texRef, null);
            string found = forLang ?? forBase;
            if (found == null)
            {
                EditorGUILayout.HelpBox("Не знайдено PNG для мови '" + Lang + "' і базового файлу без префікса: " + texRef, MessageType.Warning);
                return;
            }
            string note = forLang != null ? ("Файл (" + Lang + "): " + Path.GetFileName(forLang)) : ("Базовий файл: " + Path.GetFileName(forBase) + " (немає " + Lang + "_)");
            if (expectWideBanner && forLang == null) note += " | Рекомендовано 1024x512.";
            EditorGUILayout.LabelField(" ", note, EditorStyles.miniLabel);
        }

        static uint AllocNextLangId(Dictionary<string, SamLangFile> files, string fallbackText)
        {
            uint max = 0;
            foreach (var lf in files.Values) max = Math.Max(max, lf.MaxId());
            uint nid = max + 1;
            foreach (var lf in files.Values)
                if (lf.Exists) lf.Set(nid, fallbackText);
            return nid;
        }

        int CreatePushForActivity(string[] actRow)
        {
            int actId = ToInt(actRow[0]);
            var r = new string[push.colCount];
            for (int c = 0; c < r.Length; c++)
            {
                string type = push.colTypes != null && c < push.colTypes.Length ? push.colTypes[c].ToLowerInvariant() : "int";
                r[c] = type == "int" || type == "float" ? "0" : "null";
            }

            int newId = push.NextFreeId();
            r[0] = newId.ToString();

            // Copy localized title/desc from linked Welfare when available, else use Activity name.
            string[] linkedW = welfare != null && welfare.loadError == null
                ? welfare.rows.FirstOrDefault(w => ToInt(w[W_TYPE]) == 0 && ToInt(w[W_ACTIVE]) == actId)
                : null;
            string actName = actRow[A_NAME];

            uint titleId = AllocNextLangId(langText, actName);
            uint descId = AllocNextLangId(langText, actName);
            foreach (var l in Langs)
            {
                SamLangFile lf;
                if (!langText.TryGetValue(l, out lf) || !lf.Exists) continue;
                string titleVal = null;
                string descVal = null;
                if (linkedW != null)
                {
                    uint wTitle1, wTitle2, wDesc1;
                    SamLangFile wf;
                    if (langWelfare.TryGetValue(l, out wf) && wf.Exists)
                    {
                        if (uint.TryParse(linkedW[2], out wTitle1) && wTitle1 > 0) titleVal = wf.Get(wTitle1);
                        if (string.IsNullOrEmpty(titleVal) && uint.TryParse(linkedW[3], out wTitle2) && wTitle2 > 0) titleVal = wf.Get(wTitle2);
                        if (uint.TryParse(linkedW[13], out wDesc1) && wDesc1 > 0) descVal = wf.Get(wDesc1);
                    }
                }
                if (!string.IsNullOrEmpty(titleVal)) lf.Set(titleId, titleVal);
                if (!string.IsNullOrEmpty(descVal)) lf.Set(descId, descVal);
            }
            r[P_TITLE] = titleId.ToString();
            r[P_DESC] = descId.ToString();

            // Background banner (DlgPreviewPush BgTex is 1024x512).
            string chosenBg = popupCreateBgPath;
            if (linkedW != null)
            {
                string wPopBg = linkedW[W_POPBG];
                if (!string.IsNullOrEmpty(wPopBg) && wPopBg != "null" && wPopBg != "0") chosenBg = wPopBg;
            }
            r[P_BG] = string.IsNullOrEmpty(chosenBg) ? "Interface&Atlas&Textures&Texture_Welfare&welfare_push_11" : chosenBg;

            r[P_SHOWTIME] = "0";
            r[P_TIMEDESC] = "null";
            r[P_SHOWCOUNTDOWN] = "0";
            r[P_COUNTDOWNDESC] = "null";

            SyncPopupDatesFromActivity(r, actRow);

            r[P_OPERATE] = "0";
            int maxLayer = push.rows.Count == 0 ? 0 : push.rows.Max(x => ToInt(x[P_LAYER]));
            r[P_LAYER] = (maxLayer + 1).ToString();
            r[P_PRIORITY] = "0";
            r[P_TRIGGERTYPE] = "0";
            r[P_TRIGGERPARAM] = "0";
            r[P_LIMITTYPE] = "3";
            r[P_LIMITPARAM] = actId.ToString();
            r[P_LIMITTHRESHOLD] = "0";

            push.rows.Add(r);
            push.dirty = true;
            push.RebuildIndex();
            return newId;
        }

        void SyncPopupDatesFromActivity(string[] p, string[] a)
        {
            int ot = ToInt(a[A_OPENTYPE]);
            p[P_TIMETYPE] = ot.ToString();
            if (ot == 1)
            {
                p[P_BEGIN] = a[A_BEGIN];
                p[P_END] = a[A_END];
                p[P_DELAY] = "0";
                p[P_PERIOD] = "0";
            }
            else
            {
                p[P_BEGIN] = "0";
                p[P_END] = "0";
                int delayH = ToInt(a[A_DELAY]);
                int periodH = ToInt(a[A_PERIOD]);
                p[P_DELAY] = (delayH > 0 ? Math.Max(1, Mathf.RoundToInt(delayH / 24f)) : 0).ToString();
                p[P_PERIOD] = (periodH > 0 ? Math.Max(1, Mathf.RoundToInt(periodH / 24f)) : 0).ToString();
            }
        }

        void DrawPopupQuickCreate()
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("Автостворення спливаючого повідомлення для події", EditorStyles.boldLabel);

            EditorGUILayout.BeginHorizontal();
            popupTargetActId = EditorGUILayout.IntField("Подія (Activity id)", popupTargetActId, GUILayout.Width(260));
            if (selActs >= 0 && selActs < acts.rows.Count)
            {
                int curAct = ToInt(acts.rows[selActs][0]);
                if (GUILayout.Button("Взяти обрану в «Активностях» (#" + curAct + ")", GUILayout.Width(240)))
                    popupTargetActId = curAct;
            }
            JumpButton("→ активність", Tab.Activities, acts, popupTargetActId);
            EditorGUILayout.EndHorizontal();

            string[] actRow = popupTargetActId > 0 ? acts.Get(popupTargetActId) : null;
            if (actRow == null)
            {
                EditorGUILayout.HelpBox("Вкажіть коректний ID події з ActivityAwardTempl (або оберіть подію у вкладці «Активності» та натисніть «Автостворити спливаюче»).", MessageType.Info);
            }
            else
            {
                string[] linkedW = welfare != null && welfare.loadError == null
                    ? welfare.rows.FirstOrDefault(w => ToInt(w[W_TYPE]) == 0 && ToInt(w[W_ACTIVE]) == popupTargetActId)
                    : null;
                string timeInfo = ToInt(actRow[A_OPENTYPE]) == 1 ? (actRow[A_BEGIN] + " → " + actRow[A_END]) : OpenTypeNames[Mathf.Clamp(ToInt(actRow[A_OPENTYPE]), 0, OpenTypeNames.Length - 1)];
                EditorGUILayout.LabelField("Подія: " + actRow[0] + "  " + actRow[A_NAME] + "  |  " + timeInfo +
                    (linkedW != null ? ("  |  Welfare #" + linkedW[0] + " (pop=" + linkedW[W_POP] + ")") : "  |  без запису у Welfare"));

                popupCreateBgPath = EditorGUILayout.TextField("Банер за замовчуванням", popupCreateBgPath).Replace("\t", " ");
                EditorGUILayout.BeginHorizontal();
                if (GUILayout.Button("Створити в PreviewPush.txt (DlgPreviewPush)", GUILayout.Height(24)))
                {
                    int newId = CreatePushForActivity(actRow);
                    search = "";
                    SetSel(push.idIndex[newId]);
                    listScroll.y = Mathf.Max(0f, push.idIndex[newId] * 18f - 100f);
                    GUIUtility.ExitGUI();
                }
                GUI.enabled = linkedW != null;
                if (GUILayout.Button(linkedW != null ? ("Увімкнути показ у Welfare #" + linkedW[0] + " (DlgWelfarePackage)") : "Немає запису в Welfare.txt", GUILayout.Height(24)))
                {
                    linkedW[W_POP] = "1";
                    if (string.IsNullOrEmpty(linkedW[W_POPBG]) || linkedW[W_POPBG] == "null" || linkedW[W_POPBG] == "0")
                        linkedW[W_POPBG] = popupCreateBgPath;
                    welfare.dirty = true;
                    welfare.RebuildIndex();
                    tab = Tab.Welfare;
                    search = "";
                    SetSel(welfare.idIndex[ToInt(linkedW[0])]);
                    GUIUtility.ExitGUI();
                }
                GUI.enabled = true;
                EditorGUILayout.EndHorizontal();
            }

            var wPops = welfare != null && welfare.loadError == null
                ? welfare.rows.Where(w => ToInt(w[W_POP]) == 1).ToList()
                : new List<string[]>();
            popupShowWelfareLogin = EditorGUILayout.Foldout(popupShowWelfareLogin, "Активні в Welfare при вході (pop_if_login_role = 1): " + wPops.Count);
            if (popupShowWelfareLogin)
            {
                foreach (var w in wPops)
                {
                    EditorGUILayout.BeginHorizontal();
                    EditorGUILayout.LabelField("Welfare #" + w[0] + "  [act:" + w[W_ACTIVE] + "]  " + Text(langWelfare, w[2]) + "  |  pop_bg: " + w[W_POPBG], EditorStyles.miniLabel);
                    JumpButton("→ welfare " + w[0], Tab.Welfare, welfare, ToInt(w[0]));
                    EditorGUILayout.EndHorizontal();
                }
            }
            EditorGUILayout.EndVertical();
            EditorGUILayout.Space();
        }

        void DrawPopup(string[] r)
        {
            EditorGUILayout.LabelField("Спливаюче повідомлення (PreviewPush) " + r[0], EditorStyles.boldLabel);
            IntField(r, 0, "id");
            TextIdField(r, P_TITLE, "Заголовок (текст)", langText);
            StrField(r, P_BG, "Шлях до банера (bgPath)", "Шлях від Assets/bundleresources/ з & замість / (рекомендовано 1024x512).");
            DrawTextureStatus(r[P_BG], true);
            TextIdField(r, P_DESC, "Опис (текст)", langText);

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Відображення часу та лічильника", EditorStyles.boldLabel);
            PopupField(r, P_SHOWTIME, "Показувати текст часу", new[] { "0 Ні", "1 Так" });
            TextIdField(r, P_TIMEDESC, "Текст часу (timeDesc)", langText);
            PopupField(r, P_SHOWCOUNTDOWN, "Показувати зворотний відлік", new[] { "0 Ні", "1 Так" });
            TextIdField(r, P_COUNTDOWNDESC, "Текст відліку ({0} = днів)", langText);

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Розклад показу (delay/period у ДНЯХ)", EditorStyles.boldLabel);
            PopupField(r, P_TIMETYPE, "Тип часу", OpenTypeNames);
            if (ToInt(r[P_TIMETYPE]) == 1)
            {
                DateField(r, P_BEGIN, "Початок");
                DateField(r, P_END, "Кінець");
            }
            else
            {
                StrField(r, P_BEGIN, "Початок (сирий)");
                StrField(r, P_END, "Кінець (сирий)");
            }
            IntField(r, P_DELAY, "Затримка (днів)");
            IntField(r, P_PERIOD, "Тривалість (днів)", "0 = постійно");

            int limActId = ToInt(r[P_LIMITTYPE]) == 3 ? ToInt(r[P_LIMITPARAM]) : 0;
            string[] limAct = limActId > 0 ? acts.Get(limActId) : null;
            if (limAct != null && GUILayout.Button("Синхронізувати розклад із події #" + limActId + " (" + limAct[A_NAME] + ")", GUILayout.Width(360)))
            {
                SyncPopupDatesFromActivity(r, limAct);
                CommitAndExit();
            }

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Тригер, умова показу та порядок", EditorStyles.boldLabel);
            PopupField(r, P_TRIGGERTYPE, "Тригер показу", PushTriggerNames);
            IntField(r, P_TRIGGERPARAM, "Параметр тригера", "Для рівня = рівень; для завдання = ID завдання; при вході = 0.");
            PopupField(r, P_LIMITTYPE, "Обмеження показу", PushLimitNames);
            EditorGUILayout.BeginHorizontal();
            IntField(r, P_LIMITPARAM, "Параметр обмеження (Activity id)", "Для типу 3 = id з ActivityAwardTempl.txt.");
            JumpButton("→ активність", Tab.Activities, acts, ToInt(r[P_LIMITTYPE]) == 3 ? ToInt(r[P_LIMITPARAM]) : 0);
            EditorGUILayout.EndHorizontal();
            IntField(r, P_LIMITTHRESHOLD, "Поріг обмеження (limitThreshold)", "0 = будь-яка нагорода; >0 = N-й поріг ще не отриманий.");
            IntField(r, P_OPERATE, "LinkOperateID (кнопка переходу)", "0 = без переходу.");
            IntField(r, P_LAYER, "Шар (layer)", "Група/черга показу; різна цифра — окреме вікно.");
            StrField(r, P_PRIORITY, "Пріоритет у шарі (float)");
        }

        // ------------------------------------------------------------ next week planner
        static DateTime NextMonday(DateTime from)
        {
            int days = ((int)DayOfWeek.Monday - (int)from.DayOfWeek + 7) % 7;
            if (days == 0) days = 7;
            return from.Date.AddDays(days);
        }

        static DateTime WeekMonday(DateTime dt)
        {
            int offset = ((int)dt.DayOfWeek + 6) % 7;
            return dt.Date.AddDays(-offset);
        }

        static bool TryParseActDate(string s, out DateTime dt)
        {
            return DateTime.TryParseExact((s ?? "").Trim(), new[] { "yyyy/MM/dd-HH:mm:ss", "yyyy/M/d-H:mm:ss" },
                System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out dt);
        }

        static bool TryParseDateOnly(string s, out DateTime dt)
        {
            return DateTime.TryParseExact((s ?? "").Trim(), new[] { "yyyy/MM/dd", "yyyy/M/d" },
                System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out dt);
        }

        static bool TryParseTimeOfDay(string s, out TimeSpan ts)
        {
            return TimeSpan.TryParseExact((s ?? "").Trim(), new[] { @"hh\:mm\:ss", @"h\:mm\:ss", @"hh\:mm", @"h\:mm" },
                System.Globalization.CultureInfo.InvariantCulture, out ts);
        }

        static string UpdateNameWithDate(string oldName, DateTime begin)
        {
            string tag = "(" + begin.ToString("yyyy/MM/dd", System.Globalization.CultureInfo.InvariantCulture) + ")";
            if (Regex.IsMatch(oldName ?? "", @"\(\s*\d{4}(?:/\d{1,2}/\d{1,2})?\s*\)"))
                return Regex.Replace(oldName, @"\(\s*\d{4}(?:/\d{1,2}/\d{1,2})?\s*\)", tag);
            return string.IsNullOrEmpty(oldName) ? tag : (oldName + " " + tag);
        }

        void ComputeNextWeekRange(string[] r, WeekScheduleMode mode, DateTime targetMonday, TimeSpan defaultTime, out DateTime begin, out DateTime end)
        {
            if (mode == WeekScheduleMode.FullWeek)
            {
                begin = targetMonday.Date.Add(defaultTime);
                end = begin.AddDays(7);
                return;
            }
            if (mode >= WeekScheduleMode.Day1Mon && mode <= WeekScheduleMode.Day7Sun)
            {
                int dayIdx = (int)mode - (int)WeekScheduleMode.Day1Mon;
                begin = targetMonday.Date.AddDays(dayIdx).Add(defaultTime);
                end = begin.AddDays(1);
                return;
            }

            DateTime srcBegin, srcEnd;
            if (ToInt(r[A_OPENTYPE]) == 1 && TryParseActDate(r[A_BEGIN], out srcBegin) && TryParseActDate(r[A_END], out srcEnd) && srcEnd > srcBegin)
            {
                int dayOffset = ((int)srcBegin.DayOfWeek + 6) % 7;
                TimeSpan dur = srcEnd - srcBegin;
                begin = targetMonday.Date.AddDays(dayOffset).Add(srcBegin.TimeOfDay);
                end = begin + dur;
                return;
            }

            Match m = Regex.Match(r[A_NAME] ?? "", @"\bDay([1-7])\b", RegexOptions.IgnoreCase);
            if (m.Success)
            {
                int dayIdx = int.Parse(m.Groups[1].Value) - 1;
                begin = targetMonday.Date.AddDays(dayIdx).Add(defaultTime);
                end = begin.AddDays(1);
                return;
            }

            begin = targetMonday.Date.Add(defaultTime);
            end = begin.AddDays(7);
        }

        void SelectLatestDay1To7()
        {
            nextWeekSelected.Clear();
            var found = new Dictionary<int, int>();
            for (int i = acts.rows.Count - 1; i >= 0; i--)
            {
                string[] r = acts.rows[i];
                Match m = Regex.Match(r[A_NAME] ?? "", @"^Day([1-7])\b", RegexOptions.IgnoreCase);
                if (!m.Success) continue;
                int day = int.Parse(m.Groups[1].Value);
                if (!found.ContainsKey(day)) found[day] = ToInt(r[0]);
                if (found.Count == 7) break;
            }
            foreach (var kv in found)
                nextWeekSelected[kv.Value] = WeekScheduleMode.AutoFromSource;
            nextWeekStatusMsg = "Обрано останні Day1–Day7 (" + found.Count + " шт.).";
        }

        void SelectLatestWeekAll()
        {
            nextWeekSelected.Clear();
            DateTime latestMonday = DateTime.MinValue;
            for (int i = acts.rows.Count - 1; i >= 0; i--)
            {
                string[] r = acts.rows[i];
                DateTime b, e;
                if (ToInt(r[A_OPENTYPE]) != 1 || !TryParseActDate(r[A_BEGIN], out b) || !TryParseActDate(r[A_END], out e)) continue;
                TimeSpan dur = e - b;
                if (dur <= TimeSpan.Zero || dur > TimeSpan.FromDays(7.5)) continue;
                DateTime mon = WeekMonday(b);
                if (mon > latestMonday) latestMonday = mon;
            }
            if (latestMonday == DateTime.MinValue)
            {
                nextWeekStatusMsg = "Не знайдено жодного тижневого блоку з фіксованими датами.";
                return;
            }
            DateTime weekEnd = latestMonday.AddDays(7);
            for (int i = 0; i < acts.rows.Count; i++)
            {
                string[] r = acts.rows[i];
                DateTime b, e;
                if (ToInt(r[A_OPENTYPE]) != 1 || !TryParseActDate(r[A_BEGIN], out b) || !TryParseActDate(r[A_END], out e)) continue;
                TimeSpan dur = e - b;
                if (dur <= TimeSpan.Zero || dur > TimeSpan.FromDays(7.5)) continue;
                if (b >= latestMonday && b < weekEnd)
                    nextWeekSelected[ToInt(r[0])] = WeekScheduleMode.AutoFromSource;
            }
            nextWeekStatusMsg = "Обрано події за останній тиждень від " + latestMonday.ToString("yyyy/MM/dd", System.Globalization.CultureInfo.InvariantCulture) + " (" + nextWeekSelected.Count + " шт.).";
        }

        string FindDuplicateActivityNote(string[] srcRow, string beginStr, string endStr)
        {
            for (int i = 0; i < acts.rows.Count; i++)
            {
                string[] r = acts.rows[i];
                if (ToInt(r[A_OPENTYPE]) == 1 && r[A_BEGIN] == beginStr && r[A_END] == endStr &&
                    r[A_COND] == srcRow[A_COND] && r[A_LIST0] == srcRow[A_LIST0] && r[A_LIST0 + 1] == srcRow[A_LIST0 + 1])
                    return "вже є схожа (#" + r[0] + ")";
            }
            return null;
        }

        void CreateNextWeekEvents(DateTime targetMonday, TimeSpan defaultTime)
        {
            var orderedIds = nextWeekSelected.Keys.Where(id => acts.Get(id) != null).OrderBy(id => id).ToList();
            if (orderedIds.Count == 0) return;

            var idMap = new Dictionary<int, int>();
            var newActRows = new List<string[]>();
            var newActIds = new List<int>();
            var newWelfareIds = new List<int>();

            foreach (int oldId in orderedIds)
            {
                string[] src = acts.Get(oldId);
                WeekScheduleMode mode = nextWeekSelected[oldId];
                DateTime b, e;
                ComputeNextWeekRange(src, mode, targetMonday, defaultTime, out b, out e);

                int newId = acts.NextFreeId();
                var nr = (string[])src.Clone();
                nr[0] = newId.ToString();
                if (nextWeekUpdateNames) nr[A_NAME] = UpdateNameWithDate(src[A_NAME], b);
                nr[A_OPENTYPE] = "1";
                nr[A_BEGIN] = b.ToString("yyyy/MM/dd-HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);
                nr[A_END] = e.ToString("yyyy/MM/dd-HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);
                nr[A_DELAY] = "0";
                nr[A_PERIOD] = "0";

                acts.rows.Add(nr);
                acts.RebuildIndex();
                idMap[oldId] = newId;
                newActRows.Add(nr);
                newActIds.Add(newId);
            }

            foreach (var nr in newActRows)
            {
                int oldPre = ToInt(nr[3]);
                int mappedPre;
                if (oldPre > 0 && idMap.TryGetValue(oldPre, out mappedPre))
                    nr[3] = mappedPre.ToString();
            }
            acts.dirty = true;

            if (nextWeekCopyWelfare && welfare.loadError == null)
            {
                foreach (int oldId in orderedIds)
                {
                    int newActId = idMap[oldId];
                    var matching = welfare.rows.Where(w => ToInt(w[W_TYPE]) == 0 && ToInt(w[W_ACTIVE]) == oldId).ToList();
                    foreach (var w in matching)
                    {
                        int newWid = welfare.NextFreeId();
                        var nw = (string[])w.Clone();
                        nw[0] = newWid.ToString();
                        nw[W_ACTIVE] = newActId.ToString();
                        welfare.rows.Add(nw);
                        welfare.RebuildIndex();
                        welfare.dirty = true;
                        newWelfareIds.Add(newWid);
                    }
                }
            }

            nextWeekSelected.Clear();
            string msg = "Створено активностей: " + newActIds.Count + " (ID: " + string.Join(", ", newActIds.Select(x => x.ToString()).ToArray()) + ")";
            if (nextWeekCopyWelfare)
                msg += "\nСтворено записів Welfare: " + newWelfareIds.Count +
                    (newWelfareIds.Count > 0 ? " (ID: " + string.Join(", ", newWelfareIds.Select(x => x.ToString()).ToArray()) + ")" : "");
            msg += "\n\nНатисніть «Зберегти» у верхній панелі, а потім «Експортувати на сервер» на вкладці «Перевірка».";
            nextWeekStatusMsg = msg.Replace("\n\n", " ");
            EditorUtility.DisplayDialog("Наступний тиждень", msg, "OK");

            if (newActIds.Count > 0 && acts.idIndex.ContainsKey(newActIds[0]))
            {
                selActs = acts.idIndex[newActIds[0]];
                listScroll.y = Mathf.Max(0f, selActs * 18f - 100f);
            }
        }

        void DrawNextWeek()
        {
            if (acts.loadError != null || welfare.loadError != null) return;

            DateTime targetMonday;
            bool mondayOk = TryParseDateOnly(nextWeekMondayStr, out targetMonday);
            TimeSpan defaultTime;
            bool timeOk = TryParseTimeOfDay(nextWeekTimeStr, out defaultTime);

            if (Event.current.type == EventType.Layout)
            {
                nextWeekVisibleRows.Clear();
                string s = nextWeekSearch.Trim().ToLowerInvariant();
                if (nextWeekNewestFirst)
                {
                    for (int i = acts.rows.Count - 1; i >= 0; i--)
                    {
                        int id = ToInt(acts.rows[i][0]);
                        if (nextWeekOnlySelected && !nextWeekSelected.ContainsKey(id)) continue;
                        if (s.Length == 0 || RowTitle(Tab.Activities, acts.rows[i]).ToLowerInvariant().Contains(s))
                            nextWeekVisibleRows.Add(i);
                    }
                }
                else
                {
                    for (int i = 0; i < acts.rows.Count; i++)
                    {
                        int id = ToInt(acts.rows[i][0]);
                        if (nextWeekOnlySelected && !nextWeekSelected.ContainsKey(id)) continue;
                        if (s.Length == 0 || RowTitle(Tab.Activities, acts.rows[i]).ToLowerInvariant().Contains(s))
                            nextWeekVisibleRows.Add(i);
                    }
                }
                nextWeekOrderedIds = nextWeekSelected.Keys.Where(id => acts.Get(id) != null).OrderBy(id => id).ToList();
            }

            EditorGUILayout.BeginHorizontal();

            // Left pane: activity picker with checkboxes
            EditorGUILayout.BeginVertical(GUILayout.Width(360));
            EditorGUILayout.LabelField("1. Оберіть події-шаблони", EditorStyles.boldLabel);

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Останні Day1–Day7")) { SelectLatestDay1To7(); GUIUtility.ExitGUI(); }
            if (GUILayout.Button("Останній тиждень (усі)")) { SelectLatestWeekAll(); GUIUtility.ExitGUI(); }
            if (GUILayout.Button("Очистити", GUILayout.Width(72))) { nextWeekSelected.Clear(); nextWeekStatusMsg = ""; GUIUtility.ExitGUI(); }
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            nextWeekSearch = EditorGUILayout.TextField(nextWeekSearch, EditorStyles.toolbarSearchField);
            bool newFirst = GUILayout.Toggle(nextWeekNewestFirst, "Нові згори", EditorStyles.toolbarButton, GUILayout.Width(80));
            if (newFirst != nextWeekNewestFirst) { nextWeekNewestFirst = newFirst; nextWeekListScroll.y = 0f; GUIUtility.ExitGUI(); }
            bool onlySel = GUILayout.Toggle(nextWeekOnlySelected, "Обрані (" + nextWeekOrderedIds.Count + ")", EditorStyles.toolbarButton, GUILayout.Width(88));
            if (onlySel != nextWeekOnlySelected) { nextWeekOnlySelected = onlySel; nextWeekListScroll.y = 0f; GUIUtility.ExitGUI(); }
            EditorGUILayout.EndHorizontal();

            nextWeekListScroll = EditorGUILayout.BeginScrollView(nextWeekListScroll);
            const float rowH = 20f;
            if (Event.current.type == EventType.Layout)
            {
                float viewH = Mathf.Max(100f, position.height - 140f);
                nextWeekListScroll.y = Mathf.Clamp(nextWeekListScroll.y, 0f, Mathf.Max(0f, nextWeekVisibleRows.Count * rowH - viewH + 20f));
                nextWeekFirst = Mathf.Max(0, (int)(nextWeekListScroll.y / rowH) - 2);
                nextWeekLast = Mathf.Min(nextWeekVisibleRows.Count, nextWeekFirst + (int)(viewH / rowH) + 6);
            }
            int first = Mathf.Min(nextWeekFirst, nextWeekVisibleRows.Count);
            int last = Mathf.Clamp(nextWeekLast, first, nextWeekVisibleRows.Count);
            GUILayout.Space(first * rowH);
            for (int v = first; v < last; v++)
            {
                string[] r = acts.rows[nextWeekVisibleRows[v]];
                int id = ToInt(r[0]);
                bool wasChecked = nextWeekSelected.ContainsKey(id);
                string tag = ToInt(r[A_OPENTYPE]) == 1 ? (" [" + r[A_BEGIN].Split('-')[0] + "]") : " [без дати]";
                bool nowChecked = EditorGUILayout.ToggleLeft(r[0] + "  " + r[A_NAME] + tag, wasChecked, GUILayout.Height(rowH));
                if (nowChecked != wasChecked)
                {
                    if (nowChecked) nextWeekSelected[id] = WeekScheduleMode.AutoFromSource;
                    else nextWeekSelected.Remove(id);
                    GUIUtility.ExitGUI();
                }
            }
            GUILayout.Space((nextWeekVisibleRows.Count - last) * rowH);
            EditorGUILayout.EndScrollView();
            EditorGUILayout.EndVertical();

            // Right pane: target week settings + preview
            EditorGUILayout.BeginVertical();
            EditorGUILayout.LabelField("2. Параметри цільового тижня", EditorStyles.boldLabel);

            EditorGUILayout.BeginHorizontal();
            nextWeekMondayStr = EditorGUILayout.TextField(new GUIContent("Понеділок тижня (yyyy/MM/dd)", "Дата початку тижня (понеділок)."), nextWeekMondayStr, GUILayout.Width(320));
            if (GUILayout.Button("−7 дн", GUILayout.Width(55)) && mondayOk)
            {
                nextWeekMondayStr = targetMonday.AddDays(-7).ToString("yyyy/MM/dd", System.Globalization.CultureInfo.InvariantCulture);
                GUI.FocusControl(null);
                GUIUtility.ExitGUI();
            }
            if (GUILayout.Button("Наст. Пн", GUILayout.Width(70)))
            {
                nextWeekMondayStr = NextMonday(DateTime.Today).ToString("yyyy/MM/dd", System.Globalization.CultureInfo.InvariantCulture);
                GUI.FocusControl(null);
                GUIUtility.ExitGUI();
            }
            if (GUILayout.Button("+7 дн", GUILayout.Width(55)) && mondayOk)
            {
                nextWeekMondayStr = targetMonday.AddDays(7).ToString("yyyy/MM/dd", System.Globalization.CultureInfo.InvariantCulture);
                GUI.FocusControl(null);
                GUIUtility.ExitGUI();
            }
            GUILayout.Label(mondayOk ? (targetMonday.ToString("ddd", System.Globalization.CultureInfo.InvariantCulture) + " → " + targetMonday.AddDays(7).ToString("yyyy/MM/dd", System.Globalization.CultureInfo.InvariantCulture)) : "невірна дата");
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            nextWeekTimeStr = EditorGUILayout.TextField(new GUIContent("Час за замовчуванням (HH:mm:ss)", "Використовується для подій без фіксованих дат або при ручному виборі дня."), nextWeekTimeStr, GUILayout.Width(320));
            GUILayout.Label(timeOk ? "ок" : "невірний час", GUILayout.Width(90));
            EditorGUILayout.EndHorizontal();

            nextWeekCopyWelfare = EditorGUILayout.ToggleLeft("Також копіювати пов'язані записи у Welfare.txt (потрібно для відображення в грі)", nextWeekCopyWelfare);
            nextWeekUpdateNames = EditorGUILayout.ToggleLeft("Оновлювати дату в службовій назві активності (наприклад, Day1 (2026/11/23))", nextWeekUpdateNames);

            if (!string.IsNullOrEmpty(nextWeekStatusMsg))
                EditorGUILayout.HelpBox(nextWeekStatusMsg, MessageType.Info);

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("3. Попередній перегляд (" + nextWeekOrderedIds.Count + " обрано)", EditorStyles.boldLabel);

            nextWeekPreviewScroll = EditorGUILayout.BeginScrollView(nextWeekPreviewScroll);
            if (nextWeekOrderedIds.Count == 0)
            {
                EditorGUILayout.HelpBox("Позначте галочками події ліворуч (або скористайтеся кнопками швидкого вибору), які потрібно створити на наступний тиждень.", MessageType.Info);
            }
            else if (mondayOk && timeOk)
            {
                int nextActIdPreview = acts.NextFreeId();
                for (int idx = 0; idx < nextWeekOrderedIds.Count; idx++)
                {
                    int oldId = nextWeekOrderedIds[idx];
                    string[] src = acts.Get(oldId);
                    WeekScheduleMode mode = nextWeekSelected[oldId];
                    DateTime b, e;
                    ComputeNextWeekRange(src, mode, targetMonday, defaultTime, out b, out e);
                    string bStr = b.ToString("yyyy/MM/dd-HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);
                    string eStr = e.ToString("yyyy/MM/dd-HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);
                    string newName = nextWeekUpdateNames ? UpdateNameWithDate(src[A_NAME], b) : src[A_NAME];
                    int wCount = welfare.rows.Count(w => ToInt(w[W_TYPE]) == 0 && ToInt(w[W_ACTIVE]) == oldId);
                    string dup = FindDuplicateActivityNote(src, bStr, eStr);

                    EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                    EditorGUILayout.BeginHorizontal();
                    EditorGUILayout.LabelField("#" + oldId + " → #" + (nextActIdPreview + idx) + "   " + newName, EditorStyles.boldLabel);
                    int nMode = EditorGUILayout.Popup((int)mode, WeekScheduleLabels, GUILayout.Width(170));
                    if (nMode != (int)mode)
                    {
                        nextWeekSelected[oldId] = (WeekScheduleMode)nMode;
                        GUIUtility.ExitGUI();
                    }
                    if (GUILayout.Button("✕", GUILayout.Width(24)))
                    {
                        nextWeekSelected.Remove(oldId);
                        GUIUtility.ExitGUI();
                    }
                    EditorGUILayout.EndHorizontal();

                    string info = bStr + "  →  " + eStr;
                    if (nextWeekCopyWelfare)
                        info += (wCount > 0 ? "   |   Welfare: +" + wCount : "   |   УВАГА: немає в Welfare.txt");
                    if (dup != null) info += "   |   " + dup;
                    EditorGUILayout.LabelField(info, dup != null || (nextWeekCopyWelfare && wCount == 0) ? EditorStyles.miniBoldLabel : EditorStyles.miniLabel);
                    EditorGUILayout.EndVertical();
                }
            }
            else
            {
                EditorGUILayout.HelpBox("Вкажіть коректну дату понеділка (yyyy/MM/dd) і час (HH:mm:ss).", MessageType.Warning);
            }
            EditorGUILayout.EndScrollView();

            EditorGUILayout.Space();
            GUI.enabled = mondayOk && timeOk && nextWeekOrderedIds.Count > 0;
            if (GUILayout.Button("Створити обрані події (" + nextWeekOrderedIds.Count + ") на тиждень з " + nextWeekMondayStr, GUILayout.Height(30)))
            {
                CreateNextWeekEvents(targetMonday, defaultTime);
                GUIUtility.ExitGUI();
            }
            GUI.enabled = true;

            EditorGUILayout.EndVertical();
            EditorGUILayout.EndHorizontal();
        }

        // ------------------------------------------------------------ delete & expired cleanup helpers
        static readonly int[] HardcodedActivityIds = { 1, 2, 3, 6, 7, 13, 1420 };

        HashSet<int> CollectChildWelfareIds()
        {
            var set = new HashSet<int>();
            if (welfare == null || welfare.loadError != null) return set;
            foreach (var w in welfare.rows)
            {
                if (w.Length <= W_CHILD) continue;
                string raw = w[W_CHILD];
                if (string.IsNullOrEmpty(raw) || raw == "null" || raw == "0") continue;
                foreach (var p in raw.Split(','))
                {
                    int cid = ToInt(p.Trim());
                    if (cid > 0) set.Add(cid);
                }
            }
            return set;
        }

        void AddReason(Dictionary<int, string> map, int id, string reason)
        {
            if (id <= 0) return;
            string cur;
            if (!map.TryGetValue(id, out cur)) map[id] = reason;
            else if (!cur.Contains(reason)) map[id] = cur + "; " + reason;
        }

        Dictionary<int, string> CollectExternalProtectedActivityReasons()
        {
            var reasons = new Dictionary<int, string>();
            foreach (int hid in HardcodedActivityIds)
                AddReason(reasons, hid, "зашито в код (UEWelfareDef / LuckyWheel)");

            string chargePath = Application.dataPath + "/bundleresources/config/Charge.xml";
            if (File.Exists(chargePath))
            {
                foreach (Match m in Regex.Matches(File.ReadAllText(chargePath), "itemID=\"([^\"]*)\"[^>]*activityID=\"(\\d+)\""))
                {
                    int aid = ToInt(m.Groups[2].Value);
                    if (aid > 0) AddReason(reasons, aid, "Charge.xml (" + m.Groups[1].Value + ")");
                }
            }

            var pushTbl = (push != null && push.loadError == null) ? push : (File.Exists(UidataDir + "PreviewPush.txt") ? SamTabTable.Load(UidataDir + "PreviewPush.txt") : null);
            if (pushTbl != null && pushTbl.loadError == null)
            {
                foreach (var p in pushTbl.rows)
                {
                    if (p.Length > P_LIMITPARAM && ToInt(p[P_LIMITTYPE]) == 3)
                    {
                        int aid = ToInt(p[P_LIMITPARAM]);
                        if (aid > 0) AddReason(reasons, aid, "PreviewPush.txt (#" + p[0] + ")");
                    }
                }
            }

            return reasons;
        }

        void CollectReferencedActivityIdsFromRow(string[] r, List<KeyValuePair<int, string>> refsOut)
        {
            int srcId = ToInt(r[0]);
            int pre = ToInt(r[3]);
            if (pre > 0) refsOut.Add(new KeyValuePair<int, string>(pre, "pre_activity_id з #" + srcId));
            int cond = ToInt(r[A_COND]);
            if (cond == 18)
            {
                int p2 = ToInt(r[A_P2]), p3 = ToInt(r[A_P3]);
                if (p2 > 0) refsOut.Add(new KeyValuePair<int, string>(p2, "SignIn param2 з #" + srcId));
                if (p3 > 0) refsOut.Add(new KeyValuePair<int, string>(p3, "SignIn param3 з #" + srcId));
            }
            if (cond == 13)
            {
                int p1 = ToInt(r[A_P1]);
                if (p1 > 0) refsOut.Add(new KeyValuePair<int, string>(p1, "Level param1 з #" + srcId));
            }
        }

        List<string> GetActivityDeleteWarnings(int actId)
        {
            var warns = new List<string>();
            var ext = CollectExternalProtectedActivityReasons();
            string rsn;
            if (ext.TryGetValue(actId, out rsn)) warns.Add(rsn);

            var refs = new List<KeyValuePair<int, string>>();
            foreach (var r in acts.rows)
            {
                if (ToInt(r[0]) == actId) continue;
                refs.Clear();
                CollectReferencedActivityIdsFromRow(r, refs);
                foreach (var kv in refs)
                    if (kv.Key == actId) warns.Add(kv.Value);
            }
            return warns;
        }

        int RemoveLinkedWelfares(HashSet<int> deletedActIds, HashSet<int> childWelfareIds, out int skippedChildCount)
        {
            skippedChildCount = 0;
            if (welfare == null || welfare.loadError != null || deletedActIds.Count == 0) return 0;

            var kept = new List<string[]>(welfare.rows.Count);
            int removed = 0;
            foreach (var w in welfare.rows)
            {
                int wid = ToInt(w[0]);
                if (ToInt(w[W_TYPE]) == 0 && deletedActIds.Contains(ToInt(w[W_ACTIVE])))
                {
                    if (childWelfareIds.Contains(wid))
                    {
                        skippedChildCount++;
                        kept.Add(w);
                    }
                    else
                    {
                        removed++;
                    }
                }
                else
                {
                    kept.Add(w);
                }
            }
            if (removed > 0)
            {
                welfare.rows.Clear();
                welfare.rows.AddRange(kept);
                welfare.dirty = true;
                welfare.RebuildIndex();
                if (selWelfare >= welfare.rows.Count) selWelfare = welfare.rows.Count - 1;
            }
            return removed;
        }

        bool DeleteSelectedRow(SamTabTable table, int sel)
        {
            if (sel < 0 || sel >= table.rows.Count) return false;
            if (table != acts)
            {
                if (!EditorUtility.DisplayDialog("Видалити", "Видалити запис " + table.rows[sel][0] + "?", "Так", "Ні"))
                    return false;
                table.rows.RemoveAt(sel);
                table.dirty = true;
                table.RebuildIndex();
                SetSel(Mathf.Min(sel, table.rows.Count - 1));
                return true;
            }

            int actId = ToInt(table.rows[sel][0]);
            var childWelfareIds = CollectChildWelfareIds();
            var deletableWelfareIds = new List<int>();
            var childLockedWelfareIds = new List<int>();
            if (welfare != null && welfare.loadError == null)
            {
                foreach (var w in welfare.rows)
                {
                    if (ToInt(w[W_TYPE]) == 0 && ToInt(w[W_ACTIVE]) == actId)
                    {
                        int wid = ToInt(w[0]);
                        if (childWelfareIds.Contains(wid)) childLockedWelfareIds.Add(wid);
                        else deletableWelfareIds.Add(wid);
                    }
                }
            }

            var warns = GetActivityDeleteWarnings(actId);
            string msg = "Видалити активність " + actId + " (" + table.rows[sel][A_NAME] + ")?";
            if (warns.Count > 0)
                msg += "\n\nУВАГА — на цю активність є посилання:\n• " + string.Join("\n• ", warns.ToArray());
            if (deletableWelfareIds.Count > 0)
                msg += "\n\nПов'язані записи у Welfare.txt: " + string.Join(", ", deletableWelfareIds.Select(x => x.ToString()).ToArray()) + ".";
            if (childLockedWelfareIds.Count > 0)
                msg += "\n\nНе будуть видалені (використовуються у child_welfare_ids): " + string.Join(", ", childLockedWelfareIds.Select(x => x.ToString()).ToArray()) + ".";

            bool alsoDeleteWelfare = false;
            if (deletableWelfareIds.Count > 0)
            {
                int choice = EditorUtility.DisplayDialogComplex("Видалити активність", msg, "Видалити разом із Welfare", "Скасувати", "Лише активність");
                if (choice == 1) return false;
                alsoDeleteWelfare = (choice == 0);
            }
            else
            {
                if (!EditorUtility.DisplayDialog("Видалити активність", msg, "Видалити", "Скасувати"))
                    return false;
            }

            table.rows.RemoveAt(sel);
            table.dirty = true;
            table.RebuildIndex();
            nextWeekSelected.Remove(actId);
            SetSel(Mathf.Min(sel, table.rows.Count - 1));

            if (alsoDeleteWelfare)
            {
                int skipped;
                RemoveLinkedWelfares(new HashSet<int> { actId }, childWelfareIds, out skipped);
            }
            return true;
        }

        void ScanExpiredActivities(DateTime cutoff)
        {
            cleanupCandidateIds.Clear();
            cleanupCheckedIds.Clear();
            cleanupProtectedReasons.Clear();

            var extReasons = CollectExternalProtectedActivityReasons();
            var candidateEndOk = new HashSet<int>();
            var keptIds = new HashSet<int>();

            foreach (var r in acts.rows)
            {
                int id = ToInt(r[0]);
                DateTime endDt;
                if (ToInt(r[A_OPENTYPE]) == 1 && TryParseActDate(r[A_END], out endDt) && endDt < cutoff)
                {
                    string rsn;
                    if (extReasons.TryGetValue(id, out rsn))
                    {
                        keptIds.Add(id);
                        cleanupProtectedReasons[id] = rsn;
                    }
                    else
                    {
                        candidateEndOk.Add(id);
                    }
                }
                else
                {
                    keptIds.Add(id);
                }
            }

            // Fixed-point propagation: anything referenced by a kept activity is also protected.
            var queue = new Queue<int>(keptIds);
            var refs = new List<KeyValuePair<int, string>>();
            while (queue.Count > 0)
            {
                int curId = queue.Dequeue();
                string[] r = acts.Get(curId);
                if (r == null) continue;
                refs.Clear();
                CollectReferencedActivityIdsFromRow(r, refs);
                foreach (var kv in refs)
                {
                    if (candidateEndOk.Contains(kv.Key))
                    {
                        candidateEndOk.Remove(kv.Key);
                        AddReason(cleanupProtectedReasons, kv.Key, kv.Value);
                    }
                    if (!keptIds.Contains(kv.Key))
                    {
                        keptIds.Add(kv.Key);
                        queue.Enqueue(kv.Key);
                    }
                }
            }

            foreach (var r in acts.rows)
            {
                int id = ToInt(r[0]);
                if (candidateEndOk.Contains(id))
                {
                    cleanupCandidateIds.Add(id);
                    cleanupCheckedIds.Add(id);
                }
            }

            cleanupStatusMsg = "Знайдено прострочених до " + cutoff.ToString("yyyy/MM/dd", System.Globalization.CultureInfo.InvariantCulture) +
                ": " + cleanupCandidateIds.Count + " шт." +
                (cleanupProtectedReasons.Count > 0 ? " (пропущено захищених із датою < cutoff: " + cleanupProtectedReasons.Count + ")." : ".");
            cleanupScroll.y = 0f;
        }

        void ExecuteCleanupDeletion()
        {
            if (cleanupCheckedIds.Count == 0) return;

            // Re-protect anything referenced by rows that are NOT being deleted.
            var toDelete = new HashSet<int>(cleanupCheckedIds);
            var extReasons = CollectExternalProtectedActivityReasons();
            var blocked = new HashSet<int>();
            foreach (int id in toDelete)
                if (extReasons.ContainsKey(id)) blocked.Add(id);

            bool changed = true;
            var refs = new List<KeyValuePair<int, string>>();
            while (changed)
            {
                changed = false;
                foreach (var r in acts.rows)
                {
                    int srcId = ToInt(r[0]);
                    if (toDelete.Contains(srcId) && !blocked.Contains(srcId)) continue;
                    refs.Clear();
                    CollectReferencedActivityIdsFromRow(r, refs);
                    foreach (var kv in refs)
                    {
                        if (toDelete.Contains(kv.Key) && !blocked.Contains(kv.Key))
                        {
                            blocked.Add(kv.Key);
                            changed = true;
                        }
                    }
                }
            }
            foreach (int b in blocked) toDelete.Remove(b);
            if (toDelete.Count == 0)
            {
                EditorUtility.DisplayDialog("Очищення", "Усі обрані події виявилися захищеними посиланнями з інших активностей.", "OK");
                return;
            }

            var childWelfareIds = CollectChildWelfareIds();
            int welfareWillDelete = 0;
            int welfareChildSkipped = 0;
            if (cleanupRemoveWelfare && welfare != null && welfare.loadError == null)
            {
                foreach (var w in welfare.rows)
                {
                    if (ToInt(w[W_TYPE]) == 0 && toDelete.Contains(ToInt(w[W_ACTIVE])))
                    {
                        if (childWelfareIds.Contains(ToInt(w[0]))) welfareChildSkipped++;
                        else welfareWillDelete++;
                    }
                }
            }

            string confirmMsg = "Видалити обраних прострочених активностей: " + toDelete.Count + "?";
            if (cleanupRemoveWelfare)
                confirmMsg += "\nТакож буде видалено пов'язаних записів Welfare.txt: " + welfareWillDelete + ".";
            if (welfareChildSkipped > 0)
                confirmMsg += "\n(Пропущено Welfare у child_welfare_ids: " + welfareChildSkipped + ".)";
            if (blocked.Count > 0)
                confirmMsg += "\n(Пропущено активностей, на які посилаються необрані події: " + blocked.Count + ".)";

            if (!EditorUtility.DisplayDialog("Підтвердження очищення", confirmMsg, "Видалити", "Скасувати"))
                return;

            var keptActs = new List<string[]>(acts.rows.Count - toDelete.Count);
            foreach (var r in acts.rows)
                if (!toDelete.Contains(ToInt(r[0]))) keptActs.Add(r);
            acts.rows.Clear();
            acts.rows.AddRange(keptActs);
            acts.dirty = true;
            acts.RebuildIndex();
            if (selActs >= acts.rows.Count) selActs = acts.rows.Count - 1;
            foreach (int id in toDelete) nextWeekSelected.Remove(id);

            int removedWelfare = 0;
            int skippedChild = 0;
            if (cleanupRemoveWelfare)
                removedWelfare = RemoveLinkedWelfares(toDelete, childWelfareIds, out skippedChild);

            cleanupCandidateIds.RemoveAll(id => toDelete.Contains(id));
            cleanupCheckedIds.Clear();

            string doneMsg = "Видалено активностей: " + toDelete.Count +
                (cleanupRemoveWelfare ? ("\nВидалено записів Welfare.txt: " + removedWelfare) : "") +
                "\n\nНатисніть «Зберегти» у верхній панелі, а потім «Експортувати на сервер» на вкладці «Перевірка».";
            cleanupStatusMsg = doneMsg.Replace("\n\n", " ").Replace("\n", ", ");
            EditorUtility.DisplayDialog("Очищення завершено", doneMsg, "OK");
        }

        void DrawCleanup()
        {
            if (acts.loadError != null || welfare.loadError != null) return;

            EditorGUILayout.Space();
            EditorGUILayout.HelpBox("Видаляє лише події з фіксованими датами (open_time_type = 1), у яких «Кінець» суворо менший за вказану дату. Системні ID (UEWelfareDef, LuckyWheel), посилання з Charge.xml / PreviewPush.txt та залежності pre_activity_id / SignIn / Level захищаються автоматично.", MessageType.Info);

            DateTime cutoff;
            bool cutoffOk = TryParseDateOnly(cleanupCutoffStr, out cutoff);

            EditorGUILayout.BeginHorizontal();
            cleanupCutoffStr = EditorGUILayout.TextField(new GUIContent("Видалити події до дати (yyyy/MM/dd)", "Події, що завершилися раніше 00:00 цієї дати."), cleanupCutoffStr, GUILayout.Width(340));
            if (GUILayout.Button("До 2026/01/01", GUILayout.Width(100))) { cleanupCutoffStr = "2026/01/01"; GUI.FocusControl(null); ScanExpiredActivities(new DateTime(2026, 1, 1)); GUIUtility.ExitGUI(); }
            if (GUILayout.Button("Старші 30 дн.", GUILayout.Width(100))) { DateTime d = DateTime.Today.AddDays(-30); cleanupCutoffStr = d.ToString("yyyy/MM/dd", System.Globalization.CultureInfo.InvariantCulture); GUI.FocusControl(null); ScanExpiredActivities(d); GUIUtility.ExitGUI(); }
            if (GUILayout.Button("Старші 7 дн.", GUILayout.Width(95))) { DateTime d = DateTime.Today.AddDays(-7); cleanupCutoffStr = d.ToString("yyyy/MM/dd", System.Globalization.CultureInfo.InvariantCulture); GUI.FocusControl(null); ScanExpiredActivities(d); GUIUtility.ExitGUI(); }
            if (GUILayout.Button("До сьогодні", GUILayout.Width(90))) { DateTime d = DateTime.Today; cleanupCutoffStr = d.ToString("yyyy/MM/dd", System.Globalization.CultureInfo.InvariantCulture); GUI.FocusControl(null); ScanExpiredActivities(d); GUIUtility.ExitGUI(); }
            GUILayout.FlexibleSpace();
            GUI.enabled = cutoffOk;
            if (GUILayout.Button("Знайти прострочені", GUILayout.Width(150))) { GUI.FocusControl(null); ScanExpiredActivities(cutoff); GUIUtility.ExitGUI(); }
            GUI.enabled = true;
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            cleanupRemoveWelfare = EditorGUILayout.ToggleLeft("Також видаляти пов'язані записи з Welfare.txt (якщо не у child_welfare_ids)", cleanupRemoveWelfare, GUILayout.Width(470));
            bool showProt = EditorGUILayout.ToggleLeft("Показувати захищені (" + cleanupProtectedReasons.Count + ")", cleanupShowProtected, GUILayout.Width(190));
            if (showProt != cleanupShowProtected) { cleanupShowProtected = showProt; cleanupScroll.y = 0f; GUIUtility.ExitGUI(); }
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            cleanupSearch = EditorGUILayout.TextField(cleanupSearch, EditorStyles.toolbarSearchField);
            GUI.enabled = cleanupCandidateIds.Count > 0;
            if (GUILayout.Button("Вибрати всі", GUILayout.Width(95))) { foreach (int id in cleanupCandidateIds) cleanupCheckedIds.Add(id); GUIUtility.ExitGUI(); }
            if (GUILayout.Button("Зняти всі", GUILayout.Width(85))) { cleanupCheckedIds.Clear(); GUIUtility.ExitGUI(); }
            GUI.enabled = true;
            EditorGUILayout.EndHorizontal();

            if (!string.IsNullOrEmpty(cleanupStatusMsg))
                EditorGUILayout.HelpBox(cleanupStatusMsg, MessageType.Info);

            if (Event.current.type == EventType.Layout)
            {
                cleanupVisibleCandidateIds.Clear();
                cleanupVisibleProtectedIds.Clear();
                string s = cleanupSearch.Trim().ToLowerInvariant();
                foreach (int id in cleanupCandidateIds)
                {
                    string[] r = acts.Get(id);
                    if (r == null) continue;
                    if (s.Length == 0 || RowTitle(Tab.Activities, r).ToLowerInvariant().Contains(s))
                        cleanupVisibleCandidateIds.Add(id);
                }
                if (cleanupShowProtected)
                {
                    foreach (var kv in cleanupProtectedReasons.OrderBy(k => k.Key))
                    {
                        string[] r = acts.Get(kv.Key);
                        if (r == null) continue;
                        if (s.Length == 0 || RowTitle(Tab.Activities, r).ToLowerInvariant().Contains(s) || kv.Value.ToLowerInvariant().Contains(s))
                            cleanupVisibleProtectedIds.Add(kv.Key);
                    }
                }
            }

            int totalVisible = cleanupVisibleCandidateIds.Count + (cleanupShowProtected ? cleanupVisibleProtectedIds.Count : 0);
            cleanupScroll = EditorGUILayout.BeginScrollView(cleanupScroll);
            const float rowH = 20f;
            if (Event.current.type == EventType.Layout)
            {
                float viewH = Mathf.Max(120f, position.height - 250f);
                cleanupScroll.y = Mathf.Clamp(cleanupScroll.y, 0f, Mathf.Max(0f, totalVisible * rowH - viewH + 20f));
                cleanupFirst = Mathf.Max(0, (int)(cleanupScroll.y / rowH) - 2);
                cleanupLast = Mathf.Min(totalVisible, cleanupFirst + (int)(viewH / rowH) + 6);
            }
            int first = Mathf.Min(cleanupFirst, totalVisible);
            int last = Mathf.Clamp(cleanupLast, first, totalVisible);
            GUILayout.Space(first * rowH);
            for (int v = first; v < last; v++)
            {
                if (v < cleanupVisibleCandidateIds.Count)
                {
                    int id = cleanupVisibleCandidateIds[v];
                    string[] r = acts.Get(id);
                    if (r == null) { GUILayout.Space(rowH); continue; }
                    bool was = cleanupCheckedIds.Contains(id);
                    string label = r[0] + "  " + r[A_NAME] + "   [" + r[A_BEGIN] + " → " + r[A_END] + "]";
                    bool now = EditorGUILayout.ToggleLeft(label, was, GUILayout.Height(rowH));
                    if (now != was)
                    {
                        if (now) cleanupCheckedIds.Add(id);
                        else cleanupCheckedIds.Remove(id);
                        GUIUtility.ExitGUI();
                    }
                }
                else
                {
                    int pIdx = v - cleanupVisibleCandidateIds.Count;
                    int id = cleanupVisibleProtectedIds[pIdx];
                    string[] r = acts.Get(id);
                    string reason;
                    cleanupProtectedReasons.TryGetValue(id, out reason);
                    EditorGUILayout.LabelField("ЗАХИЩЕНО  " + id + "  " + (r != null ? r[A_NAME] : "") + "   (" + reason + ")", EditorStyles.miniLabel, GUILayout.Height(rowH));
                }
            }
            GUILayout.Space((totalVisible - last) * rowH);
            EditorGUILayout.EndScrollView();

            EditorGUILayout.Space();
            int linkedWelfareCount = 0;
            if (cleanupRemoveWelfare && cleanupCheckedIds.Count > 0 && welfare != null && welfare.loadError == null)
            {
                foreach (var w in welfare.rows)
                    if (ToInt(w[W_TYPE]) == 0 && cleanupCheckedIds.Contains(ToInt(w[W_ACTIVE]))) linkedWelfareCount++;
            }

            GUI.enabled = cleanupCheckedIds.Count > 0;
            string btnText = "Видалити обрані: " + cleanupCheckedIds.Count + " активностей" +
                (cleanupRemoveWelfare ? (" + ~" + linkedWelfareCount + " Welfare") : "");
            if (GUILayout.Button(btnText, GUILayout.Height(30)))
            {
                ExecuteCleanupDeletion();
                GUIUtility.ExitGUI();
            }
            GUI.enabled = true;
        }

        // ------------------------------------------------------------ check / export
        void DrawCheck()
        {
            EditorGUILayout.Space();
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Перевірити", GUILayout.Width(140))) RunCheck();
            GUILayout.Label("Папка серверних таблиць:", GUILayout.Width(160));
            string nd = EditorGUILayout.TextField(serverTabDir);
            if (nd != serverTabDir) { serverTabDir = nd; EditorPrefs.SetString("SamEventEditor.serverTab", nd); }
            if (GUILayout.Button("…", GUILayout.Width(24)))
            {
                string p = EditorUtility.OpenFolderPanel("config/tab сервера", serverTabDir, "");
                if (!string.IsNullOrEmpty(p)) { serverTabDir = p; EditorPrefs.SetString("SamEventEditor.serverTab", p); }
            }
            EditorGUILayout.EndHorizontal();
            if (GUILayout.Button("Експортувати на сервер (act_templ.txt + act_award_templ.txt)", GUILayout.Width(420))) ExportServer();
            EditorGUILayout.HelpBox("Експорт пише у локальну копію серверних таблиць. На живий сервер файли треба скопіювати в /data/config/tab і синхронізувати через servman.sh (пункт 10), потім перезапустити GS.", MessageType.Info);
            checkScroll = EditorGUILayout.BeginScrollView(checkScroll);
            foreach (var m in checkResults) EditorGUILayout.HelpBox(m.Value, m.Key);
            EditorGUILayout.EndScrollView();
        }

        void Add(MessageType t, string s) { checkResults.Add(new KeyValuePair<MessageType, string>(t, s)); }

        void RunCheck()
        {
            checkResults.Clear();
            foreach (var t in new[] { acts, batch, welfare, push })
            {
                if (t == null) continue;
                if (t.loadError != null) { Add(MessageType.Error, t.fileName + ": " + t.loadError); continue; }
                if (t.headerLines.Count != 4) Add(MessageType.Error, t.fileName + ": рядків заголовка " + t.headerLines.Count + " замість 4.");
                var badLen = t.rows.Where(r => r.Length != t.colCount).Select(r => r[0]).ToList();
                if (badLen.Count > 0) Add(MessageType.Error, t.fileName + ": неправильна кількість колонок у записах " + string.Join(", ", badLen.Take(20).ToArray()));
                var dup = t.rows.GroupBy(r => r[0]).Where(g => g.Count() > 1).Select(g => g.Key).ToList();
                if (dup.Count > 0) Add(MessageType.Error, t.fileName + ": повторювані id " + string.Join(", ", dup.Take(20).ToArray()));
            }
            if (acts.loadError != null || batch.loadError != null || welfare.loadError != null) return;

            if (push != null && push.loadError == null)
            {
                foreach (var p in push.rows)
                {
                    if (p.Length <= P_LIMITPARAM) continue;
                    if (ToInt(p[P_LIMITTYPE]) == 3)
                    {
                        int aid = ToInt(p[P_LIMITPARAM]);
                        if (aid <= 0 || acts.Get(aid) == null)
                            Add(MessageType.Error, "PreviewPush " + p[0] + ": подія " + p[P_LIMITPARAM] + " не існує.");
                    }
                    if (ToInt(p[P_TIMETYPE]) == 1)
                    {
                        DateTime pb, pe;
                        if (!TryParseActDate(p[P_BEGIN], out pb) || !TryParseActDate(p[P_END], out pe))
                            Add(MessageType.Error, "PreviewPush " + p[0] + ": неправильний формат дати (" + p[P_BEGIN] + " / " + p[P_END] + ").");
                        else if (pe < pb) Add(MessageType.Error, "PreviewPush " + p[0] + ": кінець раніше за початок.");
                    }
                }
            }

            foreach (var w in welfare.rows)
            {
                int type = ToInt(w[W_TYPE]), aid = ToInt(w[W_ACTIVE]);
                if (type == 0 && aid > 0 && acts.Get(aid) == null) Add(MessageType.Error, "Welfare " + w[0] + ": активність " + aid + " не існує.");
            }
            foreach (var a in acts.rows)
            {
                int cond = ToInt(a[A_COND]);
                if (cond == 18)
                    foreach (int p in new[] { ToInt(a[A_P2]), ToInt(a[A_P3]) })
                        if (p > 0 && acts.Get(p) == null) Add(MessageType.Error, "Активність " + a[0] + " (sign-in): параметр посилається на неіснуючу активність " + p + ".");
                if (cond == 13 && ToInt(a[A_P1]) > 0 && acts.Get(ToInt(a[A_P1])) == null)
                    Add(MessageType.Error, "Активність " + a[0] + " (рівень): параметр 1 = " + a[A_P1] + ", такої активності немає.");
                var ids = a[A_LIST0 + 1].Split(',');
                var missing = ids.Where(x => ToInt(x) > 0 && batch.Get(ToInt(x)) == null).ToList();
                if (missing.Count > 0) Add(MessageType.Error, "Активність " + a[0] + ": немає BatchAward " + string.Join(", ", missing.ToArray()));
                int n = a[A_LIST0].Split(',').Length;
                if (ids.Length != n) Add(MessageType.Warning, "Активність " + a[0] + ": порогів " + n + ", а нагород " + ids.Length + ".");
                if (ToInt(a[A_OPENTYPE]) == 1)
                {
                    DateTime b, e;
                    var fmts = new[] { "yyyy/MM/dd-HH:mm:ss", "yyyy/M/d-H:mm:ss" };
                    var ci = System.Globalization.CultureInfo.InvariantCulture;
                    if (!DateTime.TryParseExact(a[A_BEGIN], fmts, ci, System.Globalization.DateTimeStyles.None, out b) ||
                        !DateTime.TryParseExact(a[A_END], fmts, ci, System.Globalization.DateTimeStyles.None, out e))
                        Add(MessageType.Error, "Активність " + a[0] + ": неправильний формат дати (" + a[A_BEGIN] + " / " + a[A_END] + ").");
                    else if (e < b) Add(MessageType.Error, "Активність " + a[0] + ": кінець раніше за початок.");
                }
            }

            string chargePath = Application.dataPath + "/bundleresources/config/Charge.xml";
            if (File.Exists(chargePath))
                foreach (Match m in Regex.Matches(File.ReadAllText(chargePath), "itemID=\"([^\"]*)\"[^>]*activityID=\"(\\d+)\""))
                    if (ToInt(m.Groups[2].Value) > 0 && acts.Get(ToInt(m.Groups[2].Value)) == null)
                        Add(MessageType.Error, "Charge.xml " + m.Groups[1].Value + ": активність " + m.Groups[2].Value + " не існує.");

            RebuildBatchUsage();
            if (batchUnusedTotal > 0)
                Add(MessageType.Info, "BatchAward: невикористаних наборів " + batchUnusedTotal + " з " + batch.rows.Count + " (їх можна видалити кнопкою «Очистити невикористані» на вкладці «Нагороди»).");

            CompareServer("act_templ.txt", acts, acts.colCount);
            CompareServer("act_award_templ.txt", batch, SERVER_BATCH_COLS);

            if (checkResults.Count == 0) Add(MessageType.Info, "Помилок не знайдено.");
            else if (!checkResults.Any(m => m.Key == MessageType.Error)) Add(MessageType.Info, "Критичних помилок немає.");
        }

        List<string> ClientRowsForServer(SamTabTable t, int cols)
        {
            return t.rows.Select(r => string.Join("\t", r.Take(cols).ToArray())).ToList();
        }

        static List<string> ReadServerData(string path, out List<string> header, out bool trailing)
        {
            string text = File.ReadAllText(path, new UTF8Encoding(false)).TrimStart('﻿');
            string nl = text.Contains("\r\n") ? "\r\n" : "\n";
            trailing = text.EndsWith(nl);
            var lines = text.Split(new[] { nl }, StringSplitOptions.None).ToList();
            if (trailing) lines.RemoveAt(lines.Count - 1);
            header = lines.Take(2).ToList();
            return lines.Skip(2).Where(l => l.Length > 0).ToList();
        }

        void CompareServer(string file, SamTabTable t, int cols)
        {
            string p = Path.Combine(serverTabDir, file);
            if (!File.Exists(p)) { Add(MessageType.Warning, "Серверна таблиця не знайдена: " + p); return; }
            List<string> h; bool tr;
            var server = ReadServerData(p, out h, out tr);
            var client = ClientRowsForServer(t, cols);
            if (server.SequenceEqual(client)) Add(MessageType.Info, file + ": збігається з клієнтом.");
            else
            {
                var sIds = new HashSet<string>(server.Select(l => l.Split('\t')[0]));
                var cIds = new HashSet<string>(client.Select(l => l.Split('\t')[0]));
                int changed = client.Count(l => sIds.Contains(l.Split('\t')[0])) - client.Intersect(server).Count();
                Add(MessageType.Warning, file + ": відрізняється від клієнта (лише в клієнті: " + cIds.Except(sIds).Count() +
                    ", лише на сервері: " + sIds.Except(cIds).Count() + ", змінено: " + changed + "). Натисніть «Експортувати на сервер».");
            }
        }

        void ExportServer()
        {
            if (AnyDirty && !EditorUtility.DisplayDialog("Експорт", "Є незбережені зміни. Спершу зберегти клієнтські файли?", "Зберегти й експортувати", "Скасувати")) return;
            if (AnyDirty) SaveAll();
            int done = 0;
            foreach (var pair in new[] { new KeyValuePair<string, SamTabTable>("act_templ.txt", acts), new KeyValuePair<string, SamTabTable>("act_award_templ.txt", batch) })
            {
                string p = Path.Combine(serverTabDir, pair.Key);
                if (!File.Exists(p)) { EditorUtility.DisplayDialog("Експорт", "Не знайдено " + p, "OK"); return; }
                List<string> header; bool trailing;
                ReadServerData(p, out header, out trailing);
                int cols = pair.Key == "act_templ.txt" ? acts.colCount : SERVER_BATCH_COLS;
                var all = header.Concat(ClientRowsForServer(pair.Value, cols)).ToList();
                Backup(p);
                File.WriteAllText(p, string.Join("\r\n", all.ToArray()) + (trailing ? "\r\n" : ""), new UTF8Encoding(false));
                done++;
            }
            EditorUtility.DisplayDialog("Експорт", "Записано " + done + " файли в " + serverTabDir + ".\nНе забудьте оновити /data/config/tab на сервері.", "OK");
            RunCheck();
        }

        void SaveAll()
        {
            var dupMsg = new List<string>();
            foreach (var t in new[] { acts, batch, welfare, push })
            {
                if (t == null || !t.dirty) continue;
                var d = DuplicateIds(t);
                if (d.Count > 0) dupMsg.Add(t.fileName + ": " + string.Join(", ", d.Take(15).Select(x => x.ToString()).ToArray()) + (d.Count > 15 ? " …" : ""));
            }
            if (dupMsg.Count > 0 && !EditorUtility.DisplayDialog("Повторювані id",
                    "У таблицях є повторювані id:\n\n" + string.Join("\n", dupMsg.ToArray()) + "\n\nГра використає лише один рядок з кожним таким id. Все одно зберегти?",
                    "Зберегти", "Скасувати"))
                return;
            var changed = new List<string>();
            foreach (var t in new[] { acts, batch, welfare, push })
                if (t != null && t.dirty && t.loadError == null) { t.Save(); changed.Add(t.path); }
            foreach (var f in langWelfare.Values.Concat(langBatch.Values).Concat(langText.Values))
                if (f.dirty) { f.Save(); changed.Add(f.path); }
            foreach (var p in changed)
            {
                string rel = "Assets" + p.Substring(Application.dataPath.Length).Replace('\\', '/');
                AssetDatabase.ImportAsset(rel);
            }
            Debug.Log("[SamEventEditor] Збережено: " + string.Join(", ", changed.Select(x => Path.GetFileName(x)).ToArray()) +
                ". Для білду перезберіть config.bundle.");
        }

        public static void Backup(string path)
        {
            if (!File.Exists(path)) return;
            string dir = Path.GetFullPath(Path.Combine(Application.dataPath, "../ClaudeCLI/code_backup/event_editor_" + DateTime.Now.ToString("yyyy-MM-dd")));
            Directory.CreateDirectory(dir);
            File.Copy(path, Path.Combine(dir, DateTime.Now.ToString("HHmmss_") + Path.GetFileName(path)), true);
        }

        void OnDestroy()
        {
            if (AnyDirty && EditorUtility.DisplayDialog("Події нагород", "Є незбережені зміни. Зберегти?", "Зберегти", "Не зберігати")) SaveAll();
        }
    }
}
