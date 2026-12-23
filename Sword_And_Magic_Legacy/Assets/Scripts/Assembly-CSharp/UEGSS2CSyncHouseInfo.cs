using System.Text;
using GNET.Common;

public class UEGSS2CSyncHouseInfo : UEGSCmd
{
	public class house_info
	{
		public int house_id;

		public int statu;

		public long owner_id;

		public int name_size;

		public string owner_name;

		public byte vip_level;

		public int auction_over_time;

		public int price;

		public void UnMarshal(OctetsStreamLE os)
		{
			house_id = os.unmarshal_int();
			statu = os.unmarshal_int();
			owner_id = os.unmarshal_long();
			name_size = os.unmarshal_int();
			byte[] array = new byte[name_size];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = os.unmarshal_byte();
			}
			owner_name = Encoding.Unicode.GetString(array).TrimEnd(default(char));
			vip_level = os.unmarshal_byte();
			auction_over_time = os.unmarshal_int();
			price = os.unmarshal_int();
		}
	}

	public byte size;

	public house_info[] infos;

	public UEGSS2CSyncHouseInfo()
		: base(291)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		size = os.unmarshal_byte();
		infos = new house_info[size];
		for (int i = 0; i < infos.Length; i++)
		{
			infos[i] = new house_info();
			infos[i].UnMarshal(os);
		}
	}
}
