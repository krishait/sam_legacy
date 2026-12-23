using System.Collections;
using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class DlgSkillPerfusion : DlgPanel
{
	public class SkillPerfusionInfo
	{
		public int cur_skill_type;

		public int cur_choose_skill_type;

		public int cur_choose_skill_addon;

		public int cur_choose_skill_perfusion_times;

		public int cur_perfusion_value;

		public int last_refresh_skill_time;
	}

	private enum PerFusionOperationType
	{
		Query = 0,
		Switch = 1,
		Fuse = 2,
		Perfuse = 3,
		Count = 4
	}

	public DlgSimpleGridView _gridViewSkill;

	private DlgSkillPerfusionCell[] mSkillCells;

	public UISprite professionIcon;

	public UISprite _posIcon;

	public UILabel skillName_Label;

	public UILabel skillAddonValue_Label;

	public UILabel skillPerfusionTimes_Label;

	public UILabel skillPerfusionLevelName_Label;

	public UILabel skillCurPerfusionValue_Label;

	public UILabel skillSwitchLeftTime_Label;

	public UILabel skillPerfusionPercent_Label;

	public GameObject skillPerfusionFeeNode1;

	public GameObject skillPerfusionFeeNode2;

	public UILabel skillPerfusionFee_Label;

	public UILabel skillPerfuseValueChange_Label;

	public DlgButton help_btn;

	public GameObject FuseValue_Node;

	public UILabel FuseValue_Label;

	public UIWidget perfuseHighValueWarningNode;

	public float[] perfuseAlphaLevel;

	public GameObject FuseItem_Node;

	public string FuseBallEffect;

	public string FuseBallEffect2;

	public DlgButton skillPerfusion_Btn;

	public DlgButton skillFuse_Btn;

	public DlgButton skillSwitch_Btn;

	public DlgButton Help1_Btn;

	public DlgButton Help2_Btn;

	public GameObject Tip1_Node;

	public GameObject Tip2_Node;

	public UISprite[] consume_tween_Items;

	public UILabel[] consume_Labels;

	public DlgInventoryItem[] consume_Items;

	public DlgButton[] consumeItem_Btns;

	public UILabel switch_Label;

	public UISprite switch_Item;

	public DlgButton switchItem_Btn;

	public UIProgressBar perfusion_progressBar;

	public UIProgressBar fuse_progressBar;

	public DlgSkillActive.BranchEffect[] BranchEffects;

	public UIWidget[] BranchColorWidgets;

	public float FuseAnmiationTime1 = 0.7f;

	public float FuseAnmiationTime2 = 0.2f;

	public float PerfuseAnimationTime = 1f;

	public float FuseProgressBarBackTime = 0.5f;

	private float FuseProgressBarTime1;

	private float FuseProgressBarTime2;

	public int LimitValue = 6;

	public string FuseExplodeEffect;

	public GameObject FuseExplodeEffect_Node;

	public string PerFuseEffect_Path;

	public GameObject PerFuseEffect_Node;

	public string[] SelectedCellEffects;

	public string PerfuseCellEffects;

	public string SwitchEffect;

	private float mBlessDelta;

	private float mBlessDelta2;

	private bool mProgressInrc;

	private bool mProgressInrc2;

	private float mLastBless;

	private float mLastBless2;

	private float mFlyBegin;

	private float mFlyBegin2;

	private UESkillRune curSkillInfo;

	private int curSkillType;

	private SkillPerfusionInfo curSkillPerfusionInfo = new SkillPerfusionInfo();

	private SkillPerfusionInfo preSkillPerfusionInfo = new SkillPerfusionInfo();

	private BLOOD_PERFUSION_CONFIG mconfig;

	private bool IsQueryingCurPerfusionType;

	private bool IsReachTime;

	private uint[] ItemIds = new uint[2];

	private bool IsInited;

	private int lastHour;

	private int lastMinute;

	private int lastSeconde;

	private bool IsAnimatingFuse;

	private bool IsAnimatingPerfuse;

	private bool IsTryingFuse;

	private bool IsTryingPerfuse;

	public bool FireEffect { get; set; }

	public bool FireEffect2 { get; set; }

	private BLOOD_PERFUSION_CONFIG perfusion_config
	{
		get
		{
			if (mconfig == null)
			{
				DATA_TYPE dt;
				mconfig = UEGlobal.GetDataMan().GetData(10603u, ID_SPACE.ID_SPACE_CONFIG, out dt) as BLOOD_PERFUSION_CONFIG;
				return mconfig;
			}
			return mconfig;
		}
	}

	private bool IsAnimating
	{
		get
		{
			return IsAnimatingPerfuse || IsAnimatingFuse;
		}
	}

	public override void OnInit()
	{
		base.OnInit();
		if (skillPerfusion_Btn != null)
		{
			skillPerfusion_Btn.SetOnClickCallback(OnPerfusionBtnClickCallBack);
		}
		if (skillFuse_Btn != null)
		{
			skillFuse_Btn.SetOnClickCallback(OnFusionBtnClickCallBack);
		}
		if (help_btn != null)
		{
			help_btn.SetOnClickCallback(OnHelpClick);
		}
		if (skillSwitch_Btn != null)
		{
			skillSwitch_Btn.SetOnClickCallback(OnSwitchBtnClickCallBack);
		}
		if (consumeItem_Btns != null && consumeItem_Btns.Length >= 2)
		{
			if (consumeItem_Btns[0] != null)
			{
				consumeItem_Btns[0].SetOnClickCallback(OnConsumeItem1BtnClickCallBack);
			}
			if (consumeItem_Btns[1] != null)
			{
				consumeItem_Btns[1].SetOnClickCallback(OnConsumeItem2BtnClickCallBack);
			}
		}
		if (switchItem_Btn != null)
		{
			switchItem_Btn.SetOnClickCallback(OnSwitchItemBtnClickCallBack);
		}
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
	}

	public override void OnShow()
	{
		base.OnShow();
		InitSkillPerfusion();
	}

	private void InitSkillPerfusion()
	{
		IsAnimatingFuse = false;
		IsAnimatingPerfuse = false;
		_gridViewSkill.Init(OnInitSkill, OnSelectSkill);
		_gridViewSkill.UnSelectCell();
		_gridViewSkill.UpdateView();
		InitSkillShow();
		mLastBless = 0f;
		mLastBless2 = 0f;
		InitInfo();
		lastSeconde = -1;
		lastHour = -1;
		lastMinute = -1;
		IsReachTime = true;
		IsInited = false;
		FireEffect = false;
		FireEffect2 = false;
		preSkillPerfusionInfo.cur_skill_type = -1;
		UEUITools.ResetTween(this, 2, false);
		UEUITools.ResetTween(this, 3, false);
		UEUITools.ResetTween(this, 5, false);
		UEUITools.ResetTween(this, 6, false);
		UEMonoTools.DestroyAllChildren(PerFuseEffect_Node, false);
		QueryTheCurPerfusionTypeInfo();
	}

	public void OnBloodPerfusionCmd(UEGSS2CBloodPerfusionInfo cmd)
	{
		if (cmd != null)
		{
			IsReachTime = false;
			bool flag = false;
			if (!IsInited)
			{
				flag = true;
				preSkillPerfusionInfo.cur_skill_type = cmd.cur_skill_type;
				preSkillPerfusionInfo.cur_choose_skill_addon = cmd.choose_skill_addon;
				preSkillPerfusionInfo.cur_choose_skill_perfusion_times = cmd.choose_skill_perfusion_times;
				preSkillPerfusionInfo.cur_choose_skill_type = cmd.choose_skill_type;
				preSkillPerfusionInfo.cur_perfusion_value = cmd.cur_perfusion_value;
				preSkillPerfusionInfo.last_refresh_skill_time = cmd.last_refresh_skill_time;
				IsInited = true;
			}
			else
			{
				preSkillPerfusionInfo.cur_skill_type = curSkillPerfusionInfo.cur_skill_type;
				preSkillPerfusionInfo.cur_choose_skill_addon = curSkillPerfusionInfo.cur_choose_skill_addon;
				preSkillPerfusionInfo.cur_choose_skill_perfusion_times = curSkillPerfusionInfo.cur_choose_skill_perfusion_times;
				preSkillPerfusionInfo.cur_choose_skill_type = curSkillPerfusionInfo.cur_choose_skill_type;
				preSkillPerfusionInfo.cur_perfusion_value = curSkillPerfusionInfo.cur_perfusion_value;
				preSkillPerfusionInfo.last_refresh_skill_time = curSkillPerfusionInfo.last_refresh_skill_time;
			}
			curSkillPerfusionInfo.cur_skill_type = cmd.cur_skill_type;
			curSkillPerfusionInfo.cur_choose_skill_addon = cmd.choose_skill_addon;
			curSkillPerfusionInfo.cur_choose_skill_perfusion_times = cmd.choose_skill_perfusion_times;
			curSkillPerfusionInfo.cur_choose_skill_type = cmd.choose_skill_type;
			curSkillPerfusionInfo.cur_perfusion_value = cmd.cur_perfusion_value;
			curSkillPerfusionInfo.last_refresh_skill_time = cmd.last_refresh_skill_time;
			OnQueryCurPerfsionTypeInfoRe();
			if (preSkillPerfusionInfo.cur_skill_type != curSkillPerfusionInfo.cur_skill_type || flag)
			{
				AddEffectOnSkillCell(0, !flag);
			}
			if (IsTryingFuse)
			{
				IsTryingFuse = false;
				IsTryingPerfuse = false;
				IsAnimatingFuse = true;
				PlayFuseAnimation();
			}
			else if (IsTryingPerfuse)
			{
				IsTryingFuse = false;
				IsTryingPerfuse = false;
				IsAnimatingPerfuse = true;
				PlayPerFuseAnimation();
				EffectFly(curSkillPerfusionInfo.cur_choose_skill_addon);
				UpdatePerfuseEffect(true);
			}
			else
			{
				UpdateInfo();
				UpdatePerfuseEffect(true);
			}
		}
	}

	public void OnInitSkill(DlgGridCell cell, int index)
	{
	}

	private void OnSelectSkill(DlgGridCell cell, int index)
	{
		if (!IsAnimating)
		{
			DlgSkillPerfusionCell dlgSkillPerfusionCell = cell as DlgSkillPerfusionCell;
			if (dlgSkillPerfusionCell != null && dlgSkillPerfusionCell.SkillData != null && curSkillType != dlgSkillPerfusionCell.skillType)
			{
				curSkillInfo = dlgSkillPerfusionCell.SkillData;
				curSkillType = dlgSkillPerfusionCell.skillType;
				UEC2SCmd.SkillPerfusion(0, curSkillType);
			}
		}
	}

	private void InitSkillShow()
	{
		SetBranchColor();
		if (_gridViewSkill == null)
		{
			return;
		}
		List<DlgGridCell> cellList = _gridViewSkill.GetCellList();
		if (cellList == null)
		{
			return;
		}
		mSkillCells = new DlgSkillPerfusionCell[cellList.Count];
		for (int i = 0; i < cellList.Count; i++)
		{
			mSkillCells[i] = cellList[i] as DlgSkillPerfusionCell;
		}
		for (int j = 0; j < mSkillCells.Length; j++)
		{
			int index = j;
			if (j >= 1)
			{
				index = 3 + (j - 1) * 4;
			}
			UESkillRune uESkillRune = ((UEGlobal.GetSkillRuneMan() == null) ? null : UEGlobal.GetSkillRuneMan().GetSkillRune(GetPlayerBranch(), index));
			if (uESkillRune == null)
			{
				UELogMan.LogError("skillRune == null, _branch == " + GetPlayerBranch());
			}
			mSkillCells[j].Init(uESkillRune, j);
		}
		_gridViewSkill.UpdateView();
	}

	private int GetPlayerBranch()
	{
		return UEGlobal.GetHostPlayer().Branch;
	}

	private int GetPlayerProf()
	{
		return UEGlobal.GetHostPlayer().Profession;
	}

	private void SetBranchColor()
	{
		DlgSkillActive.BranchEffect branchEffect = GetBranchEffect();
		if (branchEffect == null)
		{
			return;
		}
		for (int i = 0; i < BranchColorWidgets.Length; i++)
		{
			if (BranchColorWidgets[i] != null)
			{
				BranchColorWidgets[i].color = branchEffect.color;
			}
		}
	}

	public DlgSkillActive.BranchEffect GetBranchEffect()
	{
		int profRealBranch = UEPlayerUtil.GetProfRealBranch(GetPlayerProf(), GetPlayerBranch());
		if (BranchEffects != null && profRealBranch >= 0 && profRealBranch < BranchEffects.Length)
		{
			return BranchEffects[profRealBranch];
		}
		return null;
	}

	private void UpdateInfo()
	{
		if (curSkillInfo == null || curSkillPerfusionInfo == null || perfusion_config == null)
		{
			return;
		}
		if (curSkillType != curSkillPerfusionInfo.cur_choose_skill_type)
		{
			UEC2SCmd.SkillPerfusion(0, curSkillType);
			return;
		}
		int num = 0;
		int num2 = 0;
		num2 = GetPlayerBranch();
		num2 = ((num2 > 0) ? (num2 - 1) : 0);
		num = GetPlayerProf();
		num = ((num > 0) ? (num - 1) : 0);
		int num3 = num * 2 + num2;
		bool flag = curSkillPerfusionInfo.cur_skill_type != curSkillType;
		string desc;
		string compDesc;
		string text;
		string attackType;
		string actionName;
		string postion;
		bool useDetail;
		string descDetail;
		curSkillInfo.GetDesc(out desc, out compDesc, out text, out attackType, out actionName, out postion, out useDetail, out descDetail);
		if (skillName_Label != null)
		{
			skillName_Label.text = text;
		}
		if (skillAddonValue_Label != null)
		{
			skillAddonValue_Label.text = string.Format(UEGlobal.GetString("BLOOD_SKILL_ADDON"), curSkillPerfusionInfo.cur_choose_skill_addon.ToString());
		}
		int perfusionLevel = GetPerfusionLevel(curSkillPerfusionInfo.cur_choose_skill_addon);
		int num4 = perfusionLevel - 1;
		if (skillPerfusionLevelName_Label != null && perfusion_config != null && perfusion_config.fillingLevelUps != null && perfusion_config.fillingLevelUps.Length > num4)
		{
			skillPerfusionLevelName_Label.text = perfusion_config.fillingLevelUps[num4].name;
		}
		if (skillCurPerfusionValue_Label != null)
		{
			skillCurPerfusionValue_Label.text = string.Format(UEGlobal.GetString("BLOOD_FUSE_CURVALUE"), curSkillPerfusionInfo.cur_perfusion_value.ToString());
		}
		if (switch_Label != null)
		{
			int num5 = ((UEGlobal.GetHostPackSet() != null) ? UEGlobal.GetHostPackSet().GetItemNum((uint)perfusion_config.switchCost[0].id) : 0);
			int num6 = perfusion_config.switchCost[0].num;
			switch_Label.text = num5 + "/" + num6;
		}
		if (switch_Item != null && perfusion_config != null)
		{
			UEIvtrItem ivrtInfo = UEDataUtil.GetIvrtInfo((uint)perfusion_config.switchCost[0].id);
			UEUITools.SetSpriteName(switch_Item, ivrtInfo.GetIconName());
		}
		float[] filling_level_coefficient = perfusion_config.filling_level_coefficient;
		float[] filling_times_coefficient = perfusion_config.filling_times_coefficient;
		if (filling_level_coefficient == null || filling_times_coefficient == null || filling_level_coefficient.Length <= 2 || filling_times_coefficient.Length <= 2)
		{
			return;
		}
		if (consume_Labels != null && consume_Labels.Length >= 2 && consume_Items != null && consume_Items.Length >= 2)
		{
			for (int i = 0; i < 2; i++)
			{
				if (consume_Labels[i] != null)
				{
					if (i < 2)
					{
						ItemIds[i] = (uint)perfusion_config.costItems[i].id[num3];
						int num7 = ((UEGlobal.GetHostPackSet() != null) ? UEGlobal.GetHostPackSet().GetItemNum((uint)perfusion_config.costItems[i].id[num3]) : 0);
						int num8 = UEMathUtil.RoundToInt((float)perfusion_config.costItems[i].num * (1f + filling_times_coefficient[i] * (float)curSkillPerfusionInfo.cur_choose_skill_perfusion_times + filling_level_coefficient[i] * (float)perfusionLevel));
						consume_Labels[i].text = num7 + "/" + num8;
					}
					else
					{
						consume_Labels[i].text = null;
					}
				}
				if (consume_Items[i] != null)
				{
					if (i < 2)
					{
						consume_Items[i].gameObject.SetActive(true);
						consume_Items[i].SetItem((uint)perfusion_config.costItems[i].id[num3]);
					}
					else
					{
						consume_Items[i].gameObject.SetActive(false);
					}
				}
				if (!(consume_tween_Items[i] != null) || consume_tween_Items.Length < 2)
				{
					continue;
				}
				if (i < 2)
				{
					UEIvtrItem ivrtInfo2 = UEDataUtil.GetIvrtInfo((uint)perfusion_config.costItems[i].id[num3]);
					if (ivrtInfo2 != null)
					{
						consume_tween_Items[i].gameObject.SetActive(true);
						UEUITools.SetSpriteName(consume_tween_Items[i], ivrtInfo2.GetIconName());
					}
					else
					{
						consume_tween_Items[i].gameObject.SetActive(false);
					}
				}
				else
				{
					consume_tween_Items[i].gameObject.SetActive(false);
				}
			}
		}
		if (flag)
		{
			ShowFusionFee(true);
		}
		else
		{
			ShowFusionFee(true);
		}
		if (skillPerfusionTimes_Label != null)
		{
			skillPerfusionTimes_Label.text = string.Format(UEGlobal.GetString("BLOOD_PERFUSE_TIMES"), curSkillPerfusionInfo.cur_choose_skill_perfusion_times.ToString());
		}
		int num9 = 0;
		int max_addon = perfusion_config.fillingLevelUps[perfusion_config.fillingLevelUps.Length - 1].max_addon;
		num9 = ((num4 > 0) ? (perfusion_config.fillingLevelUps[num4].max_addon - perfusion_config.fillingLevelUps[num4 - 1].max_addon) : perfusion_config.fillingLevelUps[0].max_addon);
		int num10 = 0;
		if (perfusion_progressBar != null)
		{
			num10 = ((num4 != 0) ? (curSkillPerfusionInfo.cur_choose_skill_addon - perfusion_config.fillingLevelUps[num4 - 1].max_addon) : curSkillPerfusionInfo.cur_choose_skill_addon);
			if (!FireEffect)
			{
				perfusion_progressBar.value = (float)num10 / (float)num9;
			}
			mLastBless = (float)num10 / (float)num9;
		}
		int num11 = (int)((float)num10 / (float)num9 * 100f);
		if (skillPerfusionPercent_Label != null)
		{
			skillPerfusionPercent_Label.text = string.Format(UEGlobal.GetString("BLOOD_RATIO"), num11);
		}
		if (fuse_progressBar != null)
		{
			if (!FireEffect2)
			{
				fuse_progressBar.value = (float)curSkillPerfusionInfo.cur_perfusion_value / (float)perfusion_config.max_filling_value;
			}
			mLastBless2 = (float)curSkillPerfusionInfo.cur_perfusion_value / (float)perfusion_config.max_filling_value;
		}
		if (flag)
		{
			if (skillPerfusion_Btn != null)
			{
				skillPerfusion_Btn.SetEnable(false);
			}
			if (skillFuse_Btn != null)
			{
				skillFuse_Btn.SetEnable(false);
			}
			if (skillSwitch_Btn != null)
			{
				skillSwitch_Btn.gameObject.SetActive(true);
			}
		}
		else
		{
			if (skillPerfusion_Btn != null)
			{
				skillPerfusion_Btn.SetEnable(true);
				if (curSkillPerfusionInfo.cur_perfusion_value == 0)
				{
					skillPerfusion_Btn.SetEnable(false);
				}
				else
				{
					skillPerfusion_Btn.SetEnable(true);
				}
			}
			if (skillFuse_Btn != null)
			{
				skillFuse_Btn.SetEnable(true);
			}
			if (skillSwitch_Btn != null)
			{
				skillSwitch_Btn.gameObject.SetActive(false);
			}
		}
		if (curSkillInfo != null)
		{
			UEUITools.SetSpriteName(professionIcon, UESkill.GetIconName((uint)curSkillInfo.GetSkillID()));
			if (_posIcon != null && curSkillInfo != null)
			{
				UEUITools.SetSpriteName(_posIcon, GetPosIconName(curSkillInfo.btnId));
			}
		}
		UpdateSkillSelectionAlpha();
	}

	private void UpdateItemCostInfo()
	{
		if (curSkillInfo == null || curSkillPerfusionInfo == null || perfusion_config == null)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		num2 = GetPlayerBranch();
		num2 = ((num2 > 0) ? (num2 - 1) : 0);
		num = GetPlayerProf();
		num = ((num > 0) ? (num - 1) : 0);
		int perfusionLevel = GetPerfusionLevel(curSkillPerfusionInfo.cur_choose_skill_addon);
		int num3 = perfusionLevel - 1;
		int num4 = num * 2 + num2;
		float[] filling_level_coefficient = perfusion_config.filling_level_coefficient;
		float[] filling_times_coefficient = perfusion_config.filling_times_coefficient;
		if (filling_level_coefficient == null || filling_times_coefficient == null || filling_level_coefficient.Length <= 2 || filling_times_coefficient.Length <= 2 || consume_Labels == null || consume_Labels.Length < 2 || consume_Items == null || consume_Items.Length < 2)
		{
			return;
		}
		for (int i = 0; i < 2; i++)
		{
			if (consume_Labels[i] != null)
			{
				if (i < 2)
				{
					ItemIds[i] = (uint)perfusion_config.costItems[i].id[num4];
					int num5 = ((UEGlobal.GetHostPackSet() != null) ? UEGlobal.GetHostPackSet().GetItemNum((uint)perfusion_config.costItems[i].id[num4]) : 0);
					int num6 = UEMathUtil.RoundToInt((float)perfusion_config.costItems[i].num * (1f + filling_times_coefficient[i] * (float)curSkillPerfusionInfo.cur_choose_skill_perfusion_times + filling_level_coefficient[i] * (float)perfusionLevel));
					consume_Labels[i].text = num5 + "/" + num6;
				}
				else
				{
					consume_Labels[i].text = null;
				}
			}
			if (consume_Items[i] != null)
			{
				if (i < 2)
				{
					consume_Items[i].gameObject.SetActive(true);
					consume_Items[i].SetItem((uint)perfusion_config.costItems[i].id[num4]);
				}
				else
				{
					consume_Items[i].gameObject.SetActive(false);
				}
			}
			if (!(consume_tween_Items[i] != null) || consume_tween_Items.Length < 2)
			{
				continue;
			}
			if (i < 2)
			{
				UEIvtrItem ivrtInfo = UEDataUtil.GetIvrtInfo((uint)perfusion_config.costItems[i].id[num4]);
				if (ivrtInfo != null)
				{
					consume_tween_Items[i].gameObject.SetActive(true);
					UEUITools.SetSpriteName(consume_tween_Items[i], ivrtInfo.GetIconName());
				}
				else
				{
					consume_tween_Items[i].gameObject.SetActive(false);
				}
			}
			else
			{
				consume_tween_Items[i].gameObject.SetActive(false);
			}
		}
	}

	private string GetPosIconName(int btnID)
	{
		return string.Format("skill_skillPosition{0}_ico", btnID + 1);
	}

	private void UpdateSkillSelectionAlpha()
	{
		if (mSkillCells == null || curSkillPerfusionInfo == null)
		{
			return;
		}
		for (int i = 0; i < mSkillCells.Length; i++)
		{
			if (!(mSkillCells[i] != null))
			{
				continue;
			}
			if (mSkillCells[i].skillType == curSkillPerfusionInfo.cur_skill_type)
			{
				UIWidget component = mSkillCells[i].GetComponent<UIWidget>();
				if (component != null)
				{
					component.alpha = 1f;
				}
			}
			else
			{
				UIWidget component2 = mSkillCells[i].GetComponent<UIWidget>();
				if (component2 != null)
				{
					component2.alpha = 0.5f;
				}
			}
		}
	}

	private void InitInfo()
	{
		if (skillName_Label != null)
		{
			skillName_Label.text = null;
		}
		ShowFusionFee(false);
		if (skillAddonValue_Label != null)
		{
			skillAddonValue_Label.text = null;
		}
		if (skillPerfusionFee_Label != null)
		{
			skillPerfusionFee_Label.text = null;
		}
		if (FuseValue_Label != null)
		{
			FuseValue_Label.text = null;
		}
		if (Tip1_Node != null)
		{
			Tip1_Node.gameObject.SetActive(false);
		}
		if (Tip2_Node != null)
		{
			Tip2_Node.gameObject.SetActive(false);
		}
		if (skillPerfusionLevelName_Label != null)
		{
			skillPerfusionLevelName_Label.text = null;
		}
		if (skillCurPerfusionValue_Label != null)
		{
			skillCurPerfusionValue_Label.text = null;
		}
		if (consume_Labels != null && consume_Items != null)
		{
			for (int i = 0; i < consume_Labels.Length; i++)
			{
				if (consume_Labels[i] != null)
				{
					consume_Labels[i].text = null;
				}
				if (consume_Items[i] != null)
				{
					consume_Items[i].gameObject.SetActive(false);
				}
			}
		}
		if (consume_tween_Items != null)
		{
			for (int j = 0; j < consume_tween_Items.Length; j++)
			{
				if (consume_tween_Items[j] != null)
				{
					consume_tween_Items[j].gameObject.SetActive(false);
				}
			}
		}
		if (skillPerfusionPercent_Label != null)
		{
			skillPerfusionPercent_Label.text = null;
		}
		if (skillPerfusionTimes_Label != null)
		{
			skillPerfusionTimes_Label.text = null;
		}
		if (perfusion_progressBar != null)
		{
			perfusion_progressBar.value = 0f;
		}
		if (skillPerfusion_Btn != null)
		{
			skillPerfusion_Btn.SetEnable(false);
		}
		if (skillFuse_Btn != null)
		{
			skillFuse_Btn.SetEnable(false);
		}
		if (skillSwitchLeftTime_Label != null)
		{
			skillSwitchLeftTime_Label.text = null;
		}
		if (skillSwitch_Btn != null)
		{
			skillSwitch_Btn.gameObject.SetActive(false);
		}
	}

	private int GetPerfusionLevel(int value)
	{
		if (perfusion_config == null)
		{
			return 1;
		}
		for (int i = 0; i < perfusion_config.fillingLevelUps.Length; i++)
		{
			int max_addon = perfusion_config.fillingLevelUps[i].max_addon;
			if (value <= max_addon)
			{
				return i + 1;
			}
		}
		return perfusion_config.fillingLevelUps.Length;
	}

	private bool IsCanFuse(bool isShowNotify = true)
	{
		int num = 0;
		int num2 = 0;
		num2 = GetPlayerBranch();
		num2 = ((num2 > 0) ? (num2 - 1) : 0);
		num = GetPlayerProf();
		num = ((num > 0) ? (num - 1) : 0);
		int num3 = num * 2 + num2;
		float[] filling_level_coefficient = perfusion_config.filling_level_coefficient;
		float[] filling_times_coefficient = perfusion_config.filling_times_coefficient;
		if (filling_level_coefficient == null || filling_times_coefficient == null || filling_level_coefficient.Length <= 2 || filling_times_coefficient.Length <= 2)
		{
			return false;
		}
		int perfusionLevel = GetPerfusionLevel(curSkillPerfusionInfo.cur_choose_skill_addon);
		int num4 = perfusionLevel - 1;
		for (int i = 0; i < 2; i++)
		{
			if (num3 >= 0 && perfusion_config != null && perfusion_config.costItems[i] != null && perfusion_config.costItems[i].id != null && num3 < perfusion_config.costItems[i].id.Length)
			{
				int num5 = ((UEGlobal.GetHostPackSet() != null) ? UEGlobal.GetHostPackSet().GetItemNum((uint)perfusion_config.costItems[i].id[num3]) : 0);
				int num6 = UEMathUtil.RoundToInt((float)perfusion_config.costItems[i].num * (1f + filling_times_coefficient[i] * (float)curSkillPerfusionInfo.cur_choose_skill_perfusion_times + filling_level_coefficient[i] * (float)perfusionLevel));
				if (num5 < num6)
				{
					string arg = null;
					UEIvtrItem ivrtInfo = UEDataUtil.GetIvrtInfo((uint)perfusion_config.costItems[i].id[num3]);
					if (ivrtInfo != null)
					{
						arg = ivrtInfo.Name;
					}
					UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("BLOOD_ITEM_NOTENOUGH"), arg));
					return false;
				}
				continue;
			}
			return false;
		}
		long num7 = UEMathUtil.RoundToInt((float)perfusion_config.perfusion_cost_money * (1f + filling_times_coefficient[2] * (float)curSkillPerfusionInfo.cur_choose_skill_perfusion_times + filling_level_coefficient[2] * (float)perfusionLevel));
		long money = UEGlobal.GetHostTreasure().Money;
		if (num7 > money)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("BLOOD_MONEY_NOTENOUGH"));
			return false;
		}
		if (curSkillPerfusionInfo != null && curSkillPerfusionInfo.cur_perfusion_value == perfusion_config.max_filling_value)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("BLOOD_FUSE_MAX"));
			return false;
		}
		int max_addon = perfusion_config.fillingLevelUps[perfusion_config.fillingLevelUps.Length - 1].max_addon;
		if (curSkillPerfusionInfo.cur_choose_skill_addon >= max_addon)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("BLOOD_CANNOT_PERFUSION"));
			return false;
		}
		return true;
	}

	private bool IsCanSwitch(bool isShowNotify = true)
	{
		for (int i = 0; i < 1; i++)
		{
			if (perfusion_config == null || perfusion_config.switchCost == null)
			{
				continue;
			}
			int num = ((UEGlobal.GetHostPackSet() != null) ? UEGlobal.GetHostPackSet().GetItemNum((uint)perfusion_config.switchCost[i].id) : 0);
			int num2 = perfusion_config.switchCost[i].num;
			if (num < num2)
			{
				string arg = null;
				UEIvtrItem ivrtInfo = UEDataUtil.GetIvrtInfo((uint)perfusion_config.switchCost[i].id);
				if (ivrtInfo != null)
				{
					arg = ivrtInfo.Name;
				}
				UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("BLOOD_ITEM_NOTENOUGH2"), arg));
				return false;
			}
		}
		return true;
	}

	private bool IsCanPerfusion(bool isShowNotify = true)
	{
		int max_addon = perfusion_config.fillingLevelUps[perfusion_config.fillingLevelUps.Length - 1].max_addon;
		if (curSkillPerfusionInfo.cur_choose_skill_addon >= max_addon)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("BLOOD_CANNOT_PERFUSION"));
			return false;
		}
		if (curSkillPerfusionInfo.cur_perfusion_value == 0)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("BLOOD_CANNOT_PERFUSION2"));
			return false;
		}
		return true;
	}

	private void OnFusionBtnClickCallBack()
	{
		if (!IsAnimating && curSkillInfo != null && IsCanFuse())
		{
			IsTryingFuse = true;
			IsTryingPerfuse = false;
			UEC2SCmd.SkillPerfusion(2, curSkillType);
		}
	}

	private void OnSwitchBtnClickCallBack()
	{
		if (!IsAnimating && curSkillInfo != null && IsCanSwitch())
		{
			UEC2SCmd.SkillPerfusion(1, curSkillType);
		}
	}

	private void OnPerfusionBtnClickCallBack()
	{
		if (!IsAnimating && curSkillInfo != null && IsCanPerfusion())
		{
			IsTryingFuse = false;
			IsTryingPerfuse = true;
			UEC2SCmd.SkillPerfusion(3, curSkillType);
		}
	}

	private void OnConsumeItem1BtnClickCallBack()
	{
		if (!IsAnimating)
		{
			UIUtility.ShowIvtrItemHover(ItemIds[0]);
		}
	}

	private void OnConsumeItem2BtnClickCallBack()
	{
		if (!IsAnimating)
		{
			UIUtility.ShowIvtrItemHover(ItemIds[1]);
		}
	}

	private void OnSwitchItemBtnClickCallBack()
	{
		if (!IsAnimating)
		{
			UIUtility.ShowIvtrItemHover((uint)perfusion_config.switchCost[0].id);
		}
	}

	private void QueryTheCurPerfusionTypeInfo()
	{
		IsQueryingCurPerfusionType = true;
		UEC2SCmd.SkillPerfusion(0, -1);
	}

	private void OnQueryCurPerfsionTypeInfoRe()
	{
		if (curSkillPerfusionInfo == null || !IsQueryingCurPerfusionType || mSkillCells == null)
		{
			return;
		}
		IsQueryingCurPerfusionType = false;
		for (int i = 0; i < mSkillCells.Length; i++)
		{
			if (mSkillCells[i] != null)
			{
				DlgSkillPerfusionCell dlgSkillPerfusionCell = mSkillCells[i];
				if (dlgSkillPerfusionCell != null && dlgSkillPerfusionCell.SkillData != null && dlgSkillPerfusionCell.skillType == curSkillPerfusionInfo.cur_choose_skill_type)
				{
					_gridViewSkill.SelectCell(i, false);
					curSkillInfo = dlgSkillPerfusionCell.SkillData;
					curSkillType = dlgSkillPerfusionCell.skillType;
					break;
				}
			}
		}
	}

	private void UpdateTime()
	{
		if (perfusion_config != null && curSkillPerfusionInfo != null && IsInited)
		{
			if (!IsReachTime)
			{
				int num = perfusion_config.refresh_skill_type_interval + curSkillPerfusionInfo.last_refresh_skill_time;
				int num2 = num - UEGlobal.GetGame().GetCurServStampTime();
				if (num2 > 0)
				{
					int num3 = num2 / 3600;
					int num4 = (num2 - num3 * 3600) / 60;
					int num5 = num2 - num3 * 3600 - num4 * 60;
					if (num3 == lastHour && num4 == lastMinute && num5 == lastSeconde)
					{
						return;
					}
					if (num3 <= 0 && num4 <= 0)
					{
						if (skillSwitchLeftTime_Label != null)
						{
							skillSwitchLeftTime_Label.text = UEGlobal.GetString("BLOOD_FUSE_LEFTTIME_ONEMINUTE");
						}
						return;
					}
					string arg = string.Format("{0:00}", num3);
					string arg2 = string.Format("{0:00}", num4);
					string arg3 = string.Format("{0:00}", num5);
					if (skillSwitchLeftTime_Label != null)
					{
						skillSwitchLeftTime_Label.text = string.Format(UEGlobal.GetString("BLOOD_FUSE_LEFTTIME"), string.Format(UEGlobal.GetString("CHAT_MSG_TIME"), arg, arg2, arg3));
					}
				}
				else
				{
					if (skillSwitchLeftTime_Label != null)
					{
						skillSwitchLeftTime_Label.text = UEGlobal.GetString("BLOOD_FUSE_LEFTTIME_ONEMINUTE");
					}
					if (curSkillInfo != null)
					{
						UEC2SCmd.SkillPerfusion(0, curSkillType);
						IsReachTime = true;
					}
					else
					{
						QueryTheCurPerfusionTypeInfo();
						IsReachTime = true;
					}
				}
			}
			else if (skillSwitchLeftTime_Label != null)
			{
				skillSwitchLeftTime_Label.text = UEGlobal.GetString("BLOOD_FUSE_LEFTTIME_ONEMINUTE");
			}
		}
		else if (skillSwitchLeftTime_Label != null)
		{
			skillSwitchLeftTime_Label.text = null;
		}
	}

	protected override void Tick()
	{
		base.Tick();
		UpdateTime();
		if (FireEffect)
		{
			if (Time.realtimeSinceStartup - mFlyBegin > 0.25f && (double)(Time.realtimeSinceStartup - mFlyBegin) <= 0.25 + (double)PerfuseAnimationTime)
			{
				mProgressInrc = true;
			}
			else if ((double)(Time.realtimeSinceStartup - mFlyBegin) > 0.25 + (double)PerfuseAnimationTime)
			{
				mProgressInrc = false;
				if (perfusion_progressBar != null)
				{
					perfusion_progressBar.value = mLastBless;
				}
			}
			else
			{
				mProgressInrc = false;
			}
			if (mProgressInrc && perfusion_progressBar != null)
			{
				float num = mBlessDelta * Time.deltaTime;
				float value = perfusion_progressBar.value;
				if (value + num > 1f)
				{
					perfusion_progressBar.value = value + num - 1f;
				}
				else
				{
					perfusion_progressBar.value += num;
				}
			}
		}
		if (!FireEffect2)
		{
			return;
		}
		if (Time.realtimeSinceStartup - mFlyBegin2 > FuseProgressBarTime1 && Time.realtimeSinceStartup - mFlyBegin2 <= FuseProgressBarTime1 + FuseProgressBarTime2)
		{
			mProgressInrc2 = true;
		}
		else if (Time.realtimeSinceStartup - mFlyBegin2 > FuseProgressBarTime1 + FuseProgressBarTime2)
		{
			mProgressInrc2 = false;
			if (fuse_progressBar != null)
			{
				fuse_progressBar.value = mLastBless2;
			}
		}
		else
		{
			mProgressInrc2 = false;
		}
		if (mProgressInrc2 && fuse_progressBar != null)
		{
			float num2 = mBlessDelta2 * Time.deltaTime;
			float value2 = fuse_progressBar.value;
			if (value2 + num2 > 1f)
			{
				fuse_progressBar.value = value2 + num2 - 1f;
			}
			else
			{
				fuse_progressBar.value += num2;
			}
		}
	}

	public void ShowFusionFee(bool isShow)
	{
		if (!isShow)
		{
			if (skillPerfusionFeeNode1 != null)
			{
				skillPerfusionFeeNode1.gameObject.SetActive(false);
			}
			if (skillPerfusionFeeNode2 != null)
			{
				skillPerfusionFeeNode2.gameObject.SetActive(false);
			}
			if (skillPerfusionFee_Label != null)
			{
				skillPerfusionFee_Label.text = null;
			}
			return;
		}
		if (skillPerfusionFeeNode1 != null)
		{
			skillPerfusionFeeNode1.gameObject.SetActive(true);
		}
		if (skillPerfusionFeeNode2 != null)
		{
			skillPerfusionFeeNode2.gameObject.SetActive(true);
		}
		if (!(skillPerfusionFee_Label != null))
		{
			return;
		}
		if (perfusion_config != null)
		{
			float[] filling_level_coefficient = perfusion_config.filling_level_coefficient;
			float[] filling_times_coefficient = perfusion_config.filling_times_coefficient;
			if (filling_level_coefficient != null && filling_level_coefficient.Length > 2 && filling_times_coefficient != null && filling_times_coefficient.Length > 2)
			{
				int perfusionLevel = GetPerfusionLevel(curSkillPerfusionInfo.cur_choose_skill_addon);
				long num = UEMathUtil.RoundToInt((float)perfusion_config.perfusion_cost_money * (1f + filling_times_coefficient[2] * (float)curSkillPerfusionInfo.cur_choose_skill_perfusion_times + filling_level_coefficient[2] * (float)perfusionLevel));
				skillPerfusionFee_Label.text = string.Format(UEGlobal.GetString("BLOOD_FUSE_FEE"), num);
			}
			else
			{
				skillPerfusionFee_Label.text = null;
			}
		}
		else
		{
			skillPerfusionFee_Label.text = null;
		}
	}

	private void OnPressDownHelp1CallBack()
	{
		if (!IsAnimating && Tip1_Node != null && !Tip1_Node.gameObject.activeSelf)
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
		if (!IsAnimating && Tip2_Node != null && !Tip2_Node.gameObject.activeSelf)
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

	public void UpdatePerfuseEffect(bool isForce = false)
	{
		if (!(perfuseHighValueWarningNode != null) || curSkillPerfusionInfo == null || preSkillPerfusionInfo == null)
		{
			return;
		}
		int cur_perfusion_value = preSkillPerfusionInfo.cur_perfusion_value;
		int cur_perfusion_value2 = curSkillPerfusionInfo.cur_perfusion_value;
		cur_perfusion_value = Mathf.Clamp(cur_perfusion_value, 0, perfusion_config.max_filling_value);
		cur_perfusion_value2 = Mathf.Clamp(cur_perfusion_value2, 0, perfusion_config.max_filling_value);
		float num = 0f;
		float num2 = 0f;
		if (perfuseAlphaLevel != null && perfuseAlphaLevel.Length > cur_perfusion_value)
		{
			num = perfuseAlphaLevel[cur_perfusion_value];
		}
		num2 = ((perfuseAlphaLevel == null || perfuseAlphaLevel.Length <= cur_perfusion_value2) ? ((float)cur_perfusion_value2 / (float)perfusion_config.max_filling_value) : perfuseAlphaLevel[cur_perfusion_value2]);
		if (!isForce)
		{
			if (preSkillPerfusionInfo.cur_skill_type == curSkillPerfusionInfo.cur_skill_type)
			{
				TweenAlpha component = perfuseHighValueWarningNode.GetComponent<TweenAlpha>();
				if (component != null)
				{
					component.from = num;
					component.to = num2;
				}
				else
				{
					perfuseHighValueWarningNode.alpha = num2;
				}
			}
			else
			{
				perfuseHighValueWarningNode.alpha = num2;
			}
		}
		else
		{
			perfuseHighValueWarningNode.alpha = num2;
		}
	}

	private void PlayFuseAnimation()
	{
		int num = curSkillPerfusionInfo.cur_perfusion_value - preSkillPerfusionInfo.cur_perfusion_value;
		if (num <= 0)
		{
			num = ((perfusion_config == null) ? (num * -1) : (num + perfusion_config.max_random_fuse_value));
		}
		if (FuseValue_Label != null)
		{
			FuseValue_Label.text = string.Format(UEGlobal.GetString("BLOOD_FUSE_VALUE"), num.ToString());
		}
		UpdateFuseChangeValue(true);
		UpdatePerfuseEffect();
		UEUITools.ResetTween(this, 2, true);
		UEUITools.PlayTween(this, 2);
		EffectFly2(curSkillPerfusionInfo.cur_perfusion_value, FuseAnmiationTime1, FuseAnmiationTime2);
		UpdateInfo();
		StartCoroutine(OnTweenOver());
	}

	private IEnumerator OnTweenOver()
	{
		yield return new WaitForSeconds(FuseAnmiationTime1);
		yield return new WaitForSeconds(FuseAnmiationTime2);
		if (curSkillPerfusionInfo.cur_perfusion_value < preSkillPerfusionInfo.cur_perfusion_value)
		{
			UEUITools.ResetTween(this, 5, true);
			UEUITools.PlayTween(this, 5);
		}
		IsAnimatingFuse = false;
	}

	private void PlayPerFuseAnimation()
	{
		UEUITools.ResetTween(this, 3, true);
		UEUITools.PlayTween(this, 3);
		if (preSkillPerfusionInfo != null && curSkillPerfusionInfo != null && preSkillPerfusionInfo.cur_choose_skill_type == curSkillPerfusionInfo.cur_choose_skill_type)
		{
			int perfusionLevel = GetPerfusionLevel(preSkillPerfusionInfo.cur_choose_skill_addon);
			int perfusionLevel2 = GetPerfusionLevel(curSkillPerfusionInfo.cur_choose_skill_addon);
			if (perfusionLevel2 > perfusionLevel)
			{
				UEUITools.ResetTween(this, 6, true);
				UEUITools.PlayTween(this, 6);
			}
		}
		StartCoroutine(OnTweenOver2());
	}

	private IEnumerator OnTweenOver2()
	{
		yield return new WaitForSeconds(PerfuseAnimationTime);
		UpdateInfo();
		IsAnimatingPerfuse = false;
	}

	public void EffectFly(int addon)
	{
		UIManager uIMan = UEGlobal.GetUIMan();
		if (uIMan != null)
		{
			FireEffect = true;
			mFlyBegin = Time.realtimeSinceStartup;
			int perfusionLevel = GetPerfusionLevel(addon);
			int num = perfusionLevel - 1;
			int num2 = 0;
			int max_addon = perfusion_config.fillingLevelUps[perfusion_config.fillingLevelUps.Length - 1].max_addon;
			num2 = ((num > 0) ? (perfusion_config.fillingLevelUps[num].max_addon - perfusion_config.fillingLevelUps[num - 1].max_addon) : perfusion_config.fillingLevelUps[0].max_addon);
			int num3 = 0;
			num3 = ((num != 0) ? (addon - perfusion_config.fillingLevelUps[num - 1].max_addon) : addon);
			float num4 = (float)num3 / (float)num2;
			if (num4 < mLastBless)
			{
				num4++;
			}
			mBlessDelta = (num4 - mLastBless) / PerfuseAnimationTime;
		}
	}

	public void EffectFly2(int addon, float time1, float time2, bool isRoundUp = true)
	{
		UIManager uIMan = UEGlobal.GetUIMan();
		if (uIMan != null)
		{
			FireEffect2 = true;
			FuseProgressBarTime1 = time1;
			FuseProgressBarTime2 = time2;
			mFlyBegin2 = Time.realtimeSinceStartup;
			int perfusionLevel = GetPerfusionLevel(addon);
			int num = perfusionLevel - 1;
			int num2 = 10;
			if (perfusion_config != null)
			{
				num2 = perfusion_config.max_filling_value;
			}
			float num3 = (float)addon / (float)num2;
			if (isRoundUp && num3 <= mLastBless2)
			{
				num3++;
			}
			if (FuseProgressBarTime2 <= 0f)
			{
				FuseProgressBarTime2 = 1f;
			}
			mBlessDelta2 = (num3 - mLastBless2) / FuseProgressBarTime2;
		}
	}

	private void AddEffectOnSkillCell(int Type, bool isSwitch)
	{
		int num = 0;
		int num2 = UEPlayerUtil.GetProfRealBranch(GetPlayerProf(), GetPlayerBranch());
		if (num2 < 0)
		{
			num2 = 0;
		}
		if (curSkillPerfusionInfo != null)
		{
			num = curSkillPerfusionInfo.cur_skill_type;
		}
		if (mSkillCells == null)
		{
			return;
		}
		for (int i = 0; i < mSkillCells.Length; i++)
		{
			if (!(mSkillCells[i] != null))
			{
				continue;
			}
			if (i == num)
			{
				if (Type == 0 && SelectedCellEffects != null && SelectedCellEffects.Length > num2)
				{
					if (isSwitch)
					{
						mSkillCells[i].AddSelectedEffect(SelectedCellEffects[num2], SwitchEffect, true);
					}
					else
					{
						mSkillCells[i].AddSelectedEffect(SelectedCellEffects[num2], null, false);
					}
				}
			}
			else
			{
				mSkillCells[i].DeleteSelectedEffect();
			}
		}
	}

	private void PlayPerfuseEffect()
	{
		UEMonoTools.DestroyAllChildren(PerFuseEffect_Node, false);
		UEGlobal.AddUIEffect(PerFuseEffect_Path, PerFuseEffect_Node.transform);
	}

	private void OnHelpClick()
	{
		UIManager.Instance.OpenDialog<DlgSkillPerfusionHelp>();
	}

	private void UpdateFuseChangeValue(bool isShow)
	{
		if (skillPerfuseValueChange_Label == null || perfusion_config == null)
		{
			return;
		}
		if (isShow)
		{
			if (preSkillPerfusionInfo != null && curSkillPerfusionInfo != null && preSkillPerfusionInfo.cur_skill_type == curSkillPerfusionInfo.cur_skill_type)
			{
				int num = curSkillPerfusionInfo.cur_perfusion_value - preSkillPerfusionInfo.cur_perfusion_value;
				if (num >= 0)
				{
					if (num == 0)
					{
						num = perfusion_config.max_filling_value;
					}
					skillPerfuseValueChange_Label.text = "[00FF00]+" + num;
				}
				else
				{
					skillPerfuseValueChange_Label.text = "[FF0000]" + num;
				}
			}
			else
			{
				skillPerfuseValueChange_Label.text = null;
			}
		}
		else
		{
			skillPerfuseValueChange_Label.text = null;
		}
	}
}
