using UEEngine;
using UnityEngine;

public class DlgEquipReinforceAttribute
{
	public GameObject _attributeCon;

	public UILabel _attriBaseLabel;

	public UILabel _attriAddCurrLabel;

	public UILabel _attriNextLabel;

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
		_attributeCon.SetActive(true);
		_reinforceType = type;
		if (type == IVTR_BASE_PROP.DMAGE && equip.IsWeapon())
		{
			addStr = UEGlobal.GetString("EQUIP_REINFORCE_ADD1");
		}
		else
		{
			addStr = UEGlobal.GetString("EQUIP_REINFORCE_ADD");
		}
		float upgradeRatio = equip.GetUpgradeRatio(equip.DynaData.upgrade_level);
		int reinforceAdd = 0;
		int upgradeAdd = 0;
		switch (type)
		{
		case IVTR_BASE_PROP.DEFENCE:
			equip.GetAddAttribute(equip.EquipProp.defence, ratio, upgradeRatio, ref reinforceAdd, ref upgradeAdd);
			_attriBaseLabel.text = string.Format(UEGlobal.GetString("EQUIP_REINFORCE_DEFINE"), equip.EquipProp.defence + upgradeAdd);
			_attriAddCurrLabel.text = string.Format(addStr, UEMathUtil.Ceil(reinforceAdd));
			currenAttritNum1 = UEMathUtil.Ceil(reinforceAdd);
			equip.GetAddAttribute(equip.EquipProp.defence, nextRatio, upgradeRatio, ref reinforceAdd, ref upgradeAdd);
			_attriNextLabel.text = string.Format(addStr, UEMathUtil.Ceil(reinforceAdd));
			break;
		case IVTR_BASE_PROP.HP:
			equip.GetAddAttribute(equip.EquipProp.hpAdded, ratio, upgradeRatio, ref reinforceAdd, ref upgradeAdd);
			_attriBaseLabel.text = string.Format(UEGlobal.GetString("EQUIP_REINFORCE_HP"), equip.EquipProp.hpAdded + upgradeAdd);
			_attriAddCurrLabel.text = string.Format(addStr, UEMathUtil.Ceil(reinforceAdd));
			currenAttritNum1 = UEMathUtil.Ceil(reinforceAdd);
			equip.GetAddAttribute(equip.EquipProp.hpAdded, nextRatio, upgradeRatio, ref reinforceAdd, ref upgradeAdd);
			_attriNextLabel.text = string.Format(addStr, UEMathUtil.Ceil(reinforceAdd));
			break;
		case IVTR_BASE_PROP.HIT:
			equip.GetAddAttribute(equip.EquipProp.hit, ratio, upgradeRatio, ref reinforceAdd, ref upgradeAdd);
			_attriBaseLabel.text = string.Format(UEGlobal.GetString("EQUIP_REINFORCE_HIT"), equip.EquipProp.hit + upgradeAdd);
			_attriAddCurrLabel.text = string.Format(addStr, UEMathUtil.Ceil(reinforceAdd));
			currenAttritNum1 = UEMathUtil.Ceil(reinforceAdd);
			equip.GetAddAttribute(equip.EquipProp.hit, nextRatio, upgradeRatio, ref reinforceAdd, ref upgradeAdd);
			_attriNextLabel.text = string.Format(addStr, UEMathUtil.Ceil(reinforceAdd));
			break;
		case IVTR_BASE_PROP.DODGE:
			equip.GetAddAttribute(equip.EquipProp.dodge, ratio, upgradeRatio, ref reinforceAdd, ref upgradeAdd);
			_attriBaseLabel.text = string.Format(UEGlobal.GetString("EQUIP_REINFORCE_DODGE"), equip.EquipProp.dodge + upgradeAdd);
			_attriAddCurrLabel.text = string.Format(addStr, UEMathUtil.Ceil(reinforceAdd));
			currenAttritNum1 = UEMathUtil.Ceil(reinforceAdd);
			equip.GetAddAttribute(equip.EquipProp.dodge, nextRatio, upgradeRatio, ref reinforceAdd, ref upgradeAdd);
			_attriNextLabel.text = string.Format(addStr, UEMathUtil.Ceil(reinforceAdd));
			break;
		case IVTR_BASE_PROP.DMAGE:
			if (equip.IsWeapon())
			{
				int reinforceAdd2 = 0;
				int reinforceAdd3 = 0;
				int upgradeAdd2 = 0;
				int upgradeAdd3 = 0;
				equip.GetAddAttribute(equip.EquipProp.damageMin, ratio, upgradeRatio, ref reinforceAdd2, ref upgradeAdd2);
				equip.GetAddAttribute(equip.EquipProp.damageMax, ratio, upgradeRatio, ref reinforceAdd3, ref upgradeAdd3);
				_attriBaseLabel.text = string.Format(UEGlobal.GetString("EQUIP_REINFORCE_ATTACK"), equip.EquipProp.damageMin + upgradeAdd2, equip.EquipProp.damageMax + upgradeAdd3);
				_attriAddCurrLabel.text = string.Format(addStr, reinforceAdd2, reinforceAdd3);
				currenAttritNum1 = upgradeAdd2;
				currenAttritNum2 = upgradeAdd3;
				equip.GetAddAttribute(equip.EquipProp.damageMin, nextRatio, upgradeRatio, ref reinforceAdd2, ref upgradeAdd2);
				equip.GetAddAttribute(equip.EquipProp.damageMax, nextRatio, upgradeRatio, ref reinforceAdd3, ref upgradeAdd3);
				_attriNextLabel.text = string.Format(addStr, reinforceAdd2, reinforceAdd3);
			}
			else
			{
				int reinforceAdd4 = 0;
				int upgradeAdd4 = 0;
				equip.GetAddAttribute(equip.EquipProp.damageAvg, ratio, upgradeRatio, ref reinforceAdd4, ref upgradeAdd4);
				_attriBaseLabel.text = string.Format(UEGlobal.GetString("EQUIP_REINFORCE_ATTACK1"), equip.EquipProp.damageAvg + upgradeAdd4);
				_attriAddCurrLabel.text = string.Format(addStr, reinforceAdd4);
				currenAttritNum1 = upgradeAdd4;
				equip.GetAddAttribute(equip.EquipProp.damageAvg, nextRatio, upgradeRatio, ref reinforceAdd4, ref upgradeAdd4);
				_attriNextLabel.text = string.Format(addStr, reinforceAdd4);
			}
			break;
		}
		if (nextRatio == 0f)
		{
			if (type == IVTR_BASE_PROP.DMAGE)
			{
				_attriNextLabel.text = string.Format(addStr, "--", "--");
			}
			else
			{
				_attriNextLabel.text = string.Format(addStr, "--");
			}
		}
	}

	public void AddReinforceNum(UEIvtrEquip equip, float ratio)
	{
		oldAttriNum1 = currenAttritNum1;
		oldAttriNum2 = currenAttritNum2;
		float upgradeRatio = equip.GetUpgradeRatio(equip.DynaData.upgrade_level);
		int upgradeAdd = 0;
		int upgradeAdd2 = 0;
		switch (_reinforceType)
		{
		case IVTR_BASE_PROP.DEFENCE:
			equip.GetAddAttribute(equip.EquipProp.defence, ratio, upgradeRatio, ref currenAttritNum1, ref upgradeAdd);
			break;
		case IVTR_BASE_PROP.HP:
			equip.GetAddAttribute(equip.EquipProp.hpAdded, ratio, upgradeRatio, ref currenAttritNum1, ref upgradeAdd);
			break;
		case IVTR_BASE_PROP.HIT:
			equip.GetAddAttribute(equip.EquipProp.hit, ratio, upgradeRatio, ref currenAttritNum1, ref upgradeAdd);
			break;
		case IVTR_BASE_PROP.DODGE:
			equip.GetAddAttribute(equip.EquipProp.dodge, ratio, upgradeRatio, ref currenAttritNum1, ref upgradeAdd);
			break;
		case IVTR_BASE_PROP.DMAGE:
			if (equip.IsWeapon())
			{
				equip.GetAddAttribute(equip.EquipProp.damageMin, ratio, upgradeRatio, ref currenAttritNum1, ref upgradeAdd);
				equip.GetAddAttribute(equip.EquipProp.damageMax, ratio, upgradeRatio, ref currenAttritNum2, ref upgradeAdd2);
			}
			else
			{
				equip.GetAddAttribute(equip.EquipProp.damageAvg, ratio, upgradeRatio, ref currenAttritNum1, ref upgradeAdd);
			}
			break;
		}
		_tickLength = (currenAttritNum1 - oldAttriNum1) / 20;
		if (_tickLength == 0)
		{
			_tickLength = 1;
		}
		currentDelay = 0f;
	}

	public void SetNextAttribute(UEIvtrEquip equip, float nextRatio)
	{
		if (nextRatio == 0f)
		{
			if (_reinforceType == IVTR_BASE_PROP.DMAGE)
			{
				_attriNextLabel.text = string.Format(addStr, "--", "--");
			}
			else
			{
				_attriNextLabel.text = string.Format(addStr, "--");
			}
			return;
		}
		float upgradeRatio = equip.GetUpgradeRatio(equip.DynaData.upgrade_level);
		int reinforceAdd = 0;
		int reinforceAdd2 = 1;
		int upgradeAdd = 0;
		int upgradeAdd2 = 0;
		switch (_reinforceType)
		{
		case IVTR_BASE_PROP.DEFENCE:
			equip.GetAddAttribute(equip.EquipProp.defence, nextRatio, upgradeRatio, ref reinforceAdd, ref upgradeAdd);
			_attriNextLabel.text = string.Format(addStr, UEMathUtil.Ceil(reinforceAdd));
			break;
		case IVTR_BASE_PROP.HP:
			equip.GetAddAttribute(equip.EquipProp.hpAdded, nextRatio, upgradeRatio, ref reinforceAdd, ref upgradeAdd);
			_attriNextLabel.text = string.Format(addStr, UEMathUtil.Ceil(reinforceAdd));
			break;
		case IVTR_BASE_PROP.HIT:
			equip.GetAddAttribute(equip.EquipProp.hit, nextRatio, upgradeRatio, ref reinforceAdd, ref upgradeAdd);
			_attriNextLabel.text = string.Format(addStr, UEMathUtil.Ceil(reinforceAdd));
			break;
		case IVTR_BASE_PROP.DODGE:
			equip.GetAddAttribute(equip.EquipProp.dodge, nextRatio, upgradeRatio, ref reinforceAdd, ref upgradeAdd);
			_attriNextLabel.text = string.Format(addStr, UEMathUtil.Ceil(reinforceAdd));
			break;
		case IVTR_BASE_PROP.DMAGE:
			if (equip.IsWeapon())
			{
				equip.GetAddAttribute(equip.EquipProp.damageMin, nextRatio, upgradeRatio, ref reinforceAdd, ref upgradeAdd);
				equip.GetAddAttribute(equip.EquipProp.damageMax, nextRatio, upgradeRatio, ref reinforceAdd2, ref upgradeAdd2);
				_attriNextLabel.text = string.Format(addStr, reinforceAdd, reinforceAdd2);
			}
			else
			{
				equip.GetAddAttribute(equip.EquipProp.damageAvg, nextRatio, upgradeRatio, ref reinforceAdd, ref upgradeAdd);
				_attriNextLabel.text = string.Format(addStr, UEMathUtil.Ceil(reinforceAdd));
			}
			break;
		}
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
			_attriAddCurrLabel.text = string.Format(addStr, oldAttriNum1, oldAttriNum2);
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
			_attriAddCurrLabel.text = string.Format(addStr, oldAttriNum1);
		}
	}

	public void ResetAttriNextLabel()
	{
		_attriNextLabel.transform.localPosition = nextLabelPos;
		_attriNextLabel.alpha = 1f;
	}
}
