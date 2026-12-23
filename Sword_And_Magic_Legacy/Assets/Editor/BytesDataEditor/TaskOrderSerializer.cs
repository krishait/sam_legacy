using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace SAM.Editor.BytesData
{
    public static class TaskOrderSerializer
    {
        public static (int version, List<TaskOrderEntry> entries) Load(string filePath)
        {
            byte[] data = File.ReadAllBytes(filePath);
            using (MemoryStream ms = new MemoryStream(data))
            using (BinaryReader br = new BinaryReader(ms))
            {
                int version = br.ReadInt32();
                int count = br.ReadInt32();
                var list = new List<TaskOrderEntry>(count);
                for (int i = 0; i < count; i++)
                {
                    uint id = br.ReadUInt32();
                    int order = br.ReadInt32();
                    list.Add(new TaskOrderEntry(id, order));
                }
                return (version, list);
            }
        }

        public static void Save(string filePath, int version, List<TaskOrderEntry> entries, bool backup = true)
        {
            if (backup && File.Exists(filePath))
            {
                File.Copy(filePath, filePath + ".bak", true);
            }

            using (FileStream fs = File.Create(filePath))
            using (BinaryWriter bw = new BinaryWriter(fs))
            {
                bw.Write(version);
                bw.Write(entries.Count);
                for (int i = 0; i < entries.Count; i++)
                {
                    bw.Write(entries[i].ID);
                    bw.Write(entries[i].Order);
                }
            }
        }

        public static void ExportCsv(string filePath, List<TaskOrderEntry> entries)
        {
            var sb = new StringBuilder();
            sb.AppendLine("TaskID,Order");
            for (int i = 0; i < entries.Count; i++)
            {
                sb.AppendLine($"{entries[i].ID},{entries[i].Order}");
            }
            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }

        public static List<TaskOrderEntry> ImportCsv(string filePath)
        {
            string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);
            var result = new List<TaskOrderEntry>();
            bool isHeader = true;

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                if (isHeader)
                {
                    isHeader = false;
                    if (line.StartsWith("TaskID", StringComparison.OrdinalIgnoreCase))
                        continue;
                }

                string[] parts = line.Split(',');
                if (parts.Length >= 2 &&
                    uint.TryParse(parts[0].Trim(), out uint id) &&
                    int.TryParse(parts[1].Trim(), out int order))
                {
                    result.Add(new TaskOrderEntry(id, order));
                }
            }
            return result;
        }
    }
}
