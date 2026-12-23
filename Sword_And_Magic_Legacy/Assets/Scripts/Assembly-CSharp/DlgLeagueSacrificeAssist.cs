using UnityEngine;

public class DlgLeagueSacrificeAssist : DlgPanel
{
	public UILabel TitleLabel;

	public DlgInventoryItem SacrificeItem;

	public UILabel HelpTimeLable;

	public DlgButton CancelBtn;

	public DlgButton ConfirmBtn;

	public UILabel ItemNumLabel;

	public DlgButton ItemHoverBtn;

	public DlgInventoryItem AwardItem;

	public DlgButton AwardHoverBtn;

	public UILabel AwardNumLabel;

	public string EffectPath;

	public GameObject EffectNode;

	private long mHelpedRoleId;

	private int mToken;

	private int mAltarId;

	private int mSacrificeId;

	private SACRIFICE_CONFIG mConfig;

	private UEHostPlayer mHostPlayer;

	private UESacrificeMan mSacrificeMan;

	public override void OnInit()
	{
		base.OnInit();
		if (CancelBtn != null)
		{
			CancelBtn.SetOnClickCallback(CancelClickHandler);
		}
		if (ConfirmBtn != null)
		{
			ConfirmBtn.SetOnClickCallback(ConfirmClickHandler);
		}
		if (ItemHoverBtn != null)
		{
			ItemHoverBtn.SetOnClickCallback(ItemHoverClickHandler);
		}
		if (EffectNode != null)
		{
			UEGlobal.AddUIEffect(EffectPath, EffectNode.transform);
		}
		if (AwardHoverBtn != null)
		{
			AwardHoverBtn.SetOnClickCallback(AwardHoverClickHandler);
		}
		mHostPlayer = UEGlobal.GetHostPlayer();
		mSacrificeMan = UEGlobal.GetSacrificeMan();
	}

	public override void OnShow()
	{
		base.OnShow();
		RefreshHelpTime();
		RefreshPackNum();
	}

	public void SetHelpInfo(long roleId, int sacrificeId, int token, int altarId)
	{
		mHelpedRoleId = roleId;
		mToken = token;
		mAltarId = altarId;
		mSacrificeId = sacrificeId;
		string playerName = UEGlobal.GetPlayerName(roleId, false);
		if (TitleLabel != null)
		{
			TitleLabel.text = string.Format(UEGlobal.GetString("SACRIFICE_HELP"), playerName);
		}
		DataMan dataMan = UEGlobal.GetDataMan();
		if (dataMan != null)
		{
			DATA_TYPE dt;
			mConfig = dataMan.GetData((uint)sacrificeId, ID_SPACE.ID_SPACE_CONFIG, out dt) as SACRIFICE_CONFIG;
			if (mConfig != null)
			{
				UEIvtrItem item = UEIvtrItem.CreateItem((uint)mConfig.info.ItemId, 0u, mConfig.info.ItemId);
				if (SacrificeItem != null)
				{
					SacrificeItem.SetItem(item);
				}
			}
		}
		if (mSacrificeMan != null)
		{
			ALTAR_CONFIG altarConfigByIndex = mSacrificeMan.GetAltarConfigByIndex(mAltarId);
			if (altarConfigByIndex != null)
			{
				UEIvtrItem sacrificeAward = mSacrificeMan.GetSacrificeAward((uint)altarConfigByIndex.AwardTaskId);
				if (AwardItem != null)
				{
					AwardItem.SetItem(sacrificeAward);
				}
				if (AwardNumLabel != null)
				{
					AwardNumLabel.text = UEGlobal.GetString("MULTIPLY") + sacrificeAward.Count;
				}
			}
		}
		RefreshHelpTime();
		RefreshPackNum();
	}

	public void RefreshHelpTime()
	{
		if (HelpTimeLable != null && mHostPlayer != null && mSacrificeMan != null)
		{
			HelpTimeLable.text = string.Format(UEGlobal.GetString("SACRIFICE_HELP_TIME"), mHostPlayer.HelpSacrificeTime, mSacrificeMan.GetMaxHelpNum());
		}
	}

	public void RefreshPackNum()
	{
		if (ItemNumLabel != null && mConfig != null)
		{
			int num = ((UEGlobal.GetHostPackSet() != null) ? UEGlobal.GetHostPackSet().GetItemNum((uint)mConfig.info.ItemId) : 0);
			ItemNumLabel.text = num + "/" + mConfig.info.ItemCount;
		}
	}

	private void CancelClickHandler()
	{
		Close();
	}

	private void ConfirmClickHandler()
	{
		if (UEGlobal.IsLimited(58))
		{
			UEGlobal.ShowNotify(UEGlobal.GetLimitedErrorTip(58));
			return;
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		UESacrificeMan sacrificeMan = UEGlobal.GetSacrificeMan();
		if (hostPlayer == null || sacrificeMan == null || mConfig == null)
		{
			return;
		}
		if (hostPlayer.HelpSacrificeTime >= sacrificeMan.GetMaxHelpNum())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("SACRIFICE_HELP_ERRO_NUM"));
			return;
		}
		int num = ((UEGlobal.GetHostPackSet() != null) ? UEGlobal.GetHostPackSet().GetItemNum((uint)mConfig.info.ItemId) : 0);
		if (num < mConfig.info.ItemCount)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("SACRIFICE_ERRO_NOTENOUGH_ITEM"));
			return;
		}
		UEC2SDlv.HelpSacrifice(mHelpedRoleId, mToken);
		Close();
	}

	private void ItemHoverClickHandler()
	{
		if (SacrificeItem != null)
		{
			UIUtility.ShowIvtrItemHover(SacrificeItem.IvtrItem);
		}
	}

	private void AwardHoverClickHandler()
	{
		if (AwardItem != null)
		{
			UIUtility.ShowIvtrItemHover(AwardItem.IvtrItem);
		}
	}
}
