using GNET.Common;

namespace GNET.Rpcdata
{
	public class LeagueCasteSkillItemInfo : MarshalData
	{
		public byte caste;

		public byte item_count;

		public LeagueCasteSkillItemInfo()
		{
			caste = 0;
			item_count = 0;
		}

		public override object Clone()
		{
			LeagueCasteSkillItemInfo leagueCasteSkillItemInfo = new LeagueCasteSkillItemInfo();
			leagueCasteSkillItemInfo.caste = caste;
			leagueCasteSkillItemInfo.item_count = item_count;
			return leagueCasteSkillItemInfo;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(caste);
			os.marshal(item_count);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref caste);
			os.unmarshal(ref item_count);
			return os;
		}
	}
}
