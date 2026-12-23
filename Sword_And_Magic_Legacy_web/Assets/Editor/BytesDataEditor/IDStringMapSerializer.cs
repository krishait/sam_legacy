using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace SAM.Editor.BytesData
{
    public static class IDStringMapSerializer
    {
        public static List<StringEntry> Load(string filePath)
        {
            byte[] data = File.ReadAllBytes(filePath);
            using (MemoryStream ms = new MemoryStream(data))
            using (BinaryReader br = new BinaryReader(ms))
            {
                int count = br.ReadInt32();
                var list = new List<StringEntry>(count);
                for (int i = 0; i < count; i++)
                {
                    uint id = br.ReadUInt32();
                    int len = br.ReadInt32();
                    string str = string.Empty;
                    if (len > 0)
                    {
                        byte[] bytes = br.ReadBytes(len * 2);
                        str = Encoding.Unicode.GetString(bytes).TrimEnd('\0');
                    }
                    list.Add(new StringEntry(id, str));
                }
                return list;
            }
        }

        public static void Save(string filePath, List<StringEntry> entries, bool backup = true)
        {
            if (backup && File.Exists(filePath))
            {
                string bakPath = filePath + ".bak";
                File.Copy(filePath, bakPath, true);
            }

            using (FileStream fs = File.Create(filePath))
            using (BinaryWriter bw = new BinaryWriter(fs))
            {
                bw.Write(entries.Count);
                for (int i = 0; i < entries.Count; i++)
                {
                    var e = entries[i];
                    bw.Write(e.ID);
                    string str = e.Text ?? string.Empty;
                    bw.Write(str.Length);
                    if (str.Length > 0)
                    {
                        byte[] bytes = Encoding.Unicode.GetBytes(str);
                        bw.Write(bytes);
                    }
                }
            }
        }

        #region CSV / TSV / JSON Export & Import

        public static void ExportCsv(string filePath, List<StringEntry> entries)
        {
            var sb = new StringBuilder();
            sb.AppendLine("ID,Text");
            for (int i = 0; i < entries.Count; i++)
            {
                var e = entries[i];
                sb.AppendLine($"{e.ID},{EscapeCsv(e.Text)}");
            }
            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }

        public static void ExportTsv(string filePath, List<StringEntry> entries)
        {
            var sb = new StringBuilder();
            sb.AppendLine("ID\tText");
            for (int i = 0; i < entries.Count; i++)
            {
                var e = entries[i];
                string escaped = (e.Text ?? string.Empty).Replace("\r\n", "\\n").Replace("\n", "\\n").Replace("\r", "\\n");
                sb.AppendLine($"{e.ID}\t{escaped}");
            }
            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }

        public static void ExportJson(string filePath, List<StringEntry> entries)
        {
            var sb = new StringBuilder();
            sb.AppendLine("[");
            for (int i = 0; i < entries.Count; i++)
            {
                var e = entries[i];
                string comma = (i < entries.Count - 1) ? "," : "";
                sb.AppendLine($"  {{ \"id\": {e.ID}, \"text\": \"{EscapeJson(e.Text)}\" }}{comma}");
            }
            sb.AppendLine("]");
            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }

        public static List<StringEntry> ImportCsv(string filePath)
        {
            string content = File.ReadAllText(filePath, Encoding.UTF8);
            var result = new List<StringEntry>();
            var records = ParseCsv(content);

            bool isHeader = true;
            foreach (var row in records)
            {
                if (row.Count < 2) continue;
                if (isHeader)
                {
                    isHeader = false;
                    if (row[0].Trim().Equals("ID", StringComparison.OrdinalIgnoreCase))
                        continue;
                }

                if (uint.TryParse(row[0].Trim(), out uint id))
                {
                    result.Add(new StringEntry(id, row[1]));
                }
            }
            return result;
        }

        public static List<StringEntry> ImportTsv(string filePath)
        {
            string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);
            var result = new List<StringEntry>();
            bool isHeader = true;

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                if (isHeader)
                {
                    isHeader = false;
                    if (line.StartsWith("ID\t", StringComparison.OrdinalIgnoreCase))
                        continue;
                }

                string[] parts = line.Split('\t');
                if (parts.Length >= 2 && uint.TryParse(parts[0].Trim(), out uint id))
                {
                    string text = parts[1].Replace("\\n", "\n");
                    result.Add(new StringEntry(id, text));
                }
            }
            return result;
        }

        public static List<StringEntry> ImportJson(string filePath)
        {
            string json = File.ReadAllText(filePath, Encoding.UTF8);
            var result = new List<StringEntry>();

            // Simple robust regex/scanner for JSON list of { "id": ..., "text": "..." }
            var matches = System.Text.RegularExpressions.Regex.Matches(json,
                @"\{\s*""id""\s*:\s*(\d+)\s*,\s*""text""\s*:\s*""((?:\\.|[^""\\])*)""\s*\}",
                System.Text.RegularExpressions.RegexOptions.Singleline);

            foreach (System.Text.RegularExpressions.Match m in matches)
            {
                if (uint.TryParse(m.Groups[1].Value, out uint id))
                {
                    string text = UnescapeJson(m.Groups[2].Value);
                    result.Add(new StringEntry(id, text));
                }
            }
            return result;
        }

        private static string EscapeCsv(string text)
        {
            if (string.IsNullOrEmpty(text)) return "\"\"";
            bool mustQuote = text.Contains(",") || text.Contains("\"") || text.Contains("\n") || text.Contains("\r");
            string replaced = text.Replace("\"", "\"\"");
            return mustQuote ? $"\"{replaced}\"" : replaced;
        }

        private static List<List<string>> ParseCsv(string text)
        {
            var rows = new List<List<string>>();
            var currentRow = new List<string>();
            var cell = new StringBuilder();
            bool inQuotes = false;

            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                if (inQuotes)
                {
                    if (c == '"')
                    {
                        if (i + 1 < text.Length && text[i + 1] == '"')
                        {
                            cell.Append('"');
                            i++; // skip escaped quote
                        }
                        else
                        {
                            inQuotes = false;
                        }
                    }
                    else
                    {
                        cell.Append(c);
                    }
                }
                else
                {
                    if (c == '"')
                    {
                        inQuotes = true;
                    }
                    else if (c == ',')
                    {
                        currentRow.Add(cell.ToString());
                        cell.Clear();
                    }
                    else if (c == '\r')
                    {
                        if (i + 1 < text.Length && text[i + 1] == '\n') i++;
                        currentRow.Add(cell.ToString());
                        cell.Clear();
                        rows.Add(currentRow);
                        currentRow = new List<string>();
                    }
                    else if (c == '\n')
                    {
                        currentRow.Add(cell.ToString());
                        cell.Clear();
                        rows.Add(currentRow);
                        currentRow = new List<string>();
                    }
                    else
                    {
                        cell.Append(c);
                    }
                }
            }

            if (cell.Length > 0 || currentRow.Count > 0)
            {
                currentRow.Add(cell.ToString());
                rows.Add(currentRow);
            }

            return rows;
        }

        private static string EscapeJson(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            var sb = new StringBuilder();
            foreach (char c in s)
            {
                switch (c)
                {
                    case '\\': sb.Append("\\\\"); break;
                    case '"': sb.Append("\\\""); break;
                    case '\n': sb.Append("\\n"); break;
                    case '\r': sb.Append("\\r"); break;
                    case '\t': sb.Append("\\t"); break;
                    default: sb.Append(c); break;
                }
            }
            return sb.ToString();
        }

        private static string UnescapeJson(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return System.Text.RegularExpressions.Regex.Unescape(s);
        }

        #endregion
    }
}
