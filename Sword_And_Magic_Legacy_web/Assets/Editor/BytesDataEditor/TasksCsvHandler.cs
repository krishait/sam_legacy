using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

namespace SAM.Editor.BytesData
{
    public static class TasksCsvHandler
    {
        public static void ExportTasksToCsv(TasksDataFile file, string filePath)
        {
            if (file == null || file.Tasks == null) return;

            var sb = new StringBuilder();
            sb.AppendLine("TaskId,TaskNameId,LocalizedName,TaskDescId,LocalizedDesc,Quality,TaskType,TimeLimit,TimeInterval,AvailFrequency,CanRedo,CanRedoAfterFailure,ClientTrigManually,CanBeShown,MapId,PosX,PosY,PosZ,NavRadius,ForceTrace,RegionId,MaxFinishCount");

            foreach (var rec in file.Tasks)
            {
                var t = rec.ParsedTask;
                if (t == null) continue;

                sb.AppendLine(string.Join(",", new string[]
                {
                    t.taskId.ToString(),
                    t.taskName.ToString(),
                    EscapeCsv(rec.LocalizedName ?? ""),
                    t.taskDesc.ToString(),
                    EscapeCsv(rec.LocalizedDesc ?? ""),
                    t.taskQuality.ToString(),
                    ((int)t.taskType).ToString(),
                    t.timeLimit.ToString(),
                    t.timeInterval.ToString(),
                    t.availFrequency.ToString(),
                    t.canRedo ? "1" : "0",
                    t.canRedoAfterFailure ? "1" : "0",
                    t.clientTrigManually ? "1" : "0",
                    t.canBeShown ? "1" : "0",
                    t.navParam.mapID.ToString(),
                    t.navParam.pos.pos.x.ToString("F2", System.Globalization.CultureInfo.InvariantCulture),
                    t.navParam.pos.pos.y.ToString("F2", System.Globalization.CultureInfo.InvariantCulture),
                    t.navParam.pos.pos.z.ToString("F2", System.Globalization.CultureInfo.InvariantCulture),
                    t.navRadius.ToString("F2", System.Globalization.CultureInfo.InvariantCulture),
                    t.forceTrace ? "1" : "0",
                    t.regionId.ToString(),
                    t.maxFinishCount.ToString()
                }));
            }

            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }

        public static (int updated, int added) ImportTasksFromCsv(TasksDataFile file, string filePath)
        {
            if (file == null || !File.Exists(filePath)) return (0, 0);

            var rows = ParseCsvFile(filePath);
            if (rows.Count < 2) return (0, 0);

            var header = rows[0].Select(h => h.Trim()).ToList();
            var dictTasks = file.Tasks.ToDictionary(r => r.TaskId, r => r);

            int updated = 0;
            int added = 0;

            var template = file.Tasks.FirstOrDefault();

            for (int r = 1; r < rows.Count; r++)
            {
                var row = rows[r];
                if (row.Count == 0 || string.IsNullOrWhiteSpace(row[0])) continue;

                if (!uint.TryParse(row[0].Trim(), out uint taskId)) continue;

                var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                for (int c = 0; c < Math.Min(header.Count, row.Count); c++)
                {
                    map[header[c]] = row[c];
                }

                if (!dictTasks.TryGetValue(taskId, out TaskRecord rec))
                {
                    rec = TasksDataSerializer.CloneTask(template, taskId);
                    if (rec == null) continue;
                    rec.Index = file.Tasks.Count;
                    file.Tasks.Add(rec);
                    dictTasks[taskId] = rec;
                    added++;
                }
                else
                {
                    updated++;
                }

                var t = rec.ParsedTask;
                if (t != null)
                {
                    if (map.TryGetValue("TaskNameId", out string tn) && uint.TryParse(tn, out uint tnVal)) t.taskName = tnVal;
                    if (map.TryGetValue("TaskDescId", out string td) && uint.TryParse(td, out uint tdVal)) t.taskDesc = tdVal;
                    if (map.TryGetValue("Quality", out string q) && uint.TryParse(q, out uint qVal)) t.taskQuality = qVal;
                    if (map.TryGetValue("TaskType", out string tt) && int.TryParse(tt, out int ttVal)) t.taskType = (UETaskDef.TaskType)ttVal;
                    if (map.TryGetValue("TimeLimit", out string tl) && uint.TryParse(tl, out uint tlVal)) t.timeLimit = tlVal;
                    if (map.TryGetValue("TimeInterval", out string ti) && uint.TryParse(ti, out uint tiVal)) t.timeInterval = tiVal;
                    if (map.TryGetValue("AvailFrequency", out string af) && uint.TryParse(af, out uint afVal)) t.availFrequency = afVal;
                    if (map.TryGetValue("CanRedo", out string cr) && int.TryParse(cr, out int crVal)) t.canRedo = crVal != 0;
                    if (map.TryGetValue("CanRedoAfterFailure", out string crf) && int.TryParse(crf, out int crfVal)) t.canRedoAfterFailure = crfVal != 0;
                    if (map.TryGetValue("ClientTrigManually", out string ctm) && int.TryParse(ctm, out int ctmVal)) t.clientTrigManually = ctmVal != 0;
                    if (map.TryGetValue("CanBeShown", out string cbs) && int.TryParse(cbs, out int cbsVal)) t.canBeShown = cbsVal != 0;
                    if (map.TryGetValue("MapId", out string mid) && int.TryParse(mid, out int midVal)) t.navParam.mapID = midVal;
                    if (map.TryGetValue("PosX", out string px) && float.TryParse(px, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float pxVal)) t.navParam.pos.pos.x = pxVal;
                    if (map.TryGetValue("PosY", out string py) && float.TryParse(py, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float pyVal)) t.navParam.pos.pos.y = pyVal;
                    if (map.TryGetValue("PosZ", out string pz) && float.TryParse(pz, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float pzVal)) t.navParam.pos.pos.z = pzVal;
                    if (map.TryGetValue("NavRadius", out string nr) && float.TryParse(nr, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float nrVal)) t.navRadius = nrVal;
                    if (map.TryGetValue("ForceTrace", out string ft) && int.TryParse(ft, out int ftVal)) t.forceTrace = ftVal != 0;
                    if (map.TryGetValue("RegionId", out string rid) && uint.TryParse(rid, out uint ridVal)) t.regionId = ridVal;
                    if (map.TryGetValue("MaxFinishCount", out string mfc) && uint.TryParse(mfc, out uint mfcVal)) t.maxFinishCount = mfcVal;

                    rec.IsModified = true;
                    TasksDataSerializer.UpdateTaskRawBytesHeader(rec);
                }
            }

            return (updated, added);
        }

        private static string EscapeCsv(string s)
        {
            if (string.IsNullOrEmpty(s)) return "\"\"";
            if (s.Contains(",") || s.Contains("\"") || s.Contains("\n") || s.Contains("\r"))
            {
                return "\"" + s.Replace("\"", "\"\"") + "\"";
            }
            return s;
        }

        private static List<List<string>> ParseCsvFile(string filePath)
        {
            var rows = new List<List<string>>();
            string content = File.ReadAllText(filePath, Encoding.UTF8);

            var curRow = new List<string>();
            var curField = new StringBuilder();
            bool inQuotes = false;

            for (int i = 0; i < content.Length; i++)
            {
                char c = content[i];

                if (inQuotes)
                {
                    if (c == '"')
                    {
                        if (i + 1 < content.Length && content[i + 1] == '"')
                        {
                            curField.Append('"');
                            i++;
                        }
                        else
                        {
                            inQuotes = false;
                        }
                    }
                    else
                    {
                        curField.Append(c);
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
                        curRow.Add(curField.ToString());
                        curField.Clear();
                    }
                    else if (c == '\r')
                    {
                        if (i + 1 < content.Length && content[i + 1] == '\n') i++;
                        curRow.Add(curField.ToString());
                        curField.Clear();
                        rows.Add(curRow);
                        curRow = new List<string>();
                    }
                    else if (c == '\n')
                    {
                        curRow.Add(curField.ToString());
                        curField.Clear();
                        rows.Add(curRow);
                        curRow = new List<string>();
                    }
                    else
                    {
                        curField.Append(c);
                    }
                }
            }

            if (curField.Length > 0 || curRow.Count > 0)
            {
                curRow.Add(curField.ToString());
                rows.Add(curRow);
            }

            return rows;
        }
    }
}
