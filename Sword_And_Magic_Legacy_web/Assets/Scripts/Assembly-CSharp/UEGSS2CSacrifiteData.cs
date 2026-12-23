using GNET.Common;

public class UEGSS2CSacrifiteData : UEGSCmd
{
	public struct ChaosWarData
	{
		public int ChaosWarTid;

		public int CommonItemNum;
	}

	public struct AltarData
	{
		public int sacrificeCfgId;

		public byte status;

		public long helper;
	}

	public AltarData[] Infos = new AltarData[5];

	public byte HelpTime;

	public long Refresh_timestamp;

	public byte chaos_war_data_size;

	public ChaosWarData[] ChaosWarInfo;

	public UEGSS2CSacrifiteData()
		: base(178)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		for (int i = 0; i < Infos.Length; i++)
		{
			Infos[i].sacrificeCfgId = os.unmarshal_int();
			Infos[i].status = os.unmarshal_byte();
			Infos[i].helper = os.unmarshal_long();
		}
		HelpTime = os.unmarshal_byte();
		Refresh_timestamp = os.unmarshal_long();
		chaos_war_data_size = os.unmarshal_byte();
		ChaosWarInfo = new ChaosWarData[chaos_war_data_size];
		for (int j = 0; j < ChaosWarInfo.Length; j++)
		{
			ChaosWarInfo[j].ChaosWarTid = os.unmarshal_int();
			ChaosWarInfo[j].CommonItemNum = os.unmarshal_int();
		}
	}
}
