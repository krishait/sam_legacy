using System;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace SAM.Editor.BytesData
{
    public class HexEditorControl
    {
        private Vector2 _scrollPos;
        private int _selectedOffset = 0;
        private string _jumpOffsetStr = "0";
        private string _searchStr = "";
        private bool _searchAsHex = false;
        private string _editHexInput = "";
        private string _statusMsg = "";

        // Formats for Inspector
        private string _editInt32Str = "";
        private string _editFloatStr = "";
        private string _editUInt32Str = "";

        private const float RowHeight = 18f;
        private const int BytesPerRow = 16;

        public void Draw(byte[] data, Action<byte[]> onDataModified)
        {
            if (data == null || data.Length == 0)
            {
                EditorGUILayout.HelpBox("Дані відсутні або порожні.", MessageType.Info);
                return;
            }

            // --- Top Toolbar ---
            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
            GUILayout.Label($"Всього байтів: {data.Length:N0} (0x{data.Length:X})", GUILayout.Width(200));

            GUILayout.Space(10);
            GUILayout.Label("Перейти до зміщення: 0x", GUILayout.Width(135));
            _jumpOffsetStr = EditorGUILayout.TextField(_jumpOffsetStr, EditorStyles.toolbarTextField, GUILayout.Width(80));
            if (GUILayout.Button("Перейти", EditorStyles.toolbarButton, GUILayout.Width(60)))
            {
                JumpToOffset(data.Length);
            }

            GUILayout.Space(15);
            GUILayout.Label("Пошук:", GUILayout.Width(50));
            _searchStr = EditorGUILayout.TextField(_searchStr, EditorStyles.toolbarTextField, GUILayout.Width(120));
            _searchAsHex = GUILayout.Toggle(_searchAsHex, "Hex", EditorStyles.toolbarButton, GUILayout.Width(40));
            if (GUILayout.Button("Шукати далі", EditorStyles.toolbarButton, GUILayout.Width(80)))
            {
                SearchNext(data);
            }

            GUILayout.FlexibleSpace();
            EditorGUILayout.EndHorizontal();

            // --- Virtualized Hex Grid ---
            int totalRows = (data.Length + BytesPerRow - 1) / BytesPerRow;
            float totalHeight = totalRows * RowHeight;

            Rect outerRect = GUILayoutUtility.GetRect(0, 10000, 200, 350);
            Rect viewRect = new Rect(0, 0, outerRect.width - 20, totalHeight);

            _scrollPos = GUI.BeginScrollView(outerRect, _scrollPos, viewRect);

            int startRow = Mathf.Max(0, (int)(_scrollPos.y / RowHeight));
            int visibleRowCount = (int)(outerRect.height / RowHeight) + 2;
            int endRow = Mathf.Min(totalRows, startRow + visibleRowCount);

            GUIStyle monoStyle = new GUIStyle(EditorStyles.label)
            {
                font = Font.CreateDynamicFontFromOSFont("Consolas", 12),
                alignment = TextAnchor.MiddleLeft,
                richText = true,
                padding = new RectOffset(2, 2, 0, 0)
            };

            for (int r = startRow; r < endRow; r++)
            {
                float rowY = r * RowHeight;
                int rowOffset = r * BytesPerRow;
                int rowBytesCount = Mathf.Min(BytesPerRow, data.Length - rowOffset);

                StringBuilder hexPart = new StringBuilder(60);
                StringBuilder asciiPart = new StringBuilder(20);

                for (int b = 0; b < BytesPerRow; b++)
                {
                    int currentByteOffset = rowOffset + b;
                    if (b < rowBytesCount)
                    {
                        byte val = data[currentByteOffset];
                        bool isSelected = (currentByteOffset == _selectedOffset);

                        if (isSelected)
                            hexPart.Append($"<color=#3897f0><b>{val:X2}</b></color> ");
                        else
                            hexPart.Append($"{val:X2} ");

                        if (b == 7) hexPart.Append(" ");

                        char c = (val >= 32 && val <= 126) ? (char)val : '.';
                        if (isSelected)
                            asciiPart.Append($"<color=#3897f0><b>{c}</b></color>");
                        else
                            asciiPart.Append(c);
                    }
                    else
                    {
                        hexPart.Append("   ");
                        if (b == 7) hexPart.Append(" ");
                        asciiPart.Append(" ");
                    }
                }

                string lineStr = $"<color=#888888>{rowOffset:X8}:</color>  {hexPart} | {asciiPart}";
                Rect rowRect = new Rect(4, rowY, viewRect.width - 8, RowHeight);

                // Handle row clicks
                if (Event.current.type == EventType.MouseDown && rowRect.Contains(Event.current.mousePosition))
                {
                    float mouseX = Event.current.mousePosition.x - 4;
                    // Approximate column detection:
                    // Offset: ~80px, Hex: ~320px
                    if (mouseX > 85 && mouseX < 450)
                    {
                        int clickedCol = Mathf.Clamp((int)((mouseX - 85) / 22), 0, rowBytesCount - 1);
                        _selectedOffset = rowOffset + clickedCol;
                        UpdateInspectFields(data);
                        Event.current.Use();
                    }
                }

                GUI.Label(rowRect, lineStr, monoStyle);
            }

            GUI.EndScrollView();

            // --- Bottom Inspector & Editor for selected offset ---
            DrawByteInspector(data, onDataModified);
        }

        private void DrawByteInspector(byte[] data, Action<byte[]> onDataModified)
        {
            if (_selectedOffset < 0 || _selectedOffset >= data.Length)
                _selectedOffset = 0;

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField($"🔍 Інспектор зміщення: 0x{_selectedOffset:X8} ({_selectedOffset:N0})", EditorStyles.boldLabel);

            EditorGUILayout.BeginHorizontal();

            // Byte / Hex view & edit
            EditorGUILayout.BeginVertical(GUILayout.Width(180));
            byte curByte = data[_selectedOffset];
            EditorGUILayout.LabelField($"Hex Byte: 0x{curByte:X2} ({curByte})");
            EditorGUILayout.BeginHorizontal();
            _editHexInput = EditorGUILayout.TextField(_editHexInput, GUILayout.Width(60));
            if (GUILayout.Button("Записати Hex", GUILayout.Width(95)))
            {
                if (byte.TryParse(_editHexInput, System.Globalization.NumberStyles.HexNumber, null, out byte newB))
                {
                    data[_selectedOffset] = newB;
                    onDataModified?.Invoke(data);
                    UpdateInspectFields(data);
                    _statusMsg = $"Записано 0x{newB:X2} за адресою 0x{_selectedOffset:X8}";
                }
            }
            EditorGUILayout.EndHorizontal();
            EditorGUILayout.EndVertical();

            // Int32 view & edit
            if (_selectedOffset + 4 <= data.Length)
            {
                EditorGUILayout.BeginVertical(GUILayout.Width(220));
                int curInt = BitConverter.ToInt32(data, _selectedOffset);
                EditorGUILayout.LabelField($"Int32: {curInt}");
                EditorGUILayout.BeginHorizontal();
                _editInt32Str = EditorGUILayout.TextField(_editInt32Str, GUILayout.Width(110));
                if (GUILayout.Button("Записати", GUILayout.Width(80)))
                {
                    if (int.TryParse(_editInt32Str, out int newInt))
                    {
                        byte[] intBytes = BitConverter.GetBytes(newInt);
                        Buffer.BlockCopy(intBytes, 0, data, _selectedOffset, 4);
                        onDataModified?.Invoke(data);
                        UpdateInspectFields(data);
                        _statusMsg = $"Записано Int32 {newInt} за адресою 0x{_selectedOffset:X8}";
                    }
                }
                EditorGUILayout.EndHorizontal();
                EditorGUILayout.EndVertical();

                // Float view & edit
                EditorGUILayout.BeginVertical(GUILayout.Width(220));
                float curFloat = BitConverter.ToSingle(data, _selectedOffset);
                EditorGUILayout.LabelField($"Float: {curFloat:F4}");
                EditorGUILayout.BeginHorizontal();
                _editFloatStr = EditorGUILayout.TextField(_editFloatStr, GUILayout.Width(110));
                if (GUILayout.Button("Записати", GUILayout.Width(80)))
                {
                    if (float.TryParse(_editFloatStr, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float newFloat))
                    {
                        byte[] floatBytes = BitConverter.GetBytes(newFloat);
                        Buffer.BlockCopy(floatBytes, 0, data, _selectedOffset, 4);
                        onDataModified?.Invoke(data);
                        UpdateInspectFields(data);
                        _statusMsg = $"Записано Float {newFloat} за адресою 0x{_selectedOffset:X8}";
                    }
                }
                EditorGUILayout.EndHorizontal();
                EditorGUILayout.EndVertical();
            }

            // UInt32 view
            if (_selectedOffset + 4 <= data.Length)
            {
                EditorGUILayout.BeginVertical(GUILayout.Width(160));
                uint curUInt = BitConverter.ToUInt32(data, _selectedOffset);
                EditorGUILayout.LabelField($"UInt32 / ID: {curUInt}");
                EditorGUILayout.EndVertical();
            }

            EditorGUILayout.EndHorizontal();

            if (!string.IsNullOrEmpty(_statusMsg))
            {
                EditorGUILayout.HelpBox(_statusMsg, MessageType.Info);
            }

            EditorGUILayout.EndVertical();
        }

        private void UpdateInspectFields(byte[] data)
        {
            if (_selectedOffset >= 0 && _selectedOffset < data.Length)
            {
                _editHexInput = $"{data[_selectedOffset]:X2}";
                if (_selectedOffset + 4 <= data.Length)
                {
                    _editInt32Str = BitConverter.ToInt32(data, _selectedOffset).ToString();
                    _editFloatStr = BitConverter.ToSingle(data, _selectedOffset).ToString("F4", System.Globalization.CultureInfo.InvariantCulture);
                    _editUInt32Str = BitConverter.ToUInt32(data, _selectedOffset).ToString();
                }
            }
        }

        private void JumpToOffset(int maxLen)
        {
            if (int.TryParse(_jumpOffsetStr, System.Globalization.NumberStyles.HexNumber, null, out int offset) ||
                int.TryParse(_jumpOffsetStr, out offset))
            {
                if (offset >= 0 && offset < maxLen)
                {
                    _selectedOffset = offset;
                    int targetRow = offset / BytesPerRow;
                    _scrollPos.y = targetRow * RowHeight;
                    _statusMsg = $"Перейдено до 0x{offset:X8}";
                }
            }
        }

        private void SearchNext(byte[] data)
        {
            if (string.IsNullOrEmpty(_searchStr)) return;

            byte[] pattern;
            if (_searchAsHex)
            {
                string cleanHex = _searchStr.Replace(" ", "").Trim();
                if (cleanHex.Length % 2 != 0) cleanHex = "0" + cleanHex;
                pattern = new byte[cleanHex.Length / 2];
                for (int i = 0; i < pattern.Length; i++)
                {
                    pattern[i] = Convert.ToByte(cleanHex.Substring(i * 2, 2), 16);
                }
            }
            else
            {
                pattern = Encoding.UTF8.GetBytes(_searchStr);
            }

            int startSearch = _selectedOffset + 1;
            int found = IndexOf(data, pattern, startSearch);
            if (found == -1 && startSearch > 0)
            {
                // Wrap around
                found = IndexOf(data, pattern, 0);
            }

            if (found != -1)
            {
                _selectedOffset = found;
                int targetRow = found / BytesPerRow;
                _scrollPos.y = targetRow * RowHeight;
                _statusMsg = $"Знайдено за зміщенням 0x{found:X8}";
            }
            else
            {
                _statusMsg = "Нічого не знайдено.";
            }
        }

        private static int IndexOf(byte[] source, byte[] pattern, int startIndex)
        {
            if (pattern.Length == 0 || startIndex >= source.Length) return -1;
            for (int i = startIndex; i <= source.Length - pattern.Length; i++)
            {
                bool match = true;
                for (int j = 0; j < pattern.Length; j++)
                {
                    if (source[i + j] != pattern[j])
                    {
                        match = false;
                        break;
                    }
                }
                if (match) return i;
            }
            return -1;
        }
    }
}
