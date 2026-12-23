using System.Text;
using GNET.Common;

public class UEGSS2CHomeGetHouseInfoRE : UEGSCmd
{
	public UEGSS2CHomeGetAllHouseInfoRe.House_Info info;

	public UEGSS2CHomeGetHouseInfoRE()
		: base(303)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		info = new UEGSS2CHomeGetAllHouseInfoRe.House_Info();
		info.world_id = os.unmarshal_int();
		info.house_id = os.unmarshal_int();
		info.house_state = os.unmarshal_int();
		info.price = os.unmarshal_int();
		info.name_size = os.unmarshal_int();
		byte[] array = new byte[info.name_size];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = os.unmarshal_byte();
		}
		info.owner_name = Encoding.Unicode.GetString(array).TrimEnd(default(char));
		info.auction_over_time = os.unmarshal_int();
		info.tid = os.unmarshal_int();
		info.house_type = os.unmarshal_int();
		info.role_id = os.unmarshal_long();
	}
}
