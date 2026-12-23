using GNET.Common;

public class UEGSS2CMegreEquipmentResutl : UEGSCmd
{
	public byte mode;

	public int main_equip_index;

	public int assist_equip_index;

	public byte result;

	public UEGSS2CMegreEquipmentResutl()
		: base(300)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		mode = os.unmarshal_byte();
		main_equip_index = os.unmarshal_int();
		assist_equip_index = os.unmarshal_int();
		result = os.unmarshal_byte();
	}
}
