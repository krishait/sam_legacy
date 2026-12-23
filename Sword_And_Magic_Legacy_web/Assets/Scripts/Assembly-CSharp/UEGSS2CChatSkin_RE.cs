using System.Collections.Generic;
using GNET.Common;

public class UEGSS2CChatSkin_RE : UEGSCmd
{
	public struct info
	{
		public int skin_id;

		public int lose_timestamp;

		public info(int _skin_id, int _lose_timestamp)
		{
			skin_id = _skin_id;
			lose_timestamp = _lose_timestamp;
		}
	}

	public int cur_skin_id;

	public int size;

	public List<info> infos = new List<info>();

	public UEGSS2CChatSkin_RE()
		: base(336)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		cur_skin_id = os.unmarshal_int();
		size = os.unmarshal_int();
		for (int i = 0; i < size; i++)
		{
			int skin_id = os.unmarshal_int();
			int lose_timestamp = os.unmarshal_int();
			infos.Add(new info(skin_id, lose_timestamp));
		}
	}
}
