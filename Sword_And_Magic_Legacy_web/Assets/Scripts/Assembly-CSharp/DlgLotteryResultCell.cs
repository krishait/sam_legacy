using UnityEngine;

public class DlgLotteryResultCell : DlgGridCell
{
	public enum PlayState
	{
		unPlay = 0,
		playing = 1,
		playEnd = 2
	}

	public UILabel CountLabel;

	public UISprite Icon;

	public UILabel Name;

	public UELottery.ResultType resultType;

	public UISprite FrameSp;

	public UISprite FrameSp1;

	public UIPlayTween PlayTween;

	public PlayState CurPlayState;

	public float NextTime;

	public Transform EffectNode;

	public GameObject GoldNode;

	public GameObject DiamondNode;

	public GameObject OrangeTip;

	public GameObject PurpleTip;

	private float mCurTime;

	private UEIvtrItem mIvtrItem;

	private UEHostServant.ServantItem mServantItem;

	private UEGSS2CLuckyDrawResult.Item mItem;

	private int mShowQuality;

	public void Init(UEGSS2CLuckyDrawResult.Item item)
	{
		mItem = item;
		InitResultCell(item);
		if (mItem != null)
		{
			if (CountLabel != null)
			{
				if (mItem.count > 1)
				{
					CountLabel.text = mItem.count.ToString();
				}
				else
				{
					CountLabel.text = string.Empty;
				}
			}
			if (Icon != null)
			{
				UEUITools.SetSpriteName(Icon, GetItemSpriteName());
			}
			if (Name != null)
			{
				Name.text = GetItemName();
			}
			if (FrameSp != null && FrameSp1 != null)
			{
				if (item.index == -1)
				{
					if (UEGlobal.GetLottery().GetLastFunType() == UELottery.FUND_TYPE.MONEY)
					{
						FrameSp.color = UEUtility.GetQualityColor32(4);
						FrameSp1.color = UEUtility.GetQualityColor32(4);
						mShowQuality = 4;
					}
					else if (UEGlobal.GetLottery().GetLastFunType() == UELottery.FUND_TYPE.CASH)
					{
						if (UEGlobal.GetLottery().GetLastDrawType() == UELottery.DRAW_TYPE.ONE_TIME)
						{
							FrameSp.color = UEUtility.GetQualityColor32(4);
							FrameSp1.color = UEUtility.GetQualityColor32(4);
							mShowQuality = 4;
						}
						else
						{
							FrameSp.color = UEUtility.GetQualityColor32(5);
							FrameSp1.color = UEUtility.GetQualityColor32(5);
							mShowQuality = 5;
						}
					}
				}
				else
				{
					UELottery.FUND_TYPE lastFunType = UEGlobal.GetLottery().GetLastFunType();
					LOTTERY_CONFIG lotteryConf = UEGlobal.GetLottery().GetLotteryConf(lastFunType);
					if (item.index >= 0 && item.index < lotteryConf.awards.Length)
					{
						FrameSp.color = UEUtility.GetQualityColor32(lotteryConf.awards[item.index].show_quality);
						FrameSp1.color = UEUtility.GetQualityColor32(lotteryConf.awards[item.index].show_quality);
						mShowQuality = lotteryConf.awards[item.index].show_quality;
					}
				}
			}
			bool flag = false;
			bool flag2 = false;
			if (resultType == UELottery.ResultType.IvtrItem && mIvtrItem != null)
			{
				UEIvtrEquip uEIvtrEquip = mIvtrItem as UEIvtrEquip;
				if (uEIvtrEquip != null && uEIvtrEquip.ShowSuiteFlag)
				{
					if (uEIvtrEquip.Quality == 5)
					{
						flag = true;
					}
					if (uEIvtrEquip.Quality == 4)
					{
						flag2 = true;
					}
				}
			}
			if (OrangeTip != null)
			{
				OrangeTip.SetActive(flag);
			}
			if (PurpleTip != null)
			{
				PurpleTip.SetActive(flag2);
			}
		}
		if (PlayTween != null)
		{
			PlayTween.onFinished.Clear();
			PlayTween.onFinished.Add(new EventDelegate(OpenTweenOver));
		}
		if (UEGlobal.GetLottery().GetLastFunType() == UELottery.FUND_TYPE.MONEY)
		{
			if (GoldNode != null)
			{
				GoldNode.SetActive(true);
			}
			if (DiamondNode != null)
			{
				DiamondNode.SetActive(false);
			}
		}
		else if (UEGlobal.GetLottery().GetLastFunType() == UELottery.FUND_TYPE.CASH)
		{
			if (GoldNode != null)
			{
				GoldNode.SetActive(false);
			}
			if (DiamondNode != null)
			{
				DiamondNode.SetActive(true);
			}
		}
	}

	private void AddEffect(int quality)
	{
		if (!(EffectNode == null))
		{
			switch (quality)
			{
			case 3:
				UEGlobal.AddUIEffect("Effect&UI&Prefabs&UI_ShiLianChou_KaPai_Lan", EffectNode);
				break;
			case 4:
				UEGlobal.AddUIEffect("Effect&UI&Prefabs&UI_ShiLianChou_KaPai_Zi", EffectNode);
				break;
			case 5:
				UEGlobal.AddUIEffect("Effect&UI&Prefabs&UI_ShiLianChou_KaPai_Jin", EffectNode);
				break;
			}
		}
	}

	private void InitResultCell(UEGSS2CLuckyDrawResult.Item item)
	{
		if (UEGlobal.GetLottery() == null)
		{
			return;
		}
		if (item.id == 0)
		{
			resultType = UELottery.ResultType.Money;
			return;
		}
		if (item.id == -1)
		{
			resultType = UELottery.ResultType.BindCash;
			return;
		}
		UELottery.FUND_TYPE lastFunType = UEGlobal.GetLottery().GetLastFunType();
		LOTTERY_CONFIG lotteryConf = UEGlobal.GetLottery().GetLotteryConf(lastFunType);
		uint id = (uint)item.id;
		DATA_TYPE dt;
		if (item.index == -1)
		{
			resultType = UELottery.ResultType.IvtrItem;
			DATA_BASE data = UEGlobal.GetDataMan().GetData(id, ID_SPACE.ID_SPACE_ESSENCE, out dt);
			if (data != null)
			{
				resultType = UELottery.ResultType.IvtrItem;
				mIvtrItem = UEIvtrItem.CreateItem(id, 0u, item.count);
			}
		}
		else if (item.index >= 0 && item.index < lotteryConf.awards.Length)
		{
			resultType = (UELottery.ResultType)lotteryConf.awards[item.index].type;
		}
		switch (resultType)
		{
		case UELottery.ResultType.Money:
		case UELottery.ResultType.BindCash:
			break;
		case UELottery.ResultType.IvtrItem:
		{
			DATA_BASE data3 = UEGlobal.GetDataMan().GetData(id, ID_SPACE.ID_SPACE_ESSENCE, out dt);
			if (data3 != null)
			{
				resultType = UELottery.ResultType.IvtrItem;
				mIvtrItem = UEIvtrItem.CreateItem(id, 0u, item.count);
			}
			break;
		}
		case UELottery.ResultType.Servant:
		{
			DATA_BASE data2 = UEGlobal.GetDataMan().GetData(id, ID_SPACE.ID_SPACE_CONFIG, out dt);
			if (dt == DATA_TYPE.DT_SERVANT_CONFIG)
			{
				resultType = UELottery.ResultType.Servant;
				mServantItem = ((UEGlobal.GetHostServant() == null) ? null : UEGlobal.GetHostServant().GetServantItem(id));
				if (mServantItem == null)
				{
					mServantItem = UEHostServant.ServantItem.CreateServantItem(id);
				}
			}
			break;
		}
		}
	}

	private string GetItemSpriteName()
	{
		if (resultType == UELottery.ResultType.Money)
		{
			return "Gold";
		}
		if (resultType == UELottery.ResultType.BindCash)
		{
			return "Item_Diamond_Blue";
		}
		if (resultType == UELottery.ResultType.IvtrItem)
		{
			if (mIvtrItem != null)
			{
				return mIvtrItem.GetIconName();
			}
		}
		else if (resultType == UELottery.ResultType.Servant && mServantItem != null)
		{
			return mServantItem.GetIcon();
		}
		return null;
	}

	private string GetItemName()
	{
		if (resultType == UELottery.ResultType.Money)
		{
			return UEGlobal.GetString("MONEY");
		}
		if (resultType == UELottery.ResultType.BindCash)
		{
			return UEGlobal.GetString("CASH");
		}
		if (resultType == UELottery.ResultType.IvtrItem)
		{
			if (mIvtrItem != null)
			{
				return mIvtrItem.Name;
			}
		}
		else if (resultType == UELottery.ResultType.Servant && mServantItem != null)
		{
			return mServantItem.GetName();
		}
		return null;
	}

	public void ShowHover()
	{
		if (resultType == UELottery.ResultType.Money || resultType == UELottery.ResultType.BindCash)
		{
			return;
		}
		if (resultType == UELottery.ResultType.IvtrItem)
		{
			if (mIvtrItem is UEIvtrEquip)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("LOTTERY_EQUIP_TIP"));
			}
			else if (mIvtrItem is UEIvtrMedal)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("LOTTERY_MEDAL_TIP"));
			}
			else
			{
				UIUtility.ShowIvtrItemHover(mIvtrItem);
			}
		}
		else if (resultType == UELottery.ResultType.Servant)
		{
			UELottery.ServantAwardInfo servantAwardInfo = new UELottery.ServantAwardInfo();
			servantAwardInfo.Servant = mServantItem;
			servantAwardInfo.Count = mItem.count;
			servantAwardInfo.Item = mItem;
			UEGlobal.GetLottery().WaitShowServant.Add(servantAwardInfo);
			ShowServant();
		}
	}

	public override void OnClickCell()
	{
		base.OnClickCell();
		if (CurPlayState == PlayState.playEnd)
		{
			ShowHover();
		}
		else if (CurPlayState == PlayState.unPlay)
		{
			OpenResult();
		}
	}

	public void OpenResult()
	{
		if (resultType == UELottery.ResultType.Servant)
		{
			UELottery.ServantAwardInfo servantAwardInfo = new UELottery.ServantAwardInfo();
			servantAwardInfo.Servant = mServantItem;
			servantAwardInfo.Count = mItem.count;
			servantAwardInfo.Item = mItem;
			UEGlobal.GetLottery().WaitShowServant.Add(servantAwardInfo);
		}
		CurPlayState = PlayState.playing;
		PlayTween.Play(true);
		AddEffect(mShowQuality);
	}

	private void OpenTweenOver()
	{
		CurPlayState = PlayState.playEnd;
		Quaternion localRotation = Quaternion.Euler(new Vector3(0f, 180f, 0f));
		base.transform.localRotation = localRotation;
		if (resultType == UELottery.ResultType.Servant)
		{
			ShowServant();
		}
	}

	private void ShowServant()
	{
		DlgLotteryServant dialog = UEGlobal.GetUIMan().GetDialog<DlgLotteryServant>();
		if (dialog == null)
		{
			DlgLotteryResult dialog2 = UEGlobal.GetUIMan().GetDialog<DlgLotteryResult>();
			if (dialog2 != null && dialog2.IsShow())
			{
				dialog2.ShowServant(true);
			}
			UEGlobal.GetUIMan().OpenDialog<DlgLotteryServant>();
		}
	}

	public bool CanOpen()
	{
		return CurPlayState == PlayState.unPlay;
	}

	public void SetToOpenOver()
	{
		CurPlayState = PlayState.playEnd;
		if ((bool)PlayTween)
		{
			PlayTween.ResetTween(false);
		}
	}
}
