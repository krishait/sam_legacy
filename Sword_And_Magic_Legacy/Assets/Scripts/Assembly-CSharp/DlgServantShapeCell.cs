using UnityEngine;

public class DlgServantShapeCell : DlgScrollCell
{
	public UILabel Name;

	public UISprite LockSprite;

	public string LockName = "appearance_ico_lock";

	public string UnlockName = "appearance_ico_unlock";

	public string UsingName = "appearance_ico_using";

	[HideInInspector]
	public UIDataServantShape ShapeData;

	[HideInInspector]
	public SERVANT_SHAPE_CONFIG ShapeConf;

	[HideInInspector]
	public AWAKE_LUCKY_CONFIG AwakeConf;

	[HideInInspector]
	public bool IsUnlock;

	public void Init(UIDataServantShape data, SERVANT_SHAPE_CONFIG baseData, AWAKE_LUCKY_CONFIG baseAwakeData)
	{
		ShapeData = data;
		ShapeConf = baseData;
		AwakeConf = baseAwakeData;
		if (baseData == null)
		{
			return;
		}
		if (Name != null)
		{
			Name.text = baseData.name;
		}
		IsUnlock = UEGlobal.GetHostServant() != null && UEGlobal.GetHostServant().IsShapeActived(data.tid);
		if (IsUnlock)
		{
			if (UEGlobal.GetHostPlayer() != null && UEGlobal.GetHostPlayer().Servant != null && UEGlobal.GetHostPlayer().Servant.ShapeConf != null && data.tid == UEGlobal.GetHostPlayer().GetServServantShapeID())
			{
				UEUITools.SetSpriteName(LockSprite, UsingName);
			}
			else
			{
				UEUITools.SetSpriteName(LockSprite, UnlockName);
			}
			ShowRedPoint(false);
		}
		else
		{
			UEUITools.SetSpriteName(LockSprite, LockName);
			if (UEGlobal.GetHostServant() != null)
			{
				ShowRedPoint(UEGlobal.GetHostServant().CanUnlockServantShape(data.tid));
			}
		}
	}
}
