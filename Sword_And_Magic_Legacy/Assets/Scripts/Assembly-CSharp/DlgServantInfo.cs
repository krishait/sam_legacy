using System;
using System.Collections.Generic;
using UnityEngine;

public class DlgServantInfo : DlgPanel
{
	[Serializable]
	public class AttributeItem
	{
		public DlgContainer NextContainer;

		public UILabel CurNum;

		public UILabel NextNum;

		public UISlider ProgressSlider;

		public UILabel ProgressLabel;

		public GameObject EffectNode;

		public UISprite ProgressBg;

		public float UpgradeDefaultProgress = 0.1f;

		public DlgContainer BestNode;

		public GameObject NormalNode;

		public int BestTweenGroupId;

		public int NormalTweenGroupId;

		public UISprite NormalBg;

		private bool mIsFull;

		private bool mNeedPlayTween;

		public void SetInfo(int value, int nextInfo)
		{
			if (CurNum != null)
			{
				CurNum.text = value.ToString();
			}
			if (nextInfo == 0)
			{
				if (NextContainer != null)
				{
					NextContainer.Show(false);
				}
				return;
			}
			if (NextContainer != null)
			{
				NextContainer.Show(true);
			}
			if (NextNum != null)
			{
				NextNum.text = nextInfo.ToString();
			}
		}

		public void SetProgressValue(float cur, float max, float grow, Color32 color)
		{
			mIsFull = cur == max;
			if (BestNode != null)
			{
				BestNode.Show(mIsFull);
			}
			if (mNeedPlayTween)
			{
				if (NormalBg != null)
				{
					NormalBg.color = color;
				}
				if (BestNode != null && mIsFull)
				{
					UEUITools.PlayTween(BestNode.gameObject, BestTweenGroupId);
				}
				if (NormalNode != null)
				{
					UEUITools.PlayTween(NormalNode, NormalTweenGroupId);
				}
				mNeedPlayTween = false;
			}
			float num = UEServantUitl.MinRateFactor();
			float num2 = max - num + UpgradeDefaultProgress;
			float num3 = cur - num + UpgradeDefaultProgress;
			if (ProgressSlider != null)
			{
				ProgressSlider.value = ((!(num2 <= 0f)) ? (num3 / num2) : 0f);
			}
			if (ProgressLabel != null)
			{
				ProgressLabel.text = string.Format(UEGlobal.GetString("SERVANT_FACTOR"), Math.Round(cur * grow, 3), Math.Round(max * grow, 3));
			}
			if (ProgressBg != null)
			{
				ProgressBg.color = color;
			}
		}

		public void PlayEffect(string path)
		{
			if (EffectNode != null)
			{
				UEGlobal.AddUIEffect(path, EffectNode.transform);
			}
			mNeedPlayTween = true;
		}
	}

	private const int COMPLEX_PROP_COUNT = 4;

	public DlgButton BackBtn;

	public DlgServantCell ServantCell;

	public UILabel fightPowerLabel;

	public UILabel LvLabel;

	public GameObject InBattleObj;

	public GameObject InactivedObj;

	public UISprite ServantStoneIcon;

	public UILabel StoneCountLabel;

	public UISlider StoneProgressBar;

	public DlgButton AddStoneBtn;

	public DlgButton StoneItemBtn;

	public DlgButton UpgradeBtn;

	public UILabel UpgradeBtnLabel;

	public UILabel ExpLabel;

	public UISlider ExpProgressBar;

	public DlgButton AddExpBtn;

	public DlgSimpleTabView RightTabView;

	public DlgContainer SimpleRoot;

	public DlgContainer ComplexRoot;

	public DlgContainer PropRoot;

	public UILabel BaseHPLabel;

	public UILabel BaseAttackLabel;

	public UILabel BaseDefenceLabel;

	public DlgScrollView SkillView;

	public UILabel DescLabel;

	public DlgScrollView ComplexScrollView;

	public UILabel ComplexLvLabel;

	public DlgCheckBox NextLevelCheckBox;

	public string CurStarColor = "[FFC300]";

	public DlgButton PreBtn;

	public DlgButton NextBtn;

	public GameObject TopGradeObj;

	public GameObject UnTopGradeObj;

	public Transform EffectNode;

	public string EffectPath = "Effect&UI&Prefabs&UI_DianJin_Jin_BaoGuang";

	public DlgGridView StarView;

	public AttributeItem AttackAttribute;

	public AttributeItem HpAttribute;

	public AttributeItem DefenceAttribute;

	public UILabel CurStarPowerLabel;

	public UILabel NextStarPowerLabel;

	public DlgContainer NextStarPowerContainer;

	public DlgGridView CurStarView;

	public DlgGridView NextStarView;

	public Color32[] Colors;

	public DlgButton RefineBtn;

	public DlgInventoryItem MaterialItem;

	public UILabel MaterialLabel;

	public string RefineEffectPath = "Effect&UI&Prefabs&UI_DianJin_Jin_BaoGuang";

	public UEHostServant.ServantItem Item;

	private DlgButton.ButtonDelegate mBackCallback;

	private List<UEHostServant.SERVANT_SKILL> mServantSkills;

	private bool mIsComplexShowNextLevel;

	public override void OnInit()
	{
		base.OnInit();
		AddStoneBtn.SetOnClickCallback(AddStoneBtnOnClick);
		StoneItemBtn.SetOnClickCallback(StoneItemBtnOnClick);
		UpgradeBtn.SetOnClickCallback(UpgradeBtnOnClick);
		AddExpBtn.SetOnClickCallback(AddExpBtnOnClick);
		PreBtn.SetOnClickCallback(PreviousBtnOnClick);
		NextBtn.SetOnClickCallback(NextBtnOnClick);
		RefineBtn.SetOnClickCallback(RefineBtnOnClick);
		if (NextLevelCheckBox != null)
		{
			NextLevelCheckBox.SetOnCheckCallback(OnNextLevelCheck);
		}
	}

	public void UpdateView(uint tid, bool resetRightTab = true)
	{
		if (UEGlobal.GetHostServant() != null)
		{
			Item = UEGlobal.GetHostServant().GetServantItem(tid);
			if (Item != null && MaterialItem != null)
			{
				MaterialItem.SetItem((uint)Item.BaseConf.refine_tool_id);
			}
			UpdateView(resetRightTab);
		}
	}

	public void UpdateView(UEHostServant.ServantItem item, bool showChangeOtherBtn = true, DlgButton.ButtonDelegate backCallback = null)
	{
		Item = item;
		if (Item != null && MaterialItem != null)
		{
			MaterialItem.SetItem((uint)Item.BaseConf.refine_tool_id);
		}
		if (BackBtn != null)
		{
			mBackCallback = backCallback;
			BackBtn.SetOnClickCallback(BackBtnOnClick);
		}
		if (NextBtn != null)
		{
			NextBtn.Show(showChangeOtherBtn);
		}
		if (PreBtn != null)
		{
			PreBtn.Show(showChangeOtherBtn);
		}
		UpdateView();
	}

	private void BackBtnOnClick()
	{
		Close();
		if (mBackCallback != null)
		{
			mBackCallback();
		}
	}

	private void OnNextLevelCheck(bool isChecked)
	{
		ShowComplex(isChecked);
	}

	private void ShowComplex(bool isNextLevel)
	{
		mIsComplexShowNextLevel = isNextLevel;
		ComplexScrollView.Init(4, OnCreateComplexCell);
		ComplexScrollView.UpdateView();
		if (ComplexLvLabel != null)
		{
			ComplexLvLabel.text = UIUtility.GetLevelText((!isNextLevel) ? Item.GetShowLevel() : (Item.GetShowLevel() + 1));
		}
	}

	public void UpdateAttributeInfo()
	{
		if (Item == null)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		bool flag = false;
		int showLevel = Item.GetShowLevel();
		int showStarNum = Item.GetShowStarNum();
		if (showStarNum < 5)
		{
			showStarNum++;
			int num5 = 0;
			if (mServantSkills != null)
			{
				for (int i = 0; i < mServantSkills.Count; i++)
				{
					num5 += mServantSkills[i].GetFightPower(showStarNum);
				}
			}
			int servantItemProp = UEServantUitl.GetServantItemProp(Item.BaseConf.init_attack, Item.AttackFactor, Item.BaseConf.attack_grow, showLevel, 2);
			int servantItemProp2 = UEServantUitl.GetServantItemProp(Item.BaseConf.init_attack, Item.AttackFactor, Item.BaseConf.attack_grow, showLevel, 3);
			num = UEServantUitl.GetServantItemProp(Item.BaseConf.init_attack, Item.AttackFactor, Item.BaseConf.attack_grow, showLevel, showStarNum);
			num2 = UEServantUitl.GetServantItemProp(Item.BaseConf.init_defense, Item.DefenceFactor, Item.BaseConf.defense_grow, showLevel, showStarNum);
			num3 = UEServantUitl.GetServantItemProp(Item.BaseConf.init_hp, Item.HpFactor, Item.BaseConf.hp_grow, showLevel, showStarNum);
			num4 = UEServantUitl.GetServantItemFightPower(num5, num, num2, num3);
		}
		else
		{
			flag = true;
		}
		float max = UEServantUitl.MaxRateFactor();
		if (AttackAttribute != null)
		{
			AttackAttribute.SetInfo(Item.GetShowAttack(), num);
			AttackAttribute.SetProgressValue(Item.AttackFactor, max, Item.BaseConf.attack_grow, GetFactorColor(Item.GetAttackFactorLv()));
		}
		if (DefenceAttribute != null)
		{
			DefenceAttribute.SetInfo(Item.GetShowDefence(), num2);
			DefenceAttribute.SetProgressValue(Item.DefenceFactor, max, Item.BaseConf.defense_grow, GetFactorColor(Item.GetDefenceFactorLv()));
		}
		if (HpAttribute != null)
		{
			HpAttribute.SetInfo(Item.GetShowHP(), num3);
			HpAttribute.SetProgressValue(Item.HpFactor, max, Item.BaseConf.hp_grow, GetFactorColor(Item.GetHpFactorLv()));
		}
		if (CurStarPowerLabel != null)
		{
			CurStarPowerLabel.text = Item.FightPower.ToString();
		}
		if (NextStarPowerContainer != null)
		{
			NextStarPowerContainer.Show(!flag);
		}
		if (!flag && NextStarPowerLabel != null)
		{
			NextStarPowerLabel.text = num4.ToString();
		}
		UEHostPackSet hostPackSet = UEGlobal.GetHostPackSet();
		if (MaterialLabel != null && hostPackSet != null)
		{
			int itemNum = hostPackSet.GetItemNum((uint)Item.BaseConf.refine_tool_id);
			MaterialLabel.text = itemNum + "/" + Item.BaseConf.refine_tool_num;
		}
	}

	private Color32 GetFactorColor(int level)
	{
		if (Colors != null && level >= 0 && level < Colors.Length)
		{
			return Colors[level];
		}
		return Color.white;
	}

	public void RefineBtnOnClick()
	{
		if (Item == null)
		{
			return;
		}
		if (Item.GetShowStarNum() < 5)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("SERVANT_REFINE_STAR_LESS"));
			return;
		}
		UEHostPackSet hostPackSet = UEGlobal.GetHostPackSet();
		if (hostPackSet != null)
		{
			int itemNum = hostPackSet.GetItemNum((uint)Item.BaseConf.refine_tool_id);
			if (itemNum < Item.BaseConf.refine_tool_num)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("SERVANT_REFINE_MATERIAL_LESS"));
				return;
			}
		}
		UEC2SCmd.RefineServant(Item.GetID());
	}

	public void RefineRe()
	{
		if (!(RightTabView != null) || RightTabView.CurSelectlIndex == 1)
		{
			if (AttackAttribute != null)
			{
				AttackAttribute.PlayEffect(RefineEffectPath);
			}
			if (DefenceAttribute != null)
			{
				DefenceAttribute.PlayEffect(RefineEffectPath);
			}
			if (HpAttribute != null)
			{
				HpAttribute.PlayEffect(RefineEffectPath);
			}
		}
	}

	public void UpdateView(bool resetRightTab = true)
	{
		if (Item == null || Item.BaseConf == null)
		{
			return;
		}
		if (BackBtn != null)
		{
			BackBtn.Show(mBackCallback != null);
		}
		SetItemContent();
		int curStoneCount = Item.GetCurStoneCount();
		int upgradeCostStoneCount = Item.GetUpgradeCostStoneCount();
		bool flag = curStoneCount >= upgradeCostStoneCount;
		StoneCountLabel.text = UIUtility.GetProgressText(curStoneCount, upgradeCostStoneCount);
		if (StoneProgressBar != null)
		{
			StoneProgressBar.value = (float)curStoneCount / (float)upgradeCostStoneCount;
		}
		AddStoneBtn.Show(!flag);
		if (Item.StarNum >= 5)
		{
			UpgradeBtn.SetEnable(false);
			UpgradeBtn.ShowSurroundEffect(false);
			if (TopGradeObj != null)
			{
				TopGradeObj.SetActive(true);
			}
			if (UnTopGradeObj != null)
			{
				UnTopGradeObj.SetActive(false);
			}
		}
		else
		{
			UpgradeBtn.SetEnable(true);
			UpgradeBtn.ShowSurroundEffect(Item.GetCurStoneCount() >= Item.GetUpgradeCostStoneCount());
			if (TopGradeObj != null)
			{
				TopGradeObj.SetActive(false);
			}
			if (UnTopGradeObj != null)
			{
				UnTopGradeObj.SetActive(true);
			}
		}
		UpgradeBtnLabel.text = UEGlobal.GetString((!Item.Actived) ? "SERVANT_INFO_BTN_ACTIVE" : "SERVANT_INFO_BTN_UPGRADE");
		ExpLabel.text = UIUtility.GetProgressText(Item.Exp, Item.GetMaxLevelExp());
		if (Item.GetMaxLevelExp() != 0)
		{
			ExpProgressBar.value = (float)Item.Exp / (float)Item.GetMaxLevelExp();
		}
		else
		{
			ExpProgressBar.value = 0f;
		}
		if (RightTabView != null)
		{
			if (resetRightTab)
			{
				RightTabView.Init(OnSelectRightTabCell);
				RightTabView.UpdateView(0);
			}
			else
			{
				RightTabView.ReselectCurCell();
			}
		}
		if (NextLevelCheckBox != null)
		{
			ShowComplex(NextLevelCheckBox.IsChecked());
		}
		List<UIDataServantItem> lstServantItem = UIDataUtil.GetLstServantItem();
		for (int i = 0; i < lstServantItem.Count; i++)
		{
			if (lstServantItem[i].tid == Item.BaseConf.id)
			{
				DescLabel.text = lstServantItem[i].desc;
			}
		}
		if (BaseHPLabel != null)
		{
			BaseHPLabel.text = Item.GetShowHP().ToString();
		}
		if (BaseAttackLabel != null)
		{
			BaseAttackLabel.text = Item.GetShowAttack().ToString();
		}
		if (BaseDefenceLabel != null)
		{
			BaseDefenceLabel.text = Item.GetShowDefence().ToString();
		}
		if (SkillView != null && UEGlobal.GetHostServant() != null)
		{
			mServantSkills = UEGlobal.GetHostServant().GetServantSkillList(Item.GetID());
			if (mServantSkills != null)
			{
				SkillView.Show();
				SkillView.Init(4, OnCreateSkillCell, OnSelectSkillCell);
				SkillView.UpdateView();
			}
			else
			{
				SkillView.Hide();
			}
		}
		if (Item != null && AddExpBtn != null)
		{
			AddExpBtn.SetGray(!Item.Actived);
		}
		if (StarView != null)
		{
			StarView.Init(5, OnCreateStarCell);
			StarView.UpdateView();
		}
		if (CurStarView != null)
		{
			CurStarView.Init(Item.GetShowStarNum(), null);
			CurStarView.UpdateView();
		}
		if (NextStarView != null)
		{
			if (Item.GetShowStarNum() < 5)
			{
				NextStarView.Show(true);
				NextStarView.Init(Item.GetShowStarNum() + 1, null);
				NextStarView.UpdateView();
			}
			else
			{
				NextStarView.Show(false);
			}
		}
		UpdateAttributeInfo();
	}

	private void OnCreateStarCell(DlgGridCell cell, int index)
	{
		if (!(cell != null))
		{
			return;
		}
		Transform cellComponent = cell.GetCellComponent<Transform>(0);
		UITweener component = cellComponent.GetComponent<UITweener>();
		if (cellComponent != null && component != null)
		{
			if (Item.Actived)
			{
				cellComponent.gameObject.SetActive(Item.GetShowStarNum() >= index);
				component.enabled = Item.GetShowStarNum() == index;
				component.ForceResetToEnd();
			}
			else
			{
				cellComponent.gameObject.SetActive(Item.GetShowStarNum() > index);
				component.enabled = Item.GetShowStarNum() > index;
				component.ForceResetToEnd();
			}
		}
	}

	private void OnCreateSkillCell(DlgGridCell cell, int index)
	{
		DlgServantSkillCell dlgServantSkillCell = cell as DlgServantSkillCell;
		if (dlgServantSkillCell != null)
		{
			if (index >= 0 && index < mServantSkills.Count)
			{
				dlgServantSkillCell.InitSkill(mServantSkills[index]);
			}
			else
			{
				dlgServantSkillCell.InitSkill(null);
			}
		}
	}

	private void OnSelectSkillCell(DlgGridCell cell, int index)
	{
		DlgServantSkillCell dlgServantSkillCell = cell as DlgServantSkillCell;
		if (dlgServantSkillCell != null && index >= 0 && index < mServantSkills.Count)
		{
			DlgServantSkillInfo dlgServantSkillInfo = UEGlobal.GetUIMan().OpenDialog<DlgServantSkillInfo>();
			if (dlgServantSkillInfo != null)
			{
				dlgServantSkillInfo.Init(mServantSkills[index]);
				dlgServantSkillInfo.AlignWith(cell);
			}
		}
	}

	private void OnCreateComplexCell(DlgGridCell cell, int index)
	{
	}

	private void OnSelectRightTabCell(DlgGridCell cell, int index)
	{
		if (SimpleRoot == null || ComplexRoot == null || PropRoot == null)
		{
			return;
		}
		switch (index)
		{
		case 0:
			SimpleRoot.Show(false);
			ComplexRoot.Show(false);
			PropRoot.Show(true);
			break;
		case 1:
			SimpleRoot.Show(false);
			ComplexRoot.Show(true);
			PropRoot.Show(false);
			break;
		case 2:
		{
			SimpleRoot.Show(true);
			ComplexRoot.Show(false);
			PropRoot.Show(false);
			DlgDemoNPC dialog = GetDialog<DlgDemoNPC>();
			if (!(dialog != null))
			{
				break;
			}
			List<UIDataServantItem> lstServantItem = UIDataUtil.GetLstServantItem();
			for (int i = 0; i < lstServantItem.Count; i++)
			{
				if (lstServantItem[i].tid == Item.BaseConf.id)
				{
					dialog.SetOffset(new Vector3(0f, lstServantItem[i].yOffset, 0f));
					break;
				}
			}
			if (UEGlobal.CanLoadUIModel(UEConfig.UIModelID.NPC_SERVANT_INFO))
			{
				dialog.LoadDemoNpc(Item.BaseConf.model_path);
				dialog.SetScale(Item.BaseConf.model_scale);
			}
			break;
		}
		}
	}

	private void SetItemContent()
	{
		if (Item != null && Item.BaseConf != null)
		{
			if (ServantCell != null)
			{
				ServantCell.Init(Item);
			}
			if (ExpLabel != null)
			{
				ExpLabel.text = Item.Exp.ToString();
			}
			if (LvLabel != null)
			{
				LvLabel.text = UIUtility.GetLevelText(Item.Level);
			}
			if (fightPowerLabel != null)
			{
				fightPowerLabel.text = Item.GetShowFightPower().ToString();
			}
			if (InBattleObj != null)
			{
				InBattleObj.SetActive(Item.IsSummoned());
			}
			if (InactivedObj != null)
			{
				InactivedObj.SetActive(!Item.Actived);
			}
		}
	}

	private void AddStoneBtnOnClick()
	{
		if (Item != null && Item.BaseConf != null)
		{
			UIUtility.ShowIvtrItemHover(Item.BaseConf.stone_id);
		}
	}

	private void StoneItemBtnOnClick()
	{
		if (Item != null && Item.BaseConf != null)
		{
			UIUtility.ShowIvtrItemHover(Item.BaseConf.stone_id);
		}
	}

	private void UpgradeBtnOnClick()
	{
		if (Item != null && Item.BaseConf != null)
		{
			if (Item.GetCurStoneCount() >= Item.GetUpgradeCostStoneCount())
			{
				UEC2SCmd.CmdServantUpgrade(Item.BaseConf.id);
				PlayEffect();
			}
			else if (Item.Actived)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("SERVANT_UPGRADE_ERROR"));
			}
			else
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("SERVANT_ACTIVE_ERRORE"));
			}
		}
	}

	private void AddExpBtnOnClick()
	{
		if (Item != null && Item.Actived)
		{
			UEGlobal.GetUIMan().OpenDialog<DlgServantExpStone>();
		}
		else
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("SERVANT_CANNOT_ADD_EXP"));
		}
	}

	private void PreviousBtnOnClick()
	{
		if (!ChooseNearServant(false))
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("SERVANT_NO_PREVIOUS"));
		}
	}

	private void NextBtnOnClick()
	{
		if (!ChooseNearServant(true))
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("SERVANT_NO_NEXT"));
		}
	}

	private bool ChooseNearServant(bool isNext)
	{
		UEHostServant hostServant = UEGlobal.GetHostServant();
		if (hostServant != null && Item != null && Item.BaseConf != null)
		{
			UEHostServant.ServantItem nearServant = hostServant.GetNearServant(Item.BaseConf.id, isNext);
			if (nearServant != null)
			{
				UpdateView(nearServant.BaseConf.id, false);
				return true;
			}
		}
		return false;
	}

	public void PlayEffect()
	{
		UEGlobal.AddUIEffect(EffectPath, EffectNode);
	}

	protected override void Tick()
	{
		base.Tick();
		if (Item != null && AddExpBtn != null)
		{
			AddExpBtn.ShowRedPoint(Item.CanShowUpgradeRedPoint());
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mServantSkills = null;
	}
}
