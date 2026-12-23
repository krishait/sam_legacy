using System.Collections.Generic;
using GNET.Common;
using UEEngine;

public class UEGSS2CSceneVarUpdate : UEGSCmd
{
	public int num;

	public Dictionary<int, int> data = new Dictionary<int, int>();

	public UEGSS2CSceneVarUpdate()
		: base(221)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		num = os.unmarshal_int();
		for (int i = 0; i < num; i++)
		{
			int key = os.unmarshal_int();
			int value = os.unmarshal_int();
			if (data.ContainsKey(key))
			{
				UELogMan.LogError("two param with same key?!");
			}
			else
			{
				data.Add(key, value);
			}
		}
	}
}
