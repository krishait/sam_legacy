using System.Collections.Generic;
using UEEngine;

public class UEServerZoneInfo
{
	private List<UEServerInfo> mLstServerInfo = new List<UEServerInfo>();

	private List<UEServerInfo> mLstHideInfo = new List<UEServerInfo>();

	public int ZoneID { get; set; }

	public string ZoneName { get; set; }

	public bool Hide { get; set; }

	public bool IsRecommand { get; set; }

	public string IPV6Ip { get; set; }

	public int IPV6Port { get; set; }

	public List<UEServerInfo> LstServerInfo
	{
		get
		{
			return mLstServerInfo;
		}
	}

	public void Release()
	{
		mLstHideInfo.Clear();
		mLstServerInfo.Clear();
		ZoneName = string.Empty;
		Hide = true;
	}

	public bool CanHide()
	{
		if (IsRecommand)
		{
			return false;
		}
		bool result = true;
		for (int i = 0; i < mLstServerInfo.Count; i++)
		{
			if (!mLstServerInfo[i].IsHide)
			{
				result = false;
				break;
			}
		}
		return result;
	}

	public bool IsCrossServerInfo(int origClusterId)
	{
		if (mLstHideInfo.Count == 0)
		{
			return false;
		}
		for (int i = 0; i < mLstHideInfo.Count; i++)
		{
			if (mLstHideInfo[i].OrigClusterId == origClusterId)
			{
				return true;
			}
		}
		return false;
	}

	public void AddServerInfo(UEServerInfo info)
	{
		if (!mLstServerInfo.Contains(info))
		{
			mLstServerInfo.Add(info);
		}
	}

	public void AddHideInfo(UEServerInfo info)
	{
		mLstHideInfo.Add(info);
	}

	public int GetSelectIndex(int origClusterId)
	{
		for (int i = 0; i < mLstServerInfo.Count; i++)
		{
			if (mLstServerInfo[i].OrigClusterId == origClusterId)
			{
				return i;
			}
		}
		return -1;
	}

	public void AddServerInfoToRecommend(UEServerZoneInfo info)
	{
		for (int i = 0; i < mLstServerInfo.Count; i++)
		{
			if (mLstServerInfo[i].Recommand)
			{
				info.AddServerInfo(mLstServerInfo[i]);
			}
		}
	}

	public void RemoveRecent()
	{
		for (int i = 0; i < mLstServerInfo.Count; i++)
		{
			mLstServerInfo[i].IsResentServer = false;
		}
	}

	public UEServerInfo GetServerInfoByClusterID(int cluserid, bool includehide)
	{
		for (int i = 0; i < mLstServerInfo.Count; i++)
		{
			if (mLstServerInfo[i].ServerClusterId == cluserid)
			{
				return mLstServerInfo[i];
			}
		}
		if (includehide)
		{
			for (int j = 0; j < mLstHideInfo.Count; j++)
			{
				if (mLstHideInfo[j].ServerClusterId == cluserid)
				{
					return mLstHideInfo[j];
				}
			}
		}
		return null;
	}

	public UEServerInfo GetServerInfoByOriginalClusterID(int origclusterid, bool includehide)
	{
		for (int i = 0; i < mLstServerInfo.Count; i++)
		{
			if (mLstServerInfo[i].OrigClusterId == origclusterid)
			{
				return mLstServerInfo[i];
			}
		}
		if (includehide)
		{
			for (int j = 0; j < mLstHideInfo.Count; j++)
			{
				if (mLstHideInfo[j].OrigClusterId == origclusterid)
				{
					return mLstHideInfo[j];
				}
			}
		}
		return null;
	}

	public bool GetServerInfoIndexInShow(UEServerInfo info, ref int serveridx)
	{
		if (info == null)
		{
			return false;
		}
		for (int i = 0; i < mLstServerInfo.Count; i++)
		{
			if (mLstServerInfo[i].OrigClusterId == info.OrigClusterId)
			{
				serveridx = i;
				return true;
			}
		}
		return false;
	}

	public UEServerInfo GetServerInfo(int index)
	{
		if (index < 0 || index >= mLstServerInfo.Count || !UESysUtil.IsAllow(mLstServerInfo[index].ServerAddress))
		{
			return null;
		}
		return mLstServerInfo[index];
	}

	public static int SortByID(UEServerZoneInfo leftinfo, UEServerZoneInfo rightinfo)
	{
		if (leftinfo.ZoneID <= rightinfo.ZoneID)
		{
			return -1;
		}
		if (leftinfo.ZoneID == rightinfo.ZoneID)
		{
			return 0;
		}
		return 1;
	}
}
