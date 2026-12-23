using System;
using UEEngine;
using UEPlayerDef;

public class UEDemoPlayer : UEPlayer
{
	protected bool mIsCreateDemo;

	protected Action<UEEntityMessageParam> loadedCallBack;

	public UEDemoPlayer(UEPlayerMan manager)
		: base(manager)
	{
	}

	public void Init(DemoPlayerInfo info, bool isLoadModel = true)
	{
		base.CID = info.pid;
		base.Profession = info.profession;
		base.Gender = info.gender;
		base.HorcruxId = info.horcruxId;
		SetNewSkin(info.skinId);
		mIsCreateDemo = info.createrole;
		loadedCallBack = info.loadedCallBack;
		mNewEquipMask = 1u;
		mNewEquips[0] = info.weaponId;
		SetServerEffectLv(info.effectLvl);
		if (base.ObjTransform != null)
		{
			base.ObjTransform.gameObject.name = "DemoPlayer_" + base.Profession + "_" + base.Gender + "_" + base.CID;
		}
		if (isLoadModel)
		{
			LoadPlayerModel();
		}
		else if (loadedCallBack != null)
		{
			loadedCallBack(default(UEEntityMessageParam));
		}
	}

	protected override void OnPlayerModelLoaded(UEEntityMessageParam param)
	{
		base.OnPlayerModelLoaded(param);
		if (param.LoadType == UEMODEL_TYPE.ENTITY && base.PlayerEntity != null && base.PlayerEntity.GameObject != null)
		{
			base.ObjTransform.gameObject.name = "DemoPlayer_" + base.Profession + "_" + base.Gender + "_" + base.CID;
			if (mIsCreateDemo)
			{
				PlayAction(PLAYER_ACTION.ACT_CREATE_SHOW);
			}
			else
			{
				PlayStandAction(true);
			}
		}
		if (loadedCallBack != null)
		{
			loadedCallBack(param);
		}
	}

	public bool IsResComplete()
	{
		if (base.PlayerEntity == null || base.PlayerEntity.GameObject == null)
		{
			return false;
		}
		return true;
	}

	public void UpdateEquipment(uint[] equips, int effectLvl)
	{
		SetServerEffectLv(effectLvl);
		if (equips == null)
		{
			return;
		}
		mNewEquipMask = 0u;
		mNewEquips = new uint[equips.Length];
		for (int i = 0; i < equips.Length; i++)
		{
			if (Equips[i] != equips[i])
			{
				mNewEquipMask |= (uint)(1 << i);
			}
			mNewEquips[i] = equips[i];
		}
	}

	public override void Release()
	{
		base.Release();
		loadedCallBack = null;
	}
}
