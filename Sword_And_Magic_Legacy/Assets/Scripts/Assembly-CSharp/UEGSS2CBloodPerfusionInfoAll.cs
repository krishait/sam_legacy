using GNET.Common;

public class UEGSS2CBloodPerfusionInfoAll : UEGSCmd
{
	public int[] skill_addons = new int[5];

	public UEGSS2CBloodPerfusionInfoAll()
		: base(332)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		for (int i = 0; i < skill_addons.Length; i++)
		{
			skill_addons[i] = os.unmarshal_int();
		}
	}
}
