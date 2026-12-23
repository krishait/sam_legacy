using UnityEngine;

public class DlgLeagueSacrificeCell : MonoBehaviour
{
	public DlgInventoryItem NeedItem;

	public DlgButton ItemHoverBtn;

	public GameObject CompleteTip;

	public GameObject UncompleteTip;

	public UILabel NumLabel;

	public GameObject EffectNode;

	public string EffectPath = "Effect&UI&Prefabs&UI_DianJin_Jin_BaoGuang";

	public int CompleteTweenId = 10;

	public GameObject NormalEffectNode;

	public string NormalEffectPath = "Effect&UI&Prefabs&UI_BaiShen_DianJi";

	private SACRIFICE_CONFIG mConfig;

	private UEGSS2CSacrifiteData.AltarData mAltarData;

	private bool mIsAddNomalEffect;

	public void Init(UEGSS2CSacrifiteData.AltarData altarData)
	{
		DataMan dataMan = UEGlobal.GetDataMan();
		if (dataMan == null)
		{
			return;
		}
		mAltarData = altarData;
		DATA_TYPE dt;
		mConfig = dataMan.GetData((uint)altarData.sacrificeCfgId, ID_SPACE.ID_SPACE_CONFIG, out dt) as SACRIFICE_CONFIG;
		if (mConfig != null)
		{
			UEIvtrItem item = UEIvtrItem.CreateItem((uint)mConfig.info.ItemId, 0u, mConfig.info.ItemCount);
			if (NeedItem != null)
			{
				NeedItem.SetItem(item);
			}
			if (ItemHoverBtn != null)
			{
				ItemHoverBtn.SetOnClickCallback(HoverClickHandler);
			}
			RefreshHaveNum();
			RefreshCompleteStatus();
			UEUITools.ResetTween(base.gameObject, CompleteTweenId, false);
			if (NormalEffectNode != null && !mIsAddNomalEffect)
			{
				UEGlobal.AddUIEffect(NormalEffectPath, NormalEffectNode.transform);
				mIsAddNomalEffect = true;
			}
		}
	}

	public void RefreshCompleteStatus()
	{
		bool flag = mAltarData.status != 0;
		if (CompleteTip != null)
		{
			CompleteTip.SetActive(flag);
		}
		if (UncompleteTip != null)
		{
			UncompleteTip.SetActive(!flag);
		}
	}

	public void RefreshHaveNum()
	{
		if (NumLabel != null && mConfig != null)
		{
			int num = ((UEGlobal.GetHostPackSet() != null) ? UEGlobal.GetHostPackSet().GetItemNum((uint)mConfig.info.ItemId, false) : 0);
			NumLabel.text = num + "/" + mConfig.info.ItemCount;
		}
	}

	private void HoverClickHandler()
	{
		if (mConfig != null)
		{
			UIUtility.ShowIvtrItemHover((uint)mConfig.info.ItemId);
		}
	}

	public void CompleteSacrifice(long helpId, UESacrificeMan.SacrificeState status)
	{
		mAltarData.helper = helpId;
		mAltarData.status = (byte)status;
		RefreshCompleteStatus();
		if (EffectNode != null)
		{
			UEGlobal.AddUIEffect(EffectPath, EffectNode.transform);
		}
		UEUITools.PlayTween(base.gameObject, CompleteTweenId);
	}
}
