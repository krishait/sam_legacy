using GNET.Common;

public class UEGSS2CMountEquipAllInfo : UEGSCmd
{
	public struct MountInfo
	{
		public int mountId;

		public int slotNum;

		public int[] slotsMountEquipId;

		public int[] cultivate_num;

		public int[] quality;
	}

	public uint power;

	public short mountSize;

	public MountInfo[] mountInfos;

	public UEGSS2CMountEquipAllInfo()
		: base(265)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		power = os.unmarshal_uint();
		mountSize = os.unmarshal_short();
		mountInfos = new MountInfo[mountSize];
		for (int i = 0; i < mountInfos.Length; i++)
		{
			mountInfos[i].mountId = os.unmarshal_int();
			mountInfos[i].slotNum = os.unmarshal_int();
			mountInfos[i].slotsMountEquipId = new int[mountInfos[i].slotNum];
			mountInfos[i].cultivate_num = new int[mountInfos[i].slotNum];
			mountInfos[i].quality = new int[mountInfos[i].slotNum];
			for (int j = 0; j < mountInfos[i].slotNum; j++)
			{
				mountInfos[i].slotsMountEquipId[j] = os.unmarshal_int();
				mountInfos[i].cultivate_num[j] = os.unmarshal_int();
				mountInfos[i].quality[j] = os.unmarshal_int();
			}
		}
	}
}
