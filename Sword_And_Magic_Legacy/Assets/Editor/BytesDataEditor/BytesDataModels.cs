using System;
using System.Collections.Generic;

namespace SAM.Editor.BytesData
{
    public enum BytesFileType
    {
        IDStringMap,
        TaskOrder,
        Skills,
        Tasks,
        DataBase,
        GenericBytes
    }

    [Serializable]
    public class StringEntry
    {
        public uint ID;
        public string Text;
        public bool IsDirty;

        public StringEntry() { }

        public StringEntry(uint id, string text)
        {
            ID = id;
            Text = text ?? string.Empty;
        }
    }

    [Serializable]
    public class TaskOrderEntry
    {
        public uint ID;
        public int Order;
        public bool IsDirty;

        public TaskOrderEntry() { }

        public TaskOrderEntry(uint id, int order)
        {
            ID = id;
            Order = order;
        }
    }

    public class SkillRecord
    {
        public int Index;
        public uint ID;
        public string InternalName;
        public string LocalizedName;
        public byte[] RawBytes;
        public bool IsModified;
        public SkillExpTypes.SKILL_DATA_BASE ParsedData;

        public SkillRecord(int index, uint id, byte[] rawBytes)
        {
            Index = index;
            ID = id;
            RawBytes = rawBytes;
        }
    }

    public class SkillSectionData
    {
        public string Name;
        public int ItemSize;
        public int Count;
        public int SectionIndex;
        public List<SkillRecord> Records = new List<SkillRecord>();
    }

    public class TaskRecord
    {
        public int Index;
        public uint TaskId;
        public uint TaskNameId;
        public uint TaskDescId;
        public string LocalizedName;
        public string LocalizedDesc;
        public UETaskDef.TaskType TaskType;
        public uint Quality;
        public byte[] RawBytes;
        public bool IsModified;
        public UETaskDef.UETask ParsedTask;

        public TaskRecord(int index, uint taskId, byte[] rawBytes)
        {
            Index = index;
            TaskId = taskId;
            RawBytes = rawBytes;
        }
    }

    public class TaskTargetRecord
    {
        public int Index;
        public byte[] RawBytes;
        public bool IsModified;
        public UETaskDef.UETask.TaskTarget ParsedTarget;

        public TaskTargetRecord(int index, byte[] rawBytes)
        {
            Index = index;
            RawBytes = rawBytes;
        }
    }

    public class TaskGroupOrderRecord
    {
        public int Index;
        public uint TaskId;
        public int OrderId;
        public bool IsModified;

        public TaskGroupOrderRecord(int index, uint taskId, int orderId)
        {
            Index = index;
            TaskId = taskId;
            OrderId = orderId;
        }
    }

    public class TasksDataFile
    {
        public uint Version;
        public uint DataVersion;
        public List<TaskRecord> Tasks = new List<TaskRecord>();
        public List<TaskTargetRecord> BountyTargets = new List<TaskTargetRecord>();
        public List<TaskTargetRecord> TreasureTargets = new List<TaskTargetRecord>();
        public List<TaskGroupOrderRecord> GroupOrders = new List<TaskGroupOrderRecord>();
    }

    public class DataBaseRecord
    {
        public int Index;
        public uint ID;
        public ushort OriginalCompressedLen;
        public byte[] CompressedData;
        public byte[] DecompressedData;
        public bool IsDecompressed;
        public bool IsModified;
        public string CachedName;
        public ParsedRecord ParsedData;

        public DataBaseRecord(int index, uint id, ushort compLen, byte[] compData)
        {
            Index = index;
            ID = id;
            OriginalCompressedLen = compLen;
            CompressedData = compData;
        }
    }

    public class DataBaseSectionData
    {
        public DATA_TYPE Type;
        public string Name;
        public int ElemSize;
        public uint RecordCount;
        public List<DataBaseRecord> Records = new List<DataBaseRecord>();
    }

    public class BytesFileInfo
    {
        public string RelativePath; // e.g. "Assets/bundleresources/data/ru_data_text.bytes"
        public string FileName;     // e.g. "ru_data_text.bytes"
        public string Category;     // e.g. "Російська (ru)"
        public long FileSize;
        public BytesFileType FileType;
    }
}
