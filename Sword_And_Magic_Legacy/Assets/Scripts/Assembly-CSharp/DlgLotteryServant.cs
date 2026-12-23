using System.Collections.Generic;
using UENPCDef;
using UnityEngine;

public class DlgLotteryServant : DlgPanel
{
	public DlgButton EndBtn;

	public UILabel NameLabel;

	public UILabel PowerLabel;

	public UILabel PowerLvLabel;

	public UILabel MaxPowerLabel;

	public UILabel MaxPowerLvLabel;

	public UILabel HpLabel;

	public UILabel HpLvLabel;

	public UILabel MaxHpLabel;

	public UILabel MaxHPLvLabel;

	public UILabel AttackLabel;

	public UILabel AttackLvLabel;

	public UILabel MaxAttackLabel;

	public UILabel MaxAttackLvLabel;

	public UILabel DefenseLable;

	public UILabel DefenseLvLabel;

	public UILabel MaxDefenseLabel;

	public UILabel MaxDefenseLvLabel;

	public DlgServantSkillCell[] SkillCells;

	public UISprite[] Stars;

	public UILabel DescLabel;

	public TweenPosition ModelTweenPostion;

	public TweenScale ModelTweenScale;

	public GameObject ModelRoot;

	public DlgButton ServantBtn;

	public Vector3 ModelPos = new Vector3(1024f, 831f, 0f);

	public Vector3 ModelBeginPos = new Vector3(780f, 1100f, 0f);

	public int SpaceX = 124;

	public int SpaceY = 124;

	public Vector3 ModelSinglePos = new Vector3(1025f, 1020f, 0f);

	private UEHostServant.ServantItem mServant;

	private UEGSS2CLuckyDrawResult.Item mItem;

	private int mCount;

	public override void OnInit()
	{
		base.OnInit();
		if (EndBtn != null)
		{
			EndBtn.SetOnClickCallback(OnBtnClick);
		}
		if (ServantBtn != null)
		{
			ServantBtn.SetOnClickCallback(OnServantClick);
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		if (ModelRoot != null && ModelTweenScale != null)
		{
			ModelRoot.transform.localScale = new Vector3(1f, 1f, 1f);
		}
		UpdateView();
		if (ModelTweenPostion != null && mServant != null)
		{
			ModelTweenPostion.from = GetTweenPosVec();
			ModelTweenPostion.to = ModelPos;
			ModelTweenPostion.ResetToBeginning();
			ModelTweenPostion.PlayForward();
		}
		if (ModelTweenScale != null && mServant != null)
		{
			ModelTweenScale.from = new Vector3(10f, 10f, 10f);
			ModelTweenScale.to = new Vector3(mServant.BaseConf.model_scale, mServant.BaseConf.model_scale, mServant.BaseConf.model_scale);
			ModelTweenScale.ResetToBeginning();
			ModelTweenScale.PlayForward();
		}
	}

	private Vector3 GetTweenPosVec()
	{
		int itemIndex = UEGlobal.GetLottery().GetItemIndex(mItem);
		if (UEGlobal.GetLottery().ResultItems != null && UEGlobal.GetLottery().ResultItems.Length > 1 && itemIndex != -1)
		{
			Vector3 modelBeginPos = ModelBeginPos;
			modelBeginPos.x += itemIndex % 5 * SpaceX;
			modelBeginPos.y -= itemIndex / 5 * SpaceY;
			return modelBeginPos;
		}
		return ModelSinglePos;
	}

	private void UpdateView()
	{
		if (UEGlobal.GetLottery().WaitShowServant.Count > 0)
		{
			mServant = UEGlobal.GetLottery().WaitShowServant[0].Servant;
			mCount = UEGlobal.GetLottery().WaitShowServant[0].Count;
			mItem = UEGlobal.GetLottery().WaitShowServant[0].Item;
			UEGlobal.GetLottery().WaitShowServant.RemoveAt(0);
			DlgDemoNPC dialog = UEGlobal.GetUIMan().GetDialog<DlgDemoNPC>();
			if (dialog != null && UEGlobal.CanLoadUIModel(UEConfig.UIModelID.NPC_SERVANT_LOTTERY))
			{
				dialog.LoadDemoNpc(mServant.BaseConf.model_path);
				dialog.SetScale(mServant.BaseConf.model_scale);
				dialog.SetDefaultAction(NPC_ACTION.ACT_FIGHT_STAND);
			}
			UpdataPrfo();
		}
		else
		{
			Close();
		}
	}

	private void UpdataPrfo()
	{
		if (mServant == null)
		{
			return;
		}
		if (NameLabel != null)
		{
			NameLabel.text = mServant.GetName();
		}
		if (PowerLabel != null)
		{
			PowerLabel.text = GetPower(1).ToString();
		}
		if (PowerLvLabel != null)
		{
			PowerLvLabel.text = GetCurLevelStr();
		}
		if (MaxPowerLabel != null)
		{
			MaxPowerLabel.text = GetPower(GetMaxLevel()).ToString();
		}
		if (MaxPowerLvLabel != null)
		{
			MaxPowerLvLabel.text = GetMaxLevelStr();
		}
		if (HpLabel != null)
		{
			HpLabel.text = GetHp(1).ToString();
		}
		if (HpLvLabel != null)
		{
			HpLvLabel.text = GetCurLevelStr();
		}
		if (MaxHpLabel != null)
		{
			MaxHpLabel.text = GetHp(GetMaxLevel()).ToString();
		}
		if (MaxHPLvLabel != null)
		{
			MaxHPLvLabel.text = GetMaxLevelStr();
		}
		if (AttackLabel != null)
		{
			AttackLabel.text = GetAttack(1).ToString();
		}
		if (AttackLvLabel != null)
		{
			AttackLvLabel.text = GetCurLevelStr();
		}
		if (MaxAttackLabel != null)
		{
			MaxAttackLabel.text = GetAttack(GetMaxLevel()).ToString();
		}
		if (MaxAttackLvLabel != null)
		{
			MaxAttackLvLabel.text = GetMaxLevelStr();
		}
		if (DefenseLable != null)
		{
			DefenseLable.text = GetDefense(1).ToString();
		}
		if (DefenseLvLabel != null)
		{
			DefenseLvLabel.text = GetCurLevelStr();
		}
		if (MaxDefenseLabel != null)
		{
			MaxDefenseLabel.text = GetDefense(GetMaxLevel()).ToString();
		}
		if (MaxDefenseLvLabel != null)
		{
			MaxDefenseLvLabel.text = GetMaxLevelStr();
		}
		if (SkillCells != null && UEGlobal.GetHostServant() != null)
		{
			List<UEHostServant.SERVANT_SKILL> servantSkillList = UEGlobal.GetHostServant().GetServantSkillList(mServant.GetID());
			for (int i = 0; i < SkillCells.Length; i++)
			{
				if (!(SkillCells[i] == null))
				{
					if (servantSkillList != null && i < servantSkillList.Count)
					{
						SkillCells[i].Show(true);
						SkillCells[i].InitSkill(servantSkillList[i]);
					}
					else
					{
						SkillCells[i].Show(false);
					}
				}
			}
		}
		if (Stars != null)
		{
			for (int j = 0; j < Stars.Length; j++)
			{
				if (Stars[j] != null)
				{
					Stars[j].gameObject.SetActive(false);
				}
			}
			switch (mServant.BaseConf.init_star)
			{
			case 1:
				ShowStars(0);
				break;
			case 2:
				ShowStars(5);
				ShowStars(6);
				break;
			case 3:
				ShowStars(0);
				ShowStars(1);
				ShowStars(2);
				break;
			case 4:
				ShowStars(5);
				ShowStars(6);
				ShowStars(7);
				ShowStars(8);
				break;
			case 5:
				ShowStars(0);
				ShowStars(1);
				ShowStars(2);
				ShowStars(3);
				ShowStars(4);
				ShowStars(5);
				break;
			}
		}
		if (DescLabel != null)
		{
			if (mCount > 0)
			{
				DescLabel.text = string.Format(UEGlobal.GetString("LOTTERY_SERVANT_DESC"), mServant.GetName(), mCount.ToString());
			}
			else
			{
				DescLabel.text = string.Empty;
			}
		}
	}

	private void ShowStars(int index)
	{
		if (index < Stars.Length && Stars[index] != null)
		{
			Stars[index].gameObject.SetActive(true);
		}
	}

	private void OnBtnClick()
	{
		UpdateView();
	}

	private void OnServantClick()
	{
		UpdateView();
	}

	public override void OnHide()
	{
		base.OnHide();
		DlgLotteryResult dialog = UEGlobal.GetUIMan().GetDialog<DlgLotteryResult>();
		if (dialog != null && dialog.IsShow())
		{
			dialog.ShowServant(false);
		}
	}

	private string GetCurLevelStr()
	{
		return "Lv.1";
	}

	private string GetMaxLevelStr()
	{
		return "Lv." + GetMaxLevel();
	}

	private int GetMaxLevel()
	{
		return UEGlobal.GetPlayerMaxLevelLimit();
	}

	private int GetAttack(int lv)
	{
		return UEServantUitl.GetServantItemProp(mServant.BaseConf.init_attack, UEServantUitl.DefaultRateFactor, mServant.BaseConf.attack_grow, lv, mServant.BaseConf.init_star);
	}

	private int GetDefense(int lv)
	{
		return UEServantUitl.GetServantItemProp(mServant.BaseConf.init_defense, UEServantUitl.DefaultRateFactor, mServant.BaseConf.defense_grow, lv, mServant.BaseConf.init_star);
	}

	private int GetHp(int lv)
	{
		return UEServantUitl.GetServantItemProp(mServant.BaseConf.init_hp, UEServantUitl.DefaultRateFactor, mServant.BaseConf.hp_grow, lv, mServant.BaseConf.init_star);
	}

	private int GetSkillPower()
	{
		int num = 0;
		List<UEHostServant.SERVANT_SKILL> servantSkillList = UEGlobal.GetHostServant().GetServantSkillList(mServant.GetID());
		for (int i = 0; i < servantSkillList.Count; i++)
		{
			num += servantSkillList[i].GetFightPower(mServant.BaseConf.init_star);
		}
		return num;
	}

	private int GetPower(int lv)
	{
		int num = 0;
		int num2 = (int)((float)GetAttack(lv) * 5f + (float)GetDefense(lv) * 15f + (float)GetHp(lv) * 0.3f);
		int skillPower = GetSkillPower();
		return num2 + skillPower;
	}

	protected override void OnClickOuterArea()
	{
		UpdateView();
	}

	public override void Close()
	{
		UELottery lottery = UEGlobal.GetLottery();
		if (lottery != null)
		{
			lottery.WaitShowServant.Clear();
		}
		if (ModelTweenPostion != null && mServant != null)
		{
			ModelTweenPostion.to = GetTweenPosVec();
			ModelTweenPostion.from = ModelPos;
			ModelTweenPostion.ResetToBeginning();
			ModelTweenPostion.PlayForward();
		}
		if (ModelTweenScale != null && mServant != null)
		{
			ModelTweenScale.to = new Vector3(10f, 10f, 10f);
			ModelTweenScale.from = new Vector3(mServant.BaseConf.model_scale, mServant.BaseConf.model_scale, mServant.BaseConf.model_scale);
			ModelTweenScale.AddOnFinished(TweenClose);
			ModelTweenScale.ResetToBeginning();
			ModelTweenScale.PlayForward();
		}
		if (mServant == null)
		{
			base.Close();
		}
	}

	private void TweenClose()
	{
		base.Close();
		DlgDemoNPC dialog = UEGlobal.GetUIMan().GetDialog<DlgDemoNPC>();
		if (dialog != null)
		{
			dialog.Release();
		}
	}
}
