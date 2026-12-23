using GNET.Common;

public class UEGSS2CCampWarProgress : UEGSCmd
{
	public int towersNum;

	public int[][] towers;

	public int strongpointNum;

	public int[][] strongpoints;

	public UEGSS2CCampWarProgress()
		: base(272)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		CampBattleConfig campBattleConfig = UEDataUtil.GetCampBattleConfig();
		if (campBattleConfig == null)
		{
			return;
		}
		towersNum = os.unmarshal_int();
		int num = towersNum / 2;
		towers = new int[2][];
		for (int i = 0; i < towers.Length; i++)
		{
			towers[i] = new int[num];
			for (int j = 0; j < towers[i].Length; j++)
			{
				towers[i][j] = os.unmarshal_int();
			}
		}
		strongpointNum = os.unmarshal_int();
		strongpoints = new int[2][];
		int num2 = strongpointNum / 2;
		for (int k = 0; k < strongpoints.Length; k++)
		{
			strongpoints[k] = new int[num2];
			for (int l = 0; l < strongpoints[k].Length; l++)
			{
				strongpoints[k][l] = os.unmarshal_int();
			}
		}
	}
}
