using System.Collections.Generic;
using UnityEngine;

public class UEDemoPlayerMan
{
	private Dictionary<long, UEDemoPlayer> mDictDemoPlayer = new Dictionary<long, UEDemoPlayer>();

	public bool HostEquipDirty { get; set; }

	public bool HostSkinDirty { get; set; }

	public GameObject ManObj { get; set; }

	public void Tick(uint deltime)
	{
		Dictionary<long, UEDemoPlayer>.Enumerator enumerator = mDictDemoPlayer.GetEnumerator();
		while (enumerator.MoveNext())
		{
			UEDemoPlayer value = enumerator.Current.Value;
			if (value != null)
			{
				value.Tick(deltime);
			}
		}
		if (HostEquipDirty)
		{
			SyncHostEquipment();
			HostEquipDirty = false;
		}
		if (HostSkinDirty)
		{
			SyncHostSkin();
			HostSkinDirty = false;
		}
	}

	public UEDemoPlayer GetDemoPlayer(long pid)
	{
		UEDemoPlayer value = null;
		mDictDemoPlayer.TryGetValue(pid, out value);
		return value;
	}

	public UEDemoPlayer CreateDemoPlayer(DemoPlayerInfo info)
	{
		if (info == null || info.pid <= 0)
		{
			return null;
		}
		UEDemoPlayer demoPlayer = GetDemoPlayer(info.pid);
		if (demoPlayer != null)
		{
			RemoveDemoPlayer(info.pid);
		}
		demoPlayer = new UEDemoPlayer(null);
		demoPlayer.Init(info);
		SetChild(demoPlayer);
		mDictDemoPlayer.Add(info.pid, demoPlayer);
		return demoPlayer;
	}

	public void RemoveDemoPlayer(long pid)
	{
		UEDemoPlayer value = null;
		if (mDictDemoPlayer.TryGetValue(pid, out value))
		{
			if (value != null)
			{
				value.Release();
				value = null;
			}
			mDictDemoPlayer.Remove(pid);
		}
	}

	public void Release()
	{
		Dictionary<long, UEDemoPlayer>.Enumerator enumerator = mDictDemoPlayer.GetEnumerator();
		while (enumerator.MoveNext())
		{
			UEDemoPlayer value = enumerator.Current.Value;
			value.Release();
			value = null;
		}
		mDictDemoPlayer.Clear();
		UEMonoTools.DestroyAllChildren(ManObj, true);
	}

	public void SyncHostEquipment()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			UEDemoPlayer demoPlayer = GetDemoPlayer(22L);
			if (demoPlayer != null)
			{
				demoPlayer.UpdateEquipment(hostPlayer.Equips, hostPlayer.ServerEffectLvl);
				demoPlayer.HorcruxId = hostPlayer.HorcruxId;
			}
			demoPlayer = GetDemoPlayer(23L);
			if (demoPlayer != null)
			{
				demoPlayer.UpdateEquipment(hostPlayer.Equips, hostPlayer.ServerEffectLvl);
				demoPlayer.HorcruxId = hostPlayer.HorcruxId;
			}
			demoPlayer = GetDemoPlayer(24L);
			if (demoPlayer != null)
			{
				demoPlayer.UpdateEquipment(hostPlayer.Equips, hostPlayer.ServerEffectLvl);
				demoPlayer.HorcruxId = hostPlayer.HorcruxId;
			}
			demoPlayer = GetDemoPlayer(20L);
			if (demoPlayer != null)
			{
				demoPlayer.UpdateEquipment(hostPlayer.Equips, hostPlayer.ServerEffectLvl);
				demoPlayer.HorcruxId = hostPlayer.HorcruxId;
			}
			demoPlayer = GetDemoPlayer(21L);
			if (demoPlayer != null)
			{
				demoPlayer.UpdateEquipment(hostPlayer.Equips, hostPlayer.ServerEffectLvl);
				demoPlayer.HorcruxId = hostPlayer.HorcruxId;
			}
		}
	}

	public void SyncHostSkin()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			UEDemoPlayer demoPlayer = GetDemoPlayer(22L);
			if (demoPlayer != null)
			{
				demoPlayer.SetNewSkin(hostPlayer.SkinID);
			}
			demoPlayer = GetDemoPlayer(23L);
			if (demoPlayer != null)
			{
				demoPlayer.SetNewSkin(hostPlayer.SkinID);
			}
			demoPlayer = GetDemoPlayer(24L);
			if (demoPlayer != null)
			{
				demoPlayer.SetNewSkin(hostPlayer.SkinID);
			}
			DlgSkin dialog = UEGlobal.GetUIMan().GetDialog<DlgSkin>();
			if (dialog != null)
			{
				dialog.UpdateView();
			}
			DlgMarriageInfoEngagedDress dialog2 = UEGlobal.GetUIMan().GetDialog<DlgMarriageInfoEngagedDress>();
			if (dialog2 != null)
			{
				dialog2.RefreshSync();
			}
			demoPlayer = GetDemoPlayer(20L);
			if (demoPlayer != null)
			{
				demoPlayer.SetNewSkin(hostPlayer.SkinID);
			}
			demoPlayer = GetDemoPlayer(21L);
			if (demoPlayer != null)
			{
				demoPlayer.SetNewSkin(hostPlayer.SkinID);
			}
		}
	}

	public void SetChild(UEDemoPlayer demoPlayer)
	{
		if (ManObj == null)
		{
			ManObj = UEMonoTools.NewGameObject("DemoPlayers");
			Object.DontDestroyOnLoad(ManObj);
		}
		if (demoPlayer != null && ManObj != null)
		{
			demoPlayer.SetParent(ManObj.transform);
		}
	}
}
