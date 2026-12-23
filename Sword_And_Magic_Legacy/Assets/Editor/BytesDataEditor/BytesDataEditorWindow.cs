using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace SAM.Editor.BytesData
{
    public class BytesDataEditorWindow : EditorWindow
    {
        private const string TargetDataDirectory = "Assets/bundleresources/data";

        // State
        private List<BytesFileInfo> _allFiles = new List<BytesFileInfo>();
        private string _fileSearchFilter = "";
        private string _selectedFilePath = "";
        private BytesFileInfo _selectedFileInfo = null;
        private Vector2 _sidebarScroll;
        private Vector2 _mainContentScroll;

        // UI Tabs & Options
        private int _viewModeTab = 0; // 0: Table/Records, 1: Raw Hex View
        private bool _createBackupOnSave = true;
        private bool _isDirty = false;
        private string _notificationMessage = "";
        private MessageType _notificationType = MessageType.Info;

        // Active File Data
        private BytesFileType _currentFileType = BytesFileType.GenericBytes;
        private byte[] _currentRawBytes = null;

        // IDStringMap data
        private List<StringEntry> _stringEntries = new List<StringEntry>();
        private string _stringSearchFilter = "";
        private int _stringPage = 0;
        private int _stringPageSize = 50;
        private readonly int[] _pageSizeOptions = new int[] { 25, 50, 100, 200, 500 };
        private uint _newEntryID = 0;
        private string _newEntryText = "";

        private static GUIStyle _toolbarLabelStyle;
        private static GUIStyle ToolbarLabelStyle
        {
            get
            {
                if (_toolbarLabelStyle == null)
                {
                    _toolbarLabelStyle = new GUIStyle(EditorStyles.miniLabel)
                    {
                        alignment = TextAnchor.MiddleLeft,
                        padding = new RectOffset(4, 4, 2, 2)
                    };
                }
                return _toolbarLabelStyle;
            }
        }

        // Task Order data
        private int _taskOrderVersion = 101;
        private List<TaskOrderEntry> _taskOrderEntries = new List<TaskOrderEntry>();
        private string _taskOrderSearchFilter = "";
        private uint _newTaskOrderID = 0;
        private int _newTaskOrderValue = 0;

        // Skills data
        private int _skillsH1, _skillsH2;
        private List<SkillSectionData> _skillSections = new List<SkillSectionData>();
        private int _selectedSkillSection = 0;
        private int _selectedSkillRecordIndex = -1;
        private string _skillSearchFilter = "";
        private int _skillPage = 0;
        private int _skillInspectorTab = 0; // 0 = Структуровані поля / Таблиця, 1 = Raw Hex
        private string _skillFieldSearchFilter = "";
        private Vector2 _skillRecordScroll;
        private Vector2 _skillFieldScroll;
        private uint _newSkillId = 0;

        // Tasks data
        private TasksDataFile _tasksData = new TasksDataFile();
        private int _selectedTaskTab = 0; // 0 = Основні завдання, 1 = Bounty, 2 = Treasure, 3 = Group Order
        private int _selectedTaskRecordIndex = -1;
        private string _taskSearchFilter = "";
        private int _taskQualityFilter = -1; // -1 = Всі
        private int _taskPage = 0;
        private int _taskInspectorTab = 0; // 0 = Структуровані поля, 1 = Raw Hex
        private string _taskFieldSearchFilter = "";
        private Vector2 _taskRecordScroll;
        private Vector2 _taskFieldScroll;
        private uint _newTaskId = 0;

        // DataBase data
        private uint _dataBaseVer, _dataBaseDataVer;
        private List<DataBaseSectionData> _dataBaseSections = new List<DataBaseSectionData>();
        private byte[] _dataBaseTrailing = null;
        private int _selectedDataBaseSectionIndex = 0;
        private int _selectedDataBaseRecordIndex = -1;
        private string _dataBaseRecordSearchFilter = "";
        private int _dataBaseRecordPage = 0;
        private int _dataBaseInspectorTab = 0; // 0 = Структуровані поля, 1 = Raw Hex
        private string _dataBaseFieldSearchFilter = "";
        private bool _dataBaseOnlyNonEmpty = true;
        private Vector2 _dataBaseRecordScroll;
        private Vector2 _dataBaseFieldScroll;
        private string _dataBaseSectionFilter = "";
        private uint _newDataBaseRecordTid = 0;

        // Hex Editor
        private HexEditorControl _hexEditor = new HexEditorControl();

        // External files (opened from disk, outside bundleresources/data)
        private const string ExternalCategory = "Файли з ПК (тільки читання)";
        private const string ExternalSessionKey = "SAM.BytesDataEditor.ExternalFiles";
        private const string ExternalLastDirKey = "SAM.BytesDataEditor.ExternalLastDir";
        private List<BytesFileInfo> _externalFiles = new List<BytesFileInfo>();
        private bool _allowExternalWrite = false;

        private static readonly string[] FileTypeNames = { "IDStringMap (рядки)", "TaskOrder", "Skills", "Tasks", "DataBase", "Raw Hex" };

        // Sidebar categories foldout
        private Dictionary<string, bool> _categoryFoldouts = new Dictionary<string, bool>();

        public static void ShowWindow()
        {
            var win = GetWindow<BytesDataEditorWindow>("Bytes Data Editor");
            win.minSize = new Vector2(900, 600);
            win.Show();
        }

        public static void OpenWithFile(string filePath)
        {
            var win = GetWindow<BytesDataEditorWindow>("Bytes Data Editor");
            win.minSize = new Vector2(900, 600);
            win.Show();
            win.LoadFile(filePath);
        }

        private void OnEnable()
        {
            RestoreExternalFiles();
            RefreshFileList();
            if (string.IsNullOrEmpty(_selectedFilePath) && _allFiles.Count > 0)
            {
                // Default to a friendly string file
                var defaultFile = _allFiles.FirstOrDefault(f => f.FileName.StartsWith("ru_data_text")) ?? _allFiles[0];
                LoadFile(defaultFile.RelativePath);
            }
        }

        private void RefreshFileList()
        {
            _allFiles.Clear();
            AppendExternalFiles();
            if (!Directory.Exists(TargetDataDirectory)) return;

            string[] files = Directory.GetFiles(TargetDataDirectory, "*.bytes");
            foreach (string file in files)
            {
                string normPath = file.Replace('\\', '/');
                string fName = Path.GetFileName(normPath);
                var fInfo = new FileInfo(normPath);

                BytesFileType fType = DetectFileType(fName);
                string cat = DetectCategory(fName);

                _allFiles.Add(new BytesFileInfo
                {
                    RelativePath = normPath,
                    FileName = fName,
                    Category = cat,
                    FileSize = fInfo.Length,
                    FileType = fType
                });

                if (!_categoryFoldouts.ContainsKey(cat))
                {
                    _categoryFoldouts[cat] = true;
                }
            }
        }

        #region External files

        private bool IsExternalPath(string path)
        {
            if (string.IsNullOrEmpty(path)) return false;
            string n = path.Replace('\\', '/');
            return !n.StartsWith(TargetDataDirectory + "/", StringComparison.OrdinalIgnoreCase);
        }

        private bool IsCurrentFileReadOnly => IsExternalPath(_selectedFilePath) && !_allowExternalWrite;

        // Absolute path inside this project -> "Assets/..." so project files are treated as usual.
        private static string ToProjectRelativeIfPossible(string absPath)
        {
            string n = absPath.Replace('\\', '/');
            string dataPath = Application.dataPath.Replace('\\', '/');
            if (n.StartsWith(dataPath + "/", StringComparison.OrdinalIgnoreCase))
                return "Assets" + n.Substring(dataPath.Length);
            return n;
        }

        // Looser detection for files from disk (e.g. "data_base_old.bytes", "tasks_240.bytes").
        private BytesFileType DetectExternalFileType(string fileName)
        {
            string n = fileName.ToLowerInvariant();
            if (n.Contains("data_base")) return BytesFileType.DataBase;
            if (n.Contains("skills")) return BytesFileType.Skills;
            if (n.Contains("task_bit_order") || n.Contains("task_pos_order")) return BytesFileType.TaskOrder;
            if (n.StartsWith("tasks")) return BytesFileType.Tasks;
            return DetectFileType(fileName);
        }

        private void OpenExternalFileDialog()
        {
            string lastDir = EditorPrefs.GetString(ExternalLastDirKey, "");
            string path = EditorUtility.OpenFilePanel("Відкрити .bytes файл з ПК", lastDir, "bytes");
            if (string.IsNullOrEmpty(path)) return;

            EditorPrefs.SetString(ExternalLastDirKey, Path.GetDirectoryName(path));
            path = ToProjectRelativeIfPossible(path);

            if (IsExternalPath(path))
                AddExternalFile(path, null);
            else
                RefreshFileList();

            LoadFile(path);
        }

        private BytesFileInfo AddExternalFile(string path, BytesFileType? type)
        {
            string norm = path.Replace('\\', '/');
            var existing = _externalFiles.FirstOrDefault(f => f.RelativePath.Equals(norm, StringComparison.OrdinalIgnoreCase));
            if (existing != null)
            {
                if (type.HasValue) existing.FileType = type.Value;
                return existing;
            }

            string fName = Path.GetFileName(norm);
            var info = new BytesFileInfo
            {
                RelativePath = norm,
                FileName = fName,
                Category = ExternalCategory,
                FileSize = File.Exists(norm) ? new FileInfo(norm).Length : 0,
                FileType = type ?? DetectExternalFileType(fName)
            };
            _externalFiles.Add(info);
            _categoryFoldouts[ExternalCategory] = true;
            SaveExternalFiles();
            RefreshFileList();
            return info;
        }

        private void RemoveExternalFile(BytesFileInfo info)
        {
            if (info.RelativePath.Equals(_selectedFilePath, StringComparison.OrdinalIgnoreCase))
            {
                if (_isDirty && !EditorUtility.DisplayDialog("Незбережені зміни",
                    $"У файлі {info.FileName} є незбережені зміни. Закрити без збереження?", "Закрити", "Скасувати"))
                    return;
                _isDirty = false;
                _selectedFilePath = "";
                _selectedFileInfo = null;
                _currentRawBytes = null;
            }
            _externalFiles.Remove(info);
            SaveExternalFiles();
            RefreshFileList();
        }

        private void AppendExternalFiles()
        {
            _externalFiles.RemoveAll(f => !File.Exists(f.RelativePath));
            foreach (var f in _externalFiles)
            {
                f.FileSize = new FileInfo(f.RelativePath).Length;
                _allFiles.Add(f);
            }
            if (_externalFiles.Count > 0 && !_categoryFoldouts.ContainsKey(ExternalCategory))
                _categoryFoldouts[ExternalCategory] = true;
        }

        // Survives script reloads within the editor session: "path|type;path|type".
        private void SaveExternalFiles()
        {
            SessionState.SetString(ExternalSessionKey,
                string.Join(";", _externalFiles.Select(f => f.RelativePath + "|" + (int)f.FileType)));
        }

        private void RestoreExternalFiles()
        {
            _externalFiles.Clear();
            string raw = SessionState.GetString(ExternalSessionKey, "");
            if (string.IsNullOrEmpty(raw)) return;
            foreach (string item in raw.Split(';'))
            {
                string[] parts = item.Split('|');
                if (parts.Length != 2 || !File.Exists(parts[0])) continue;
                if (!int.TryParse(parts[1], out int t)) continue;
                _externalFiles.Add(new BytesFileInfo
                {
                    RelativePath = parts[0],
                    FileName = Path.GetFileName(parts[0]),
                    Category = ExternalCategory,
                    FileSize = new FileInfo(parts[0]).Length,
                    FileType = (BytesFileType)t
                });
            }
        }

        #endregion

        private BytesFileType DetectFileType(string fileName)
        {
            if (fileName.Equals("skills.bytes", StringComparison.OrdinalIgnoreCase))
                return BytesFileType.Skills;

            if (fileName.Equals("data_base.bytes", StringComparison.OrdinalIgnoreCase))
                return BytesFileType.DataBase;

            if (fileName.Equals("task_bit_order.bytes", StringComparison.OrdinalIgnoreCase) ||
                fileName.Equals("task_pos_order.bytes", StringComparison.OrdinalIgnoreCase))
                return BytesFileType.TaskOrder;

            // Tasks.bytes
            if (fileName.Equals("tasks.bytes", StringComparison.OrdinalIgnoreCase))
                return BytesFileType.Tasks;

            // Default: All 75 string tables and expressions
            return BytesFileType.IDStringMap;
        }

        private string DetectCategory(string fileName)
        {
            if (fileName.StartsWith("ru_", StringComparison.OrdinalIgnoreCase)) return "Російська (ru)";
            if (fileName.StartsWith("en_", StringComparison.OrdinalIgnoreCase)) return "Англійська (en)";
            if (fileName.StartsWith("zhcn_", StringComparison.OrdinalIgnoreCase)) return "Китайська спрощ. (zhcn)";
            if (fileName.StartsWith("zhtw_", StringComparison.OrdinalIgnoreCase)) return "Китайська трад. (zhtw)";
            if (fileName.StartsWith("th_", StringComparison.OrdinalIgnoreCase)) return "Тайська (th)";
            if (fileName.StartsWith("id_", StringComparison.OrdinalIgnoreCase)) return "Індонезійська (id)";

            if (fileName.Contains("expression") || fileName.Equals("data_path.bytes", StringComparison.OrdinalIgnoreCase))
                return "Шляхи та Формули";

            if (fileName.Contains("task"))
                return "Завдання (Tasks)";

            if (fileName.Equals("skills.bytes", StringComparison.OrdinalIgnoreCase))
                return "Навички (Skills)";

            if (fileName.Equals("data_base.bytes", StringComparison.OrdinalIgnoreCase))
                return "База конфігурацій (data_base)";

            return "Інші файли";
        }

        public void LoadFile(string path)
        {
            if (!File.Exists(path)) return;

            if (_isDirty)
            {
                if (!EditorUtility.DisplayDialog("Незбережені зміни",
                    $"У файлі {_selectedFileInfo?.FileName} є незбережені зміни. Бажаєте продовжити без збереження?",
                    "Продовжити", "Скасувати"))
                {
                    return;
                }
            }

            string newPath = path.Replace('\\', '/');
            if (!newPath.Equals(_selectedFilePath, StringComparison.OrdinalIgnoreCase))
                _allowExternalWrite = false;
            _selectedFilePath = newPath;
            _selectedFileInfo = _allFiles.FirstOrDefault(f => f.RelativePath.Equals(_selectedFilePath, StringComparison.OrdinalIgnoreCase));
            if (_selectedFileInfo == null)
            {
                RefreshFileList();
                _selectedFileInfo = _allFiles.FirstOrDefault(f => f.RelativePath.Equals(_selectedFilePath, StringComparison.OrdinalIgnoreCase));
            }

            _currentFileType = _selectedFileInfo != null ? _selectedFileInfo.FileType : DetectFileType(Path.GetFileName(path));
            _currentRawBytes = File.ReadAllBytes(_selectedFilePath);
            _isDirty = false;
            _viewModeTab = 0;
            _notificationMessage = "";

            try
            {
                switch (_currentFileType)
                {
                    case BytesFileType.IDStringMap:
                        _stringEntries = IDStringMapSerializer.Load(_selectedFilePath);
                        _stringPage = 0;
                        _stringSearchFilter = "";
                        break;

                    case BytesFileType.TaskOrder:
                        var orderData = TaskOrderSerializer.Load(_selectedFilePath);
                        _taskOrderVersion = orderData.version;
                        _taskOrderEntries = orderData.entries;
                        _taskOrderSearchFilter = "";
                        break;

                    case BytesFileType.Skills:
                        var skillsData = SkillsDataSerializer.Load(_selectedFilePath);
                        _skillsH1 = skillsData.h1;
                        _skillsH2 = skillsData.h2;
                        _skillSections = skillsData.sections;
                        _selectedSkillSection = 0;
                        _selectedSkillRecordIndex = -1;
                        _skillPage = 0;
                        _skillInspectorTab = 0;
                        _skillSearchFilter = "";
                        _newSkillId = _skillSections.Count > 0 && _skillSections[0].Records.Count > 0 
                            ? _skillSections[0].Records.Max(r => r.ID) + 1 : 1;
                        break;

                    case BytesFileType.Tasks:
                        _tasksData = TasksDataSerializer.Load(_selectedFilePath);
                        _selectedTaskTab = 0;
                        _selectedTaskRecordIndex = -1;
                        _taskPage = 0;
                        _taskInspectorTab = 0;
                        _taskSearchFilter = "";
                        _newTaskId = _tasksData.Tasks.Count > 0 ? _tasksData.Tasks.Max(t => t.TaskId) + 1 : 1;
                        break;

                    case BytesFileType.DataBase:
                        DataBaseRecordInspector.EnsureLocalizationLoaded();
                        var dbData = DataBaseSerializer.Load(_selectedFilePath);
                        _dataBaseVer = dbData.ver;
                        _dataBaseDataVer = dbData.dataVer;
                        _dataBaseSections = dbData.sections;
                        _dataBaseTrailing = dbData.trailing;
                        _selectedDataBaseSectionIndex = 0;
                        _selectedDataBaseRecordIndex = -1;
                        _dataBaseRecordPage = 0;
                        _dataBaseInspectorTab = 0;
                        if (IsExternalPath(_selectedFilePath))
                        {
                            int expected = (int)DATA_TYPE.DT_MAX - 1;
                            _notificationMessage = $"Файл з ПК: ver {_dataBaseVer}, dataVer {_dataBaseDataVer}, секцій {_dataBaseSections.Count} (поточний формат: {expected})."
                                + (_dataBaseSections.Count < expected ? " Файл старіший: частини секцій немає." : "");
                            _notificationType = _dataBaseSections.Count < expected ? MessageType.Warning : MessageType.Info;
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                _notificationMessage = $"Помилка розбору файлу: {ex.Message}. Перемкнуто в режим Raw Hex.";
                _notificationType = MessageType.Error;
                _currentFileType = BytesFileType.GenericBytes;
                _viewModeTab = 1;
            }

            Repaint();
        }

        private void SaveCurrentFile()
        {
            if (string.IsNullOrEmpty(_selectedFilePath)) return;

            bool external = IsExternalPath(_selectedFilePath);
            if (external && !_allowExternalWrite)
            {
                _notificationMessage = "Файл відкрито з ПК у режимі тільки читання. Увімкніть \"Дозволити запис\", якщо справді треба його змінити.";
                _notificationType = MessageType.Warning;
                return;
            }

            try
            {
                switch (_currentFileType)
                {
                    case BytesFileType.IDStringMap:
                        IDStringMapSerializer.Save(_selectedFilePath, _stringEntries, _createBackupOnSave);
                        break;

                    case BytesFileType.TaskOrder:
                        TaskOrderSerializer.Save(_selectedFilePath, _taskOrderVersion, _taskOrderEntries, _createBackupOnSave);
                        break;

                    case BytesFileType.Skills:
                        SkillsDataSerializer.Save(_selectedFilePath, _skillsH1, _skillsH2, _skillSections, _createBackupOnSave);
                        break;

                    case BytesFileType.Tasks:
                        TasksDataSerializer.Save(_selectedFilePath, _tasksData, _createBackupOnSave);
                        break;

                    case BytesFileType.DataBase:
                        DataBaseSerializer.Save(_selectedFilePath, _dataBaseVer, _dataBaseDataVer, _dataBaseSections, _dataBaseTrailing, _createBackupOnSave);
                        break;

                    case BytesFileType.GenericBytes:
                        if (_createBackupOnSave && File.Exists(_selectedFilePath))
                            File.Copy(_selectedFilePath, _selectedFilePath + ".bak", true);
                        File.WriteAllBytes(_selectedFilePath, _currentRawBytes);
                        break;
                }

                _isDirty = false;
                _currentRawBytes = File.ReadAllBytes(_selectedFilePath);
                _notificationMessage = $"Файл {_selectedFileInfo?.FileName} успішно збережено!";
                _notificationType = MessageType.Info;

                if (!external)
                    AssetDatabase.ImportAsset(_selectedFilePath, ImportAssetOptions.ForceUpdate);
            }
            catch (Exception ex)
            {
                _notificationMessage = $"Помилка при збереженні: {ex.Message}";
                _notificationType = MessageType.Error;
            }
        }

        #region GUI Drawing

        private void OnGUI()
        {
            DrawTopToolbar();

            EditorGUILayout.BeginHorizontal();

            // Left Sidebar
            DrawSidebar(280);

            // Separator
            GUILayout.Box("", GUILayout.Width(2), GUILayout.ExpandHeight(true));

            // Right Main Workspace
            DrawMainWorkspace();

            EditorGUILayout.EndHorizontal();
        }

        private void DrawTopToolbar()
        {
            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);

            if (GUILayout.Button("🔄 Оновити список файлів", EditorStyles.toolbarButton, GUILayout.Width(160)))
            {
                RefreshFileList();
            }

            if (GUILayout.Button("📂 Відкрити з ПК...", EditorStyles.toolbarButton, GUILayout.Width(130)))
            {
                OpenExternalFileDialog();
                GUIUtility.ExitGUI();
            }

            GUILayout.Space(10);
            _createBackupOnSave = GUILayout.Toggle(_createBackupOnSave, "Створювати .bak перед збереженням", EditorStyles.toolbarButton);

            GUILayout.FlexibleSpace();

            if (_selectedFileInfo != null)
            {
                string dirtyBadge = _isDirty ? " <color=#ff4444>● [Незбережено]</color>" : "";
                var titleStyle = new GUIStyle(EditorStyles.label) { richText = true, fontStyle = FontStyle.Bold };
                bool externalFile = IsExternalPath(_selectedFilePath);
                string extBadge = externalFile ? (_allowExternalWrite ? " <color=#ffaa33>[з ПК, запис дозволено]</color>" : " <color=#66aaff>[з ПК, тільки читання]</color>") : "";
                GUILayout.Label(new GUIContent($"Файл: {_selectedFileInfo.FileName}{extBadge}{dirtyBadge}", _selectedFilePath), titleStyle);

                if (externalFile)
                {
                    int curType = (int)_selectedFileInfo.FileType;
                    int newType = EditorGUILayout.Popup(curType, FileTypeNames, EditorStyles.toolbarPopup, GUILayout.Width(130));
                    if (newType != curType && (!_isDirty || EditorUtility.DisplayDialog("Незбережені зміни",
                        "Перечитати файл як інший тип без збереження змін?", "Так", "Скасувати")))
                    {
                        _selectedFileInfo.FileType = (BytesFileType)newType;
                        SaveExternalFiles();
                        _isDirty = false;
                        LoadFile(_selectedFilePath);
                        GUIUtility.ExitGUI();
                    }

                    bool allow = GUILayout.Toggle(_allowExternalWrite, "Дозволити запис", EditorStyles.toolbarButton, GUILayout.Width(110));
                    if (allow != _allowExternalWrite)
                    {
                        if (!allow || EditorUtility.DisplayDialog("Запис у файл з ПК",
                            $"Дозволити збереження змін у\n{_selectedFilePath}?", "Дозволити", "Скасувати"))
                            _allowExternalWrite = allow;
                        GUIUtility.ExitGUI();
                    }
                }

                using (new EditorGUI.DisabledScope(IsCurrentFileReadOnly))
                {
                    GUI.backgroundColor = _isDirty ? new Color(0.3f, 1f, 0.4f) : Color.white;
                    if (GUILayout.Button("💾 Зберегти зміни", EditorStyles.toolbarButton, GUILayout.Width(120)))
                    {
                        SaveCurrentFile();
                    }
                    GUI.backgroundColor = Color.white;
                }

                if (GUILayout.Button("↺ Скинути", EditorStyles.toolbarButton, GUILayout.Width(70)))
                {
                    LoadFile(_selectedFilePath);
                }
            }

            EditorGUILayout.EndHorizontal();
        }

        private void DrawSidebar(float width)
        {
            EditorGUILayout.BeginVertical(GUILayout.Width(width));

            EditorGUILayout.LabelField("📁 Файли (bundleresources/data)", EditorStyles.boldLabel);

            // Search filter
            EditorGUILayout.BeginHorizontal();
            _fileSearchFilter = EditorGUILayout.TextField(_fileSearchFilter, EditorStyles.toolbarSearchField);
            if (GUILayout.Button("✕", EditorStyles.toolbarButton, GUILayout.Width(20)))
            {
                _fileSearchFilter = "";
                GUI.FocusControl(null);
            }
            EditorGUILayout.EndHorizontal();

            _sidebarScroll = EditorGUILayout.BeginScrollView(_sidebarScroll);

            var filteredFiles = string.IsNullOrEmpty(_fileSearchFilter)
                ? _allFiles
                : _allFiles.Where(f => f.FileName.IndexOf(_fileSearchFilter, StringComparison.OrdinalIgnoreCase) >= 0).ToList();

            var groups = filteredFiles.GroupBy(f => f.Category);

            foreach (var group in groups)
            {
                string catName = group.Key;
                if (!_categoryFoldouts.ContainsKey(catName)) _categoryFoldouts[catName] = true;

                _categoryFoldouts[catName] = EditorGUILayout.Foldout(_categoryFoldouts[catName], $"{catName} ({group.Count()})", true, EditorStyles.foldoutHeader);

                if (_categoryFoldouts[catName])
                {
                    foreach (var f in group)
                    {
                        bool isSelected = f.RelativePath.Equals(_selectedFilePath, StringComparison.OrdinalIgnoreCase);
                        GUI.backgroundColor = isSelected ? new Color(0.35f, 0.65f, 1f) : Color.white;

                        EditorGUILayout.BeginHorizontal();
                        string sizeStr = FormatBytes(f.FileSize);
                        if (GUILayout.Button(new GUIContent($" {f.FileName}", f.RelativePath), EditorStyles.miniButtonLeft, GUILayout.Height(20)))
                        {
                            LoadFile(f.RelativePath);
                            GUIUtility.ExitGUI();
                        }
                        GUILayout.Label(sizeStr, EditorStyles.miniLabel, GUILayout.Width(55));
                        if (f.Category == ExternalCategory)
                        {
                            if (GUILayout.Button(new GUIContent("✕", "Прибрати зі списку (файл не видаляється)"), EditorStyles.miniButtonRight, GUILayout.Width(20), GUILayout.Height(20)))
                            {
                                GUI.backgroundColor = Color.white;
                                RemoveExternalFile(f);
                                GUIUtility.ExitGUI();
                            }
                        }
                        EditorGUILayout.EndHorizontal();

                        GUI.backgroundColor = Color.white;
                    }
                }
            }

            EditorGUILayout.EndScrollView();
            EditorGUILayout.EndVertical();
        }

        private void DrawMainWorkspace()
        {
            EditorGUILayout.BeginVertical();

            if (_selectedFileInfo == null)
            {
                EditorGUILayout.HelpBox("Оберіть файл зі списку зліва для редагування.", MessageType.Info);
                EditorGUILayout.EndVertical();
                return;
            }

            // Top Status & Tabs
            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
            GUILayout.Label($"Тип: {_currentFileType}  |  Розмір: {FormatBytes(_selectedFileInfo.FileSize)}", ToolbarLabelStyle);

            GUILayout.FlexibleSpace();

            if (_currentFileType != BytesFileType.GenericBytes)
            {
                _viewModeTab = GUILayout.Toolbar(_viewModeTab, new string[] { "📊 Структура / Таблиця", "🔍 Raw Hex" }, EditorStyles.toolbarButton, GUILayout.Width(240));
            }
            else
            {
                _viewModeTab = 1;
                GUILayout.Label("Режим: Raw Hex (Бінарний)", ToolbarLabelStyle);
            }

            EditorGUILayout.EndHorizontal();

            if (!string.IsNullOrEmpty(_notificationMessage))
            {
                EditorGUILayout.HelpBox(_notificationMessage, _notificationType);
            }

            // View Content
            if (_viewModeTab == 1)
            {
                _hexEditor.Draw(_currentRawBytes, (modifiedBytes) =>
                {
                    _currentRawBytes = modifiedBytes;
                    _isDirty = true;
                });
            }
            else
            {
                switch (_currentFileType)
                {
                    case BytesFileType.IDStringMap:
                        DrawStringMapEditor();
                        break;
                    case BytesFileType.TaskOrder:
                        DrawTaskOrderEditor();
                        break;
                    case BytesFileType.Skills:
                        DrawSkillsEditor();
                        break;
                    case BytesFileType.Tasks:
                        DrawTasksEditor();
                        break;
                    case BytesFileType.DataBase:
                        DrawDataBaseEditor();
                        break;
                }
            }

            EditorGUILayout.EndVertical();
        }

        #endregion

        #region String Table (IDStringMap) Editor

        private void DrawStringMapEditor()
        {
            // Toolbar for Export/Import & Search
            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);

            GUILayout.Label($"Записів: {_stringEntries.Count:N0}", ToolbarLabelStyle, GUILayout.Width(110));

            GUILayout.Space(10);
            GUILayout.Label("Пошук:", GUILayout.Width(45));
            _stringSearchFilter = EditorGUILayout.TextField(_stringSearchFilter, EditorStyles.toolbarSearchField, GUILayout.Width(150));
            if (GUILayout.Button("✕", EditorStyles.toolbarButton, GUILayout.Width(20)))
            {
                _stringSearchFilter = "";
                GUI.FocusControl(null);
            }

            GUILayout.Space(15);
            if (GUILayout.Button("📤 Експорт CSV", EditorStyles.toolbarButton, GUILayout.Width(90)))
            {
                string exportPath = EditorUtility.SaveFilePanel("Експорт CSV", "", Path.GetFileNameWithoutExtension(_selectedFileInfo.FileName), "csv");
                if (!string.IsNullOrEmpty(exportPath))
                {
                    IDStringMapSerializer.ExportCsv(exportPath, _stringEntries);
                    _notificationMessage = $"Експортовано до {exportPath}";
                    _notificationType = MessageType.Info;
                }
            }

            if (GUILayout.Button("📤 Експорт TSV", EditorStyles.toolbarButton, GUILayout.Width(90)))
            {
                string exportPath = EditorUtility.SaveFilePanel("Експорт TSV", "", Path.GetFileNameWithoutExtension(_selectedFileInfo.FileName), "txt");
                if (!string.IsNullOrEmpty(exportPath))
                {
                    IDStringMapSerializer.ExportTsv(exportPath, _stringEntries);
                    _notificationMessage = $"Експортовано до {exportPath}";
                    _notificationType = MessageType.Info;
                }
            }

            if (GUILayout.Button("📥 Імпорт CSV", EditorStyles.toolbarButton, GUILayout.Width(90)))
            {
                string importPath = EditorUtility.OpenFilePanel("Імпорт CSV", "", "csv");
                if (!string.IsNullOrEmpty(importPath))
                {
                    int opt = EditorUtility.DisplayDialogComplex("Режим імпорту",
                        "Як бажаєте імпортувати дані?",
                        "Замінити всі", "Об'єднати / Оновити", "Скасувати");

                    if (opt == 0) // Replace
                    {
                        _stringEntries = IDStringMapSerializer.ImportCsv(importPath);
                        _isDirty = true;
                    }
                    else if (opt == 1) // Merge
                    {
                        var imported = IDStringMapSerializer.ImportCsv(importPath);
                        var map = _stringEntries.ToDictionary(e => e.ID);
                        foreach (var item in imported)
                        {
                            if (map.TryGetValue(item.ID, out var existing))
                                existing.Text = item.Text;
                            else
                                _stringEntries.Add(item);
                        }
                        _isDirty = true;
                    }
                }
            }

            GUILayout.FlexibleSpace();
            EditorGUILayout.EndHorizontal();

            // Add new entry bar
            EditorGUILayout.BeginHorizontal(EditorStyles.helpBox);
            GUILayout.Label("➕ Додати запис:", GUILayout.Width(100));
            GUILayout.Label("ID:", GUILayout.Width(25));
            _newEntryID = (uint)EditorGUILayout.IntField((int)_newEntryID, GUILayout.Width(80));
            GUILayout.Label("Текст:", GUILayout.Width(45));
            _newEntryText = EditorGUILayout.TextField(_newEntryText);
            if (GUILayout.Button("Додати", GUILayout.Width(80)))
            {
                if (_stringEntries.Any(e => e.ID == _newEntryID))
                {
                    EditorUtility.DisplayDialog("Увага", $"Запис з ID {_newEntryID} вже існує!", "OK");
                }
                else
                {
                    _stringEntries.Add(new StringEntry(_newEntryID, _newEntryText));
                    _isDirty = true;
                    _newEntryID++;
                    _newEntryText = "";
                }
            }
            EditorGUILayout.EndHorizontal();

            // Filter entries
            var filtered = string.IsNullOrEmpty(_stringSearchFilter)
                ? _stringEntries
                : _stringEntries.Where(e => e.ID.ToString().Contains(_stringSearchFilter) ||
                                            (e.Text != null && e.Text.IndexOf(_stringSearchFilter, StringComparison.OrdinalIgnoreCase) >= 0)).ToList();

            // Pagination Controls
            int totalPages = Mathf.Max(1, (filtered.Count + _stringPageSize - 1) / _stringPageSize);
            _stringPage = Mathf.Clamp(_stringPage, 0, totalPages - 1);

            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
            if (GUILayout.Button("<<", EditorStyles.toolbarButton, GUILayout.Width(30)) && _stringPage > 0) _stringPage = 0;
            if (GUILayout.Button("<", EditorStyles.toolbarButton, GUILayout.Width(25)) && _stringPage > 0) _stringPage--;

            GUILayout.Label($"Сторінка {_stringPage + 1} з {totalPages} (Знайдено: {filtered.Count})", ToolbarLabelStyle, GUILayout.Width(200));

            if (GUILayout.Button(">", EditorStyles.toolbarButton, GUILayout.Width(25)) && _stringPage < totalPages - 1) _stringPage++;
            if (GUILayout.Button(">>", EditorStyles.toolbarButton, GUILayout.Width(30)) && _stringPage < totalPages - 1) _stringPage = totalPages - 1;

            GUILayout.Space(20);
            GUILayout.Label("Елементів на сторінці:", GUILayout.Width(140));
            int newSizeIndex = EditorGUILayout.Popup(Array.IndexOf(_pageSizeOptions, _stringPageSize), _pageSizeOptions.Select(s => s.ToString()).ToArray(), EditorStyles.toolbarPopup, GUILayout.Width(60));
            if (newSizeIndex >= 0) _stringPageSize = _pageSizeOptions[newSizeIndex];

            GUILayout.FlexibleSpace();
            EditorGUILayout.EndHorizontal();

            // Table Header
            EditorGUILayout.BeginHorizontal(EditorStyles.helpBox);
            GUILayout.Label("ID", EditorStyles.boldLabel, GUILayout.Width(100));
            GUILayout.Label("Довжина", EditorStyles.boldLabel, GUILayout.Width(70));
            GUILayout.Label("Текст / Значення", EditorStyles.boldLabel);
            GUILayout.Label("Дії", EditorStyles.boldLabel, GUILayout.Width(80));
            EditorGUILayout.EndHorizontal();

            // Entries List
            _mainContentScroll = EditorGUILayout.BeginScrollView(_mainContentScroll);

            int startIndex = _stringPage * _stringPageSize;
            int countToDisplay = Mathf.Min(_stringPageSize, filtered.Count - startIndex);

            StringEntry toRemove = null;

            for (int i = 0; i < countToDisplay; i++)
            {
                var entry = filtered[startIndex + i];
                EditorGUILayout.BeginHorizontal(EditorStyles.helpBox);

                // ID field
                uint newID = (uint)EditorGUILayout.IntField((int)entry.ID, GUILayout.Width(100));
                if (newID != entry.ID)
                {
                    entry.ID = newID;
                    _isDirty = true;
                }

                // Length
                int charCount = entry.Text != null ? entry.Text.Length : 0;
                GUILayout.Label($"{charCount} симв.", EditorStyles.miniLabel, GUILayout.Width(70));

                // Text field (TextArea for multiline, TextField for singleline)
                bool isMultiLine = entry.Text != null && (entry.Text.Contains("\n") || entry.Text.Length > 80);
                string newText;
                if (isMultiLine)
                {
                    newText = EditorGUILayout.TextArea(entry.Text ?? "", GUILayout.MinHeight(36));
                }
                else
                {
                    newText = EditorGUILayout.TextField(entry.Text ?? "");
                }

                if (newText != entry.Text)
                {
                    entry.Text = newText;
                    _isDirty = true;
                }

                // Copy button
                if (GUILayout.Button("📋", GUILayout.Width(30)))
                {
                    EditorGUIUtility.systemCopyBuffer = entry.Text;
                }

                // Delete button
                GUI.backgroundColor = new Color(1f, 0.5f, 0.5f);
                if (GUILayout.Button("✕", GUILayout.Width(30)))
                {
                    toRemove = entry;
                }
                GUI.backgroundColor = Color.white;

                EditorGUILayout.EndHorizontal();
            }

            if (toRemove != null)
            {
                _stringEntries.Remove(toRemove);
                _isDirty = true;
            }

            EditorGUILayout.EndScrollView();
        }

        #endregion

        #region Task Order Editor

        private void DrawTaskOrderEditor()
        {
            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
            GUILayout.Label($"Версія: {_taskOrderVersion}  |  Записів: {_taskOrderEntries.Count}", ToolbarLabelStyle, GUILayout.Width(200));

            GUILayout.Space(10);
            GUILayout.Label("Пошук:", GUILayout.Width(50));
            _taskOrderSearchFilter = EditorGUILayout.TextField(_taskOrderSearchFilter, EditorStyles.toolbarSearchField, GUILayout.Width(140));

            GUILayout.Space(15);
            if (GUILayout.Button("📤 Експорт CSV", EditorStyles.toolbarButton, GUILayout.Width(95)))
            {
                string exportPath = EditorUtility.SaveFilePanel("Експорт CSV", "", Path.GetFileNameWithoutExtension(_selectedFileInfo.FileName), "csv");
                if (!string.IsNullOrEmpty(exportPath))
                {
                    TaskOrderSerializer.ExportCsv(exportPath, _taskOrderEntries);
                    _notificationMessage = $"Експортовано до {exportPath}";
                    _notificationType = MessageType.Info;
                }
            }

            if (GUILayout.Button("📥 Імпорт CSV", EditorStyles.toolbarButton, GUILayout.Width(95)))
            {
                string importPath = EditorUtility.OpenFilePanel("Імпорт CSV", "", "csv");
                if (!string.IsNullOrEmpty(importPath))
                {
                    _taskOrderEntries = TaskOrderSerializer.ImportCsv(importPath);
                    _isDirty = true;
                }
            }

            GUILayout.FlexibleSpace();
            EditorGUILayout.EndHorizontal();

            // Add new row bar
            EditorGUILayout.BeginHorizontal(EditorStyles.helpBox);
            GUILayout.Label("➕ Додати:", GUILayout.Width(70));
            GUILayout.Label("Task ID:", GUILayout.Width(60));
            _newTaskOrderID = (uint)EditorGUILayout.IntField((int)_newTaskOrderID, GUILayout.Width(90));
            GUILayout.Label("Order:", GUILayout.Width(50));
            _newTaskOrderValue = EditorGUILayout.IntField(_newTaskOrderValue, GUILayout.Width(90));
            if (GUILayout.Button("Додати рядок", GUILayout.Width(100)))
            {
                _taskOrderEntries.Add(new TaskOrderEntry(_newTaskOrderID, _newTaskOrderValue));
                _isDirty = true;
            }
            EditorGUILayout.EndHorizontal();

            // Table Header
            EditorGUILayout.BeginHorizontal(EditorStyles.helpBox);
            GUILayout.Label("№", EditorStyles.boldLabel, GUILayout.Width(50));
            GUILayout.Label("Task ID (uint)", EditorStyles.boldLabel, GUILayout.Width(150));
            GUILayout.Label("Order (int)", EditorStyles.boldLabel, GUILayout.Width(150));
            GUILayout.Label("Дії", EditorStyles.boldLabel);
            EditorGUILayout.EndHorizontal();

            var filtered = string.IsNullOrEmpty(_taskOrderSearchFilter)
                ? _taskOrderEntries
                : _taskOrderEntries.Where(e => e.ID.ToString().Contains(_taskOrderSearchFilter) || e.Order.ToString().Contains(_taskOrderSearchFilter)).ToList();

            _mainContentScroll = EditorGUILayout.BeginScrollView(_mainContentScroll);
            TaskOrderEntry toRemove = null;

            for (int i = 0; i < filtered.Count; i++)
            {
                var entry = filtered[i];
                EditorGUILayout.BeginHorizontal(EditorStyles.helpBox);

                GUILayout.Label($"{i + 1}", EditorStyles.miniLabel, GUILayout.Width(50));

                uint newID = (uint)EditorGUILayout.IntField((int)entry.ID, GUILayout.Width(150));
                if (newID != entry.ID) { entry.ID = newID; _isDirty = true; }

                int newOrder = EditorGUILayout.IntField(entry.Order, GUILayout.Width(150));
                if (newOrder != entry.Order) { entry.Order = newOrder; _isDirty = true; }

                GUI.backgroundColor = new Color(1f, 0.5f, 0.5f);
                if (GUILayout.Button("✕ Видалити", GUILayout.Width(90)))
                {
                    toRemove = entry;
                }
                GUI.backgroundColor = Color.white;

                EditorGUILayout.EndHorizontal();
            }

            if (toRemove != null)
            {
                _taskOrderEntries.Remove(toRemove);
                _isDirty = true;
            }

            EditorGUILayout.EndScrollView();
        }

        #endregion

        #region Skills Editor

        private void DrawSkillsEditor()
        {
            if (_skillSections == null || _skillSections.Count == 0) return;

            // Section selection tabs
            string[] sectionNames = _skillSections.Select((s, i) => $"Секція {i}: {s.Name.Split(' ')[0]} ({s.Records.Count})").ToArray();
            int newSec = GUILayout.Toolbar(_selectedSkillSection, sectionNames, EditorStyles.toolbarButton);
            if (newSec != _selectedSkillSection)
            {
                _selectedSkillSection = newSec;
                _selectedSkillRecordIndex = -1;
                _skillPage = 0;
            }

            var curSection = _skillSections[_selectedSkillSection];

            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
            GUILayout.Label($"Елементів: {curSection.Records.Count:N0}  |  Розмір елемента: {curSection.ItemSize} байт", ToolbarLabelStyle);

            GUILayout.Space(15);
            GUILayout.Label("Пошук навичок:", GUILayout.Width(100));
            _skillSearchFilter = EditorGUILayout.TextField(_skillSearchFilter, EditorStyles.toolbarSearchField, GUILayout.Width(140));
            if (GUILayout.Button("✕", EditorStyles.toolbarButton, GUILayout.Width(20)))
            {
                _skillSearchFilter = "";
                GUI.FocusControl(null);
            }

            GUILayout.FlexibleSpace();
            if (GUILayout.Button(new GUIContent("📤 Експорт CSV", "Експортувати поточну секцію навичок у CSV-файл"), EditorStyles.toolbarButton, GUILayout.Width(95)))
            {
                ExportSkillsSectionToCsv(curSection);
            }
            if (GUILayout.Button(new GUIContent("📥 Імпорт CSV", "Імпортувати дані для поточної секції з CSV-файлу"), EditorStyles.toolbarButton, GUILayout.Width(90)))
            {
                ImportSkillsSectionFromCsv(curSection);
            }
            EditorGUILayout.EndHorizontal();

            var filtered = string.IsNullOrEmpty(_skillSearchFilter)
                ? curSection.Records
                : curSection.Records.Where(r => 
                    r.ID.ToString().Contains(_skillSearchFilter) ||
                    (!string.IsNullOrEmpty(r.InternalName) && r.InternalName.IndexOf(_skillSearchFilter, StringComparison.OrdinalIgnoreCase) >= 0) ||
                    (!string.IsNullOrEmpty(r.LocalizedName) && r.LocalizedName.IndexOf(_skillSearchFilter, StringComparison.OrdinalIgnoreCase) >= 0)
                  ).ToList();

            EditorGUILayout.BeginHorizontal();

            // Records list pane (left)
            EditorGUILayout.BeginVertical(GUILayout.Width(340));
            GUILayout.Label($"Список записів ({filtered.Count:N0}):", EditorStyles.boldLabel);

            int totalPages = Mathf.Max(1, (filtered.Count + 50 - 1) / 50);
            _skillPage = Mathf.Clamp(_skillPage, 0, totalPages - 1);

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("<", GUILayout.Width(25)) && _skillPage > 0) _skillPage--;
            GUILayout.Label($"Стор. {_skillPage + 1}/{totalPages}", EditorStyles.centeredGreyMiniLabel);
            if (GUILayout.Button(">", GUILayout.Width(25)) && _skillPage < totalPages - 1) _skillPage++;
            EditorGUILayout.EndHorizontal();

            _skillRecordScroll = EditorGUILayout.BeginScrollView(_skillRecordScroll);
            int startIdx = _skillPage * 50;
            int count = Mathf.Min(50, filtered.Count - startIdx);

            for (int i = 0; i < count; i++)
            {
                var rec = filtered[startIdx + i];
                bool isSelected = (_selectedSkillRecordIndex == rec.Index);
                GUI.backgroundColor = isSelected ? new Color(0.35f, 0.65f, 1f) : Color.white;

                string label = $"ID: {rec.ID}";
                if (!string.IsNullOrEmpty(rec.LocalizedName))
                    label += $" | {rec.LocalizedName}";
                else if (!string.IsNullOrEmpty(rec.InternalName))
                    label += $" | {rec.InternalName}";

                if (rec.IsModified) label += "  [MOD]";

                if (GUILayout.Button(label, EditorStyles.miniButton))
                {
                    _selectedSkillRecordIndex = rec.Index;
                }
                GUI.backgroundColor = Color.white;
            }
            EditorGUILayout.EndScrollView();

            // Add record bar
            EditorGUILayout.BeginHorizontal(EditorStyles.helpBox);
            GUILayout.Label("ID:", GUILayout.Width(25));
            _newSkillId = (uint)EditorGUILayout.IntField((int)_newSkillId, GUILayout.Width(70));
            if (GUILayout.Button("➕ Додати запис", EditorStyles.miniButton))
            {
                if (curSection.Records.Any(r => r.ID == _newSkillId))
                {
                    EditorUtility.DisplayDialog("Увага", $"Запис з ID {_newSkillId} вже існує у цій секції!", "OK");
                }
                else
                {
                    var newRec = SkillsDataSerializer.CreateNewRecord(_selectedSkillSection, _newSkillId, $"Skill_{_newSkillId}");
                    newRec.Index = curSection.Records.Count;
                    curSection.Records.Add(newRec);
                    _selectedSkillRecordIndex = newRec.Index;
                    _isDirty = true;
                    _newSkillId++;
                }
            }
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.EndVertical();

            // Record details pane (right)
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            if (_selectedSkillRecordIndex >= 0 && _selectedSkillRecordIndex < curSection.Records.Count)
            {
                var record = curSection.Records[_selectedSkillRecordIndex];

                EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
                string title = $"🔧 Навичка ID: {record.ID}";
                if (!string.IsNullOrEmpty(record.LocalizedName)) title += $" ({record.LocalizedName})";
                GUILayout.Label(title, EditorStyles.boldLabel);
                GUILayout.FlexibleSpace();

                _skillInspectorTab = GUILayout.Toolbar(_skillInspectorTab, new string[] { "⚙️ Властивості / Таблиця", "🔍 Hex-редактор" }, EditorStyles.toolbarButton, GUILayout.Width(220));
                EditorGUILayout.EndHorizontal();

                if (_skillInspectorTab == 0)
                {
                    EditorGUILayout.BeginHorizontal();
                    GUILayout.Label("Фільтр полів:", GUILayout.Width(85));
                    _skillFieldSearchFilter = EditorGUILayout.TextField(_skillFieldSearchFilter, EditorStyles.toolbarSearchField);
                    if (GUILayout.Button("✕", EditorStyles.toolbarButton, GUILayout.Width(20)))
                    {
                        _skillFieldSearchFilter = "";
                        GUI.FocusControl(null);
                    }
                    EditorGUILayout.EndHorizontal();

                    _skillFieldScroll = EditorGUILayout.BeginScrollView(_skillFieldScroll);
                    if (SkillRecordInspector.DrawSkillRecord(_selectedSkillSection, record, _skillFieldSearchFilter))
                    {
                        _isDirty = true;
                    }
                    EditorGUILayout.EndScrollView();
                }
                else
                {
                    EditorGUILayout.LabelField($"Розмір запису: {record.RawBytes.Length} байтів", EditorStyles.miniLabel);
                    _hexEditor.Draw(record.RawBytes, (modified) =>
                    {
                        record.RawBytes = modified;
                        record.ID = BitConverter.ToUInt32(modified, 0);
                        record.IsModified = true;
                        SkillsDataSerializer.ParseRecord(_selectedSkillSection, record);
                        _isDirty = true;
                    });
                }
            }
            else
            {
                EditorGUILayout.HelpBox("Оберіть запис навички зі списку зліва для перегляду та редагування.", MessageType.Info);
            }
            EditorGUILayout.EndVertical();

            EditorGUILayout.EndHorizontal();
        }

        private void ExportSkillsSectionToCsv(SkillSectionData section)
        {
            string defaultName = $"{Path.GetFileNameWithoutExtension(_selectedFilePath)}_{section.Name.Split(' ')[0]}.csv";
            string savePath = EditorUtility.SaveFilePanel("Експорт секції навичок у CSV", "", defaultName, "csv");
            if (!string.IsNullOrEmpty(savePath))
            {
                SkillsCsvHandler.ExportSectionToCsv(section, savePath);
                _notificationMessage = $"Секцію {section.Name} експортовано в {Path.GetFileName(savePath)} ({section.Records.Count} зап.)";
                _notificationType = MessageType.Info;
            }
        }

        private void ImportSkillsSectionFromCsv(SkillSectionData section)
        {
            string importPath = EditorUtility.OpenFilePanel("Імпорт секції навичок з CSV", "", "csv");
            if (!string.IsNullOrEmpty(importPath))
            {
                var (updated, added) = SkillsCsvHandler.ImportSectionFromCsv(section, importPath);
                _isDirty = true;
                _notificationMessage = $"Імпорт завершено: оновлено {updated}, додано {added} нових записів.";
                _notificationType = MessageType.Info;
            }
        }

        #endregion

        #region Tasks (tasks.bytes) Editor

        private void DrawTasksEditor()
        {
            if (_tasksData == null) return;

            // Section selection tabs
            string[] tabNames = new string[]
            {
                $"Основні завдання ({_tasksData.Tasks.Count})",
                $"Цілі винагород ({_tasksData.BountyTargets.Count})",
                $"Цілі скарбів ({_tasksData.TreasureTargets.Count})",
                $"Порядок груп ({_tasksData.GroupOrders.Count})"
            };

            int newTab = GUILayout.Toolbar(_selectedTaskTab, tabNames, EditorStyles.toolbarButton);
            if (newTab != _selectedTaskTab)
            {
                _selectedTaskTab = newTab;
                _selectedTaskRecordIndex = -1;
                _taskPage = 0;
            }

            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
            GUILayout.Label($"Версія: {_tasksData.Version}  |  Версія даних: {_tasksData.DataVersion}", ToolbarLabelStyle);

            GUILayout.Space(15);
            GUILayout.Label("Пошук:", GUILayout.Width(45));
            _taskSearchFilter = EditorGUILayout.TextField(_taskSearchFilter, EditorStyles.toolbarSearchField, GUILayout.Width(130));
            if (GUILayout.Button("✕", EditorStyles.toolbarButton, GUILayout.Width(20)))
            {
                _taskSearchFilter = "";
                GUI.FocusControl(null);
            }

            if (_selectedTaskTab == 0)
            {
                GUILayout.Space(10);
                GUILayout.Label("Якість:", GUILayout.Width(45));
                string[] qLabels = new[] { "Всі", "0 (Біла)", "1 (Зелена)", "2 (Синя)", "3 (Фіолетова)", "4 (Помаранчева)", "5 (Золота)" };
                int curQIdx = _taskQualityFilter + 1;
                int newQIdx = EditorGUILayout.Popup(curQIdx, qLabels, EditorStyles.toolbarPopup, GUILayout.Width(110));
                if (newQIdx != curQIdx)
                {
                    _taskQualityFilter = newQIdx - 1;
                    _taskPage = 0;
                }
            }

            GUILayout.FlexibleSpace();
            if (GUILayout.Button(new GUIContent("📤 Експорт CSV", "Експортувати список завдань у CSV"), EditorStyles.toolbarButton, GUILayout.Width(95)))
            {
                ExportTasksToCsv();
            }
            if (GUILayout.Button(new GUIContent("📥 Імпорт CSV", "Імпортувати завдання з CSV-файлу"), EditorStyles.toolbarButton, GUILayout.Width(90)))
            {
                ImportTasksFromCsv();
            }
            EditorGUILayout.EndHorizontal();

            // Main View based on tab
            switch (_selectedTaskTab)
            {
                case 0:
                    DrawMainTasksTab();
                    break;
                case 1:
                    DrawTargetsTab(_tasksData.BountyTargets, "Цілі винагород (Bounty Targets)");
                    break;
                case 2:
                    DrawTargetsTab(_tasksData.TreasureTargets, "Цілі скарбів (Treasure Targets)");
                    break;
                case 3:
                    DrawGroupOrdersTab();
                    break;
            }
        }

        private void DrawMainTasksTab()
        {
            var filtered = _tasksData.Tasks.Where(t =>
                (_taskQualityFilter < 0 || t.Quality == (uint)_taskQualityFilter) &&
                (string.IsNullOrEmpty(_taskSearchFilter) ||
                 t.TaskId.ToString().Contains(_taskSearchFilter) ||
                 (!string.IsNullOrEmpty(t.LocalizedName) && t.LocalizedName.IndexOf(_taskSearchFilter, StringComparison.OrdinalIgnoreCase) >= 0) ||
                 (!string.IsNullOrEmpty(t.LocalizedDesc) && t.LocalizedDesc.IndexOf(_taskSearchFilter, StringComparison.OrdinalIgnoreCase) >= 0)
                )
            ).ToList();

            EditorGUILayout.BeginHorizontal();

            // Left Pane: Tasks List (Table Browser)
            EditorGUILayout.BeginVertical(GUILayout.Width(360));
            GUILayout.Label($"Список завдань ({filtered.Count:N0}):", EditorStyles.boldLabel);

            int totalPages = Mathf.Max(1, (filtered.Count + 50 - 1) / 50);
            _taskPage = Mathf.Clamp(_taskPage, 0, totalPages - 1);

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("<", GUILayout.Width(25)) && _taskPage > 0) _taskPage--;
            GUILayout.Label($"Стор. {_taskPage + 1}/{totalPages}", EditorStyles.centeredGreyMiniLabel);
            if (GUILayout.Button(">", GUILayout.Width(25)) && _taskPage < totalPages - 1) _taskPage++;
            EditorGUILayout.EndHorizontal();

            _taskRecordScroll = EditorGUILayout.BeginScrollView(_taskRecordScroll);
            int startIdx = _taskPage * 50;
            int count = Mathf.Min(50, filtered.Count - startIdx);

            for (int i = 0; i < count; i++)
            {
                var rec = filtered[startIdx + i];
                bool isSelected = (_selectedTaskRecordIndex == rec.Index);
                GUI.backgroundColor = isSelected ? new Color(0.35f, 0.65f, 1f) : Color.white;

                string title = $"ID {rec.TaskId}";
                if (!string.IsNullOrEmpty(rec.LocalizedName)) title += $" | {rec.LocalizedName}";
                if (rec.IsModified) title += "  [MOD]";

                EditorGUILayout.BeginHorizontal();
                GUI.color = TaskRecordInspector.GetQualityColor(rec.Quality);
                GUILayout.Box(GUIContent.none, GUILayout.Width(10), GUILayout.Height(18));
                GUI.color = Color.white;

                if (GUILayout.Button(title, EditorStyles.miniButton))
                {
                    _selectedTaskRecordIndex = rec.Index;
                }
                EditorGUILayout.EndHorizontal();

                GUI.backgroundColor = Color.white;
            }
            EditorGUILayout.EndScrollView();

            // Add Task Bar
            EditorGUILayout.BeginHorizontal(EditorStyles.helpBox);
            GUILayout.Label("ID:", GUILayout.Width(25));
            _newTaskId = (uint)EditorGUILayout.IntField((int)_newTaskId, GUILayout.Width(70));
            if (GUILayout.Button("➕ Нове завдання", EditorStyles.miniButton))
            {
                if (_tasksData.Tasks.Any(t => t.TaskId == _newTaskId))
                {
                    EditorUtility.DisplayDialog("Увага", $"Завдання з ID {_newTaskId} вже існує!", "OK");
                }
                else
                {
                    var template = _tasksData.Tasks.FirstOrDefault();
                    var newRec = TasksDataSerializer.CloneTask(template, _newTaskId);
                    if (newRec != null)
                    {
                        newRec.Index = _tasksData.Tasks.Count;
                        _tasksData.Tasks.Add(newRec);
                        _selectedTaskRecordIndex = newRec.Index;
                        _isDirty = true;
                        _newTaskId++;
                    }
                }
            }
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.EndVertical();

            // Right Pane: Task Inspector & Hex Editor
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            if (_selectedTaskRecordIndex >= 0 && _selectedTaskRecordIndex < _tasksData.Tasks.Count)
            {
                var record = _tasksData.Tasks[_selectedTaskRecordIndex];

                EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
                string title = $"📜 Завдання ID: {record.TaskId}";
                if (!string.IsNullOrEmpty(record.LocalizedName)) title += $" ({record.LocalizedName})";
                GUILayout.Label(title, EditorStyles.boldLabel);
                GUILayout.FlexibleSpace();

                _taskInspectorTab = GUILayout.Toolbar(_taskInspectorTab, new string[] { "⚙️ Властивості / Таблиця", "🔍 Hex-редактор" }, EditorStyles.toolbarButton, GUILayout.Width(220));
                EditorGUILayout.EndHorizontal();

                if (_taskInspectorTab == 0)
                {
                    EditorGUILayout.BeginHorizontal();
                    GUILayout.Label("Фільтр полів:", GUILayout.Width(85));
                    _taskFieldSearchFilter = EditorGUILayout.TextField(_taskFieldSearchFilter, EditorStyles.toolbarSearchField);
                    if (GUILayout.Button("✕", EditorStyles.toolbarButton, GUILayout.Width(20)))
                    {
                        _taskFieldSearchFilter = "";
                        GUI.FocusControl(null);
                    }
                    EditorGUILayout.EndHorizontal();

                    _taskFieldScroll = EditorGUILayout.BeginScrollView(_taskFieldScroll);
                    if (TaskRecordInspector.DrawTaskRecord(record, _taskFieldSearchFilter))
                    {
                        _isDirty = true;
                    }
                    EditorGUILayout.EndScrollView();
                }
                else
                {
                    EditorGUILayout.LabelField($"Розмір бінарних даних завдання: {record.RawBytes.Length} байтів", EditorStyles.miniLabel);
                    _hexEditor.Draw(record.RawBytes, (modified) =>
                    {
                        record.RawBytes = modified;
                        record.TaskId = BitConverter.ToUInt32(modified, 0);
                        record.IsModified = true;
                        using (var ms = new MemoryStream(modified))
                        using (var br = new BinaryReader(ms))
                        {
                            record.ParsedTask = new UETaskDef.UETask();
                            record.ParsedTask.ReadData(br);
                        }
                        _isDirty = true;
                    });
                }
            }
            else
            {
                EditorGUILayout.HelpBox("Оберіть завдання зі списку зліва для перегляду та редагування параметрів.", MessageType.Info);
            }
            EditorGUILayout.EndVertical();

            EditorGUILayout.EndHorizontal();
        }

        private void DrawTargetsTab(List<TaskTargetRecord> list, string title)
        {
            if (list == null) return;

            EditorGUILayout.BeginHorizontal();

            // Left
            EditorGUILayout.BeginVertical(GUILayout.Width(260));
            GUILayout.Label($"{title} ({list.Count}):", EditorStyles.boldLabel);

            _taskRecordScroll = EditorGUILayout.BeginScrollView(_taskRecordScroll);
            for (int i = 0; i < list.Count; i++)
            {
                var target = list[i];
                bool isSelected = (_selectedTaskRecordIndex == i);
                GUI.backgroundColor = isSelected ? new Color(0.35f, 0.65f, 1f) : Color.white;

                string lbl = $"Ціль #{i}";
                if (target.ParsedTarget != null)
                {
                    lbl += $" | Метод: {target.ParsedTarget.finishMethod}";
                }

                if (GUILayout.Button(lbl, EditorStyles.miniButton))
                {
                    _selectedTaskRecordIndex = i;
                }
                GUI.backgroundColor = Color.white;
            }
            EditorGUILayout.EndScrollView();
            EditorGUILayout.EndVertical();

            // Right
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            if (_selectedTaskRecordIndex >= 0 && _selectedTaskRecordIndex < list.Count)
            {
                var targetRec = list[_selectedTaskRecordIndex];
                EditorGUILayout.LabelField($"🎯 Параметри цілі #{_selectedTaskRecordIndex}", EditorStyles.boldLabel);

                if (targetRec.ParsedTarget != null)
                {
                    var pt = targetRec.ParsedTarget;
                    EditorGUILayout.LabelField($"Метод завершення: {pt.finishMethod}");
                    EditorGUILayout.LabelField($"Опис (descriptID): {pt.descriptID}");
                    EditorGUILayout.LabelField($"Бали (score): {pt.score}");
                    EditorGUILayout.LabelField($"Рівень: {pt.level}");
                    EditorGUILayout.LabelField($"Радіус навігації: {pt.navRadius}");
                }

                EditorGUILayout.Space(10);
                EditorGUILayout.LabelField($"Шістнадцятковий перегляд ({targetRec.RawBytes?.Length ?? 0} байт):", EditorStyles.boldLabel);
                _hexEditor.Draw(targetRec.RawBytes, (modified) =>
                {
                    targetRec.RawBytes = modified;
                    targetRec.IsModified = true;
                    _isDirty = true;
                });
            }
            else
            {
                EditorGUILayout.HelpBox("Оберіть ціль зі списку зліва.", MessageType.Info);
            }
            EditorGUILayout.EndVertical();

            EditorGUILayout.EndHorizontal();
        }

        private void DrawGroupOrdersTab()
        {
            if (_tasksData == null || _tasksData.GroupOrders == null) return;

            var filtered = string.IsNullOrEmpty(_taskSearchFilter)
                ? _tasksData.GroupOrders
                : _tasksData.GroupOrders.Where(g => g.TaskId.ToString().Contains(_taskSearchFilter) || g.OrderId.ToString().Contains(_taskSearchFilter)).ToList();

            EditorGUILayout.BeginHorizontal();

            // Left
            EditorGUILayout.BeginVertical(GUILayout.Width(300));
            GUILayout.Label($"Порядок завдань у групах ({filtered.Count}):", EditorStyles.boldLabel);

            int totalPages = Mathf.Max(1, (filtered.Count + 50 - 1) / 50);
            _taskPage = Mathf.Clamp(_taskPage, 0, totalPages - 1);

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("<", GUILayout.Width(25)) && _taskPage > 0) _taskPage--;
            GUILayout.Label($"Стор. {_taskPage + 1}/{totalPages}", EditorStyles.centeredGreyMiniLabel);
            if (GUILayout.Button(">", GUILayout.Width(25)) && _taskPage < totalPages - 1) _taskPage++;
            EditorGUILayout.EndHorizontal();

            _taskRecordScroll = EditorGUILayout.BeginScrollView(_taskRecordScroll);
            int startIdx = _taskPage * 50;
            int count = Mathf.Min(50, filtered.Count - startIdx);

            for (int i = 0; i < count; i++)
            {
                var item = filtered[startIdx + i];
                bool isSelected = (_selectedTaskRecordIndex == item.Index);
                GUI.backgroundColor = isSelected ? new Color(0.35f, 0.65f, 1f) : Color.white;

                if (GUILayout.Button($"Task ID: {item.TaskId}  -->  Order: {item.OrderId}", EditorStyles.miniButton))
                {
                    _selectedTaskRecordIndex = item.Index;
                }
                GUI.backgroundColor = Color.white;
            }
            EditorGUILayout.EndScrollView();
            EditorGUILayout.EndVertical();

            // Right
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            if (_selectedTaskRecordIndex >= 0 && _selectedTaskRecordIndex < _tasksData.GroupOrders.Count)
            {
                var item = _tasksData.GroupOrders[_selectedTaskRecordIndex];
                EditorGUILayout.LabelField("🔢 Редагування мапінгу порядку групи", EditorStyles.boldLabel);

                EditorGUI.BeginChangeCheck();
                long newTid = EditorGUILayout.LongField("Task ID:", (long)item.TaskId);
                int newOrd = EditorGUILayout.IntField("Group Order ID:", item.OrderId);
                if (EditorGUI.EndChangeCheck())
                {
                    item.TaskId = (uint)Mathf.Clamp(newTid, 0, uint.MaxValue);
                    item.OrderId = newOrd;
                    item.IsModified = true;
                    _isDirty = true;
                }
            }
            else
            {
                EditorGUILayout.HelpBox("Оберіть мапінг зі списку зліва.", MessageType.Info);
            }
            EditorGUILayout.EndVertical();

            EditorGUILayout.EndHorizontal();
        }

        private void ExportTasksToCsv()
        {
            string savePath = EditorUtility.SaveFilePanel("Експорт завдань у CSV", "", "tasks_export.csv", "csv");
            if (!string.IsNullOrEmpty(savePath))
            {
                TasksCsvHandler.ExportTasksToCsv(_tasksData, savePath);
                _notificationMessage = $"Завдання успішно експортовано в {Path.GetFileName(savePath)} ({_tasksData.Tasks.Count} зап.)";
                _notificationType = MessageType.Info;
            }
        }

        private void ImportTasksFromCsv()
        {
            string importPath = EditorUtility.OpenFilePanel("Імпорт завдань з CSV", "", "csv");
            if (!string.IsNullOrEmpty(importPath))
            {
                var (updated, added) = TasksCsvHandler.ImportTasksFromCsv(_tasksData, importPath);
                _isDirty = true;
                _notificationMessage = $"Імпорт завдань завершено: оновлено {updated}, додано {added} нових завдань.";
                _notificationType = MessageType.Info;
            }
        }

        #endregion

        #region DataBase (data_base.bytes) Editor

        private void DrawDataBaseEditor()
        {
            if (_dataBaseSections == null || _dataBaseSections.Count == 0) return;

            // Section selection & filter bar
            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
            GUILayout.Label("Конфігурація (DATA_TYPE):", GUILayout.Width(160));

            // Filter sections list
            var visibleSections = _dataBaseSections.Where(s => 
                (!_dataBaseOnlyNonEmpty || s.Records.Count > 0) &&
                (string.IsNullOrEmpty(_dataBaseSectionFilter) || s.Name.IndexOf(_dataBaseSectionFilter, StringComparison.OrdinalIgnoreCase) >= 0)
            ).ToList();

            if (visibleSections.Count == 0)
            {
                visibleSections = _dataBaseSections;
            }

            int currentVisibleIndex = visibleSections.FindIndex(s => s.Type == _dataBaseSections[_selectedDataBaseSectionIndex].Type);
            if (currentVisibleIndex < 0) currentVisibleIndex = 0;

            string[] sectionLabels = visibleSections.Select(s => $"{s.Type} ({s.Records.Count:N0} зап., {s.ElemSize} Б)").ToArray();
            int newVisibleIndex = EditorGUILayout.Popup(currentVisibleIndex, sectionLabels, EditorStyles.toolbarPopup, GUILayout.Width(330));
            if (newVisibleIndex != currentVisibleIndex && newVisibleIndex >= 0 && newVisibleIndex < visibleSections.Count)
            {
                var chosenSec = visibleSections[newVisibleIndex];
                _selectedDataBaseSectionIndex = _dataBaseSections.IndexOf(chosenSec);
                _selectedDataBaseRecordIndex = -1;
                _dataBaseRecordPage = 0;
                _newDataBaseRecordTid = chosenSec.Records.Count > 0 ? chosenSec.Records.Max(r => r.ID) + 1 : 1;
            }

            GUILayout.Space(10);
            _dataBaseOnlyNonEmpty = GUILayout.Toggle(_dataBaseOnlyNonEmpty, "Тільки з даними (>0)", EditorStyles.toolbarButton, GUILayout.Width(140));

            GUILayout.Space(10);
            GUILayout.Label("Фільтр таблиць:", GUILayout.Width(95));
            _dataBaseSectionFilter = EditorGUILayout.TextField(_dataBaseSectionFilter, EditorStyles.toolbarSearchField, GUILayout.Width(110));

            var curSection = _dataBaseSections[_selectedDataBaseSectionIndex];

            GUILayout.FlexibleSpace();
            if (GUILayout.Button(new GUIContent("📤 Експорт CSV", "Експортувати поточну таблицю в CSV-файл для редагування в Excel"), EditorStyles.toolbarButton, GUILayout.Width(100)))
            {
                ExportCurrentSectionToCsv(curSection);
            }
            if (GUILayout.Button(new GUIContent("📥 Імпорт CSV", "Імпортувати змінені дані з CSV-файлу назад у поточну таблицю"), EditorStyles.toolbarButton, GUILayout.Width(95)))
            {
                ImportCurrentSectionFromCsv(curSection);
            }
            if (GUILayout.Button(new GUIContent("♻ Замінити з CSV", "Повністю замінити таблицю: записи, яких немає в CSV, буде видалено, решту оновлено/додано"), EditorStyles.toolbarButton, GUILayout.Width(115)))
            {
                ImportCurrentSectionFromCsv(curSection, true);
                GUIUtility.ExitGUI();
            }

            EditorGUILayout.EndHorizontal();

            // Main 2-column layout: Left = Record Browser / Table, Right = Field Inspector
            EditorGUILayout.BeginHorizontal();

            // ================= LEFT: Records Table / List =================
            EditorGUILayout.BeginVertical(GUILayout.Width(360));
            EditorGUILayout.BeginHorizontal(EditorStyles.helpBox);
            GUILayout.Label($"<b>{curSection.Name}</b> ({curSection.Records.Count:N0} зап.)", EditorStyles.boldLabel);
            GUILayout.FlexibleSpace();
            GUILayout.Label($"{curSection.ElemSize} байт/рядок", EditorStyles.miniLabel);
            EditorGUILayout.EndHorizontal();

            // Add / Duplicate record bar
            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
            GUILayout.Label("Новий TID:", GUILayout.Width(70));
            if (_newDataBaseRecordTid == 0 && curSection.Records.Count > 0)
            {
                _newDataBaseRecordTid = curSection.Records.Max(r => r.ID) + 1;
            }
            _newDataBaseRecordTid = (uint)Mathf.Max(1, EditorGUILayout.IntField((int)_newDataBaseRecordTid, EditorStyles.toolbarTextField, GUILayout.Width(70)));
            if (GUILayout.Button(new GUIContent("➕ Додати", "Створити новий порожній запис з вказаним TID"), EditorStyles.toolbarButton, GUILayout.Width(72)))
            {
                CreateNewDataBaseRecord(curSection, _newDataBaseRecordTid, cloneFromSelected: false);
            }
            bool canClone = (_selectedDataBaseRecordIndex >= 0 && _selectedDataBaseRecordIndex < curSection.Records.Count);
            GUI.enabled = canClone;
            if (GUILayout.Button(new GUIContent("📋 Копія", "Створити новий запис, скопіювавши дані з обраного запису"), EditorStyles.toolbarButton, GUILayout.Width(62)))
            {
                CreateNewDataBaseRecord(curSection, _newDataBaseRecordTid, cloneFromSelected: true);
            }
            GUI.enabled = true;
            EditorGUILayout.EndHorizontal();

            // Search by TID or Localized Name
            EditorGUILayout.BeginHorizontal();
            GUILayout.Label("🔍 Пошук:", GUILayout.Width(55));
            string prevSearch = _dataBaseRecordSearchFilter;
            _dataBaseRecordSearchFilter = EditorGUILayout.TextField(_dataBaseRecordSearchFilter, EditorStyles.toolbarSearchField);
            if (GUILayout.Button("✕", EditorStyles.toolbarButton, GUILayout.Width(20)))
            {
                _dataBaseRecordSearchFilter = "";
                GUI.FocusControl(null);
            }
            EditorGUILayout.EndHorizontal();

            // If searching by text (non-numeric), ensure names in this section are resolved
            if (!string.IsNullOrEmpty(_dataBaseRecordSearchFilter))
            {
                bool hasLetters = _dataBaseRecordSearchFilter.Any(char.IsLetter);
                if (hasLetters && prevSearch != _dataBaseRecordSearchFilter)
                {
                    EnsureSectionNamesCached(curSection);
                }
            }

            var filtered = string.IsNullOrEmpty(_dataBaseRecordSearchFilter)
                ? curSection.Records
                : curSection.Records.Where(r => 
                    r.ID.ToString().Contains(_dataBaseRecordSearchFilter) ||
                    (!string.IsNullOrEmpty(r.CachedName) && r.CachedName.IndexOf(_dataBaseRecordSearchFilter, StringComparison.OrdinalIgnoreCase) >= 0)
                ).ToList();

            // Pagination
            int pageSize = 50;
            int totalPages = Mathf.Max(1, (filtered.Count + pageSize - 1) / pageSize);
            _dataBaseRecordPage = Mathf.Clamp(_dataBaseRecordPage, 0, totalPages - 1);

            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
            if (GUILayout.Button("|<", EditorStyles.toolbarButton, GUILayout.Width(24)) && _dataBaseRecordPage > 0) _dataBaseRecordPage = 0;
            if (GUILayout.Button("<", EditorStyles.toolbarButton, GUILayout.Width(22)) && _dataBaseRecordPage > 0) _dataBaseRecordPage--;
            GUILayout.Label($"Стор. {_dataBaseRecordPage + 1}/{totalPages} ({filtered.Count:N0} знайдено)", EditorStyles.centeredGreyMiniLabel);
            if (GUILayout.Button(">", EditorStyles.toolbarButton, GUILayout.Width(22)) && _dataBaseRecordPage < totalPages - 1) _dataBaseRecordPage++;
            if (GUILayout.Button(">|", EditorStyles.toolbarButton, GUILayout.Width(24)) && _dataBaseRecordPage < totalPages - 1) _dataBaseRecordPage = totalPages - 1;
            EditorGUILayout.EndHorizontal();

            // Records scroll view
            _dataBaseRecordScroll = EditorGUILayout.BeginScrollView(_dataBaseRecordScroll);
            int startIdx = _dataBaseRecordPage * pageSize;
            int count = Mathf.Min(pageSize, filtered.Count - startIdx);

            for (int i = 0; i < count; i++)
            {
                var rec = filtered[startIdx + i];
                bool isSelected = (_selectedDataBaseRecordIndex == rec.Index);

                // Ensure name is cached for visible records
                if (rec.CachedName == null)
                {
                    if (rec.DecompressedData == null)
                    {
                        DataBaseSerializer.DecompressRecord(curSection, rec);
                    }
                    if (rec.DecompressedData != null && rec.DecompressedData.Length >= 8)
                    {
                        uint idName = BitConverter.ToUInt32(rec.DecompressedData, 4);
                        rec.CachedName = DataBaseRecordInspector.ResolveName(idName);
                    }
                    else
                    {
                        rec.CachedName = string.Empty;
                    }
                }

                Color origBg = GUI.backgroundColor;
                if (isSelected)
                {
                    GUI.backgroundColor = new Color(0.25f, 0.6f, 1f, 1f);
                }
                else if (rec.IsModified)
                {
                    GUI.backgroundColor = new Color(0.8f, 1f, 0.8f, 1f);
                }

                string nameText = string.IsNullOrEmpty(rec.CachedName) ? "" : $" | {rec.CachedName}";
                string modText = rec.IsModified ? " ✏️" : "";
                string buttonLabel = $"TID: {rec.ID}{nameText}{modText}\n<color=#888888>Розмір: {curSection.ElemSize} Б (стиснуто: {rec.OriginalCompressedLen} Б)</color>";

                GUIStyle itemStyle = new GUIStyle(EditorStyles.miniButton)
                {
                    richText = true,
                    alignment = TextAnchor.MiddleLeft,
                    fixedHeight = 36,
                    padding = new RectOffset(6, 6, 2, 2)
                };

                if (GUILayout.Button(buttonLabel, itemStyle))
                {
                    _selectedDataBaseRecordIndex = rec.Index;
                    if (rec.DecompressedData == null)
                    {
                        DataBaseSerializer.DecompressRecord(curSection, rec);
                    }
                    if (rec.ParsedData == null)
                    {
                        rec.ParsedData = DataBaseRecordInspector.ParseRecord(curSection, rec);
                    }
                    GUI.FocusControl(null);
                }

                GUI.backgroundColor = origBg;
            }

            if (filtered.Count == 0)
            {
                EditorGUILayout.HelpBox("Записів не знайдено за заданим фільтром.", MessageType.Info);
            }

            EditorGUILayout.EndScrollView();
            EditorGUILayout.EndVertical();

            // ================= RIGHT: Record Inspector =================
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);

            if (_selectedDataBaseRecordIndex >= 0 && _selectedDataBaseRecordIndex < curSection.Records.Count)
            {
                var rec = curSection.Records[_selectedDataBaseRecordIndex];

                // Header Info
                EditorGUILayout.BeginHorizontal();
                string headerName = string.IsNullOrEmpty(rec.CachedName) ? "" : $" — «{rec.CachedName}»";
                EditorGUILayout.LabelField($"📦 {curSection.Name}  |  TID: {rec.ID}{headerName}", EditorStyles.boldLabel);
                GUILayout.FlexibleSpace();
                GUI.backgroundColor = new Color(1f, 0.45f, 0.45f);
                if (GUILayout.Button("🗑️ Видалити запис", EditorStyles.miniButton, GUILayout.Width(130)))
                {
                    if (EditorUtility.DisplayDialog("Видалити запис?", $"Ви впевнені, що хочете видалити запис TID {rec.ID} {(string.IsNullOrEmpty(rec.CachedName) ? "" : $"({rec.CachedName}) ")}з таблиці {curSection.Name}?\nЦю дію не можна буде скасувати без перезавантаження файлу.", "Так, видалити", "Скасувати"))
                    {
                        DeleteCurrentDataBaseRecord(curSection, rec);
                    }
                }
                GUI.backgroundColor = Color.white;
                EditorGUILayout.EndHorizontal();

                EditorGUILayout.LabelField($"Розмір розпакованого: {curSection.ElemSize} байт  |  Стиснуто: {rec.OriginalCompressedLen} байт  |  Статус: {(rec.IsModified ? "Змінено ✏️" : "Оригінал")}", EditorStyles.miniLabel);

                EditorGUILayout.Space(2);

                // View Mode Tabs: Structured Fields vs Raw Hex
                EditorGUILayout.BeginHorizontal();
                _dataBaseInspectorTab = GUILayout.Toolbar(_dataBaseInspectorTab, new string[] { "📋 Структуровані поля (Редактор)", "🔢 Raw Hex Редактор" }, EditorStyles.toolbarButton, GUILayout.Height(22));
                EditorGUILayout.EndHorizontal();

                EditorGUILayout.Space(4);

                if (_dataBaseInspectorTab == 0)
                {
                    // === Structured Fields Editor ===
                    EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
                    GUILayout.Label("Фільтр полів:", GUILayout.Width(80));
                    _dataBaseFieldSearchFilter = EditorGUILayout.TextField(_dataBaseFieldSearchFilter, EditorStyles.toolbarSearchField, GUILayout.Width(180));
                    if (GUILayout.Button("✕", EditorStyles.toolbarButton, GUILayout.Width(20)))
                    {
                        _dataBaseFieldSearchFilter = "";
                        GUI.FocusControl(null);
                    }

                    GUILayout.FlexibleSpace();

                    if (rec.IsModified && GUILayout.Button("↩️ Скинути до оригіналу", EditorStyles.toolbarButton, GUILayout.Width(150)))
                    {
                        // Reload original compressed data
                        rec.DecompressedData = null;
                        DataBaseSerializer.DecompressRecord(curSection, rec);
                        rec.ParsedData = DataBaseRecordInspector.ParseRecord(curSection, rec);
                        rec.IsModified = false;
                        _isDirty = _dataBaseSections.Any(s => s.Records.Any(r => r.IsModified));
                    }

                    EditorGUILayout.EndHorizontal();

                    // Parse record if not yet parsed
                    if (rec.ParsedData == null)
                    {
                        rec.ParsedData = DataBaseRecordInspector.ParseRecord(curSection, rec);
                    }

                    _dataBaseFieldScroll = EditorGUILayout.BeginScrollView(_dataBaseFieldScroll);

                    bool fieldModified = DataBaseRecordInspector.DrawRecordFields(curSection, rec.ParsedData, _dataBaseFieldSearchFilter);
                    if (fieldModified)
                    {
                        byte[] serializedBytes = DataBaseRecordInspector.SerializeRecord(curSection, rec.ParsedData);
                        if (serializedBytes != null)
                        {
                            rec.DecompressedData = serializedBytes;
                            rec.ID = rec.ParsedData.ID;
                            rec.CachedName = rec.ParsedData.ResolvedName;
                            rec.IsModified = true;
                            _isDirty = true;
                        }
                    }

                    EditorGUILayout.EndScrollView();
                }
                else
                {
                    // === Raw Hex Editor ===
                    if (rec.DecompressedData == null)
                    {
                        DataBaseSerializer.DecompressRecord(curSection, rec);
                    }

                    if (rec.DecompressedData != null)
                    {
                        _hexEditor.Draw(rec.DecompressedData, (modified) =>
                        {
                            rec.DecompressedData = modified;
                            rec.ID = BitConverter.ToUInt32(modified, 0);
                            rec.IsModified = true;
                            rec.ParsedData = null; // Re-parse on next switch
                            _isDirty = true;
                        });
                    }
                    else
                    {
                        EditorGUILayout.HelpBox("Не вдалося розпакувати запис zlib.", MessageType.Error);
                    }
                }
            }
            else
            {
                EditorGUILayout.HelpBox("Оберіть TID зі списку зліва або введіть значення у полі пошуку для перегляду та редагування полів.", MessageType.Info);
            }

            EditorGUILayout.EndVertical();

            EditorGUILayout.EndHorizontal();
        }

        private void EnsureSectionNamesCached(DataBaseSectionData sec)
        {
            if (sec == null || sec.Records == null) return;
            foreach (var r in sec.Records)
            {
                if (r.CachedName == null)
                {
                    if (r.DecompressedData == null)
                    {
                        DataBaseSerializer.DecompressRecord(sec, r);
                    }
                    if (r.DecompressedData != null && r.DecompressedData.Length >= 8)
                    {
                        uint idName = BitConverter.ToUInt32(r.DecompressedData, 4);
                        r.CachedName = DataBaseRecordInspector.ResolveName(idName);
                    }
                    else
                    {
                        r.CachedName = string.Empty;
                    }
                }
            }
        }

        private void ExportCurrentSectionToCsv(DataBaseSectionData sec)
        {
            if (sec == null || sec.Records == null || sec.Records.Count == 0)
            {
                EditorUtility.DisplayDialog("Експорт CSV", "Поточна таблиця не містить записів для експорту.", "OK");
                return;
            }

            string defaultName = $"{sec.Name}.csv";
            string path = EditorUtility.SaveFilePanel($"Експорт таблиці {sec.Name} у CSV", "", defaultName, "csv");
            if (string.IsNullOrEmpty(path)) return;

            var result = DataBaseCsvHandler.ExportSectionToCsv(sec, path);
            if (result.success)
            {
                _notificationMessage = result.message;
                _notificationType = MessageType.Info;
                EditorUtility.DisplayDialog("Експорт CSV", result.message, "OK");
            }
            else
            {
                _notificationMessage = result.message;
                _notificationType = MessageType.Error;
                EditorUtility.DisplayDialog("Помилка експорту CSV", result.message, "OK");
            }
        }

        private void ImportCurrentSectionFromCsv(DataBaseSectionData sec, bool replaceAll = false)
        {
            if (sec == null) return;
            string path = EditorUtility.OpenFilePanel(replaceAll ? $"Замінити таблицю {sec.Name} з CSV" : $"Імпорт таблиці {sec.Name} з CSV", "", "csv");
            if (string.IsNullOrEmpty(path)) return;

            if (replaceAll && !EditorUtility.DisplayDialog("Замінити таблицю?",
                $"Таблицю {sec.Name} ({sec.Records.Count:N0} записів) буде повністю замінено вмістом\n{Path.GetFileName(path)}.\n\nЗаписи, TID яких немає в CSV, буде видалено. До збереження файлу зміни можна скасувати кнопкою «↺ Скинути».",
                "Замінити", "Скасувати"))
                return;

            var result = DataBaseCsvHandler.ImportSectionFromCsv(sec, path, replaceAll);
            if (result.success)
            {
                if (result.updatedCount > 0 || result.addedCount > 0 || result.removedCount > 0)
                {
                    _isDirty = true;
                    _selectedDataBaseRecordIndex = -1;
                    _newDataBaseRecordTid = sec.Records.Count > 0 ? sec.Records.Max(r => r.ID) + 1 : 1;
                }
                _notificationMessage = result.message;
                _notificationType = MessageType.Info;
                EditorUtility.DisplayDialog("Імпорт CSV", result.message, "OK");
            }
            else
            {
                _notificationMessage = result.message;
                _notificationType = MessageType.Error;
                EditorUtility.DisplayDialog("Помилка імпорту CSV", result.message, "OK");
            }
        }

        private void CreateNewDataBaseRecord(DataBaseSectionData sec, uint tid, bool cloneFromSelected)
        {
            if (sec == null) return;
            if (tid == 0)
            {
                EditorUtility.DisplayDialog("Помилка", "TID не може дорівнювати 0.", "OK");
                return;
            }
            if (sec.Records.Any(r => r.ID == tid))
            {
                EditorUtility.DisplayDialog("Помилка", $"Запис з TID {tid} вже існує в таблиці {sec.Name}!", "OK");
                return;
            }

            DataBaseRecord newRec = null;
            if (cloneFromSelected && _selectedDataBaseRecordIndex >= 0 && _selectedDataBaseRecordIndex < sec.Records.Count)
            {
                var sourceRec = sec.Records[_selectedDataBaseRecordIndex];
                if (sourceRec.DecompressedData == null)
                {
                    DataBaseSerializer.DecompressRecord(sec, sourceRec);
                }
                if (sourceRec.ParsedData == null)
                {
                    sourceRec.ParsedData = DataBaseRecordInspector.ParseRecord(sec, sourceRec);
                }

                byte[] clonedBytes = (byte[])sourceRec.DecompressedData.Clone();
                Buffer.BlockCopy(BitConverter.GetBytes(tid), 0, clonedBytes, 0, 4);

                newRec = new DataBaseRecord(sec.Records.Count, tid, (ushort)clonedBytes.Length, null)
                {
                    DecompressedData = clonedBytes,
                    IsDecompressed = true,
                    IsModified = true,
                    CachedName = sourceRec.CachedName
                };

                newRec.ParsedData = DataBaseRecordInspector.ParseRecord(sec, newRec);
                if (newRec.ParsedData != null)
                {
                    newRec.ParsedData.ID = tid;
                }
            }
            else
            {
                var parsed = new ParsedRecord();
                DATA_BASE obj = DataMan.CreateTypeData(sec.Type);
                if (obj != null)
                {
                    obj.dataman = DataBaseRecordInspector.SharedDataMan;
                    parsed.ID = tid;
                    parsed.IdName = tid;
                    parsed.Obj = obj;
                    parsed.IsParsed = true;
                    parsed.ResolvedName = DataBaseRecordInspector.ResolveName(tid);

                    byte[] serBytes = DataBaseRecordInspector.SerializeRecord(sec, parsed);
                    if (serBytes == null)
                    {
                        serBytes = new byte[sec.ElemSize > 0 ? sec.ElemSize : 8];
                        Buffer.BlockCopy(BitConverter.GetBytes(tid), 0, serBytes, 0, 4);
                        Buffer.BlockCopy(BitConverter.GetBytes(tid), 0, serBytes, 4, 4);
                    }
                    if (sec.ElemSize == 0) sec.ElemSize = serBytes.Length;

                    newRec = new DataBaseRecord(sec.Records.Count, tid, (ushort)serBytes.Length, null)
                    {
                        DecompressedData = serBytes,
                        IsDecompressed = true,
                        IsModified = true,
                        CachedName = parsed.ResolvedName,
                        ParsedData = parsed
                    };
                }
            }

            if (newRec != null)
            {
                sec.Records.Add(newRec);
                sec.Records.Sort((a, b) => a.ID.CompareTo(b.ID));
                for (int i = 0; i < sec.Records.Count; i++)
                {
                    sec.Records[i].Index = i;
                }
                sec.RecordCount = (uint)sec.Records.Count;

                _selectedDataBaseRecordIndex = newRec.Index;
                _dataBaseRecordPage = newRec.Index / 50;

                _isDirty = true;
                _notificationMessage = $"Запис TID {tid} успішно додано до {sec.Name}!";
                _notificationType = MessageType.Info;

                _newDataBaseRecordTid = sec.Records.Max(r => r.ID) + 1;
            }
        }

        private void DeleteCurrentDataBaseRecord(DataBaseSectionData sec, DataBaseRecord rec)
        {
            if (sec == null || rec == null) return;
            sec.Records.Remove(rec);
            for (int i = 0; i < sec.Records.Count; i++)
            {
                sec.Records[i].Index = i;
            }
            sec.RecordCount = (uint)sec.Records.Count;
            _selectedDataBaseRecordIndex = -1;
            _isDirty = true;
            _notificationMessage = $"Запис TID {rec.ID} успішно видалено з {sec.Name}!";
            _notificationType = MessageType.Info;
        }

        #endregion

        private static string FormatBytes(long bytes)
        {
            if (bytes >= 1024 * 1024)
                return $"{(bytes / (1024f * 1024f)):F2} MB";
            if (bytes >= 1024)
                return $"{(bytes / 1024f):F1} KB";
            return $"{bytes} B";
        }
    }
}
