using System.Text;
using GNET.Common;

public class UEGSS2CHomeGetAllHouseInfoRe : UEGSCmd
{
	public class House_Info
	{
		public int world_id;

		public int house_id;

		public int house_state;

		public int price;

		public int name_size;

		public string owner_name;

		public int auction_over_time;

		public int tid;

		public int house_type;

		public long role_id;
	}

	public int info_size;

	public House_Info[] infos;

	public UEGSS2CHomeGetAllHouseInfoRe()
		: base(304)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		info_size = os.unmarshal_int();
		if (info_size <= 0)
		{
			return;
		}
		infos = new House_Info[info_size];
		for (int i = 0; i < infos.Length; i++)
		{
			infos[i] = new House_Info();
			infos[i].world_id = os.unmarshal_int();
			infos[i].house_id = os.unmarshal_int();
			infos[i].house_state = os.unmarshal_int();
			infos[i].price = os.unmarshal_int();
			infos[i].name_size = os.unmarshal_int();
			byte[] array = new byte[infos[i].name_size];
			for (int j = 0; j < array.Length; j++)
			{
				array[j] = os.unmarshal_byte();
			}
			infos[i].owner_name = Encoding.Unicode.GetString(array).TrimEnd(default(char));
			infos[i].auction_over_time = os.unmarshal_int();
			infos[i].tid = os.unmarshal_int();
			infos[i].house_type = os.unmarshal_int();
			infos[i].role_id = os.unmarshal_long();
		}
	}
}
