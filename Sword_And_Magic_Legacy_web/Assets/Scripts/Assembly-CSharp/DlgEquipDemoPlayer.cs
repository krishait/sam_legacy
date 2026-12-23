using UnityEngine;

public class DlgEquipDemoPlayer : DlgDemoPlayer
{
	public GameObject EffectRoot;

	public string EFFECT_PATH = "Effect&UI&Prefabs&UI_RenWuJiaoXiao";

	public override void OnInit()
	{
		base.OnInit();
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null || UEGlobal.GetDemoPlayerMan() == null)
		{
			return;
		}
		mDemoPlayer = UEGlobal.GetDemoPlayerMan().GetDemoPlayer(22L);
		if (mDemoPlayer == null || !mDemoPlayer.IsResComplete())
		{
			DemoPlayerInfo demoPlayerInfo = new DemoPlayerInfo();
			demoPlayerInfo.pid = 22L;
			demoPlayerInfo.gender = hostPlayer.Gender;
			demoPlayerInfo.profession = hostPlayer.Profession;
			demoPlayerInfo.skinId = hostPlayer.SkinID;
			demoPlayerInfo.weaponId = hostPlayer.Equips[0];
			demoPlayerInfo.effectLvl = hostPlayer.ServerEffectLvl;
			demoPlayerInfo.horcruxId = hostPlayer.HorcruxId;
			if (UEGlobal.CanLoadUIModel(UEConfig.UIModelID.PLAYER_EQUIP_DEMO))
			{
				mDemoPlayer = UEGlobal.GetDemoPlayerMan().CreateDemoPlayer(demoPlayerInfo);
				if (EffectRoot != null)
				{
					UEGlobal.AddUIEffect(EFFECT_PATH, EffectRoot.transform);
				}
			}
		}
		if (mDemoPlayer != null && mDemoPlayer.PlayerEntity != null)
		{
			Init(mDemoPlayer.PlayerEntity, false);
			mDemoPlayer.PlayerEntity.Visible = false;
		}
	}
}
