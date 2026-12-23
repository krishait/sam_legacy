using GNET.Common;

public class UEGSS2CPlayerInstanceGradesData : UEGSCmd
{
	public class Grade
	{
		public uint instance_tid;

		public byte grade;
	}

	public int count;

	public Grade[] grades;

	public UEGSS2CPlayerInstanceGradesData()
		: base(109)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		count = os.unmarshal_int();
		grades = new Grade[count];
		for (int i = 0; i < grades.Length; i++)
		{
			grades[i] = new Grade();
			grades[i].instance_tid = os.unmarshal_uint();
			grades[i].grade = os.unmarshal_byte();
		}
	}
}
