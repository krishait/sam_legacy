using UEEngine;
using UEPlayerDef;
using UnityEngine;

public class DlgDemoPlayer : DlgDemoObject
{
	protected UEDemoPlayer mDemoPlayer;

	protected override bool IsObjectLoaded()
	{
		if (mDemoPlayer == null)
		{
			return false;
		}
		if (mDemoPlayer.Equips == null || mDemoPlayer.Equips.Length <= 0)
		{
			return false;
		}
		if (mDemoPlayer.Equips[0] != 0 && !mDemoPlayer.IsResReady(UEMODEL_TYPE.ATTACH))
		{
			return false;
		}
		return mDemoPlayer.IsResReady(UEMODEL_TYPE.ENTITY) && mDemoPlayer.IsResReady(UEMODEL_TYPE.SKIN);
	}

	protected override void PlayDefaultAction()
	{
		base.PlayDefaultAction();
		if (mDemoPlayer != null)
		{
			mDemoPlayer.PlayAction(PLAYER_ACTION.ACT_STAND, false, true);
		}
	}

	protected override void OnCacheEntity()
	{
		if (mDemoPlayer != null && UEGlobal.GetDemoPlayerMan() != null && UEGlobal.GetDemoPlayerMan().ManObj != null)
		{
			mDemoPlayer.SetParent(UEGlobal.GetDemoPlayerMan().ManObj.transform);
		}
	}

	protected override GameObject GetGameObject()
	{
		if (mDemoPlayer != null && mDemoPlayer.ObjTransform != null)
		{
			return mDemoPlayer.ObjTransform.gameObject;
		}
		return null;
	}
}
