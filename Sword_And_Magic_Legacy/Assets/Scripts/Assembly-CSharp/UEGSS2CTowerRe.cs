using GNET.Common;

public class UEGSS2CTowerRe : UEGSCmd
{
	public class TowerLayerInfo
	{
		public int fasttime;
	}

	public byte mode;

	public int challenge_resist_time;

	public int challenge_buy_limit;

	public int Layer_num;

	public TowerLayerInfo[] TowerInfos;

	public UEGSS2CTowerRe()
		: base(333)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		mode = os.unmarshal_byte();
		challenge_resist_time = os.unmarshal_int();
		challenge_buy_limit = os.unmarshal_int();
		Layer_num = os.unmarshal_int();
		if (Layer_num > 0)
		{
			TowerInfos = new TowerLayerInfo[Layer_num];
			for (int i = 0; i < TowerInfos.Length; i++)
			{
				TowerInfos[i] = new TowerLayerInfo();
				TowerInfos[i].fasttime = os.unmarshal_int();
			}
		}
	}
}
