using GNET.Common;

public class ChatEquipItemS2C
{
	public enum ItemType
	{
		CHAT_EQUIP_ITEM = 1,
		CHAT_SKIN_ID = 2
	}

	public struct chat_equip_item
	{
		public int type;

		public int expire_date;

		public uint state;

		public ushort content_length;

		public byte[] content;
	}

	public struct chat_skin_id
	{
		public int skin_id;
	}

	public short cmd_id;

	public chat_equip_item theEquip = default(chat_equip_item);

	public chat_skin_id theChatSkinID = default(chat_skin_id);

	public void Unmarshal(OctetsStreamLE os)
	{
		cmd_id = os.unmarshal_short();
		if ((cmd_id & 1) != 0)
		{
			theEquip.type = os.unmarshal_int();
			theEquip.expire_date = os.unmarshal_int();
			theEquip.state = os.unmarshal_uint();
			theEquip.content_length = os.unmarshal_ushort();
			theEquip.content = new byte[theEquip.content_length];
			for (int i = 0; i < theEquip.content.Length; i++)
			{
				theEquip.content[i] = os.unmarshal_byte();
			}
		}
		if ((cmd_id & 2) != 0)
		{
			theChatSkinID.skin_id = os.unmarshal_int();
		}
	}
}
