public class UEIvtrDef
{
	public const int INVALID_SLOT = -1;

	public const int INVALID_SPECIAL_LVL = -1;

	public const int EQUIP_WEAPON = 0;

	public const int EQUIP_HELMET = 1;

	public const int EQUIP_SHOULDER = 2;

	public const int EQUIP_WRIST = 3;

	public const int EQUIP_BREAST = 4;

	public const int EQUIP_BELT = 5;

	public const int EQUIP_PANTS = 6;

	public const int EQUIP_SHOES = 7;

	public const int EQUIP_NECKLACE = 8;

	public const int EQUIP_RING = 9;

	public const int EQUIP_NUMBER = 10;

	public const int EQUIP = 10;

	public const uint STATE_BIND = 1u;

	public const uint STATE_EQUIP_BIND = 2u;

	public const uint STATE_PICK_BIND = 4u;

	public static EQUIPMENT_SLOT GetEquipSlot(uint equipmask)
	{
		for (int i = 0; i < 10; i++)
		{
			uint num = (uint)(1 << i);
			if ((equipmask & num) != 0)
			{
				return (EQUIPMENT_SLOT)i;
			}
		}
		return EQUIPMENT_SLOT.INVALID;
	}
}
