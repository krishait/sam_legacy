using System.Collections.Generic;
using System.Linq;

public class UERedPacketMan
{
	private List<RedPacketInfo> mWorldRedPacket = new List<RedPacketInfo>();

	private List<RedPacketInfo> mLeagueRedPacket = new List<RedPacketInfo>();

	public void AddRedPacket(RedPacketInfo packet)
	{
		List<RedPacketInfo> list = new List<RedPacketInfo>();
		list.Add(packet);
		RED_PACKET_CONFIG redPacketConfig = UEDataUtil.GetRedPacketConfig();
		if (redPacketConfig == null)
		{
			return;
		}
		int display_num = redPacketConfig.display_num;
		if (packet.mRedPacketType == RedPacketType.World)
		{
			if (mWorldRedPacket.Count >= display_num)
			{
				list.AddRange(mWorldRedPacket.Take(display_num - 1));
			}
			else
			{
				list.AddRange(mWorldRedPacket);
			}
			mWorldRedPacket = list;
		}
		else if (packet.mRedPacketType == RedPacketType.League)
		{
			if (mLeagueRedPacket.Count >= display_num)
			{
				list.AddRange(mLeagueRedPacket.Take(display_num - 1));
			}
			else
			{
				list.AddRange(mLeagueRedPacket);
			}
			mLeagueRedPacket = list;
		}
	}

	public bool Init()
	{
		mWorldRedPacket.Clear();
		mLeagueRedPacket.Clear();
		return true;
	}

	public void Tick(uint deltaTime)
	{
	}

	public bool HasUnReceivedRedPacket()
	{
		return HasUnReceivedWorldPacket() | HasUnReceivedLeaguePacket();
	}

	public bool HasUnReceivedWorldPacket()
	{
		foreach (RedPacketInfo item in mWorldRedPacket)
		{
			if (!item.HasReceived())
			{
				return true;
			}
		}
		return false;
	}

	public bool HasUnReceivedLeaguePacket()
	{
		foreach (RedPacketInfo item in mLeagueRedPacket)
		{
			if (!item.HasReceived())
			{
				return true;
			}
		}
		return false;
	}

	public void DeleteRedPacket(uint packetID)
	{
		foreach (RedPacketInfo item in mWorldRedPacket)
		{
			if (item.mRedPacketID == packetID)
			{
				mWorldRedPacket.Remove(item);
				return;
			}
		}
		foreach (RedPacketInfo item2 in mLeagueRedPacket)
		{
			if (item2.mRedPacketID == packetID)
			{
				mLeagueRedPacket.Remove(item2);
				break;
			}
		}
	}

	public RedPacketInfo FindRedPacketByID(uint packetID)
	{
		foreach (RedPacketInfo item in mWorldRedPacket)
		{
			if (item.mRedPacketID == packetID)
			{
				return item;
			}
		}
		foreach (RedPacketInfo item2 in mLeagueRedPacket)
		{
			if (item2.mRedPacketID == packetID)
			{
				return item2;
			}
		}
		return null;
	}

	public RedPacketType GetPacketTypeByID(uint packetID)
	{
		foreach (RedPacketInfo item in mWorldRedPacket)
		{
			if (item.mRedPacketID == packetID)
			{
				return RedPacketType.World;
			}
		}
		foreach (RedPacketInfo item2 in mLeagueRedPacket)
		{
			if (item2.mRedPacketID == packetID)
			{
				return RedPacketType.League;
			}
		}
		return RedPacketType.ERROR;
	}

	public List<RedPacketInfo> WorldRedPacket()
	{
		return mWorldRedPacket;
	}

	public List<RedPacketInfo> LeagueRedPacket()
	{
		return mLeagueRedPacket;
	}
}
