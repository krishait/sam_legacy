using System;
using System.Collections.Generic;
using UnityEngine;

public class DlgAwakeInfo : DlgChild
{
	public enum AwakeState
	{
		Awake = 0,
		StarUp = 1,
		Advance = 2,
		Complete = 3,
		Count = 4
	}

	private class AwakeCondi
	{
		public enum CondiType
		{
			Item = 0,
			Mission = 1
		}

		public CondiType Type;

		public int ItemID;

		public int ItemNum;

		public int MissionID;
	}

	private class _CppCeiling
	{
		public static bool is_integer_value(float value)
		{
			return (double)Math.Abs(value - (float)(int)value) < 0.001;
		}

		public static int ceiling(float f)
		{
			int num = 0;
			if (!is_integer_value(f))
			{
				return (int)f + 1;
			}
			return (int)f;
		}
	}

	public DlgScrollView AwakeInfoSrollView;

	public GameObject[] buttonStates;

	public DlgButton AwakeBtn;

	public DlgButton StarUpBtn;

	public DlgButton AdvanceBtn;

	public DlgCheckBox Condition1_Check;

	public GameObject Condition1_Item;

	public UILabel Condition1_Item_name;

	public UILabel Condition1_Item_count;

	public UISprite Condition1_Item_icon;

	public GameObject Condition1_Task;

	public UILabel Condition1_Task_Desc;

	public DlgButton Condition1_Btn;

	public DlgCheckBox Condition2_Check;

	public GameObject Condition2_Item;

	public UILabel Condition2_Item_name;

	public UILabel Condition2_Item_count;

	public UISprite Condition2_Item_icon;

	public GameObject Condition2_Task;

	public UILabel Condition2_Task_Desc;

	public UISprite AdvanceSprite;

	public UILabel LuckyName;

	public UILabel AdvanceName;

	public DlgGridView LuckyStarView;

	public UILabel AwakeDesc;

	public UILabel AwakeBuffRatio;

	public UILabel LuckyAttack;

	public UILabel LuckyDefence;

	public UILabel LuckyHealth;

	public DlgButton Help1_Btn;

	public DlgButton Help2_Btn;

	public GameObject Tip1_Node;

	public GameObject Tip2_Node;

	public GameObject AfterAwakeObj;

	public GameObject BeforeAwakeObj;

	public UISprite AwakePropIcon;

	public DlgButton AwakePropBtn;

	public DlgServantShapeCell mShapeCell;

	private List<AWAKE_LUCKY_CONFIG.servant> servantList = new List<AWAKE_LUCKY_CONFIG.servant>();

	private List<AwakeCondi> condiList = new List<AwakeCondi>();

	private bool CanAwake;

	private AwakeState mAwakeState;

	public override void OnInit()
	{
		base.OnInit();
		if (mShapeCell != null)
		{
			SetInfo(mShapeCell);
		}
	}

	private AwakeState GetLuckyAwakeState()
	{
		UEHostLuckyAwake luckyAwakeMan = UEGlobal.GetHostUser().LuckyAwakeMan;
		if (luckyAwakeMan != null)
		{
			AwakeInfo awakeInfoByID = luckyAwakeMan.GetAwakeInfoByID((int)mShapeCell.AwakeConf.id);
			if (awakeInfoByID == null)
			{
				return AwakeState.Awake;
			}
			if (awakeInfoByID.star < mShapeCell.AwakeConf.advances[awakeInfoByID.advance - 1].star_num)
			{
				return AwakeState.StarUp;
			}
			if (awakeInfoByID.star >= mShapeCell.AwakeConf.advances[awakeInfoByID.advance - 1].star_num)
			{
				if (awakeInfoByID.advance < mShapeCell.AwakeConf.advance_num)
				{
					return AwakeState.Advance;
				}
				if (awakeInfoByID.advance == mShapeCell.AwakeConf.advance_num)
				{
					return AwakeState.Complete;
				}
			}
		}
		return AwakeState.Count;
	}

	private void ShowState(AwakeState state)
	{
		if (state == AwakeState.Awake)
		{
			AfterAwakeObj.SetActive(false);
			BeforeAwakeObj.SetActive(true);
		}
		else
		{
			AfterAwakeObj.SetActive(true);
			BeforeAwakeObj.SetActive(false);
		}
		for (int i = 0; i < 4; i++)
		{
			buttonStates[i].SetActive(false);
		}
		buttonStates[(int)state].SetActive(true);
	}

	public void SetInfo(DlgServantShapeCell shapeCell)
	{
		CanAwake = true;
		mShapeCell = shapeCell;
		mAwakeState = GetLuckyAwakeState();
		ShowState(mAwakeState);
		AddServantToList();
		if (mAwakeState == AwakeState.Awake)
		{
			if (AwakeInfoSrollView != null)
			{
				AwakeInfoSrollView.Init(servantList.Count, OnCreateAwakeInfoScrollView, OnSelectAwakeInfoScrollView);
				AwakeInfoSrollView.UpdateView();
			}
			AddConditionsToList();
			ProcessAwakeCondition();
			if (AwakeBtn != null)
			{
				AwakeBtn.SetOnClickCallback(AwakeLucky);
			}
		}
		else if (mAwakeState == AwakeState.StarUp)
		{
			ProcessLuckyInfo();
			if (StarUpBtn != null)
			{
				StarUpBtn.SetOnClickCallback(OpenStarUpDlg);
			}
		}
		else if (mAwakeState == AwakeState.Advance)
		{
			ProcessLuckyInfo();
			if (AdvanceBtn != null)
			{
				AdvanceBtn.SetOnClickCallback(OpenAdvanceDlg);
			}
		}
		else if (mAwakeState == AwakeState.Complete)
		{
			ProcessLuckyInfo();
		}
	}

	public void UpdateView()
	{
		SetInfo(mShapeCell);
	}

	private void ProcessAwakeCondition()
	{
		if (condiList.Count == 0)
		{
			Condition1_Item.SetActive(false);
			Condition1_Task.SetActive(false);
			Condition1_Check.gameObject.SetActive(false);
			Condition2_Item.SetActive(false);
			Condition2_Task.SetActive(false);
			Condition2_Check.gameObject.SetActive(false);
			return;
		}
		if (condiList.Count == 1)
		{
			Condition2_Item.SetActive(false);
			Condition2_Task.SetActive(false);
			Condition2_Check.gameObject.SetActive(false);
			Condition1_Check.gameObject.SetActive(true);
			if (condiList[0].Type == AwakeCondi.CondiType.Item)
			{
				Condition1_Item.SetActive(true);
				Condition1_Task.SetActive(false);
				Condition1_Item_name.text = UEDataUtil.GetItemName((uint)condiList[0].ItemID);
				if (Condition1_Item_icon != null)
				{
					UEIvtrItem ivrtInfo = UEDataUtil.GetIvrtInfo((uint)condiList[0].ItemID);
					if (ivrtInfo != null)
					{
						UEUITools.SetSpriteName(Condition1_Item_icon, ivrtInfo.GetIconName());
					}
				}
				if (Condition1_Item_name.gameObject.GetComponent<DlgButton>() != null)
				{
					Condition1_Item_name.gameObject.GetComponent<DlgButton>().SetOnClickCallback(() =>
					{
						UIUtility.ShowIvtrItemHover((uint)condiList[0].ItemID);
					});
				}
				if (Condition1_Item_icon.gameObject.GetComponent<DlgButton>() != null)
				{
					Condition1_Item_icon.gameObject.GetComponent<DlgButton>().SetOnClickCallback(() =>
					{
						UIUtility.ShowIvtrItemHover((uint)condiList[0].ItemID);
					});
				}
				int itemNum = UEGlobal.GetHostPackSet().GetItemNum((uint)condiList[0].ItemID);
				int itemNum2 = condiList[0].ItemNum;
				Condition1_Item_count.text = "(" + itemNum + "/" + itemNum2 + ")";
				if (itemNum2 <= itemNum)
				{
					Condition1_Item_count.color = Color.green;
					Condition1_Check.SetChecked(true);
					Condition1_Check.LockClick(true, DlgButton.LockType.None);
				}
				else
				{
					Condition1_Item_count.color = Color.red;
					Condition1_Check.SetChecked(false);
					Condition1_Check.LockClick(true, DlgButton.LockType.None);
					CanAwake = false;
				}
			}
			else
			{
				if (condiList[0].Type != AwakeCondi.CondiType.Mission)
				{
					return;
				}
				Condition1_Item.SetActive(false);
				Condition1_Task.SetActive(true);
				string taskDesc = UEGlobal.GetTaskMan().GetTaskDesc((uint)condiList[0].MissionID);
				Condition1_Task_Desc.text = (string.IsNullOrEmpty(taskDesc) ? string.Empty : taskDesc);
				UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
				if (hostTaskMan != null)
				{
					if (!hostTaskMan.IsTaskComplete((uint)condiList[0].MissionID))
					{
						CanAwake = false;
						Condition1_Check.SetChecked(false);
						Condition1_Check.LockClick(true, DlgButton.LockType.None);
					}
					else
					{
						Condition1_Check.SetChecked(true);
						Condition1_Check.LockClick(true, DlgButton.LockType.None);
					}
				}
			}
			return;
		}
		Condition2_Check.gameObject.SetActive(true);
		Condition1_Check.gameObject.SetActive(true);
		if (condiList[0].Type == AwakeCondi.CondiType.Item)
		{
			Condition1_Item.SetActive(true);
			Condition1_Task.SetActive(false);
			Condition1_Item_name.text = UEDataUtil.GetItemName((uint)condiList[0].ItemID);
			if (Condition1_Item_icon != null)
			{
				UEIvtrItem ivrtInfo2 = UEDataUtil.GetIvrtInfo((uint)condiList[0].ItemID);
				if (ivrtInfo2 != null)
				{
					UEUITools.SetSpriteName(Condition1_Item_icon, ivrtInfo2.GetIconName());
				}
			}
			if (Condition1_Item_name.gameObject.GetComponent<DlgButton>() != null)
			{
				Condition1_Item_name.gameObject.GetComponent<DlgButton>().SetOnClickCallback(() =>
				{
					UIUtility.ShowIvtrItemHover((uint)condiList[0].ItemID);
				});
			}
			if (Condition1_Item_icon.gameObject.GetComponent<DlgButton>() != null)
			{
				Condition1_Item_icon.gameObject.GetComponent<DlgButton>().SetOnClickCallback(() =>
				{
					UIUtility.ShowIvtrItemHover((uint)condiList[0].ItemID);
				});
			}
			int itemNum3 = UEGlobal.GetHostPackSet().GetItemNum((uint)condiList[0].ItemID);
			int itemNum4 = condiList[0].ItemNum;
			Condition1_Item_count.text = "(" + itemNum3 + "/" + itemNum4 + ")";
			if (itemNum4 <= itemNum3)
			{
				Condition1_Item_count.color = Color.green;
				Condition1_Check.SetChecked(true);
				Condition1_Check.LockClick(true, DlgButton.LockType.None);
			}
			else
			{
				Condition1_Item_count.color = Color.red;
				Condition1_Check.SetChecked(false);
				Condition1_Check.LockClick(true, DlgButton.LockType.None);
				CanAwake = false;
			}
		}
		else if (condiList[0].Type == AwakeCondi.CondiType.Mission)
		{
			Condition1_Item.SetActive(false);
			Condition1_Task.SetActive(true);
			string taskDesc2 = UEGlobal.GetTaskMan().GetTaskDesc((uint)condiList[0].MissionID);
			Condition1_Task_Desc.text = (string.IsNullOrEmpty(taskDesc2) ? string.Empty : taskDesc2);
			UEHostTask hostTaskMan2 = UEGlobal.GetHostTaskMan();
			if (hostTaskMan2 != null)
			{
				if (!hostTaskMan2.IsTaskComplete((uint)condiList[0].MissionID))
				{
					CanAwake = false;
					Condition1_Check.SetChecked(false);
					Condition1_Check.LockClick(true, DlgButton.LockType.None);
				}
				else
				{
					Condition1_Check.SetChecked(true);
					Condition1_Check.LockClick(true, DlgButton.LockType.None);
				}
			}
		}
		if (condiList[1].Type == AwakeCondi.CondiType.Item)
		{
			Condition2_Item.SetActive(true);
			Condition2_Task.SetActive(false);
			Condition2_Item_name.text = UEDataUtil.GetItemName((uint)condiList[1].ItemID);
			if (Condition2_Item_icon != null)
			{
				UEIvtrItem ivrtInfo3 = UEDataUtil.GetIvrtInfo((uint)condiList[1].ItemID);
				if (ivrtInfo3 != null)
				{
					UEUITools.SetSpriteName(Condition2_Item_icon, ivrtInfo3.GetIconName());
				}
			}
			if (Condition2_Item_name.gameObject.GetComponent<DlgButton>() != null)
			{
				Condition2_Item_name.gameObject.GetComponent<DlgButton>().SetOnClickCallback(() =>
				{
					UIUtility.ShowIvtrItemHover((uint)condiList[1].ItemID);
				});
			}
			if (Condition2_Item_icon.gameObject.GetComponent<DlgButton>() != null)
			{
				Condition2_Item_icon.gameObject.GetComponent<DlgButton>().SetOnClickCallback(() =>
				{
					UIUtility.ShowIvtrItemHover((uint)condiList[1].ItemID);
				});
			}
			int itemNum5 = UEGlobal.GetHostPackSet().GetItemNum((uint)condiList[1].ItemID);
			int itemNum6 = condiList[1].ItemNum;
			Condition2_Item_count.text = "(" + itemNum5 + "/" + itemNum6 + ")";
			if (itemNum6 <= itemNum5)
			{
				Condition2_Item_count.color = Color.green;
				Condition2_Check.SetChecked(true);
				Condition2_Check.LockClick(true, DlgButton.LockType.None);
			}
			else
			{
				Condition2_Item_count.color = Color.red;
				Condition2_Check.SetChecked(false);
				Condition2_Check.LockClick(true, DlgButton.LockType.None);
				CanAwake = false;
			}
		}
		else
		{
			if (condiList[1].Type != AwakeCondi.CondiType.Mission)
			{
				return;
			}
			Condition2_Item.SetActive(false);
			Condition2_Task.SetActive(true);
			string taskDesc3 = UEGlobal.GetTaskMan().GetTaskDesc((uint)condiList[1].MissionID);
			Condition2_Task_Desc.text = (string.IsNullOrEmpty(taskDesc3) ? string.Empty : taskDesc3);
			UEHostTask hostTaskMan3 = UEGlobal.GetHostTaskMan();
			if (hostTaskMan3 != null)
			{
				if (!hostTaskMan3.IsTaskComplete((uint)condiList[1].MissionID))
				{
					CanAwake = false;
					Condition2_Check.SetChecked(false);
					Condition2_Check.LockClick(true, DlgButton.LockType.None);
				}
				else
				{
					Condition2_Check.SetChecked(true);
					Condition2_Check.LockClick(true, DlgButton.LockType.None);
				}
			}
		}
	}

	private void ProcessLuckyInfo()
	{
		if (Help1_Btn != null)
		{
			Help1_Btn.SetOnPressDownCallback(OnPressDownHelp1CallBack);
			Help1_Btn.SetOnPressUpCallback(OnPressUpHelp1CallBack);
		}
		if (Help2_Btn != null)
		{
			Help2_Btn.SetOnPressDownCallback(OnPressDownHelp2CallBack);
			Help2_Btn.SetOnPressUpCallback(OnPressUpHelp2CallBack);
		}
		UEHostLuckyAwake luckyAwakeMan = UEGlobal.GetHostUser().LuckyAwakeMan;
		if (luckyAwakeMan == null)
		{
			return;
		}
		AwakeInfo thisInfo = luckyAwakeMan.GetAwakeInfoByID((int)mShapeCell.AwakeConf.id);
		if (thisInfo == null)
		{
			return;
		}
		int star = thisInfo.star;
		int advance = thisInfo.advance;
		if (LuckyName != null)
		{
			LuckyName.text = mShapeCell.ShapeConf.name;
		}
		if (AdvanceSprite != null)
		{
			string luckyLevelIconNameByLevel = UEHostLuckyAwake.GetLuckyLevelIconNameByLevel(thisInfo.advance);
			UEUITools.SetSpriteName(AdvanceSprite, luckyLevelIconNameByLevel);
		}
		if (AdvanceName != null)
		{
			string luckyLevelNameByLevel = UEHostLuckyAwake.GetLuckyLevelNameByLevel(thisInfo.advance);
			AdvanceName.text = luckyLevelNameByLevel;
		}
		if (LuckyStarView != null)
		{
			LuckyStarView.Init(mShapeCell.AwakeConf.advances[thisInfo.advance - 1].star_num, (DlgGridCell cell, int index) =>
			{
				if (cell != null)
				{
					Transform cellComponent = cell.GetCellComponent<Transform>(0);
					cellComponent.gameObject.SetActive(thisInfo.star > index);
				}
			});
			LuckyStarView.UpdateView();
		}
		if (AwakeDesc != null)
		{
			string useDesc;
			string compDesc;
			string text;
			UEServantUitl.GetDesc(mShapeCell.AwakeConf.advance_skill_id, thisInfo.advance, out useDesc, out compDesc, out text);
			AwakeDesc.text = useDesc.Replace("Color", "00FF00");
		}
		if (AwakeBuffRatio != null)
		{
			AwakeBuffRatio.text = GetTotalRatio(thisInfo.advance, thisInfo.star) * 100f + "%";
		}
		if (!(LuckyAttack != null) || !(LuckyDefence != null) || !(LuckyHealth != null))
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		float totalRatio = GetTotalRatio(thisInfo.advance, thisInfo.star);
		foreach (AWAKE_LUCKY_CONFIG.servant servant in servantList)
		{
			UEHostServant.ServantItem servantItem = ((UEGlobal.GetHostServant() == null) ? null : UEGlobal.GetHostServant().GetServantItem((uint)servant.id));
			num += servantItem.Attack;
			num2 += servantItem.Defence;
			num3 += servantItem.HP;
		}
		num = _CppCeiling.ceiling((float)num * totalRatio);
		num2 = _CppCeiling.ceiling((float)num2 * totalRatio);
		num3 = _CppCeiling.ceiling((float)num3 * totalRatio);
		LuckyAttack.text = num.ToString();
		LuckyDefence.text = num2.ToString();
		LuckyHealth.text = num3.ToString();
	}

	private float GetTotalRatio(int advance, int star)
	{
		return (float)mShapeCell.AwakeConf.advances[advance - 1].percent[star] / 1000f;
	}

	private void OpenAdvanceDlg()
	{
		DlgAwakeAdvance dlgAwakeAdvance = UEGlobal.GetUIMan().OpenDialog<DlgAwakeAdvance>();
		if (dlgAwakeAdvance != null)
		{
			dlgAwakeAdvance.SetInfo(mShapeCell);
		}
	}

	private void OpenStarUpDlg()
	{
		DlgAwakeStar dlgAwakeStar = UEGlobal.GetUIMan().OpenDialog<DlgAwakeStar>();
		if (dlgAwakeStar != null)
		{
			dlgAwakeStar.SetInfo(mShapeCell);
		}
	}

	private void AwakeLucky()
	{
		if (mShapeCell != null && mShapeCell.AwakeConf != null)
		{
			UEC2SCmd.AwakeLucky((int)mShapeCell.AwakeConf.id);
		}
	}

	private void OnCreateAwakeInfoScrollView(DlgGridCell cell, int index)
	{
		DlgAwakeInfoCell dlgAwakeInfoCell = cell as DlgAwakeInfoCell;
		if (dlgAwakeInfoCell != null)
		{
			dlgAwakeInfoCell.Init(servantList[index]);
			if (!dlgAwakeInfoCell.MeetDemand)
			{
				CanAwake = false;
			}
		}
	}

	private void OnSelectAwakeInfoScrollView(DlgGridCell cell, int index)
	{
		DlgServantShape dlgServantShape = base.ParentPanel as DlgServantShape;
		if (dlgServantShape != null)
		{
			dlgServantShape.Hide();
		}
		DlgAwakeInfoCell dlgAwakeInfoCell = cell as DlgAwakeInfoCell;
		if (dlgAwakeInfoCell != null)
		{
			DlgServantInfo dlgServantInfo = UEGlobal.GetUIMan().OpenDialog<DlgServantInfo>();
			if (dlgServantInfo != null)
			{
				dlgServantInfo.UpdateView(dlgAwakeInfoCell.Item, false, BackCallback);
			}
		}
	}

	private void BackCallback()
	{
		DlgServantShape dlgServantShape = base.ParentPanel as DlgServantShape;
		if (dlgServantShape != null)
		{
			dlgServantShape.Show();
		}
	}

	private void AddConditionsToList()
	{
		condiList.Clear();
		if (!(mShapeCell != null) || mShapeCell.AwakeConf == null)
		{
			return;
		}
		AWAKE_LUCKY_CONFIG.AwakeItem[] awakeItems = mShapeCell.AwakeConf.awakeItems;
		foreach (AWAKE_LUCKY_CONFIG.AwakeItem awakeItem in awakeItems)
		{
			if (awakeItem.id > 0)
			{
				AwakeCondi awakeCondi = new AwakeCondi();
				awakeCondi.Type = AwakeCondi.CondiType.Item;
				awakeCondi.ItemID = awakeItem.id;
				awakeCondi.ItemNum = awakeItem.count;
				condiList.Add(awakeCondi);
			}
		}
		int[] task_id = mShapeCell.AwakeConf.task_id;
		foreach (int num in task_id)
		{
			if (num > 0)
			{
				AwakeCondi awakeCondi2 = new AwakeCondi();
				awakeCondi2.Type = AwakeCondi.CondiType.Mission;
				awakeCondi2.MissionID = num;
				condiList.Add(awakeCondi2);
			}
		}
	}

	private void AddServantToList()
	{
		servantList.Clear();
		if (!(mShapeCell != null) || mShapeCell.AwakeConf == null)
		{
			return;
		}
		AWAKE_LUCKY_CONFIG.servant[] servants = mShapeCell.AwakeConf.servants;
		foreach (AWAKE_LUCKY_CONFIG.servant servant in servants)
		{
			if (servant.id > 0)
			{
				servantList.Add(servant);
			}
		}
	}

	public string GetLuckyName()
	{
		if (mShapeCell != null && mShapeCell.ShapeConf != null && mShapeCell.ShapeConf.name != null)
		{
			return mShapeCell.ShapeConf.name;
		}
		return string.Empty;
	}

	public int GetLuckyLevel()
	{
		UEHostLuckyAwake luckyAwakeMan = UEGlobal.GetHostUser().LuckyAwakeMan;
		if (luckyAwakeMan != null && mShapeCell != null && mShapeCell.AwakeConf != null)
		{
			AwakeInfo awakeInfoByID = luckyAwakeMan.GetAwakeInfoByID((int)mShapeCell.AwakeConf.id);
			if (awakeInfoByID != null)
			{
				return awakeInfoByID.advance;
			}
		}
		return 0;
	}

	private void OnPressDownHelp1CallBack()
	{
		if (Tip1_Node != null && !Tip1_Node.gameObject.activeSelf)
		{
			Tip1_Node.gameObject.SetActive(true);
		}
	}

	private void OnPressUpHelp1CallBack(bool isOnBtn)
	{
		if (Tip1_Node != null && Tip1_Node.gameObject.activeSelf)
		{
			Tip1_Node.gameObject.SetActive(false);
		}
	}

	private void OnPressDownHelp2CallBack()
	{
		if (Tip2_Node != null && !Tip2_Node.gameObject.activeSelf)
		{
			Tip2_Node.gameObject.SetActive(true);
		}
	}

	private void OnPressUpHelp2CallBack(bool isOnBtn)
	{
		if (Tip2_Node != null && Tip2_Node.gameObject.activeSelf)
		{
			Tip2_Node.gameObject.SetActive(false);
		}
	}
}
