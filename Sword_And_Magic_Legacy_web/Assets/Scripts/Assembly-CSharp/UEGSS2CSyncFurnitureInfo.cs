using System.Text;
using GNET.Common;

public class UEGSS2CSyncFurnitureInfo : UEGSCmd
{
	public class Furniture_Info_GS
	{
		public int index;

		public int dir;

		public int cellX;

		public int cellZ;

		public int statu;

		public int tid;

		public virtual void UnMarshal(OctetsStreamLE os)
		{
			index = os.unmarshal_int();
			dir = os.unmarshal_int();
			cellX = os.unmarshal_int();
			cellZ = os.unmarshal_int();
			statu = os.unmarshal_int();
			tid = os.unmarshal_int();
		}

		public virtual void Clone(Furniture_Info_GS cloneInfo)
		{
			index = cloneInfo.index;
			dir = cloneInfo.dir;
			cellX = cloneInfo.cellX;
			cellZ = cloneInfo.cellZ;
			statu = cloneInfo.statu;
			tid = cloneInfo.tid;
		}
	}

	public class Furniture_Info_GS_AddPreViewInfo : Furniture_Info_GS
	{
		public int previewId;

		public override void UnMarshal(OctetsStreamLE os)
		{
			base.UnMarshal(os);
			previewId = os.unmarshal_int();
			previewId = ((previewId < 10000) ? (-1) : previewId);
		}

		public override void Clone(Furniture_Info_GS cloneInfo)
		{
			base.Clone(cloneInfo);
			if (cloneInfo is Furniture_Info_GS_AddPreViewInfo)
			{
				previewId = (cloneInfo as Furniture_Info_GS_AddPreViewInfo).previewId;
			}
		}
	}

	public class Maid_Info
	{
		public int index;

		public int tid;

		public void UnMarshal(OctetsStreamLE os)
		{
			index = os.unmarshal_int();
			tid = os.unmarshal_int();
		}
	}

	public int landmark_tid;

	public int home_tid;

	public long owner_id;

	public int name_size;

	public string owner_name;

	public int gender;

	public int size;

	public Furniture_Info_GS_AddPreViewInfo[] infos;

	public int maid_size;

	public Maid_Info[] maids;

	public Maid_Info _active;

	public UEGSS2CSyncFurnitureInfo()
		: base(299)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		landmark_tid = os.unmarshal_int();
		home_tid = os.unmarshal_int();
		owner_id = os.unmarshal_long();
		name_size = os.unmarshal_int();
		byte[] array = new byte[name_size];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = os.unmarshal_byte();
		}
		owner_name = Encoding.Unicode.GetString(array).TrimEnd(default(char));
		gender = os.unmarshal_int();
		size = os.unmarshal_int();
		infos = new Furniture_Info_GS_AddPreViewInfo[size];
		for (int j = 0; j < infos.Length; j++)
		{
			infos[j] = new Furniture_Info_GS_AddPreViewInfo();
			infos[j].UnMarshal(os);
		}
		maid_size = os.unmarshal_int();
		maids = new Maid_Info[maid_size];
		for (int k = 0; k < maids.Length; k++)
		{
			maids[k] = new Maid_Info();
			maids[k].UnMarshal(os);
		}
		_active = new Maid_Info();
		_active.UnMarshal(os);
	}
}
