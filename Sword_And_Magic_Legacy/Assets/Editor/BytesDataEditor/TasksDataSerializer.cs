using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace SAM.Editor.BytesData
{
    public static class TasksDataSerializer
    {
        private static Dictionary<uint, string> s_taskNames = new Dictionary<uint, string>();
        private static Dictionary<uint, string> s_taskTexts = new Dictionary<uint, string>();
        private static bool s_localizationLoaded = false;

        public static void EnsureLocalizationLoaded(string baseDataDir = "Assets/bundleresources/data")
        {
            if (s_localizationLoaded) return;
            s_taskNames.Clear();
            s_taskTexts.Clear();

            string[] prefixes = new[] { "ru_", "en_", "zhcn_", "zhtw_", "id_", "th_" };
            string namePrefix = "ru_";
            foreach (var p in prefixes)
            {
                if (File.Exists(Path.Combine(baseDataDir, $"{p}task_name.bytes")))
                {
                    namePrefix = p;
                    break;
                }
            }

            LoadStrings(Path.Combine(baseDataDir, $"{namePrefix}task_name.bytes"), s_taskNames);
            LoadStrings(Path.Combine(baseDataDir, $"{namePrefix}task_text.bytes"), s_taskTexts);

            s_localizationLoaded = true;
        }

        private static void LoadStrings(string filePath, Dictionary<uint, string> dict)
        {
            if (!File.Exists(filePath)) return;
            try
            {
                var list = IDStringMapSerializer.Load(filePath);
                foreach (var item in list)
                {
                    dict[item.ID] = item.Text;
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[TasksDataSerializer] Не вдалося завантажити {filePath}: {ex.Message}");
            }
        }

        public static string ResolveTaskName(uint id)
        {
            if (id == 0) return string.Empty;
            EnsureLocalizationLoaded();
            if (s_taskNames.TryGetValue(id, out string name)) return name;
            return string.Empty;
        }

        public static string ResolveTaskDesc(uint id)
        {
            if (id == 0) return string.Empty;
            EnsureLocalizationLoaded();
            if (s_taskTexts.TryGetValue(id, out string desc)) return desc;
            if (s_taskNames.TryGetValue(id, out string desc2)) return desc2;
            return string.Empty;
        }

        public static TasksDataFile Load(string filePath)
        {
            EnsureLocalizationLoaded();
            byte[] fileBytes = File.ReadAllBytes(filePath);

            var result = new TasksDataFile();

            using (MemoryStream ms = new MemoryStream(fileBytes))
            using (BinaryReader br = new BinaryReader(ms))
            {
                result.Version = br.ReadUInt32();
                result.DataVersion = br.ReadUInt32();

                int numTasks = br.ReadInt32();
                int numBounties = br.ReadInt32();
                int numTreasures = br.ReadInt32();
                int numOrders = br.ReadInt32();

                // 1. Main tasks
                result.Tasks = new List<TaskRecord>(numTasks);

                for (int i = 0; i < numTasks; i++)
                {
                    long startPos = ms.Position;
                    var uTask = new UETaskDef.UETask();
                    uTask.ReadData(br);
                    long endPos = ms.Position;

                    int len = (int)(endPos - startPos);
                    byte[] raw = new byte[len];
                    Array.Copy(fileBytes, startPos, raw, 0, len);

                    var rec = new TaskRecord(i, uTask.taskId, raw)
                    {
                        TaskNameId = uTask.taskName,
                        TaskDescId = uTask.taskDesc,
                        Quality = uTask.taskQuality,
                        TaskType = uTask.taskType,
                        LocalizedName = ResolveTaskName(uTask.taskName),
                        LocalizedDesc = ResolveTaskDesc(uTask.taskDesc),
                        ParsedTask = uTask
                    };
                    result.Tasks.Add(rec);
                }

                // 2. Bounty targets
                result.BountyTargets = new List<TaskTargetRecord>(numBounties);
                for (int l = 0; l < numBounties; l++)
                {
                    long startPos = ms.Position;
                    var target = new UETaskDef.UETask.TaskTarget();
                    target.ReadData(br);
                    long endPos = ms.Position;

                    int len = (int)(endPos - startPos);
                    byte[] raw = new byte[len];
                    Array.Copy(fileBytes, startPos, raw, 0, len);

                    result.BountyTargets.Add(new TaskTargetRecord(l, raw) { ParsedTarget = target });
                }

                // 3. Treasure targets
                result.TreasureTargets = new List<TaskTargetRecord>(numTreasures);
                for (int m = 0; m < numTreasures; m++)
                {
                    long startPos = ms.Position;
                    var target = new UETaskDef.UETask.TaskTarget();
                    target.ReadData(br);
                    long endPos = ms.Position;

                    int len = (int)(endPos - startPos);
                    byte[] raw = new byte[len];
                    Array.Copy(fileBytes, startPos, raw, 0, len);

                    result.TreasureTargets.Add(new TaskTargetRecord(m, raw) { ParsedTarget = target });
                }

                // 4. Group order ID mappings
                result.GroupOrders = new List<TaskGroupOrderRecord>(numOrders);
                for (int n = 0; n < numOrders; n++)
                {
                    uint taskId = br.ReadUInt32();
                    int orderId = br.ReadInt32();
                    result.GroupOrders.Add(new TaskGroupOrderRecord(n, taskId, orderId));
                }

                if (ms.Position != ms.Length)
                {
                    Debug.LogWarning($"[TasksDataSerializer] Залишились непрочитані байти в {filePath}: прочитано {ms.Position}/{ms.Length}");
                }
            }

            return result;
        }

        public static void UpdateTaskRawBytesHeader(TaskRecord rec)
        {
            if (rec == null || rec.RawBytes == null || rec.ParsedTask == null || rec.RawBytes.Length < 122) return;

            var t = rec.ParsedTask;
            byte[] raw = rec.RawBytes;

            BitConverter.GetBytes(t.taskId).CopyTo(raw, 0);
            BitConverter.GetBytes(t.taskName).CopyTo(raw, 4);
            BitConverter.GetBytes(t.taskDesc).CopyTo(raw, 8);
            BitConverter.GetBytes(t.taskQuality).CopyTo(raw, 12);
            raw[16] = (byte)(t.canBeShown ? 1 : 0);

            BitConverter.GetBytes(t.navParam.mapID).CopyTo(raw, 17);
            BitConverter.GetBytes(t.navParam.pos.pos.x).CopyTo(raw, 21);
            BitConverter.GetBytes(t.navParam.pos.pos.y).CopyTo(raw, 25);
            BitConverter.GetBytes(t.navParam.pos.pos.z).CopyTo(raw, 29);
            BitConverter.GetBytes(t.navRadius).CopyTo(raw, 33);
            raw[37] = (byte)(t.forceTrace ? 1 : 0);

            BitConverter.GetBytes((int)t.taskType).CopyTo(raw, 38);
            BitConverter.GetBytes(t.regionId).CopyTo(raw, 42);
            BitConverter.GetBytes(t.isIgnoreRegionAndMap).CopyTo(raw, 46);
            BitConverter.GetBytes(t.reginShowMode).CopyTo(raw, 50);
            BitConverter.GetBytes(t.subTargetMode).CopyTo(raw, 54);
            raw[58] = t.randomTargetNum;

            raw[59] = (byte)(t.deadUnreceive ? 1 : 0);
            raw[60] = (byte)(t.finishTask ? 1 : 0);
            raw[61] = (byte)(t.deadFail ? 1 : 0);
            raw[62] = (byte)(t.logoutFail ? 1 : 0);

            BitConverter.GetBytes(t.timeLimit).CopyTo(raw, 63);
            raw[67] = (byte)(t.absTime ? 1 : 0);
            BitConverter.GetBytes(t.availFrequency).CopyTo(raw, 68);
            BitConverter.GetBytes(t.timeInterval).CopyTo(raw, 72);

            raw[76] = (byte)(t.canRedo ? 1 : 0);
            raw[77] = (byte)(t.canRedoAfterFailure ? 1 : 0);
            raw[78] = (byte)(t.clearAsGiveUp ? 1 : 0);
            raw[79] = (byte)(t.needRecord ? 1 : 0);

            BitConverter.GetBytes((int)t.tiggerTiming).CopyTo(raw, 80);
            raw[84] = (byte)(t.clientTrigManually ? 1 : 0);
            raw[85] = (byte)(t.deathTrig ? 1 : 0);
            raw[86] = (byte)(t.recFinishCount ? 1 : 0);
            raw[87] = (byte)(t.incEvenWhenFail ? 1 : 0);
            BitConverter.GetBytes(t.maxFinishCount).CopyTo(raw, 88);

            // FinishClearTime at 92..115 (TaskTm: 6 ints = 24 bytes)
            BitConverter.GetBytes(t.finishClearTime.year).CopyTo(raw, 92);
            BitConverter.GetBytes(t.finishClearTime.month).CopyTo(raw, 96);
            BitConverter.GetBytes(t.finishClearTime.day).CopyTo(raw, 100);
            BitConverter.GetBytes(t.finishClearTime.hour).CopyTo(raw, 104);
            BitConverter.GetBytes(t.finishClearTime.min).CopyTo(raw, 108);
            BitConverter.GetBytes(t.finishClearTime.wday).CopyTo(raw, 112);

            BitConverter.GetBytes((int)t.finishTimeType).CopyTo(raw, 116);
            raw[120] = (byte)(t.clearSummonedUnitsOnEnd ? 1 : 0);
            raw[121] = (byte)(t.finishWhenSummonMonsterLost ? 1 : 0);

            // Update record model cached fields
            rec.TaskId = t.taskId;
            rec.TaskNameId = t.taskName;
            rec.TaskDescId = t.taskDesc;
            rec.Quality = t.taskQuality;
            rec.TaskType = t.taskType;
            rec.LocalizedName = ResolveTaskName(t.taskName);
            rec.LocalizedDesc = ResolveTaskDesc(t.taskDesc);
        }

        public static TaskRecord CloneTask(TaskRecord template, uint newTaskId)
        {
            if (template == null || template.RawBytes == null) return null;

            byte[] newRaw = new byte[template.RawBytes.Length];
            Array.Copy(template.RawBytes, newRaw, newRaw.Length);

            using (MemoryStream ms = new MemoryStream(newRaw))
            using (BinaryReader br = new BinaryReader(ms))
            {
                var newTask = new UETaskDef.UETask();
                newTask.ReadData(br);
                newTask.taskId = newTaskId;

                var newRec = new TaskRecord(0, newTaskId, newRaw)
                {
                    TaskNameId = newTask.taskName,
                    TaskDescId = newTask.taskDesc,
                    Quality = newTask.taskQuality,
                    TaskType = newTask.taskType,
                    LocalizedName = ResolveTaskName(newTask.taskName),
                    LocalizedDesc = ResolveTaskDesc(newTask.taskDesc),
                    ParsedTask = newTask,
                    IsModified = true
                };

                UpdateTaskRawBytesHeader(newRec);
                return newRec;
            }
        }

        public static void Save(string filePath, TasksDataFile file, bool backup = true)
        {
            if (file == null) return;

            if (backup && File.Exists(filePath))
            {
                File.Copy(filePath, filePath + ".bak", true);
            }

            using (FileStream fs = File.Create(filePath))
            using (BinaryWriter bw = new BinaryWriter(fs))
            {
                bw.Write(file.Version);
                bw.Write(file.DataVersion);

                bw.Write(file.Tasks.Count);
                bw.Write(file.BountyTargets.Count);
                bw.Write(file.TreasureTargets.Count);
                bw.Write(file.GroupOrders.Count);

                // 1. Tasks
                for (int i = 0; i < file.Tasks.Count; i++)
                {
                    var rec = file.Tasks[i];
                    if (rec.IsModified && rec.ParsedTask != null)
                    {
                        UpdateTaskRawBytesHeader(rec);
                    }
                    bw.Write(rec.RawBytes);
                }

                // 2. Bounty
                for (int l = 0; l < file.BountyTargets.Count; l++)
                {
                    bw.Write(file.BountyTargets[l].RawBytes);
                }

                // 3. Treasure
                for (int m = 0; m < file.TreasureTargets.Count; m++)
                {
                    bw.Write(file.TreasureTargets[m].RawBytes);
                }

                // 4. Group Orders
                for (int n = 0; n < file.GroupOrders.Count; n++)
                {
                    var o = file.GroupOrders[n];
                    bw.Write(o.TaskId);
                    bw.Write(o.OrderId);
                }
            }
        }
    }
}
