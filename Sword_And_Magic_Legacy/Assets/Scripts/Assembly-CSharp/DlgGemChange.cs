using System.Collections.Generic;
using GNET;

public class DlgGemChange : DlgPanel
{
	private class GemInfo
	{
		public int gemLevelIndex = -1;

		public int gemType = -1;

		public uint gemTid;

		public int gemIndex = -1;

		public int Num;

		public UEIvtrItem gemItemInPack;

		public int gemLevel
		{
			get
			{
				return gemLevelIndex + 1;
			}
		}

		public bool isDataValid()
		{
			if (gemLevelIndex < 0 || gemLevelIndex >= 11)
			{
				return false;
			}
			if (gemIndex < 0)
			{
				return false;
			}
			if (gemType <= -1 || gemType >= 5)
			{
				return false;
			}
			if (gemTid == 0)
			{
				return false;
			}
			if (gemItemInPack == null)
			{
				return false;
			}
			return true;
		}
	}

	public DlgScrollView GemHostHave_ScrollView;

	public UILabel[] GemTransformType_Labels;

	public DlgCheckBox[] GemTransformType_CheckBoxes;

	public DlgButton GemTransform_Btn;

	public UILabel GemTransformFee_Label;

	private int[] GEM_TEMPLATE_TIDS = new int[5] { 12701, 12702, 12703, 12704, 12705 };

	private int[] GEM_TYPES = new int[5] { 0, 1, 2, 3, 4 };

	private GEM_CONVERT_CONFIG[] GEM_TEMPLATES;

	private UEInventory hostNormalPack;

	private GEM_CONVERT_CONFIG gem_Template;

	private List<GemInfo> hostGemInfos = new List<GemInfo>();

	private int currentGemTransformTypeSelectIndex = -10;

	private SPECIAL_ID_CONFIG special_config;

	private UECounter refreshCounter = new UECounter();

	private const int refreshPeroid = 1000;

	public override void OnInit()
	{
		base.OnInit();
		InitUI();
		RefreshPanel();
	}

	public void RefreshPanel()
	{
		RefreshGemData();
		RefreshUI();
	}

	private void InitUI()
	{
		if (GemTransformType_Labels != null)
		{
			string text = null;
			int num = 0;
			for (int i = 0; i < GemTransformType_Labels.Length; i++)
			{
				text = "GEM_CHANGE_TYPE_" + (i + 1);
				if (GemTransformType_Labels[i] != null)
				{
					GemTransformType_Labels[i].text = UEGlobal.GetString(text);
				}
			}
		}
		if (GemTransformFee_Label != null)
		{
			GemTransformFee_Label.text = string.Empty;
		}
		if (GemTransform_Btn != null)
		{
			GemTransform_Btn.SetOnClickCallback(OnGemTransformBtnClick);
		}
		if (GemTransformType_CheckBoxes != null)
		{
			for (int j = 0; j < GemTransformType_CheckBoxes.Length; j++)
			{
				switch (j)
				{
				case 0:
					GemTransformType_CheckBoxes[j].SetOnCheckCallback(OnCheckBoxType1Check);
					GemTransformType_CheckBoxes[j].SetChecked(false, false);
					break;
				case 1:
					GemTransformType_CheckBoxes[j].SetOnCheckCallback(OnCheckBoxType2Check);
					GemTransformType_CheckBoxes[j].SetChecked(false, false);
					break;
				case 2:
					GemTransformType_CheckBoxes[j].SetOnCheckCallback(OnCheckBoxType3Check);
					GemTransformType_CheckBoxes[j].SetChecked(false, false);
					break;
				case 3:
					GemTransformType_CheckBoxes[j].SetOnCheckCallback(OnCheckBoxType4Check);
					GemTransformType_CheckBoxes[j].SetChecked(false, false);
					break;
				case 4:
					GemTransformType_CheckBoxes[j].SetOnCheckCallback(OnCheckBoxType5Check);
					GemTransformType_CheckBoxes[j].SetChecked(false, false);
					break;
				}
			}
		}
		if (GemHostHave_ScrollView != null)
		{
			GemHostHave_ScrollView.Init(0, null);
			GemHostHave_ScrollView.UpdateView();
		}
	}

	private void RefreshGemData()
	{
		if (special_config == null)
		{
			special_config = UEDataUtil.GetSpecialIDConfig();
		}
		if (GEM_TEMPLATES == null && GEM_TEMPLATE_TIDS != null && GEM_TEMPLATE_TIDS.Length == 5)
		{
			GEM_TEMPLATES = new GEM_CONVERT_CONFIG[5];
			for (int i = 0; i < GEM_TEMPLATES.Length; i++)
			{
				DATA_TYPE dt;
				GEM_TEMPLATES[i] = UEGlobal.GetDataMan().GetData((uint)GEM_TEMPLATE_TIDS[i], ID_SPACE.ID_SPACE_CONFIG, out dt) as GEM_CONVERT_CONFIG;
			}
		}
		if (hostNormalPack == null)
		{
			hostNormalPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_NORMAL_PACK);
		}
		hostGemInfos.Clear();
		if (hostNormalPack == null)
		{
			return;
		}
		List<int> ItemIndexs;
		List<UEIvtrItem> allItemsByIDClassWithItemIndexs = hostNormalPack.GetAllItemsByIDClassWithItemIndexs(IVTR_ITEMCLASS.ICID_GEM, out ItemIndexs);
		if (allItemsByIDClassWithItemIndexs == null || ItemIndexs == null || allItemsByIDClassWithItemIndexs.Count != ItemIndexs.Count)
		{
			return;
		}
		UEIvtrGem uEIvtrGem = null;
		for (int j = 0; j < allItemsByIDClassWithItemIndexs.Count; j++)
		{
			uEIvtrGem = allItemsByIDClassWithItemIndexs[j] as UEIvtrGem;
			if (uEIvtrGem != null)
			{
				GemInfo gemInfo = new GemInfo();
				gemInfo.gemLevelIndex = uEIvtrGem.GemLevel - 1;
				gemInfo.gemTid = uEIvtrGem.Tid;
				gemInfo.Num = uEIvtrGem.Count;
				gemInfo.gemIndex = ItemIndexs[j];
				gemInfo.gemType = GetGemType(gemInfo.gemTid);
				gemInfo.gemItemInPack = uEIvtrGem;
				if (gemInfo.isDataValid())
				{
					hostGemInfos.Add(gemInfo);
				}
			}
		}
	}

	private void RefreshUI()
	{
		if (GemHostHave_ScrollView != null && hostGemInfos != null)
		{
			GemHostHave_ScrollView.Init(hostGemInfos.Count, OnGemCellCreate, OnGemCellSelect);
			GemHostHave_ScrollView.UpdateView();
		}
		if (GemTransformFee_Label != null)
		{
			GemTransformFee_Label.text = string.Empty;
		}
	}

	private int GetGemType(uint gemTid)
	{
		if (GEM_TEMPLATES != null)
		{
			for (int i = 0; i < GEM_TEMPLATES.Length; i++)
			{
				if (GEM_TEMPLATES[i] == null || GEM_TEMPLATES[i].gem_tids == null)
				{
					continue;
				}
				for (int j = 0; j < GEM_TEMPLATES[i].gem_tids.Length; j++)
				{
					if (GEM_TEMPLATES[i].gem_tids[j] == gemTid)
					{
						return GEM_TEMPLATES[i].gem_type;
					}
				}
			}
		}
		return -1;
	}

	private void OnGemCellCreate(DlgGridCell cell, int index)
	{
		DlgGemChangeCell dlgGemChangeCell = cell as DlgGemChangeCell;
		if (dlgGemChangeCell != null && hostGemInfos != null && index >= 0 && index < hostGemInfos.Count)
		{
			dlgGemChangeCell.SetItem(hostGemInfos[index].gemItemInPack);
		}
	}

	private void OnGemCellSelect(DlgGridCell cell, int index)
	{
		RefreshTransformFee();
	}

	private void RefreshTransformFee()
	{
		if (!(GemTransformFee_Label != null))
		{
			return;
		}
		DlgGridCell selectedCell = GemHostHave_ScrollView.GetSelectedCell();
		if (selectedCell != null)
		{
			int index = selectedCell.Index;
			if (index < 0 || index >= hostGemInfos.Count)
			{
				return;
			}
			GemInfo gemInfo = hostGemInfos[index];
			if (gemInfo != null)
			{
				int gemLevel = gemInfo.gemLevel;
				if (gemLevel <= 0 || gemLevel > 11)
				{
					GemTransformFee_Label.text = string.Empty;
					return;
				}
				if (special_config == null)
				{
					GemTransformFee_Label.text = string.Empty;
					return;
				}
				long num = (long)special_config.gem_switch_cost_money[gemLevel - 1] * (long)gemInfo.gemItemInPack.Count;
				GemTransformFee_Label.text = num.ToString();
			}
		}
		else
		{
			GemTransformFee_Label.text = string.Empty;
		}
	}

	private void OnGemTransformBtnClick()
	{
		if (hostGemInfos == null)
		{
			return;
		}
		if (hostGemInfos.Count <= 0)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GEM_CHANGE_NOGEM"));
			return;
		}
		int num = currentGemTransformTypeSelectIndex;
		if (num <= -1 || num >= 5)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GEM_CHANGE_TYPENOTSELECT"));
		}
		else
		{
			if (!(GemHostHave_ScrollView != null))
			{
				return;
			}
			DlgGridCell selectedCell = GemHostHave_ScrollView.GetSelectedCell();
			if (selectedCell != null)
			{
				int index = selectedCell.Index;
				int num2 = -1;
				if (index < 0 || index >= hostGemInfos.Count)
				{
					return;
				}
				GemInfo gemInfo = hostGemInfos[index];
				if (gemInfo == null)
				{
					return;
				}
				num2 = gemInfo.gemType;
				if (num2 <= -1 || num2 >= 5)
				{
					UEGlobal.ShowNotify(UEGlobal.GetString("GEM_CHANGE_TYPE_ERRO"));
				}
				else if (num2 == num)
				{
					UEGlobal.ShowNotify(UEGlobal.GetString("GEM_CHANGE_TYPE_ALREADY"));
				}
				else
				{
					if (special_config == null)
					{
						return;
					}
					int gemLevel = gemInfo.gemLevel;
					if (gemLevel <= 0 || gemLevel > 11)
					{
						return;
					}
					long num3 = special_config.gem_switch_cost_money[gemLevel - 1];
					long money = UEGlobal.GetHostTreasure().Money;
					long num4 = num3 * gemInfo.gemItemInPack.Count;
					if (num4 > money)
					{
						UEGlobal.ShowNotify(UEGlobal.GetString("GEM_CHANGE_MONEY_ERR"));
					}
					else
					{
						if (num <= -1 || num > GEM_TEMPLATES.Length)
						{
							return;
						}
						GEM_CONVERT_CONFIG gEM_CONVERT_CONFIG = GEM_TEMPLATES[num];
						if (gEM_CONVERT_CONFIG != null && gEM_CONVERT_CONFIG.gem_tids != null && gEM_CONVERT_CONFIG.gem_tids.Length >= 0 && gEM_CONVERT_CONFIG.gem_tids.Length >= gemLevel)
						{
							int num5 = gEM_CONVERT_CONFIG.gem_tids[gemLevel - 1];
							if (gemInfo.gemItemInPack != null && !gemInfo.gemItemInPack.IsBind())
							{
								UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, UEGlobal.GetString("GEM_CHANGE_BIND"), string.Empty, CallbackChangeGem, gemInfo, num5);
							}
							else
							{
								UEC2SCmd.ConvertGem((int)gemInfo.gemTid, gemInfo.gemIndex, num5, gemInfo.Num);
							}
						}
					}
				}
			}
			else
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("GEM_CHANGE_NOTSELECT"));
			}
		}
	}

	private void CallbackChangeGem(DlgMsgBox.MB_BUTTON btn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (btn == DlgMsgBox.MB_BUTTON.OK)
		{
			GemInfo gemInfo = (GemInfo)info1;
			int dst_gem_tid = (int)info2;
			if (gemInfo != null)
			{
				UEC2SCmd.ConvertGem((int)gemInfo.gemTid, gemInfo.gemIndex, dst_gem_tid, gemInfo.Num);
			}
		}
	}

	private void OnCheckBoxType1Check(bool isCheck)
	{
		if (isCheck)
		{
			if (GemTransformType_CheckBoxes != null && GemTransformType_CheckBoxes.Length > currentGemTransformTypeSelectIndex && currentGemTransformTypeSelectIndex >= 0 && currentGemTransformTypeSelectIndex != 0 && GemTransformType_CheckBoxes[currentGemTransformTypeSelectIndex].IsChecked())
			{
				GemTransformType_CheckBoxes[currentGemTransformTypeSelectIndex].SetChecked(false, false);
			}
			currentGemTransformTypeSelectIndex = 0;
		}
		else
		{
			currentGemTransformTypeSelectIndex = -1;
		}
	}

	private void OnCheckBoxType2Check(bool isCheck)
	{
		if (isCheck)
		{
			if (GemTransformType_CheckBoxes != null && GemTransformType_CheckBoxes.Length > currentGemTransformTypeSelectIndex && currentGemTransformTypeSelectIndex >= 0 && currentGemTransformTypeSelectIndex != 1 && GemTransformType_CheckBoxes[currentGemTransformTypeSelectIndex].IsChecked())
			{
				GemTransformType_CheckBoxes[currentGemTransformTypeSelectIndex].SetChecked(false, false);
			}
			currentGemTransformTypeSelectIndex = 1;
		}
		else
		{
			currentGemTransformTypeSelectIndex = -1;
		}
	}

	private void OnCheckBoxType3Check(bool isCheck)
	{
		if (isCheck)
		{
			if (GemTransformType_CheckBoxes != null && GemTransformType_CheckBoxes.Length > currentGemTransformTypeSelectIndex && currentGemTransformTypeSelectIndex >= 0 && currentGemTransformTypeSelectIndex != 2 && GemTransformType_CheckBoxes[currentGemTransformTypeSelectIndex].IsChecked())
			{
				GemTransformType_CheckBoxes[currentGemTransformTypeSelectIndex].SetChecked(false, false);
			}
			currentGemTransformTypeSelectIndex = 2;
		}
		else
		{
			currentGemTransformTypeSelectIndex = -1;
		}
	}

	private void OnCheckBoxType4Check(bool isCheck)
	{
		if (isCheck)
		{
			if (GemTransformType_CheckBoxes != null && GemTransformType_CheckBoxes.Length > currentGemTransformTypeSelectIndex && currentGemTransformTypeSelectIndex >= 0 && currentGemTransformTypeSelectIndex != 3 && GemTransformType_CheckBoxes[currentGemTransformTypeSelectIndex].IsChecked())
			{
				GemTransformType_CheckBoxes[currentGemTransformTypeSelectIndex].SetChecked(false, false);
			}
			currentGemTransformTypeSelectIndex = 3;
		}
		else
		{
			currentGemTransformTypeSelectIndex = -1;
		}
	}

	private void OnCheckBoxType5Check(bool isCheck)
	{
		if (isCheck)
		{
			if (GemTransformType_CheckBoxes != null && GemTransformType_CheckBoxes.Length > currentGemTransformTypeSelectIndex && currentGemTransformTypeSelectIndex >= 0 && currentGemTransformTypeSelectIndex != 4 && GemTransformType_CheckBoxes[currentGemTransformTypeSelectIndex].IsChecked())
			{
				GemTransformType_CheckBoxes[currentGemTransformTypeSelectIndex].SetChecked(false, false);
			}
			currentGemTransformTypeSelectIndex = 4;
		}
		else
		{
			currentGemTransformTypeSelectIndex = -1;
		}
	}

	public void OnGemChangeCmdRe(UEGSS2CGemConvert_Re cmd)
	{
		if (cmd != null)
		{
			if (cmd.retcode == 0)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("GEM_CHANGE_SUCCESS"));
			}
			else
			{
				UEGlobal.ShowNotify(UEGlobal.GetGSErrorMsg((GS_ERROR)cmd.retcode));
			}
			RefreshPanel();
		}
	}
}
