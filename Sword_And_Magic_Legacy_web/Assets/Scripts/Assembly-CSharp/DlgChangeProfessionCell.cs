using UnityEngine;

public class DlgChangeProfessionCell : DlgGridCell
{
	public UILabel professionName_Label;

	public UISprite item_Icon;

	public UILabel itemNum_Label;

	public UILabel itemName_Label;

	public DlgButton itemBuy_Btn;

	public DlgButton itemInfo_Btn;

	public DlgSimpleTabView professionBranch_SimpleTabView;

	public DlgSimpleTabView GenderBranch_SimpleTabView;

	public DlgButton changeProfession_Btn;

	public UILabel changeProfession_Label;

	private int profession = -1;

	private UIDataSwitchProf profBranchData;

	private SPECIAL_ID_CONFIG special_config;

	private UEClientSpecialConf client_config;

	private bool isInited;

	private void InitUIConfig()
	{
		if (!isInited)
		{
			if (GenderBranch_SimpleTabView != null)
			{
				GenderBranch_SimpleTabView.Init(OnGenderBranchSelect);
			}
			if (professionBranch_SimpleTabView != null)
			{
				professionBranch_SimpleTabView.Init(OnProfessionBranchSelect);
			}
			if (itemBuy_Btn != null)
			{
				itemBuy_Btn.SetOnClickCallback(OnItemBuyBtnClick);
			}
			if (changeProfession_Btn != null)
			{
				changeProfession_Btn.SetOnClickCallback(OnChangeProfessoinBtnClick);
			}
			if (itemInfo_Btn != null)
			{
				itemInfo_Btn.SetOnClickCallback(OnItemInfoBtnClick);
			}
			SetCellToEmpty();
			isInited = true;
		}
	}

	public void InitProfessionCell(UIDataSwitchProf profInfo)
	{
		if (profInfo != null && profInfo.prof > 0 && profInfo.prof < 7)
		{
			special_config = UEDataUtil.GetSpecialIDConfig();
			client_config = UEGlobal.GetClientSpecialConf();
			profession = profInfo.prof;
			profBranchData = profInfo;
			UpdateCellInfo();
		}
		else
		{
			SetCellToEmpty();
		}
	}

	private void UpdateCellInfo()
	{
		InitUIConfig();
		if (profession > 0 && profession < 7)
		{
			if (professionName_Label != null)
			{
				professionName_Label.text = UEPlayerUtil.GetProfessionName(profession);
			}
			for (int i = 0; i < GenderBranch_SimpleTabView.GetCellCount(); i++)
			{
				if (GenderBranch_SimpleTabView.GetCell(i) != null)
				{
					if (UEPlayerUtil.GetProfGenderOpenState(profession, i) != 2)
					{
						GenderBranch_SimpleTabView.GetCell(i).Show(true);
						GenderBranch_SimpleTabView.GetCell(i).SetEnable(false);
					}
					else
					{
						GenderBranch_SimpleTabView.GetCell(i).Show();
					}
				}
			}
			DlgGridCell cell = professionBranch_SimpleTabView.GetCell(0);
			if (cell != null)
			{
				UILabel componentInChildren = UEMonoTools.GetComponentInChildren<UILabel>(cell.gameObject, true);
				if (componentInChildren != null)
				{
					componentInChildren.text = profBranchData.branchNameLeft;
				}
				cell.Show();
			}
			cell = professionBranch_SimpleTabView.GetCell(1);
			if (cell != null)
			{
				UILabel componentInChildren2 = UEMonoTools.GetComponentInChildren<UILabel>(cell.gameObject, true);
				if (componentInChildren2 != null)
				{
					componentInChildren2.text = profBranchData.branchNameRight;
				}
				cell.Show();
			}
			RefreshCell();
		}
		else
		{
			SetCellToEmpty();
		}
	}

	private void SetCellToEmpty()
	{
		if (professionName_Label != null)
		{
			professionName_Label.text = string.Empty;
		}
		if (itemNum_Label != null)
		{
			itemNum_Label.text = string.Empty;
		}
		if (itemName_Label != null)
		{
			itemName_Label.text = string.Empty;
		}
		if (itemBuy_Btn != null)
		{
			itemBuy_Btn.gameObject.SetActive(false);
		}
		if (item_Icon != null)
		{
			item_Icon.gameObject.SetActive(false);
		}
		for (int i = 0; i < GenderBranch_SimpleTabView.GetCellCount(); i++)
		{
			if (GenderBranch_SimpleTabView.GetCell(i) != null)
			{
				GenderBranch_SimpleTabView.GetCell(i).Hide();
			}
		}
		for (int j = 0; j < professionBranch_SimpleTabView.GetCellCount(); j++)
		{
			if (professionBranch_SimpleTabView.GetCell(j) != null)
			{
				professionBranch_SimpleTabView.GetCell(j).Hide();
			}
		}
	}

	private void OnGenderBranchSelect(DlgGridCell cell, int index)
	{
		if (!base.Selected)
		{
			ClickCell();
		}
	}

	private void OnProfessionBranchSelect(DlgGridCell cell, int index)
	{
		if (!base.Selected)
		{
			ClickCell();
		}
	}

	private void OnItemBuyBtnClick()
	{
		if (special_config != null && special_config.switch_prof_need_item_id > 0 && special_config.switch_prof_need_item_count > 0)
		{
			DlgGeneralItemBuy dlgGeneralItemBuy = UEGlobal.GetUIMan().OpenDialog<DlgGeneralItemBuy>();
			if (dlgGeneralItemBuy != null && special_config.switch_prof_need_item_id > 0)
			{
				dlgGeneralItemBuy.InitData((uint)special_config.switch_prof_need_item_id);
			}
		}
	}

	private void OnItemInfoBtnClick()
	{
		if (special_config != null && special_config.switch_prof_need_item_id > 0 && special_config.switch_prof_need_item_count > 0)
		{
			UIUtility.ShowIvtrItemHover((uint)special_config.switch_prof_need_item_id);
		}
	}

	private void OnChangeProfessoinBtnClick()
	{
		if (!(professionBranch_SimpleTabView != null) || !(GenderBranch_SimpleTabView != null))
		{
			return;
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return;
		}
		if (CheckTask(false))
		{
			int num = -1;
			int num2 = -1;
			int num3 = hostPlayer.Profession;
			int branch = hostPlayer.Branch;
			int gender = hostPlayer.Gender;
			if (!base.Selected)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("PROF_CHANGE_SELECT_PROF"));
			}
			else if (professionBranch_SimpleTabView.GetSelectedCell() != null)
			{
				num = professionBranch_SimpleTabView.GetSelectedCell().Index;
				num++;
				if (GenderBranch_SimpleTabView.GetSelectedCell() != null)
				{
					num2 = GenderBranch_SimpleTabView.GetSelectedCell().Index;
					if (profession == num3)
					{
						UEGlobal.ShowNotify(UEGlobal.GetString("PROF_CHANGE_FORBID"));
					}
					else
					{
						if (special_config == null)
						{
							return;
						}
						uint num4 = 0u;
						int num5 = 0;
						int num6 = 0;
						string empty = string.Empty;
						num4 = (uint)special_config.switch_prof_need_item_id;
						num6 = special_config.switch_prof_need_item_count;
						empty = UEDataUtil.GetItemName(num4);
						if (num4 != 0)
						{
							UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_NORMAL_PACK);
							if (hostPack != null)
							{
								num5 = hostPack.GetItemTotalNum(num4);
							}
							if (num5 < num6)
							{
								UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("PROF_CHANGE_ITEMNEED"), empty));
								return;
							}
						}
						int hostPlayerLevel = UEGlobal.GetHostPlayerLevel();
						if (hostPlayerLevel < special_config.switch_prof_min_level)
						{
							UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("PROF_CHANGE_LEVEL"), special_config.switch_prof_min_level));
						}
						else if (UEPlayerUtil.IsHostInInstance())
						{
							UEGlobal.ShowNotify(UEGlobal.GetString("PROF_CHNAGE_IN_DUNGEON"));
						}
						else if (UEPlayerUtil.IsHostInChaosMazeMap())
						{
							UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_CANNOT_CHANG_PROF"));
						}
						else if (hostPlayer != null)
						{
							if (hostPlayer.PrepareFighting)
							{
								UEGlobal.ShowNotify(UEGlobal.GetString("PROF_CHANGE_ERRO_FIGHTING"));
							}
							else if (hostPlayer.IsInParade())
							{
								UEGlobal.ShowNotify(UEGlobal.GetString("PROF_CHANGE_ERRO_PARADE"));
							}
							else if (hostPlayer.Team != null)
							{
								UEGlobal.ShowNotify(UEGlobal.GetString("PROF_CHANGE_ERRO_TEAM"));
							}
							else
							{
								UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, UEGlobal.GetString("PROF_CHANGE_HINT"), string.Empty, CallbackChangeProf, num, num2);
							}
						}
					}
				}
				else
				{
					UEGlobal.ShowNotify(UEGlobal.GetString("PROF_CHANGE_NOGENDER"));
				}
			}
			else
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("PROF_CHANGE_NOBRANCH"));
			}
		}
		else if (client_config != null && client_config.ProfessionChangeMapId != 0 && client_config.ProfessionChangePosition != null && client_config.ProfessionChangePosition.Length != 0 && client_config.ProfessionChangePosition.Length >= 3)
		{
			Vector3 destPos = new Vector3(client_config.ProfessionChangePosition[0], client_config.ProfessionChangePosition[1], client_config.ProfessionChangePosition[2]);
			if (hostPlayer != null)
			{
				hostPlayer.NavToPos(destPos, client_config.ProfessionChangeMapId, null, true);
			}
			UEGlobal.GetUIMan().CloseAllDialogBut(UIDataUtil.GetDlgsSavedOnBtnClose());
		}
	}

	private void CallbackChangeProf(DlgMsgBox.MB_BUTTON btn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (btn == DlgMsgBox.MB_BUTTON.OK)
		{
			int num = (int)info1;
			int num2 = (int)info2;
			if (num >= 1 && num <= 2 && num2 >= 0 && num2 <= 1)
			{
				UEC2SCmd.ChangeProf(profession, num, num2);
			}
		}
	}

	public void RefreshCell()
	{
		uint num = 0u;
		string spriteName = string.Empty;
		string empty = string.Empty;
		int num2 = 0;
		int num3 = 0;
		if (special_config != null)
		{
			num = (uint)special_config.switch_prof_need_item_id;
			num3 = special_config.switch_prof_need_item_count;
			UEIvtrItem uEIvtrItem = UEIvtrItem.CreateItem(num, 0u, 1);
			if (uEIvtrItem != null)
			{
				empty = uEIvtrItem.Name;
				spriteName = uEIvtrItem.GetIconName();
			}
		}
		if (num == 0)
		{
			if (item_Icon != null)
			{
				item_Icon.gameObject.SetActive(false);
			}
			if (itemNum_Label != null)
			{
				itemNum_Label.text = string.Empty;
			}
			if (itemName_Label != null)
			{
				itemName_Label.text = string.Empty;
			}
			if (itemBuy_Btn != null)
			{
				itemBuy_Btn.gameObject.SetActive(false);
			}
		}
		else
		{
			UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_NORMAL_PACK);
			if (hostPack != null)
			{
				num2 = hostPack.GetItemTotalNum(num);
			}
			if (item_Icon != null)
			{
				item_Icon.gameObject.SetActive(true);
				UEUITools.SetSpriteName(item_Icon, spriteName);
			}
			if (itemNum_Label != null)
			{
				itemNum_Label.text = string.Format(UEGlobal.GetString("PROF_CHANGE_ITEMNUM"), num2, num3);
			}
			if (itemName_Label != null)
			{
				itemName_Label.text = empty;
			}
			if (itemBuy_Btn != null)
			{
				if (num2 >= num3)
				{
					itemBuy_Btn.gameObject.SetActive(false);
				}
				else
				{
					itemBuy_Btn.gameObject.SetActive(true);
				}
			}
		}
		RefreshBtn();
	}

	private void RefreshBtn()
	{
		if (CheckTask(false))
		{
			if (changeProfession_Label != null)
			{
				changeProfession_Label.text = UEGlobal.GetString("PROF_CHANGE_DO");
			}
		}
		else if (changeProfession_Label != null)
		{
			changeProfession_Label.text = UEGlobal.GetString("PROF_CHANGE_GOTO");
		}
	}

	private bool CheckTask(bool showNotify)
	{
		if (client_config == null)
		{
			return true;
		}
		if (client_config.ProfessionChangeTaskId != 0)
		{
			UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
			if (hostTaskMan != null)
			{
				UETaskDef.ActiveTask activeTaskByID = hostTaskMan.GetActiveTaskByID((uint)client_config.ProfessionChangeTaskId);
				if (activeTaskByID == null)
				{
					if (showNotify)
					{
					}
					return false;
				}
			}
		}
		return true;
	}

	public void UnSelectedAllOption()
	{
		if (professionBranch_SimpleTabView != null)
		{
			for (int i = 0; i < professionBranch_SimpleTabView.GetCellCount(); i++)
			{
				if (professionBranch_SimpleTabView.GetCell(i) != null)
				{
					professionBranch_SimpleTabView.UnSelectCell(i);
				}
			}
		}
		if (!(GenderBranch_SimpleTabView != null))
		{
			return;
		}
		for (int j = 0; j < GenderBranch_SimpleTabView.GetCellCount(); j++)
		{
			if (GenderBranch_SimpleTabView.GetCell(j) != null)
			{
				GenderBranch_SimpleTabView.UnSelectCell(j);
			}
		}
	}
}
