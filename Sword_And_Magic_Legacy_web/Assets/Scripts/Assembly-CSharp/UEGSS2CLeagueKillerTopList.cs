using System.Text;
using GNET.Common;

public class UEGSS2CLeagueKillerTopList : UEGSCmd
{
	public struct KillerInfo
	{
		public long roleId;

		public uint name_len;

		public string name;

		public byte prof;

		public byte gender;

		public uint kills;

		public uint score;
	}

	public long leagueId;

	public uint num;

	public KillerInfo[] killerInfos;

	public UEGSS2CLeagueKillerTopList()
		: base(177)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		leagueId = os.unmarshal_long();
		num = os.unmarshal_uint();
		killerInfos = new KillerInfo[num];
		for (int i = 0; i < killerInfos.Length; i++)
		{
			killerInfos[i].roleId = os.unmarshal_long();
			killerInfos[i].name_len = os.unmarshal_uint();
			byte[] array = new byte[killerInfos[i].name_len];
			for (int j = 0; j < array.Length; j++)
			{
				array[j] = os.unmarshal_byte();
			}
			killerInfos[i].name = Encoding.Unicode.GetString(array).TrimEnd(default(char));
			killerInfos[i].prof = os.unmarshal_byte();
			killerInfos[i].gender = os.unmarshal_byte();
			killerInfos[i].kills = os.unmarshal_uint();
			killerInfos[i].score = os.unmarshal_uint();
		}
	}
}
