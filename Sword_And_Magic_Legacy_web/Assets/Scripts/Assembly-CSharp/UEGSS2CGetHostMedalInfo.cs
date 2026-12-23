using GNET.Common;

public class UEGSS2CGetHostMedalInfo : UEGSCmd
{
	public class SlotInfo
	{
		public bool isLock = true;

		public int medal_id;

		public byte[] content = new byte[28];
	}

	public int title_big_level;

	public int title_small_level;

	public SlotInfo[,] hostMedalInfo = new SlotInfo[5, 9];

	public UEGSS2CGetHostMedalInfo()
		: base(363)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		title_big_level = os.unmarshal_int();
		title_small_level = os.unmarshal_int();
		for (int i = 0; i < 5; i++)
		{
			for (int j = 0; j < 9; j++)
			{
				hostMedalInfo[i, j] = new SlotInfo();
				hostMedalInfo[i, j].isLock = os.unmarshal_byte() != 0;
				hostMedalInfo[i, j].medal_id = os.unmarshal_int();
				for (int k = 0; k < hostMedalInfo[i, j].content.Length; k++)
				{
					hostMedalInfo[i, j].content[k] = os.unmarshal_byte();
				}
			}
		}
	}
}
