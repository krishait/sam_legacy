using System.IO;

public class WIPEOUT_WEEK_TASK_CONFIG : DATA_CONFIG
{
	public struct TASK_INFO
	{
		public uint task_id;

		public uint item_tid;

		public int item_num;
	}

	public TASK_INFO[] taskInfos = new TASK_INFO[30];

	public override void load_data(BinaryReader br)
	{
		for (int i = 0; i < taskInfos.Length; i++)
		{
			taskInfos[i].task_id = br.ReadUInt32();
			taskInfos[i].item_tid = br.ReadUInt32();
			taskInfos[i].item_num = br.ReadInt32();
		}
	}
}
