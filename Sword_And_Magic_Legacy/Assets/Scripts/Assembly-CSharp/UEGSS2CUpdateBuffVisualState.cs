using System.Collections.Generic;
using GNET.Common;
using UEEngine;

public class UEGSS2CUpdateBuffVisualState : UEGSCmd
{
	public long who;

	public byte num;

	public List<byte> buffVisualState;

	public UEGSS2CUpdateBuffVisualState()
		: base(61)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		who = os.unmarshal_long();
		num = os.unmarshal_byte();
		buffVisualState = new List<byte>();
		for (int i = 0; i < num; i++)
		{
			byte item = os.unmarshal_byte();
			if (!buffVisualState.Contains(item))
			{
				buffVisualState.Add(item);
			}
			else
			{
				UELogMan.LogError("the same buff visual?!");
			}
		}
	}
}
