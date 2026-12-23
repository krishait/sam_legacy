using System.Collections.Generic;
using UEWelfare;

public class UEWelfareActivityBuyBack : UEWelfareBase
{
	private UEGSS2CBuyBackActivityInfo mBuyBackServerData;

	public UEWelfareActivityBuyBack(UIDataWelfare uidata)
		: base(uidata)
	{
	}

	protected override void InitAwards()
	{
		List<UIDataBuyBack> lstBuyBackTempl = UIDataUtil.GetLstBuyBackTempl();
		List<BatchAward> list = new List<BatchAward>();
		if (lstBuyBackTempl != null && lstBuyBackTempl.Count > 0)
		{
			for (int i = 0; i < lstBuyBackTempl.Count; i++)
			{
				UIDataBuyBack uIDataBuyBack = lstBuyBackTempl[i];
				if (uIDataBuyBack == null || string.IsNullOrEmpty(uIDataBuyBack.award_content_id_list))
				{
					continue;
				}
				string[] array = uIDataBuyBack.award_content_id_list.Split(',');
				string[] array2 = uIDataBuyBack.level_list.Split(',');
				if (array == null || array.Length <= 0)
				{
					continue;
				}
				List<int> list2 = new List<int>();
				for (int j = 0; j < array.Length; j++)
				{
					int result;
					if (int.TryParse(array[j], out result))
					{
						list2.Add(result);
					}
				}
				if (list2 == null || list2.Count <= 0)
				{
					continue;
				}
				for (int k = 0; k < list2.Count; k++)
				{
					int doubleVip = 0;
					int welfareCardParam = 0;
					int threshold = 0;
					string itemID = null;
					int limitVip = 0;
					int num = 0;
					int price = uIDataBuyBack.price;
					int ori_price = uIDataBuyBack.ori_price;
					int weight = 0;
					int result2 = 0;
					if (k >= 0 && k < array2.Length && !string.IsNullOrEmpty(array2[k]))
					{
						int.TryParse(array2[k], out result2);
					}
					int result3 = int.MaxValue;
					if (k + 1 >= 0 && k + 1 < array2.Length && !string.IsNullOrEmpty(array2[k + 1]))
					{
						int.TryParse(array2[k + 1], out result3);
					}
					BatchAward batchAward = new BatchAward(this, k, doubleVip, welfareCardParam, threshold, itemID, limitVip, num, price, ori_price, weight);
					batchAward.InitAward(list2[k]);
					batchAward.SetBuyBackTempl(uIDataBuyBack);
					batchAward.SetLevelLimit(result2, result3);
					list.Add(batchAward);
				}
			}
		}
		mAwards = list.ToArray();
	}

	public void OnReceiveServerBuyBackActivityData(UEGSS2CBuyBackActivityInfo cmd)
	{
		mBuyBackServerData = cmd;
		if (mOnInfoChanged != null)
		{
			mOnInfoChanged();
		}
	}

	public int GetLeftTimes(uint buyBackID)
	{
		if (mBuyBackServerData != null)
		{
			for (int i = 0; i < mBuyBackServerData.infos.Length; i++)
			{
				if (mBuyBackServerData.infos[i].tid == buyBackID)
				{
					return mBuyBackServerData.infos[i].times;
				}
			}
		}
		return 0;
	}

	private BatchAward GetAwardByBuyBackID(uint buyBackID)
	{
		if (mAwards != null)
		{
			for (int i = 0; i < mAwards.Length; i++)
			{
				if (mAwards[i] != null && mAwards[i].GetBuyBackID() == buyBackID)
				{
					return mAwards[i];
				}
			}
		}
		return null;
	}

	public int GetBuyAllCost()
	{
		int num = 0;
		List<BatchAward> awards = GetAwards();
		if (awards != null)
		{
			for (int i = 0; i < awards.Count; i++)
			{
				if (awards[i] != null)
				{
					num += awards[i].GetPrice() * awards[i].GetNumber();
				}
			}
		}
		return num;
	}

	public override ActivityState GetState()
	{
		if (HasCanShowAward())
		{
			return ActivityState.Doing;
		}
		return ActivityState.OutofDate;
	}

	public override bool CanShowRed(ref DlgButton.RedPointType redPointType)
	{
		redPointType = DlgButton.RedPointType.Red;
		return HasCanShowAward();
	}
}
