using System.Text;
using GNET.Common;

public class UEGSS2CBloodPlayerNotLogin : UEGSCmd
{
	public struct player_info
	{
		public uint name_len;

		public string name;
	}

	public int player_count;

	public player_info[] infos;

	public UEGSS2CBloodPlayerNotLogin()
		: base(302)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		player_count = os.unmarshal_int();
		if (player_count <= 0)
		{
			return;
		}
		infos = new player_info[player_count];
		for (int i = 0; i < player_count; i++)
		{
			infos[i].name_len = os.unmarshal_uint();
			if (infos[i].name_len != 0)
			{
				byte[] array = new byte[infos[i].name_len];
				for (int j = 0; j < array.Length; j++)
				{
					array[j] = os.unmarshal_byte();
				}
				infos[i].name = Encoding.Unicode.GetString(array).TrimEnd(default(char));
			}
		}
	}
}
