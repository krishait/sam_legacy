using UnityEngine;

public class DlgServantExpStoneCell : DlgScrollCell
{
	public DlgServantCell ServantInfo;

	public Transform EffectNode;

	public string AddExpEffectPath = "Effect&UI&Prefabs&UI_DianJin_Lan_BaoGuang";

	public string LevelUpEffectPath = "Effect&UI&Prefabs&UI_DianJin_Jin_BaoGuang";

	public UEHostServant.ServantItem Item;

	public void Init(UEHostServant.ServantItem servantItem)
	{
		Item = servantItem;
		if (Item != null && ServantInfo != null)
		{
			ServantInfo.Init();
			ServantInfo.Init(Item);
		}
	}

	public void UpdateItemContent()
	{
		if (ServantInfo != null)
		{
			ServantInfo.SetItemContent();
		}
	}

	public void PlayEffect(bool isLevelUp)
	{
		if (isLevelUp)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("SERVANT_UPGRADE_LEVEL"), DlgTipMan.MessageType.SUCCES);
			UEGlobal.AddUIEffect(AddExpEffectPath, EffectNode);
		}
		else
		{
			UEGlobal.AddUIEffect(AddExpEffectPath, EffectNode);
		}
	}
}
