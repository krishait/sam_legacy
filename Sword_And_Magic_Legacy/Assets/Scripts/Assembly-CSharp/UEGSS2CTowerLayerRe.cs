using System.Text;
using GNET.Common;

public class UEGSS2CTowerLayerRe : UEGSCmd
{
	public byte mode;

	public int layer;

	public int self_time;

	public long short_roleid;

	public byte short_gender;

	public byte short_prof;

	public int short_time;

	public uint name_size;

	public string owner_name;

	public UEGSS2CTowerLayerRe()
		: base(334)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		mode = os.unmarshal_byte();
		layer = os.unmarshal_int();
		self_time = os.unmarshal_int();
		short_roleid = os.unmarshal_long();
		short_gender = os.unmarshal_byte();
		short_prof = os.unmarshal_byte();
		short_time = os.unmarshal_int();
		name_size = os.unmarshal_uint();
		byte[] array = new byte[name_size];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = os.unmarshal_byte();
		}
		owner_name = Encoding.Unicode.GetString(array).TrimEnd(default(char));
	}
}
