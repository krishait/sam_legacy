using System.Collections.Generic;
using System.Text;
using UEEngine;
using UnityEngine;

public class DlgEquipHoverMsg : DlgChild
{
	public DlgInventoryItem _inventoryItem;

	public UILabel _name;

	public UILabel _fightValue;

	public UILabel _prof;

	public UILabel _lv;

	public Transform Content;

	public Transform ReinforceCon;

	public UILabel[] _baseProps;

	public UILabel _reinforceLv;

	public Transform AdvanceCon;

	public UILabel AdvanceLv;

	public UILabel AdvanceProps;

	public Transform AddonCon;

	public UILabel AddonProps;

	public Transform GemCon;

	public DlgInventoryItem[] GemItems;

	public UILabel[] GemProps;

	public UILabel[] GemPropValue;

	public GameObject[] GemLocks;

	public Transform SoulCon;

	public UILabel SoulReinforceLv;

	public DlgEquipSoulItem SoulItem;

	public UILabel SoulBaseProp;

	public UILabel SoulAddonProps;

	public DlgFitContentScrollView ScrollView;

	public DlgFitContentScrollCell FitCell;

	public GameObject ToBottomTip;

	private UEIvtrEquip mCurEquip;

	private float LocalPos;

	private float mInterval = 10f;

	private float mAdvanceGem;

	private UECounter mCounter;

	public override void OnInit()
	{
		base.OnInit();
		mCounter = new UECounter();
		mCounter.period = 100u;
	}

	public void Init(UEIvtrEquip curEquip, UIDataIvtrItem itemData)
	{
		mAdvanceGem = 0f;
		mCurEquip = curEquip;
		UpdateTitle();
		UpdateReinforce();
		UpdateAdvance();
		UpdateAddon();
		UpdateGem();
		UpdateSoul();
		List<DlgGridCell> list = new List<DlgGridCell>();
		if (FitCell != null)
		{
			list.Add(FitCell);
		}
		if (ScrollView != null && FitCell != null)
		{
			ScrollView.Init(list);
			ScrollView.UpdateView();
		}
	}

	private void UpdateTitle()
	{
		if (_inventoryItem != null)
		{
			_inventoryItem.SetItem(mCurEquip);
		}
		if (_fightValue != null)
		{
			_fightValue.text = string.Format(UEGlobal.GetString("EQUIP_PROP_FIGHT_POWER"), mCurEquip.GetFinalFightPower(false));
		}
		if (_prof != null)
		{
			_prof.text = mCurEquip.GetProfReqDesc();
		}
		if (_lv != null)
		{
			_lv.text = mCurEquip.GetLevelRequirement().ToString();
			_lv.color = ((UEGlobal.GetHostPlayer().Level < mCurEquip.GetLevelRequirement()) ? Color.red : Color.white);
		}
	}

	private void UpdateReinforce()
	{
		if (_baseProps != null)
		{
			List<string> basePropDesc = mCurEquip.GetBasePropDesc();
			for (int i = 0; i < _baseProps.Length; i++)
			{
				if (basePropDesc != null && basePropDesc.Count > 0 && i < basePropDesc.Count)
				{
					_baseProps[i].gameObject.SetActive(true);
					_baseProps[i].text = basePropDesc[i];
				}
				else
				{
					_baseProps[i].gameObject.SetActive(false);
				}
			}
		}
		if (_reinforceLv != null)
		{
			_reinforceLv.text = string.Format(UEGlobal.GetString("EQUIP_PROP_REINFORCE_LV"), mCurEquip.EquipProp.reinforceLv);
		}
		Bounds bounds = NGUIMath.CalculateRelativeWidgetBounds(Content, ReinforceCon, false);
		LocalPos = bounds.center.y - bounds.extents.y - mInterval;
	}

	private void UpdateAdvance()
	{
		bool flag = false;
		UEIvtrEquipAdvance equipAdvanceInfo = mCurEquip.GetEquipAdvanceInfo();
		if (equipAdvanceInfo != null && equipAdvanceInfo.CanEquipAdvance() && equipAdvanceInfo.IsEquipAdvanced())
		{
			flag = true;
		}
		if (AdvanceCon != null)
		{
			AdvanceCon.gameObject.SetActive(flag);
		}
		if (equipAdvanceInfo == null || AdvanceCon == null || !flag)
		{
			return;
		}
		if (AdvanceLv != null)
		{
			AdvanceLv.text = string.Format(UEGlobal.GetString("EQUIP_PROP_ADVANCE_LV"), equipAdvanceInfo.GetCurrentEquipAdvanceLevel());
		}
		if (AdvanceProps != null)
		{
			List<string> list = new List<string>();
			EquipAdvanceProp[] currentEquipAdvanceStarsInfo = equipAdvanceInfo.GetCurrentEquipAdvanceStarsInfo();
			if (currentEquipAdvanceStarsInfo != null)
			{
				int currentEquipPropOpenNum = equipAdvanceInfo.GetCurrentEquipPropOpenNum();
				float num = 0f;
				for (int i = 0; i < currentEquipAdvanceStarsInfo.Length && i < currentEquipPropOpenNum; i++)
				{
					num = currentEquipAdvanceStarsInfo[i].ratio_pervious + currentEquipAdvanceStarsInfo[i].ratio_present;
					if (num == 0f)
					{
						continue;
					}
					DATA_TYPE dt;
					REFINE_ADDON_CONFIG rEFINE_ADDON_CONFIG = UEGlobal.GetDataMan().GetData((uint)currentEquipAdvanceStarsInfo[i].RefineId, ID_SPACE.ID_SPACE_CONFIG, out dt) as REFINE_ADDON_CONFIG;
					if (rEFINE_ADDON_CONFIG != null)
					{
						AddonProp addonProp = new AddonProp();
						addonProp.refineAddonConf = rEFINE_ADDON_CONFIG;
						addonProp.type = rEFINE_ADDON_CONFIG.prop_type;
						addonProp.isInt = rEFINE_ADDON_CONFIG.diff == 0;
						if (rEFINE_ADDON_CONFIG.diff == 0)
						{
							addonProp.intValue = (int)(rEFINE_ADDON_CONFIG.high * num);
						}
						else
						{
							addonProp.floatValue = rEFINE_ADDON_CONFIG.high * num;
						}
						list.Add(addonProp.GetDesc());
					}
				}
			}
			EQUIP_TRAIN_CONFIG curEquipAdvanceLevelStarConfig = equipAdvanceInfo.GetCurEquipAdvanceLevelStarConfig();
			if (curEquipAdvanceLevelStarConfig != null)
			{
				if (curEquipAdvanceLevelStarConfig.reinforce_prop_add > 0f)
				{
					list.Add(string.Format(UEGlobal.GetString("EQUIPADVANCE_STRENGTHEN_EFFECT1"), UEMathUtil.FloatToInt(curEquipAdvanceLevelStarConfig.reinforce_prop_add * 100f).ToString()));
				}
				if (curEquipAdvanceLevelStarConfig.gem_prop_add > 0f)
				{
					mAdvanceGem = curEquipAdvanceLevelStarConfig.gem_prop_add;
					list.Add(string.Format(UEGlobal.GetString("EQUIPADVANCE_STRENGTHEN_EFFECT2"), UEMathUtil.FloatToInt(curEquipAdvanceLevelStarConfig.gem_prop_add * 100f).ToString()));
				}
				if (curEquipAdvanceLevelStarConfig.refine_prop_add > 0f)
				{
					list.Add(string.Format(UEGlobal.GetString("EQUIPADVANCE_STRENGTHEN_EFFECT3"), UEMathUtil.FloatToInt(curEquipAdvanceLevelStarConfig.refine_prop_add * 100f).ToString()));
				}
			}
			StringBuilder stringBuilder = new StringBuilder();
			for (int j = 0; j < list.Count; j++)
			{
				if (j == list.Count - 1)
				{
					stringBuilder.Append(list[j]);
				}
				else
				{
					stringBuilder.AppendLine(list[j]);
				}
			}
			AdvanceProps.text = stringBuilder.ToString();
			stringBuilder = null;
			list = null;
		}
		SetLocalPos(AdvanceCon);
	}

	private void UpdateAddon()
	{
		List<string> list = new List<string>();
		if (mCurEquip.DetailDataReady)
		{
			List<string> addonDesc = mCurEquip.GetAddonDesc();
			for (int i = 0; i < addonDesc.Count; i++)
			{
				list.Add(addonDesc[i]);
			}
		}
		else
		{
			int addonPropsNum = mCurEquip.GetAddonPropsNum();
			string item = UEGlobal.GetString("EQUIP_ADDON_EMPTY");
			for (int j = 0; j < addonPropsNum; j++)
			{
				list.Add(item);
			}
		}
		if (AddonProps != null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int k = 0; k < list.Count; k++)
			{
				if (k == list.Count - 1)
				{
					stringBuilder.Append(list[k]);
				}
				else
				{
					stringBuilder.AppendLine(list[k]);
				}
			}
			AddonProps.text = stringBuilder.ToString();
			stringBuilder = null;
			list = null;
		}
		if (AddonCon != null)
		{
			SetLocalPos(AddonCon, -10);
		}
	}

	private void UpdateGem()
	{
		uint num = (mCurEquip.HaveGemSlotProp() ? mCurEquip.MaxGemSlotNum : 0u);
		int slotNum = mCurEquip.GetSlotNum();
		if (num == 0)
		{
			if (GemCon != null)
			{
				GemCon.gameObject.SetActive(false);
			}
			return;
		}
		if (GemCon != null)
		{
			GemCon.gameObject.SetActive(true);
		}
		uint[] inlayGem = mCurEquip.GetInlayGem();
		List<uint> list = new List<uint>();
		if (inlayGem != null)
		{
			for (int i = 0; i < inlayGem.Length; i++)
			{
				if (inlayGem[i] != 0)
				{
					list.Add(inlayGem[i]);
				}
			}
		}
		if (GemItems != null)
		{
			for (int j = 0; j < GemItems.Length; j++)
			{
				if (j >= num)
				{
					GemItems[j].gameObject.SetActive(false);
					continue;
				}
				GemItems[j].gameObject.SetActive(true);
				if (GemLocks != null && j < GemLocks.Length && GemLocks[j] != null)
				{
					if (j >= slotNum)
					{
						GemLocks[j].SetActive(true);
					}
					else
					{
						GemLocks[j].SetActive(false);
					}
				}
				UEIvtrGem uEIvtrGem = ((j < list.Count) ? (UEDataUtil.GetIvrtInfo(list[j]) as UEIvtrGem) : null);
				if (uEIvtrGem != null)
				{
					GemItems[j].gameObject.SetActive(true);
					GemItems[j].SetItem(uEIvtrGem);
					List<AddonProp> addonPropLst = uEIvtrGem.GetAddonPropLst();
					if (addonPropLst != null && addonPropLst.Count > 0)
					{
						if (addonPropLst[0].isInt)
						{
							addonPropLst[0].intValue = Mathf.CeilToInt((float)addonPropLst[0].intValue * (1f + mAdvanceGem));
						}
						else
						{
							addonPropLst[0].floatValue = Mathf.Ceil(addonPropLst[0].floatValue * (1f + mAdvanceGem));
						}
						if (GemProps != null && j < GemProps.Length && GemProps[j] != null)
						{
							GemProps[j].text = addonPropLst[0].GetPropTypeDesc();
						}
						if (GemPropValue != null && j < GemPropValue.Length && GemPropValue[j] != null)
						{
							GemPropValue[j].text = addonPropLst[0].GetValueToString();
						}
					}
				}
				else
				{
					GemItems[j].SetItem(null);
					if (GemProps != null && j < GemProps.Length && GemProps[j] != null)
					{
						GemProps[j].text = string.Empty;
					}
					if (GemPropValue != null && j < GemPropValue.Length && GemPropValue[j] != null)
					{
						GemPropValue[j].text = string.Empty;
					}
				}
			}
		}
		if (GemCon != null)
		{
			SetLocalPos(GemCon, -10);
		}
	}

	private void UpdateSoul()
	{
		UEIvtrEquipSoul inlayEquipSoul = mCurEquip.GetInlayEquipSoul();
		if (inlayEquipSoul == null)
		{
			if (SoulCon != null)
			{
				SoulCon.gameObject.SetActive(false);
			}
			return;
		}
		if (SoulCon != null)
		{
			SoulCon.gameObject.SetActive(true);
		}
		if (SoulItem != null)
		{
			SoulItem.SetItem(inlayEquipSoul);
		}
		if (SoulReinforceLv != null)
		{
			SoulReinforceLv.text = string.Format(UEGlobal.GetString("EQUIP_PROP_REINFORCE_LV"), inlayEquipSoul.GetReinforceLv().ToString());
		}
		if (SoulBaseProp != null && inlayEquipSoul.BaseAddonProp != null)
		{
			SoulBaseProp.text = string.Format(UEGlobal.GetString("EQUIP_PROP_ADDON_INT"), inlayEquipSoul.BaseAddonProp.GetPropTypeDesc(), inlayEquipSoul.BaseAddonProp.GetValueToString());
		}
		if (inlayEquipSoul.AddonPropLst != null)
		{
			List<string> list = new List<string>();
			StringBuilder stringBuilder = new StringBuilder();
			if (inlayEquipSoul.AddonPropLst.Count == 0)
			{
				stringBuilder.Append(UEGlobal.GetString("EQUIP_SOUL_ADDON_EMPTY"));
				stringBuilder.AppendLine();
			}
			else
			{
				for (int i = 0; i < inlayEquipSoul.AddonPropLst.Count; i++)
				{
					stringBuilder.Append(inlayEquipSoul.AddonPropLst[i].GetDesc());
					if (i < inlayEquipSoul.AddonPropLst.Count - 1)
					{
						stringBuilder.AppendLine();
					}
				}
			}
			if (SoulAddonProps != null)
			{
				SoulAddonProps.text = stringBuilder.ToString();
			}
		}
		SetLocalPos(SoulCon);
	}

	private void SetLocalPos(Transform conTrans, int restInterval = 0)
	{
		if (!(Content == null) && !(conTrans == null))
		{
			Bounds bounds = NGUIMath.CalculateRelativeWidgetBounds(Content, conTrans, false);
			float num = bounds.center.y + bounds.extents.y;
			float num2 = LocalPos - num;
			Vector3 localPosition = conTrans.localPosition;
			localPosition.y += num2;
			conTrans.localPosition = localPosition;
			if (restInterval == 0)
			{
				LocalPos = bounds.center.y - bounds.extents.y + num2 - mInterval;
			}
			else
			{
				LocalPos = bounds.center.y - bounds.extents.y + num2 - (float)restInterval;
			}
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (mCounter == null || mCounter.pause || !mCounter.IncCounter((uint)(Time.deltaTime * 1000f)))
		{
			return;
		}
		if (!ScrollView.IsFitContent() && (double)ScrollView.GetProgress() < 0.95)
		{
			if (ToBottomTip != null)
			{
				ToBottomTip.SetActive(true);
			}
			mCounter.Reset();
			return;
		}
		if (ToBottomTip != null)
		{
			ToBottomTip.SetActive(false);
		}
		mCounter.Reset();
		mCounter.pause = true;
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
	}
}
