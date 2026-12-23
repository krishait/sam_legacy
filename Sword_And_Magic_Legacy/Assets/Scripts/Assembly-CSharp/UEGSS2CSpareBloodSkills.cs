using GNET.Common;

public class UEGSS2CSpareBloodSkills : UEGSCmd
{
	public struct SkillData
	{
		public int id;

		public int level;
	}

	public int size;

	public SkillData[] data;

	public UEGSS2CSpareBloodSkills()
		: base(262)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		size = os.unmarshal_int();
		data = new SkillData[size];
		for (int i = 0; i < data.Length; i++)
		{
			data[i].id = os.unmarshal_int();
			data[i].level = os.unmarshal_int();
		}
	}
}
