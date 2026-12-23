using System.Collections.Generic;
using UnityEngine;

public class DlgVisionBuffCell : DlgGridCell
{
	public UILabel BuffNameLabel;

	public UILabel BuffDesLabel;

	public UILabel BuffCostLabel;

	public GameObject BuffLevel_Node;

	public UILabel BuffLevelLabel;

	public UISprite BuffCoinIcon;

	public UISprite BuffDiamondIcon;

	public GameObject BuffBGAlways;

	public UISprite BuffIcon;

	public GameObject BG;

	public DlgButton BuffBuyBtn;

	private int cellindex;

	private DlgGridViewBase.DelegateCellEvent btncallback;

	public bool isCumulative;

	public int bufflevel;

	public bool ishavebuff;

	public override void OnInit()
	{
		base.OnInit();
		if (BuffCoinIcon != null)
		{
			BuffCoinIcon.gameObject.SetActive(true);
		}
		if (BuffDiamondIcon != null)
		{
			BuffDiamondIcon.gameObject.SetActive(false);
		}
		if (BG != null)
		{
			BG.SetActive(true);
		}
	}

	public void SetData(DlgVision3V3Buff.BuffCostInfo buffcost, int index, DlgGridViewBase.DelegateCellEvent callback)
	{
		btncallback = callback;
		cellindex = index;
		if (BuffBuyBtn != null)
		{
			BuffBuyBtn.SetOnClickCallback(BtnOnClickCallBack);
		}
		SkillExpTypes.SKILL_BUFF buff = UEGlobal.GetSkillMan().GetBuff((uint)buffcost.buffid);
		if (buff != null)
		{
			isCumulative = buffcost.isCumulative;
			SetBuff(buff);
			SetBuffCost(buffcost.buffcost);
		}
	}

	private void BtnOnClickCallBack()
	{
		if (btncallback != null)
		{
			btncallback(this, cellindex);
		}
	}

	private void SetBuff(SkillExpTypes.SKILL_BUFF buff)
	{
		string text = null;
		string text2 = null;
		if (buff == null)
		{
			return;
		}
		text = UEGlobal.GetDataMan().GetSkillTextByID((uint)buff.buffdes);
		text2 = UEGlobal.GetDataMan().GetSkillTextByID(buff.takeEffectDes);
		if (BuffIcon != null)
		{
			string iconName = UIUtility.GetIconName((uint)UEBloodArenaMan.GetBuffSpecailIconId((int)buff.id));
			UEUITools.SetSpriteName(BuffIcon, iconName);
		}
		List<BuffInfo> lstBuffInfo = UEGlobal.GetHostPlayer().LstBuffInfo;
		bufflevel = 0;
		ishavebuff = false;
		if (lstBuffInfo != null)
		{
			for (int i = 0; i < lstBuffInfo.Count; i++)
			{
				if (lstBuffInfo[i] != null && lstBuffInfo[i].id == buff.id)
				{
					ishavebuff = true;
					bufflevel = lstBuffInfo[i].level;
					break;
				}
			}
		}
		if (!ishavebuff)
		{
			if (BuffLevel_Node != null)
			{
				BuffLevel_Node.gameObject.SetActive(false);
			}
		}
		else if (bufflevel == 0)
		{
			if (BuffLevel_Node != null)
			{
				BuffLevel_Node.gameObject.SetActive(false);
			}
		}
		else
		{
			if (BuffLevel_Node != null)
			{
				BuffLevel_Node.gameObject.SetActive(true);
			}
			if (BuffLevelLabel != null)
			{
				BuffLevelLabel.text = bufflevel.ToString();
			}
		}
		if (BuffNameLabel != null)
		{
			BuffNameLabel.text = text2;
		}
		if (BuffDesLabel != null)
		{
			BuffDesLabel.text = text;
		}
		if (!isCumulative)
		{
			if (BuffBGAlways != null)
			{
				BuffBGAlways.SetActive(false);
			}
		}
		else if (BuffBGAlways != null)
		{
			BuffBGAlways.SetActive(true);
		}
	}

	private void SetBuffCost(int amount)
	{
		if (BuffCostLabel != null)
		{
			if (amount >= 0)
			{
				BuffCostLabel.text = amount.ToString();
			}
			else
			{
				BuffCostLabel.text = "0";
			}
		}
	}

	public void SetBuyButtonActive(bool isActive)
	{
		if (BuffBuyBtn != null)
		{
			BuffBuyBtn.gameObject.SetActive(isActive);
		}
	}
}
