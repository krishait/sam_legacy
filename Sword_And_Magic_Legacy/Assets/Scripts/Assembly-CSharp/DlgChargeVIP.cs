using System.Collections.Generic;
using UnityEngine;

public class DlgChargeVIP : DlgPanel
{
	public class ChargeVipData
	{
		public int vipLevel;

		public string vipPriName;

		public string icoRecommand;

		public string vipPriDesc;

		public bool open;

		public int linkID;

		public int isRecommand;

		public bool isGray;

		public bool isReached;

		public bool isBought;
	}

	public GameObject RootObj0;

	public GameObject RootObj;

	public DlgScrollView ScrollView;

	public UILabel VipLevel;

	public UIProgressBar VipProgressBar;

	public UILabel VipCash;

	public DlgButton UpBtn;

	public DlgButton DownBtn;

	private UEHostVip mVip;

	private List<ChargeVipData> mChargeVipData;

	private const int MAX_VIP_LEVEL = 21;

	private int mNowUsePage;

	public override void OnInit()
	{
		base.OnInit();
		if (UEGlobal.GetHostUser() == null)
		{
			return;
		}
		mVip = UEGlobal.GetHostUser().VipInfo;
		if (mVip == null)
		{
			return;
		}
		if (UpBtn != null)
		{
			UpBtn.SetOnClickCallback(OnUpBtnClick);
		}
		if (DownBtn != null)
		{
			DownBtn.SetOnClickCallback(OnDownBtnClick);
		}
		if (RootObj0 != null && RootObj != null)
		{
			if (mVip.VipLevel > 0)
			{
				RootObj0.SetActive(false);
				RootObj.SetActive(true);
				if (VipLevel != null)
				{
					string vipStr = string.Format(UEGlobal.GetString("VIP_LEVEL"), mVip.VipLevel);
					VipLevel.text = UIUtility.FormatVipText(vipStr);
				}
				VIP_CONFIG vipConfig = UEDataUtil.GetVipConfig();
				if (vipConfig == null)
				{
					return;
				}
				int num = 0;
				if (mVip.VipLevel == 1)
				{
					UpBtn.gameObject.SetActive(false);
				}
				if (mVip.VipLevel < 20)
				{
					num = vipConfig.level_conf[mVip.VipLevel + 1].need_charge;
				}
				if (VipCash != null)
				{
					if (mVip.VipLevel == 20)
					{
						VipCash.gameObject.SetActive(false);
						DownBtn.gameObject.SetActive(false);
					}
					else
					{
						string text = string.Format(UEGlobal.GetString("VIP_GAP"), num - mVip.CashAdd);
						VipCash.text = text + UIUtility.FormatVipText((mVip.VipLevel + 1).ToString());
					}
				}
				if (VipProgressBar != null)
				{
					if (mVip.VipLevel < 20)
					{
						float value = (float)mVip.CashAdd / (float)num;
						VipProgressBar.value = value;
					}
					else
					{
						VipProgressBar.value = 1f;
					}
				}
			}
			else
			{
				RootObj0.SetActive(true);
				RootObj.SetActive(false);
			}
		}
		if (!(ScrollView != null))
		{
			return;
		}
		if (mVip.VipLevel == 20)
		{
			if (GetIndexForBuy() <= mVip.VipLevel && GetIndexForBuy() > 0)
			{
				mNowUsePage = GetIndexForBuy();
			}
			else
			{
				mNowUsePage = mVip.VipLevel;
			}
		}
		else if (mVip.VipLevel > 0)
		{
			if (GetIndexForBuy() <= mVip.VipLevel + 1 && GetIndexForBuy() > 0)
			{
				mNowUsePage = GetIndexForBuy();
			}
			else
			{
				mNowUsePage = mVip.VipLevel + 1;
			}
		}
		else
		{
			mNowUsePage = mVip.VipLevel;
		}
		if (mNowUsePage == 1)
		{
			UpBtn.gameObject.SetActive(false);
		}
		else
		{
			UpBtn.gameObject.SetActive(true);
		}
		if (mNowUsePage == 20)
		{
			DownBtn.gameObject.SetActive(false);
		}
		else
		{
			DownBtn.gameObject.SetActive(true);
		}
		mChargeVipData = GetVipList(mNowUsePage);
		ScrollView.Init(mChargeVipData.Count, OnCreateScrollCell, OnSelectScrollCell);
		ScrollView.UpdateView();
	}

	private void OnUpBtnClick()
	{
		if (mNowUsePage - 1 >= 1)
		{
			mNowUsePage--;
			if (mNowUsePage == 1)
			{
				UpBtn.gameObject.SetActive(false);
			}
			else
			{
				UpBtn.gameObject.SetActive(true);
			}
			if (mNowUsePage == 20)
			{
				DownBtn.gameObject.SetActive(false);
			}
			else
			{
				DownBtn.gameObject.SetActive(true);
			}
			mChargeVipData = GetVipList(mNowUsePage);
			ScrollView.Init(mChargeVipData.Count, OnCreateScrollCell, OnSelectScrollCell);
			ScrollView.UpdateView();
		}
	}

	private void OnDownBtnClick()
	{
		if (mNowUsePage + 1 < 21)
		{
			mNowUsePage++;
			if (mNowUsePage == 1)
			{
				UpBtn.gameObject.SetActive(false);
			}
			else
			{
				UpBtn.gameObject.SetActive(true);
			}
			if (mNowUsePage == 20)
			{
				DownBtn.gameObject.SetActive(false);
			}
			else if (mNowUsePage == 15 && mVip.VipLevel < 15)
			{
				DownBtn.gameObject.SetActive(false);
			}
			else
			{
				DownBtn.gameObject.SetActive(true);
			}
			mChargeVipData = GetVipList(mNowUsePage);
			ScrollView.Init(mChargeVipData.Count, OnCreateScrollCell, OnSelectScrollCell);
			ScrollView.UpdateView();
		}
	}

	public List<ChargeVipData> GetVipList(int vipLevel)
	{
		if (mVip == null)
		{
			return null;
		}
		List<ChargeVipData> list = new List<ChargeVipData>();
		List<UIDataVip> lstVip = UIDataUtil.GetLstVip();
		if (vipLevel >= lstVip.Count)
		{
			return null;
		}
		for (int i = 0; i < 15 && !string.IsNullOrEmpty(lstVip[vipLevel].privilegeInfos[i].privilege_name); i++)
		{
			ChargeVipData chargeVipData = new ChargeVipData();
			if (vipLevel > 0)
			{
				chargeVipData.open = true;
			}
			else
			{
				chargeVipData.open = false;
			}
			if (vipLevel > mVip.VipLevel + 1)
			{
				chargeVipData.isGray = false;
			}
			else
			{
				chargeVipData.isGray = true;
			}
			if (mVip.VipLevel < vipLevel)
			{
				chargeVipData.isReached = false;
			}
			else
			{
				chargeVipData.isReached = true;
			}
			chargeVipData.isBought = CheckBoughtByLevel(vipLevel);
			chargeVipData.vipLevel = lstVip[vipLevel].privilegeInfos[i].privilege_level;
			chargeVipData.vipPriName = lstVip[vipLevel].privilegeInfos[i].privilege_name;
			chargeVipData.vipPriDesc = lstVip[vipLevel].privilegeInfos[i].privilege_desc;
			chargeVipData.icoRecommand = lstVip[vipLevel].privilegeInfos[i].privilege_ico;
			chargeVipData.linkID = lstVip[vipLevel].privilegeInfos[i].privilege_linkid;
			chargeVipData.isRecommand = lstVip[vipLevel].privilegeInfos[i].privilege_isrecommand;
			list.Add(chargeVipData);
		}
		return list;
	}

	public void OnCreateScrollCell(DlgGridCell item, int index)
	{
		DlgChargeVIPCell component = item.GetComponent<DlgChargeVIPCell>();
		if (component != null)
		{
			component.Init(mChargeVipData[index], index);
		}
	}

	public void OnSelectScrollCell(DlgGridCell cell, int index)
	{
		if (mChargeVipData[index] != null && mChargeVipData[index].linkID > 0 && UEGlobal.GetLinkOperateMan() != null)
		{
			UEGlobal.GetLinkOperateMan().LinkOperate(mChargeVipData[index].linkID, string.Empty);
		}
	}

	public bool CheckBoughtByLevel(int level)
	{
		bool result = false;
		if (UEGlobal.GetHostUser() == null)
		{
			return false;
		}
		mVip = UEGlobal.GetHostUser().VipInfo;
		if (mVip == null)
		{
			return false;
		}
		if (level <= mVip.VipLevel && level > 0)
		{
			result = (((mVip.VipGiftReceived & (1 << level)) > 0) ? true : false);
		}
		return result;
	}

	public override void OnShow()
	{
		base.OnShow();
		mChargeVipData = GetVipList(mNowUsePage);
		if (ScrollView != null && mChargeVipData != null)
		{
			ScrollView.Init(mChargeVipData.Count, OnCreateScrollCell, OnSelectScrollCell);
			ScrollView.UpdateView();
		}
	}

	public int GetIndexForBuy()
	{
		int result = -1;
		for (int i = 1; i < 21; i++)
		{
			if (!CheckBoughtByLevel(i))
			{
				return i;
			}
		}
		return result;
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mChargeVipData = null;
	}
}
