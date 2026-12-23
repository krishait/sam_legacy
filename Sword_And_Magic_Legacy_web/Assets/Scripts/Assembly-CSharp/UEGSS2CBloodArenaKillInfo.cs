using System.Text;
using GNET.Common;

public class UEGSS2CBloodArenaKillInfo : UEGSCmd
{
	public struct victim_info
	{
		public long roleid;

		public uint name_len;

		public string name;

		public int faction;

		public byte prof;

		public byte gender;
	}

	public struct kill_info
	{
		public long roleid;

		public uint name_len;

		public string name;

		public int faction;

		public byte prof;

		public byte gender;
	}

	public victim_info victimplayer;

	public kill_info killer;

	public UEGSS2CBloodArenaKillInfo()
		: base(286)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		victimplayer.roleid = os.unmarshal_long();
		victimplayer.name_len = os.unmarshal_uint();
		if (!UENetDef.IsNPCID(victimplayer.roleid))
		{
			byte[] array = new byte[victimplayer.name_len];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = os.unmarshal_byte();
			}
			victimplayer.name = Encoding.Unicode.GetString(array).TrimEnd(default(char));
		}
		else
		{
			victimplayer.name = null;
		}
		victimplayer.faction = os.unmarshal_int();
		victimplayer.prof = os.unmarshal_byte();
		victimplayer.gender = os.unmarshal_byte();
		killer.roleid = os.unmarshal_long();
		killer.name_len = os.unmarshal_uint();
		if (!UENetDef.IsNPCID(killer.roleid))
		{
			byte[] array2 = new byte[killer.name_len];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = os.unmarshal_byte();
			}
			killer.name = Encoding.Unicode.GetString(array2).TrimEnd(default(char));
		}
		else
		{
			killer.name = null;
		}
		killer.faction = os.unmarshal_int();
		killer.prof = os.unmarshal_byte();
		killer.gender = os.unmarshal_byte();
	}
}
