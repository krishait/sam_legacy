using GNET.Common;
using UnityEngine;

public class InfoMatter
{
	public long mid;

	public uint tid;

	public Vector3 pos;

	public byte sdir;

	public byte rad;

	public float scale;

	public byte positionType;

	public ushort type;

	public byte lootQuality;

	public byte lootCount;

	public byte lootOwnerType;

	public long ownerId;

	public byte matterCount;

	public byte ownerType;

	public uint money;

	public byte moneyOwnerType;

	public long moneyOwner;

	public long occupyLeagueId;

	public void UnMarshal(OctetsStreamLE os)
	{
		mid = os.unmarshal_long();
		tid = os.unmarshal_uint();
		pos.x = os.unmarshal_float();
		pos.y = os.unmarshal_float();
		pos.z = os.unmarshal_float();
		sdir = os.unmarshal_byte();
		rad = os.unmarshal_byte();
		scale = os.unmarshal_float();
		positionType = os.unmarshal_byte();
		type = os.unmarshal_ushort();
		if (type == 8)
		{
			lootQuality = os.unmarshal_byte();
			lootCount = os.unmarshal_byte();
			lootOwnerType = os.unmarshal_byte();
			if (lootOwnerType == 0 || lootOwnerType == 2)
			{
				ownerId = os.unmarshal_long();
			}
			else
			{
				ownerId = -1L;
			}
		}
		else if (type == 2)
		{
			matterCount = os.unmarshal_byte();
			ownerType = os.unmarshal_byte();
			if (ownerType == 0 || ownerType == 2)
			{
				ownerId = os.unmarshal_long();
			}
			else
			{
				ownerId = -1L;
			}
		}
		else if (type == 16)
		{
			money = os.unmarshal_uint();
			moneyOwnerType = os.unmarshal_byte();
			if (moneyOwnerType != 1)
			{
				moneyOwner = os.unmarshal_long();
			}
			else
			{
				moneyOwner = -1L;
			}
		}
		else if (type == 64)
		{
			occupyLeagueId = os.unmarshal_long();
		}
	}
}
