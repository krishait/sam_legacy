using GNET.Common;

public class ChatEquipItemC2S
{
	public enum ItemType
	{
		CHAT_EQUIP_ITEM = 1,
		CHAT_SKIN_ID = 2
	}

	public struct chat_equip_item
	{
		public byte where;

		public short index;
	}

	public struct chat_skin_id
	{
		public int skin_id;
	}

	public short cmd_id;

	public chat_equip_item theEquip = default(chat_equip_item);

	public chat_skin_id theChatSkinID = default(chat_skin_id);

	public OctetsStreamLE Marshal(OctetsStreamLE os)
	{
		os.marshal(cmd_id);
		if ((cmd_id & 1) != 0)
		{
			os.marshal(theEquip.where);
			os.marshal(theEquip.index);
		}
		if ((cmd_id & 2) != 0)
		{
			os.marshal(theChatSkinID.skin_id);
		}
		return os;
	}
}
