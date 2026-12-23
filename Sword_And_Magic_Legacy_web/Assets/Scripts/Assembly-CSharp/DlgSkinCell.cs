using UnityEngine;

public class DlgSkinCell : DlgScrollCell
{
	public UILabel[] Names;

	public GameObject[] LockedActiveObjs;

	public GameObject[] LockedInactiveObjs;

	public GameObject[] UnlockActiveObjs;

	public GameObject[] UnlockInactiveObjs;

	public GameObject[] UsingActiveObjs;

	public GameObject[] UsingInactiveObjs;

	[HideInInspector]
	public UIDataSkin SkinUIData;

	[HideInInspector]
	public bool IsUnlock;

	public bool IsUnlockfover;

	public SKIN_CONFIG BaseConf;

	public void Init(UIDataSkin data)
	{
		if (data == null || UEGlobal.GetUserSkin() == null)
		{
			return;
		}
		SkinUIData = data;
		BaseConf = UEGlobal.GetUserSkin().GetConfig(SkinUIData.tid);
		if (BaseConf == null)
		{
			return;
		}
		if (Names != null)
		{
			for (int i = 0; i < Names.Length; i++)
			{
				if (Names[i] != null)
				{
					Names[i].text = BaseConf.name;
				}
			}
		}
		IsUnlock = UEGlobal.GetUserSkin().IsSkinUnlock((ushort)data.tid);
		IsUnlockfover = UEGlobal.GetUserSkin().IsSkinUnlockFover((ushort)data.tid);
		if (IsUnlock)
		{
			if (UEGlobal.GetHostPlayer() != null && data.tid == UEGlobal.GetHostPlayer().SkinID)
			{
				SetState(UsingActiveObjs, UsingInactiveObjs);
			}
			else
			{
				SetState(UnlockActiveObjs, UnlockInactiveObjs);
			}
		}
		else
		{
			SetState(LockedActiveObjs, LockedInactiveObjs);
		}
		ShowRedPoint(CanUnlock(), RedPointType.Yellow);
	}

	private void SetState(GameObject[] activeObjs, GameObject[] inactiveObjs)
	{
		if (activeObjs != null)
		{
			for (int i = 0; i < activeObjs.Length; i++)
			{
				if (activeObjs[i] != null)
				{
					activeObjs[i].SetActive(true);
				}
			}
		}
		if (inactiveObjs == null)
		{
			return;
		}
		for (int j = 0; j < inactiveObjs.Length; j++)
		{
			if (inactiveObjs[j] != null)
			{
				inactiveObjs[j].SetActive(false);
			}
		}
	}

	public bool CanUnlock()
	{
		if (UEGlobal.GetUserSkin() == null || SkinUIData == null || BaseConf == null)
		{
			return false;
		}
		if (BaseConf.unlock_type == 1)
		{
			return !IsUnlock && UEGlobal.GetUserSkin().DoHaveAllItems(SkinUIData.tid);
		}
		if (IsUnlockfover)
		{
			return false;
		}
		UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_NORMAL_PACK);
		if (hostPack != null)
		{
			int itemTotalNum = hostPack.GetItemTotalNum(BaseConf.unlock_item_id);
			if (itemTotalNum >= BaseConf.unlock_item_num_forever)
			{
				return true;
			}
			if (itemTotalNum >= BaseConf.unlock_item_num_thirty && BaseConf.unlock_item_num_thirty != 0)
			{
				return true;
			}
			if (itemTotalNum >= BaseConf.unlock_item_num_seven && BaseConf.unlock_item_num_seven != 0)
			{
				return true;
			}
		}
		return false;
	}
}
