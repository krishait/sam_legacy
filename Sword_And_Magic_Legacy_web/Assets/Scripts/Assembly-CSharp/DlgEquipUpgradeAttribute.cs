using UEEngine;
using UnityEngine;

public class DlgEquipUpgradeAttribute
{
	public GameObject AttributeCon;

	public UILabel AttriBaseLabel;

	public UILabel AttriAddCurrLabel;

	public UILabel AttriNextLabel;

	public Vector3 nextLabelPos = default(Vector3);

	public IVTR_BASE_PROP _reinforceType = IVTR_BASE_PROP.COUNT;

	public bool _needTick;

	public int _tickLength;

	private float tickDelay = 0.5f;

	private float currentDelay;

	private int oldAttriNum1;

	private int oldAttriNum2;

	private int currenAttritNum1;

	private int currenAttritNum2;

	private string addStr = string.Empty;

	public void SetInfo(UEIvtrEquip equip, IVTR_BASE_PROP type, float ratio, float nextRatio)
	{
		if (equip == null)
		{
			return;
		}
		AttributeCon.SetActive(true);
		_reinforceType = type;
		if (type == IVTR_BASE_PROP.DMAGE && equip.IsWeapon())
		{
			addStr = UEGlobal.GetString("EQUIP_UPGRADE_ADD1");
		}
		else
		{
			addStr = UEGlobal.GetString("EQUIP_UPGRADE_ADD");
		}
		float reinforceRatioChanged = equip.EquipProp.reinforceRatioChanged;
		int reinforceAdd = 0;
		int upgradeAdd = 0;
		switch (type)
		{
		case IVTR_BASE_PROP.DEFENCE:
			equip.GetAddAttribute(equip.EquipProp.defence, reinforceRatioChanged, ratio, ref reinforceAdd, ref upgradeAdd);
			AttriBaseLabel.text = string.Format(UEGlobal.GetString("EQUIP_REINFORCE_DEFINE"), equip.EquipProp.defence + reinforceAdd);
			AttriAddCurrLabel.text = string.Format(addStr, UEMathUtil.Ceil(upgradeAdd));
			currenAttritNum1 = UEMathUtil.Ceil(upgradeAdd);
			equip.GetAddAttribute(equip.EquipProp.defence, reinforceRatioChanged, nextRatio, ref reinforceAdd, ref upgradeAdd);
			AttriNextLabel.text = string.Format(addStr, UEMathUtil.Ceil(upgradeAdd));
			break;
		case IVTR_BASE_PROP.HP:
			equip.GetAddAttribute(equip.EquipProp.hpAdded, reinforceRatioChanged, ratio, ref reinforceAdd, ref upgradeAdd);
			AttriBaseLabel.text = string.Format(UEGlobal.GetString("EQUIP_REINFORCE_HP"), equip.EquipProp.hpAdded + reinforceAdd);
			AttriAddCurrLabel.text = string.Format(addStr, UEMathUtil.Ceil(upgradeAdd));
			currenAttritNum1 = UEMathUtil.Ceil(upgradeAdd);
			equip.GetAddAttribute(equip.EquipProp.hpAdded, reinforceRatioChanged, nextRatio, ref reinforceAdd, ref upgradeAdd);
			AttriNextLabel.text = string.Format(addStr, UEMathUtil.Ceil(upgradeAdd));
			break;
		case IVTR_BASE_PROP.HIT:
			equip.GetAddAttribute(equip.EquipProp.hit, reinforceRatioChanged, ratio, ref reinforceAdd, ref upgradeAdd);
			AttriBaseLabel.text = string.Format(UEGlobal.GetString("EQUIP_REINFORCE_HIT"), equip.EquipProp.hit + reinforceAdd);
			AttriAddCurrLabel.text = string.Format(addStr, UEMathUtil.Ceil(upgradeAdd));
			currenAttritNum1 = UEMathUtil.Ceil(upgradeAdd);
			equip.GetAddAttribute(equip.EquipProp.hit, reinforceRatioChanged, nextRatio, ref reinforceAdd, ref upgradeAdd);
			AttriNextLabel.text = string.Format(addStr, UEMathUtil.Ceil(upgradeAdd));
			break;
		case IVTR_BASE_PROP.DODGE:
			equip.GetAddAttribute(equip.EquipProp.dodge, reinforceRatioChanged, ratio, ref reinforceAdd, ref upgradeAdd);
			AttriBaseLabel.text = string.Format(UEGlobal.GetString("EQUIP_REINFORCE_DODGE"), equip.EquipProp.dodge + reinforceAdd);
			AttriAddCurrLabel.text = string.Format(addStr, UEMathUtil.Ceil(upgradeAdd));
			currenAttritNum1 = UEMathUtil.Ceil(upgradeAdd);
			equip.GetAddAttribute(equip.EquipProp.dodge, reinforceRatioChanged, nextRatio, ref reinforceAdd, ref upgradeAdd);
			AttriNextLabel.text = string.Format(addStr, UEMathUtil.Ceil(upgradeAdd));
			break;
		case IVTR_BASE_PROP.DMAGE:
			if (equip.IsWeapon())
			{
				int reinforceAdd2 = 0;
				int reinforceAdd3 = 0;
				int upgradeAdd2 = 0;
				int upgradeAdd3 = 0;
				equip.GetAddAttribute(equip.EquipProp.damageMin, reinforceRatioChanged, ratio, ref reinforceAdd2, ref upgradeAdd2);
				equip.GetAddAttribute(equip.EquipProp.damageMax, reinforceRatioChanged, ratio, ref reinforceAdd3, ref upgradeAdd3);
				AttriBaseLabel.text = string.Format(UEGlobal.GetString("EQUIP_REINFORCE_ATTACK"), equip.EquipProp.damageMin + reinforceAdd2, equip.EquipProp.damageMax + reinforceAdd3);
				AttriAddCurrLabel.text = string.Format(addStr, upgradeAdd2, upgradeAdd3);
				currenAttritNum1 = reinforceAdd2;
				currenAttritNum2 = reinforceAdd3;
				equip.GetAddAttribute(equip.EquipProp.damageMin, reinforceRatioChanged, nextRatio, ref reinforceAdd2, ref upgradeAdd2);
				equip.GetAddAttribute(equip.EquipProp.damageMax, reinforceRatioChanged, nextRatio, ref reinforceAdd3, ref upgradeAdd3);
				AttriNextLabel.text = string.Format(addStr, upgradeAdd2, upgradeAdd3);
			}
			else
			{
				int reinforceAdd4 = 0;
				int upgradeAdd4 = 0;
				equip.GetAddAttribute(equip.EquipProp.damageAvg, reinforceRatioChanged, ratio, ref reinforceAdd4, ref upgradeAdd4);
				AttriBaseLabel.text = string.Format(UEGlobal.GetString("EQUIP_REINFORCE_ATTACK1"), equip.EquipProp.damageAvg + reinforceAdd4);
				AttriAddCurrLabel.text = string.Format(addStr, upgradeAdd4);
				currenAttritNum1 = reinforceAdd4;
				equip.GetAddAttribute(equip.EquipProp.damageAvg, reinforceRatioChanged, nextRatio, ref reinforceAdd4, ref upgradeAdd4);
				AttriNextLabel.text = string.Format(addStr, upgradeAdd4);
			}
			break;
		}
		if (nextRatio == 0f)
		{
			if (type == IVTR_BASE_PROP.DMAGE)
			{
				AttriNextLabel.text = string.Format(addStr, "--", "--");
			}
			else
			{
				AttriNextLabel.text = string.Format(addStr, "--");
			}
		}
	}

	public void SpecialSetNextAttri(int nextLv)
	{
		if (AttriNextLabel != null)
		{
			AttriNextLabel.text = string.Format(UEGlobal.GetString("EQUIP_UPGRADE_MAX"), nextLv.ToString());
		}
	}

	public void AddReinforceNum(UEIvtrEquip.ENHANCE_PROPERTY equipProp, float ratio)
	{
		oldAttriNum1 = currenAttritNum1;
		oldAttriNum2 = currenAttritNum2;
		switch (_reinforceType)
		{
		case IVTR_BASE_PROP.DEFENCE:
			currenAttritNum1 = UEMathUtil.Ceil((float)equipProp.defence * ratio);
			break;
		case IVTR_BASE_PROP.HP:
			currenAttritNum1 = UEMathUtil.Ceil((float)equipProp.hpAdded * ratio);
			break;
		case IVTR_BASE_PROP.HIT:
			currenAttritNum1 = UEMathUtil.Ceil((float)equipProp.hit * ratio);
			break;
		case IVTR_BASE_PROP.DODGE:
			currenAttritNum1 = UEMathUtil.Ceil((float)equipProp.dodge * ratio);
			break;
		case IVTR_BASE_PROP.DMAGE:
			currenAttritNum1 = UEMathUtil.Ceil((float)equipProp.damageMin * ratio);
			currenAttritNum2 = UEMathUtil.Ceil((float)equipProp.damageMax * ratio);
			break;
		}
		_tickLength = (currenAttritNum1 - oldAttriNum1) / 20;
		if (_tickLength == 0)
		{
			_tickLength = 1;
		}
		currentDelay = 0f;
	}

	public void Tick()
	{
		if (currentDelay < tickDelay)
		{
			currentDelay += Time.deltaTime;
		}
		else if (_reinforceType == IVTR_BASE_PROP.DMAGE)
		{
			if (oldAttriNum1 == currenAttritNum1 && oldAttriNum2 == currenAttritNum2)
			{
				_needTick = false;
				return;
			}
			if (oldAttriNum1 < currenAttritNum1)
			{
				oldAttriNum1 += _tickLength;
			}
			if (oldAttriNum2 < currenAttritNum2)
			{
				oldAttriNum2 += _tickLength;
			}
			if (oldAttriNum1 > currenAttritNum1)
			{
				oldAttriNum1 = currenAttritNum1;
			}
			if (oldAttriNum2 > currenAttritNum2)
			{
				oldAttriNum2 = currenAttritNum2;
			}
			AttriAddCurrLabel.text = string.Format(addStr, oldAttriNum1, oldAttriNum2);
		}
		else if (oldAttriNum1 == currenAttritNum1)
		{
			_needTick = false;
		}
		else
		{
			if (oldAttriNum1 < currenAttritNum1)
			{
				oldAttriNum1 += _tickLength;
			}
			if (oldAttriNum1 > currenAttritNum1)
			{
				oldAttriNum1 = currenAttritNum1;
			}
			AttriAddCurrLabel.text = string.Format(addStr, oldAttriNum1);
		}
	}

	public void ResetAttriNextLabel()
	{
		AttriNextLabel.transform.localPosition = nextLabelPos;
		AttriNextLabel.alpha = 1f;
	}
}
