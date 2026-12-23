using System.Collections.Generic;
using GNET.Common;

public class UEGSS2CAccountReputation : UEGSCmd
{
	public int count;

	public List<int> reputation = new List<int>();

	public UEGSS2CAccountReputation()
		: base(141)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		count = os.unmarshal_int();
		for (int i = 0; i < count; i++)
		{
			reputation.Add(os.unmarshal_int());
		}
	}
}
