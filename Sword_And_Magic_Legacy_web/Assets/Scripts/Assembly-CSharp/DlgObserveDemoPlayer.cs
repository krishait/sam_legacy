using UnityEngine;

public class DlgObserveDemoPlayer : DlgDemoPlayer
{
	public GameObject EffectRoot;

	public string EFFECT_PATH = "Effect&UI&Prefabs&UI_RenWuJiaoXiao";

	public override void OnInit()
	{
		base.OnInit();
		UpdateShow();
	}

	public void UpdateShow()
	{
		if (UEGlobal.CanLoadUIModel(UEConfig.UIModelID.PLAYER_OBSERVE))
		{
			mDemoPlayer = UEGlobal.GetDemoPlayerMan().CreateDemoPlayer(UEObserveMan.Get().Demoinfo);
			if (EffectRoot != null)
			{
				UEGlobal.AddUIEffect(EFFECT_PATH, EffectRoot.transform);
			}
		}
		if (mDemoPlayer != null && mDemoPlayer.PlayerEntity != null)
		{
			Init(mDemoPlayer.PlayerEntity, false);
			mDemoPlayer.PlayerEntity.Visible = false;
		}
	}

	public override void Close()
	{
		base.Close();
	}

	public void showSkin()
	{
		mDemoPlayer = ((UEGlobal.GetDemoPlayerMan() == null) ? null : UEGlobal.GetDemoPlayerMan().GetDemoPlayer(29L));
		if (mDemoPlayer != null && UEObserveMan.Get().Demoinfo != null)
		{
			mDemoPlayer.SetNewSkin(UEObserveMan.Get().Demoinfo.skinId);
		}
	}
}
