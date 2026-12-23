using GNET.Common;

public class UEGSS2CSwitchProf_Re : UEGSCmd
{
	public byte prof;

	public byte branch;

	public byte gender;

	public int retcode;

	public UEGSS2CSwitchProf_Re()
		: base(335)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		prof = os.unmarshal_byte();
		branch = os.unmarshal_byte();
		gender = os.unmarshal_byte();
		retcode = os.unmarshal_int();
	}
}
