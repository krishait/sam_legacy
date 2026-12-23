using UnityEngine;

public class DlgSkinDemoPlayer : DlgDemoPlayer
{
	public GameObject EffectRoot;

	public string EFFECT_PATH = "Effect&UI&Prefabs&UI_RenWuJiaoXiao";

	private uint mSkinId;

	public void Init(uint skinId)
	{
		mSkinId = skinId;
	}

	public void SetSkinId(uint skinId, float scale, float yOffset)
	{
		SetScale(scale);
		SetOffset(new Vector3(0f, yOffset, 0f));
		Init(skinId);
	}

	public void ChangeGender(int gender)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		UEDemoPlayer uEDemoPlayer = ((UEGlobal.GetDemoPlayerMan() == null) ? null : UEGlobal.GetDemoPlayerMan().GetDemoPlayer(23L));
		if (uEDemoPlayer != null && uEDemoPlayer.PlayerEntity != null)
		{
			uEDemoPlayer.PlayerEntity.Visible = false;
			if (UEGlobal.GetDemoPlayerMan() != null)
			{
				UEGlobal.GetDemoPlayerMan().SetChild(uEDemoPlayer);
			}
		}
		uEDemoPlayer = ((UEGlobal.GetDemoPlayerMan() == null) ? null : UEGlobal.GetDemoPlayerMan().GetDemoPlayer(24L));
		if (uEDemoPlayer != null && uEDemoPlayer.PlayerEntity != null)
		{
			uEDemoPlayer.PlayerEntity.Visible = false;
			if (UEGlobal.GetDemoPlayerMan() != null)
			{
				UEGlobal.GetDemoPlayerMan().SetChild(uEDemoPlayer);
			}
		}
		long num = 0L;
		num = ((gender != 0) ? 24 : 23);
		UEMonoTools.DestroyAllChildren(EffectRoot, false);
		if (hostPlayer == null || UEGlobal.GetDemoPlayerMan() == null)
		{
			return;
		}
		mDemoPlayer = UEGlobal.GetDemoPlayerMan().GetDemoPlayer(num);
		if (mDemoPlayer == null || !mDemoPlayer.IsResComplete())
		{
			DemoPlayerInfo demoPlayerInfo = new DemoPlayerInfo();
			demoPlayerInfo.pid = num;
			demoPlayerInfo.gender = gender;
			demoPlayerInfo.profession = hostPlayer.Profession;
			demoPlayerInfo.skinId = mSkinId;
			demoPlayerInfo.weaponId = hostPlayer.Equips[0];
			demoPlayerInfo.effectLvl = hostPlayer.ServerEffectLvl;
			demoPlayerInfo.horcruxId = hostPlayer.HorcruxId;
			if (UEGlobal.CanLoadUIModel(UEConfig.UIModelID.PLAYER_SKIN))
			{
				mDemoPlayer = UEGlobal.GetDemoPlayerMan().CreateDemoPlayer(demoPlayerInfo);
				if (EffectRoot != null)
				{
					UEGlobal.AddUIEffect(EFFECT_PATH, EffectRoot.transform);
				}
			}
		}
		else if (mDemoPlayer.SkinID != mSkinId)
		{
			mDemoPlayer.SetNewSkin(mSkinId);
		}
		if (mDemoPlayer != null && mDemoPlayer.PlayerEntity != null)
		{
			Init(mDemoPlayer.PlayerEntity, false);
			mDemoPlayer.PlayerEntity.Visible = false;
		}
	}
}
