using System;
using System.Collections.Generic;
using System.Text;
using UEEngine;
using UnityEngine;

public class DlgEquipInherit : DlgEquipmentPanel
{
	private class InheritEffectNode
	{
		public enum EffectState
		{
			INVALID = -1,
			IDLE = 0,
			BUSY = 1,
			COUNT = 2
		}

		public GameObject mInheritEffectNodeBegin;

		public GameObject mInheritEffectNodeEnd;

		public GameObject mInheritEffectNodeEndSecond;

		public Transform EffectNode;

		public bool mFireSecond;

		public bool mFireEffect;

		public float mFlyBegin;

		public UISlider mSlider;

		private EffectState mEffectState = EffectState.INVALID;

		private string JINGYANEFFECT = "Effect&UI&Prefabs&UI_JingYanHuoDe";

		public void Set(Transform beginParent, Transform endParent, Transform endSecondParent, UISlider slider)
		{
			if (mInheritEffectNodeBegin == null)
			{
				mInheritEffectNodeBegin = UEMonoTools.NewGameObject();
				mInheritEffectNodeBegin.layer = 16;
				UIManager uIMan = UEGlobal.GetUIMan();
				if (uIMan != null)
				{
					uIMan.AddEffect(JINGYANEFFECT, mInheritEffectNodeBegin.transform);
				}
			}
			mInheritEffectNodeBegin.transform.parent = beginParent.transform;
			mInheritEffectNodeBegin.transform.localPosition = Vector3.zero;
			mInheritEffectNodeBegin.transform.localScale = new Vector3(1f, 1f, 1f);
			if (mInheritEffectNodeEnd == null)
			{
				mInheritEffectNodeEnd = UEMonoTools.NewGameObject();
				mInheritEffectNodeEnd.layer = 16;
			}
			mInheritEffectNodeEnd.transform.parent = endParent.transform;
			mInheritEffectNodeEnd.transform.localPosition = Vector3.zero;
			mInheritEffectNodeEnd.transform.localScale = new Vector3(1f, 1f, 1f);
			if (mInheritEffectNodeEndSecond == null)
			{
				mInheritEffectNodeEndSecond = UEMonoTools.NewGameObject();
				mInheritEffectNodeEndSecond.layer = 16;
			}
			mInheritEffectNodeEndSecond.transform.parent = endSecondParent.transform;
			mInheritEffectNodeEndSecond.transform.localPosition = Vector3.zero;
			mInheritEffectNodeEndSecond.transform.localScale = new Vector3(1f, 1f, 1f);
			EffectNode = beginParent;
			mInheritEffectNodeBegin.SetActive(false);
			mSlider = slider;
			mEffectState = EffectState.BUSY;
		}

		public EffectState GetState()
		{
			return mEffectState;
		}

		public void SetState(EffectState state)
		{
			mEffectState = state;
			if (state == EffectState.IDLE)
			{
				mInheritEffectNodeBegin.SetActive(false);
			}
		}

		public void Tick()
		{
			if (mEffectState != EffectState.BUSY || !mFireEffect)
			{
				return;
			}
			if (Time.realtimeSinceStartup - mFlyBegin > 0.25f && Time.realtimeSinceStartup - mFlyBegin <= 0.45f)
			{
				mFireSecond = true;
			}
			else if (Time.realtimeSinceStartup - mFlyBegin > 0.45f)
			{
				mFireSecond = false;
				mFireEffect = false;
				if (mInheritEffectNodeBegin != null)
				{
					mInheritEffectNodeBegin.SetActive(false);
					mInheritEffectNodeBegin.transform.position = EffectNode.position;
				}
			}
			if (mFireSecond)
			{
				iTween.MoveTo(mInheritEffectNodeBegin, mInheritEffectNodeEndSecond.transform.position, 0.2f);
			}
		}
	}

	public enum SHOW_INHERIT_TYPE
	{
		INVALID = -1,
		NORMAL = 0,
		SPECIAL = 1,
		COUNT = 2
	}

	public struct MaterialEquip
	{
		public UEIvtrEquip equip;

		public int slot;
	}

	[Serializable]
	public class RateColor
	{
		public float max;

		public Color color;
	}

	public DlgButton PackBtn;

	public DlgButton MaterialBtn;

	public DlgInventoryItem MaterialItem;

	public DlgGridView MaterialAttriView;

	public DlgGridView EquipAttriView;

	public DlgGridView PackEquipView;

	public DlgContainer NormalInheritNode;

	public DlgContainer NoEquipNode;

	public DlgContainer NoMateialNode;

	public DlgContainer PackNode;

	public DlgContainer PackNoItemNode;

	public DlgButton InheritBtn;

	public GameObject InheritFullNode;

	public GameObject InheritNoAddonNode;

	public DlgButton PackCloseBtn;

	public UIPlayTween SucPlayTween;

	public UILabel NormalRateLabel;

	public DlgCheckBox SwitchInheritBtn;

	public DlgContainer SpecialInheritNode;

	public DlgGridView SpecialEquipAttriView;

	public DlgInventoryItem SpecialSelectItem;

	public UILabel SpecialRateLabel;

	public DlgContainer SpecialItemNode;

	public DlgInventoryItem SpecialItem;

	public DlgButton SpecialItemBtn;

	public UILabel SpecialItemNum;

	public UILabel SpecialItemNeedNum;

	public Transform EffectNode;

	public string EffectPath;

	public RateColor[] RateToColor;

	public Transform SpecialEffectNode;

	public Transform NormalEffectNode;

	public string SpecialSuccessEffect = "Effect&UI&Prefabs&UI_DianJin_Jin_BaoGuang";

	private float mSpecialRate = 1f;

	private List<AddonProp> EquipAddon;

	private List<AddonProp> mAllEquipAddon;

	private List<MaterialEquip> mPackEquips = new List<MaterialEquip>();

	private UEIvtrEquip mMaterialEquip;

	private int mMaterialIndex;

	private List<AddonProp> MaterialAddon;

	private uint mSelectAddonType;

	private MERGE_EQUIP_CONFIG mMergeEquipConfig;

	private UEIvtrItem mSpecialItem;

	private EQUIP_TRAIN_CONFIG[] mEquipTrainConfig;

	private bool mRefresh;

	private int mTweenGroup = 3;

	private InheritEffectNode[] mInheritEffectNodes;

	private List<InheritEffectNode> mAllEffectNodes = new List<InheritEffectNode>();

	public override void OnPostInit()
	{
		base.OnPostInit();
		mMergeEquipConfig = UEDataUtil.GetMergeEquipConfig();
		if (PackBtn != null)
		{
			PackBtn.SetOnClickCallback(PackBtnOnClick);
		}
		if (MaterialAttriView != null)
		{
			MaterialAttriView.Init(0, null);
			MaterialAttriView.UpdateView();
		}
		if (SucPlayTween != null)
		{
			SucPlayTween.resetOnPlay = true;
		}
		ClearMaterial();
		if (InheritBtn != null)
		{
			InheritBtn.SetOnClickCallback(InheritBtnOnClick);
		}
		if (PackCloseBtn != null)
		{
			PackCloseBtn.SetOnClickCallback(PackCloseBtnOnClick);
		}
		if (SwitchInheritBtn != null)
		{
			SwitchInheritBtn.SetOnCheckCallback(SwitchInheritHandler);
		}
		mSpecialItem = UEIvtrItem.CreateItem((uint)mMergeEquipConfig.special_item_id, 0u, 1);
		if (SpecialItem != null && mSpecialItem != null)
		{
			SpecialItem.SetItem(mSpecialItem);
		}
		if (SpecialItemBtn != null)
		{
			SpecialItemBtn.SetOnClickCallback(OnClickSpecialBtn);
		}
		mRefresh = false;
	}

	public override void OnShow()
	{
		base.OnShow();
		Refresh();
	}

	private void PackBtnOnClick()
	{
		if (mSelectItem == null)
		{
			return;
		}
		if (PackNode != null)
		{
			PackNode.Show(true);
		}
		if (NormalInheritNode != null)
		{
			NormalInheritNode.Show(false);
		}
		if (SpecialInheritNode != null)
		{
			SpecialInheritNode.Show(false);
		}
		if (SwitchInheritBtn != null)
		{
			SwitchInheritBtn.Show(false);
		}
		if (InheritBtn != null)
		{
			InheritBtn.Show(false);
		}
		if (InheritFullNode != null)
		{
			InheritFullNode.SetActive(false);
		}
		UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_EQUIP_PACK);
		if (hostPack == null)
		{
			return;
		}
		mPackEquips.Clear();
		for (int i = 0; i < hostPack.GetSize(); i++)
		{
			UEIvtrItem item = hostPack.GetItem(i);
			if (item != null && item is UEIvtrEquip)
			{
				UEIvtrEquip uEIvtrEquip = item as UEIvtrEquip;
				if (CheckCanInherit(uEIvtrEquip, mSelectItem))
				{
					MaterialEquip item2 = new MaterialEquip
					{
						equip = uEIvtrEquip,
						slot = i
					};
					mPackEquips.Add(item2);
				}
			}
		}
		if (PackEquipView != null)
		{
			PackEquipView.Init(mPackEquips.Count, PackCellCreate, PackCellSelect);
			PackEquipView.UpdateView();
		}
		if (PackNoItemNode != null)
		{
			PackNoItemNode.Show(mPackEquips.Count == 0);
		}
	}

	private void PackCellCreate(DlgGridCell cell, int index)
	{
		DlgInventoryItem cellComponent = cell.GetCellComponent<DlgInventoryItem>(0);
		if (cellComponent != null)
		{
			cellComponent.SetItem(mPackEquips[index].equip);
		}
	}

	private void PackCellSelect(DlgGridCell cell, int index)
	{
		if (PackNode != null)
		{
			PackNode.Show(false);
		}
		if (NormalInheritNode != null)
		{
			NormalInheritNode.Show(true);
		}
		if (NoMateialNode != null)
		{
			NoMateialNode.Show(false);
		}
		if (SpecialInheritNode != null)
		{
			SpecialInheritNode.Show(false);
		}
		if (SwitchInheritBtn != null)
		{
			SwitchInheritBtn.Show(true);
		}
		mRefresh = false;
		mMaterialEquip = mPackEquips[index].equip;
		mMaterialIndex = mPackEquips[index].slot;
		UpdateMaterial();
		mSelectAddonType = 0u;
		if (MaterialItem != null)
		{
			MaterialItem.SetItem(mPackEquips[index].equip);
		}
		if (EquipAttriView != null)
		{
			ClearViewSelectAttri(EquipAttriView);
		}
		UpdateNormalRate();
		ShowInheritNode();
	}

	public override void SelectItem()
	{
		base.SelectItem();
		if (SelectNameLabel != null)
		{
			if (mSelectItem != null)
			{
				SelectNameLabel.text = mSelectItem.GetNameWithColor() + GetAdvanceLvStrWithColor(mSelectItem);
			}
			else
			{
				SelectNameLabel.text = string.Empty;
			}
		}
		mRefresh = false;
		if (mSelectItem == null)
		{
			if (NoEquipNode != null)
			{
				NoEquipNode.Show(true);
			}
			if (PackNode != null)
			{
				PackNode.Show(false);
			}
			if (NormalInheritNode != null)
			{
				NormalInheritNode.Show(false);
			}
			if (SpecialInheritNode != null)
			{
				SpecialInheritNode.Show(false);
			}
			if (SwitchInheritBtn != null)
			{
				SwitchInheritBtn.Show(true);
				SwitchInheritBtn.SetChecked(false);
			}
			ClearMaterial();
			EquipAddon = null;
			mEquipTrainConfig = null;
		}
		else
		{
			if (NoEquipNode != null)
			{
				NoEquipNode.Show(false);
			}
			if (PackNode != null)
			{
				PackNode.Show(false);
			}
			if (NormalInheritNode != null)
			{
				NormalInheritNode.Show(true);
			}
			if (SpecialInheritNode != null)
			{
				SpecialInheritNode.Show(false);
			}
			if (SwitchInheritBtn != null)
			{
				SwitchInheritBtn.Show(true);
				SwitchInheritBtn.SetChecked(false);
			}
			ClearMaterial();
			UpdateEquipAttri();
			UpdateEquipTrainConfig();
		}
		UpdateNormalRate();
		ShowInheritNode();
	}

	public override void OperateCall(string str)
	{
		base.OperateCall(str);
		int result = 0;
		if (int.TryParse(str, out result) && result > -1 && result < 2)
		{
			SwitchInheritBtn.SetChecked(result == 1);
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (mInheritEffectNodes == null)
		{
			return;
		}
		for (int i = 0; i < mInheritEffectNodes.Length; i++)
		{
			if (mInheritEffectNodes[i] != null)
			{
				mInheritEffectNodes[i].Tick();
			}
		}
	}

	private void RefreshSpecialItem(bool isCheck)
	{
		if (!isCheck)
		{
			return;
		}
		if (NoEquipNode != null)
		{
			NoEquipNode.Show(false);
		}
		if (PackNode != null)
		{
			PackNode.Show(false);
		}
		if (NormalInheritNode != null)
		{
			NormalInheritNode.Show(false);
		}
		if (SpecialInheritNode != null)
		{
			SpecialInheritNode.Show(true);
		}
		if (SwitchInheritBtn != null)
		{
			SwitchInheritBtn.Show(true);
			if (!SwitchInheritBtn.IsChecked())
			{
				SwitchInheritBtn.SetChecked(true);
			}
		}
		UpdateSpecialEquip();
		UpdateSpecialEquipAttri();
		UpdateSpecialMaterial();
		CheckCanSelectSpecialView();
		ShowInheritNode();
	}

	private void ShowInheritNode()
	{
		bool flag = false;
		bool isShow = false;
		bool flag2 = false;
		if (mSelectItem != null)
		{
			if (CheckNoAddon())
			{
				flag2 = true;
			}
			else if (CheckAllAddonFull())
			{
				flag = true;
			}
			else
			{
				isShow = true;
			}
		}
		if (InheritBtn != null)
		{
			InheritBtn.Show(isShow);
		}
		if (SwitchInheritBtn != null)
		{
			SwitchInheritBtn.Show(isShow);
		}
		if (InheritFullNode != null)
		{
			InheritFullNode.SetActive(flag);
		}
		if (InheritNoAddonNode != null)
		{
			InheritNoAddonNode.SetActive(flag2);
		}
	}

	private bool CheckNoAddon()
	{
		if (mSelectItem != null && EquipAddon != null)
		{
			if (EquipAddon.Count == 0)
			{
				return true;
			}
			return false;
		}
		return true;
	}

	private bool CheckAllAddonFull()
	{
		if (mSelectItem != null && EquipAddon != null)
		{
			foreach (AddonProp item in EquipAddon)
			{
				if (item.ratio < 1f)
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}

	private string GetAdvanceLvStrWithColor(UEIvtrEquip equip)
	{
		int advanceLv = GetAdvanceLv(equip);
		if (advanceLv > 0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(equip.GetNameColorStr());
			stringBuilder.Append(string.Format(UEGlobal.GetString("MERGE_EQUIP_ADVANCE_LV"), advanceLv));
			stringBuilder.Append("[-]");
			return stringBuilder.ToString();
		}
		return string.Empty;
	}

	private int GetAdvanceLv(UEIvtrEquip equip)
	{
		return equip.DynaData.equip_advance.GetCurrentEquipAdvanceLevel();
	}

	private uint GetEquipMask(UEIvtrEquip equip)
	{
		if (equip != null)
		{
			return equip.EquipMask;
		}
		return 0u;
	}

	private void ClearMaterial()
	{
		mMaterialEquip = null;
		mMaterialIndex = -1;
		MaterialAddon = null;
		if (MaterialItem != null)
		{
			MaterialItem.SetItem(null);
		}
		if (MaterialAttriView != null)
		{
			MaterialAttriView.Clear();
		}
		mSelectAddonType = 0u;
		if (EquipAttriView != null)
		{
			ClearViewSelectAttri(EquipAttriView);
		}
		if (NoMateialNode != null)
		{
			NoMateialNode.Show(true);
		}
	}

	private void UpdateEquipAttri()
	{
		EquipAddon = ((mSelectItem == null) ? new List<AddonProp>() : mSelectItem.GetRefineAddonProps());
		mAllEquipAddon = ((mSelectItem == null) ? new List<AddonProp>() : mSelectItem.GetRefineAddonProps());
		ClearGemAttri(EquipAddon);
		if (EquipAttriView != null)
		{
			ClearInheritEffectNode();
			mInheritEffectNodes = new InheritEffectNode[EquipAddon.Count];
			EquipAttriView.Init(EquipAddon.Count, EquipAttriCellCreate);
			EquipAttriView.UpdateView();
		}
	}

	private void UpdateEquipTrainConfig()
	{
		if (mSelectItem != null)
		{
			mEquipTrainConfig = mSelectItem.DynaData.equip_advance.GetCurEquipAllStarConfig();
		}
	}

	private void EquipAttriCellCreate(DlgGridCell cell, int index)
	{
		DlgEquipInheritAttri dlgEquipInheritAttri = cell as DlgEquipInheritAttri;
		if (dlgEquipInheritAttri != null && EquipAddon[index] != null)
		{
			float addonHighValue = GetAddonHighValue(mSelectItem, EquipAddon[index]);
			float addonValue = GetAddonValue(EquipAddon[index]);
			dlgEquipInheritAttri.SetCanCheck(addonHighValue > addonValue);
			dlgEquipInheritAttri.SetAttribute(EquipAddon[index].GetDesc(), EquipAddon[index].type);
			dlgEquipInheritAttri.StopTween(!mRefresh);
			dlgEquipInheritAttri.SetAttributeSpriteProgress(GetProgressValue(EquipAddon[index]));
			if (addonHighValue <= addonValue)
			{
				string addAttri = UEGlobal.GetString("MERGE_EQUIP_ADD_FULL");
				dlgEquipInheritAttri.ShowAddAttribute(true, addAttri, true);
			}
			else
			{
				dlgEquipInheritAttri.ShowAddAttribute(false, string.Empty);
			}
			InheritEffectNode orAddEffectNodes = GetOrAddEffectNodes();
			Transform transform = ((!SwitchInheritBtn.IsChecked()) ? NormalEffectNode : SpecialEffectNode);
			if (transform != null && dlgEquipInheritAttri.EffectNode != null)
			{
				orAddEffectNodes.Set(transform, dlgEquipInheritAttri.EffectNode, dlgEquipInheritAttri.EffectNode, dlgEquipInheritAttri.Progress);
				mInheritEffectNodes[index] = orAddEffectNodes;
			}
		}
	}

	private InheritEffectNode GetOrAddEffectNodes()
	{
		InheritEffectNode inheritEffectNode = null;
		foreach (InheritEffectNode mAllEffectNode in mAllEffectNodes)
		{
			if (mAllEffectNode.GetState() == InheritEffectNode.EffectState.IDLE)
			{
				inheritEffectNode = mAllEffectNode;
				break;
			}
		}
		if (inheritEffectNode == null)
		{
			inheritEffectNode = new InheritEffectNode();
			mAllEffectNodes.Add(inheritEffectNode);
		}
		return inheritEffectNode;
	}

	private void UpdateMaterial()
	{
		if (MaterialAttriView != null && mMaterialEquip != null)
		{
			MaterialAddon = mMaterialEquip.GetRefineAddonProps();
			if (MaterialAddon != null)
			{
				ClearGemAttri(MaterialAddon);
				MaterialAttriView.Init(MaterialAddon.Count, MaterialAttriCellCreate, MaterialAttriCellSelect);
				MaterialAttriView.UpdateView();
			}
		}
	}

	private void UpdateNormalRate()
	{
		if (NormalRateLabel != null)
		{
			NormalRateLabel.gameObject.SetActive(mMaterialEquip != null && mSelectAddonType != 0);
			if (mMaterialEquip != null && mSelectAddonType != 0)
			{
				NormalRateLabel.text = GetRateDes();
				NormalRateLabel.color = GetRateColor();
			}
		}
	}

	private string GetRateDes()
	{
		if (mSelectItem == null)
		{
			return string.Empty;
		}
		if (SwitchInheritBtn.IsChecked())
		{
			return GetRateStr(mSpecialRate);
		}
		int diff = GetDiff();
		float rate = GetRate(diff);
		return GetRateStr(rate);
	}

	private int GetDiff()
	{
		int num = -1;
		int num2 = -1;
		if (mSelectItem != null)
		{
			num = GetEquipRateLv(mSelectItem);
		}
		if (mMaterialEquip != null)
		{
			num2 = GetEquipRateLv(mMaterialEquip);
		}
		return num - num2;
	}

	private int GetEquipRateLv(UEIvtrEquip equip)
	{
		if (equip != null)
		{
			int num = (equip.DBEssence.can_upgrade ? 1 : 0);
			return equip.GetEquipmentLevel() + num + equip.Quality + UEMathUtil.FloatToInt((float)GetCurAddonIntervalLevel(equip) / 2f - 0.5f);
		}
		return -1;
	}

	private float GetRate(int diff)
	{
		if (mMergeEquipConfig != null)
		{
			MERGE_EQUIP_CONFIG.rating_difference[] rating_diff = mMergeEquipConfig.rating_diff;
			for (int i = 0; i < rating_diff.Length; i++)
			{
				if (diff == rating_diff[i].diff)
				{
					return rating_diff[i].rate;
				}
			}
			if (diff <= mMergeEquipConfig.rating_low.diff)
			{
				return mMergeEquipConfig.rating_low.rate;
			}
			if (diff >= mMergeEquipConfig.rating_high.diff)
			{
				return mMergeEquipConfig.rating_high.rate;
			}
		}
		return 0f;
	}

	private string GetRateStr(float rate)
	{
		return string.Format(UEGlobal.GetString("MERGE_EQUIP_RATE"), rate * 100f);
	}

	private Color32 GetRateColor()
	{
		float rate;
		if (SwitchInheritBtn.IsChecked())
		{
			rate = mSpecialRate;
		}
		else
		{
			int diff = GetDiff();
			rate = GetRate(diff);
		}
		if (RateToColor != null)
		{
			for (int i = 0; i < RateToColor.Length - 1; i++)
			{
				if (i == 0)
				{
					if (rate <= RateToColor[i].max && rate >= RateToColor[i + 1].max)
					{
						return RateToColor[i].color;
					}
				}
				else if (rate < RateToColor[i].max && rate >= RateToColor[i + 1].max)
				{
					return RateToColor[i].color;
				}
			}
			return RateToColor[RateToColor.Length - 1].color;
		}
		return Color.red;
	}

	private void MaterialAttriCellCreate(DlgGridCell cell, int index)
	{
		DlgEquipInheritAttri dlgEquipInheritAttri = cell as DlgEquipInheritAttri;
		if (!(dlgEquipInheritAttri != null) || MaterialAddon[index] == null || EquipAddon == null)
		{
			return;
		}
		bool canCheck = false;
		if (UEPropUtil.CanPropInherit(MaterialAddon[index].type))
		{
			for (int i = 0; i < EquipAddon.Count; i++)
			{
				if (CheckAttriCanInherit(MaterialAddon[index], EquipAddon[i]))
				{
					canCheck = true;
					break;
				}
			}
		}
		dlgEquipInheritAttri.SetCanCheck(canCheck);
		dlgEquipInheritAttri.SetAttribute(MaterialAddon[index].GetDesc(), MaterialAddon[index].type);
	}

	private void MaterialAttriCellSelect(DlgGridCell cell, int index)
	{
		DlgEquipInheritAttri dlgEquipInheritAttri = cell as DlgEquipInheritAttri;
		if (!(dlgEquipInheritAttri != null))
		{
			return;
		}
		if (dlgEquipInheritAttri.GetCanCheck() && MaterialAddon[index] != null)
		{
			mSelectAddonType = MaterialAddon[index].type;
			dlgEquipInheritAttri.ShowSelectInfo(true);
			for (int i = 0; i < MaterialAttriView.GetCellCount(); i++)
			{
				if (i != index)
				{
					DlgEquipInheritAttri dlgEquipInheritAttri2 = MaterialAttriView.GetCell(i) as DlgEquipInheritAttri;
					if (dlgEquipInheritAttri2 != null && dlgEquipInheritAttri2.GetCanCheck())
					{
						dlgEquipInheritAttri2.ShowSelectInfo(false);
					}
				}
			}
			if (EquipAttriView != null)
			{
				ShowViewSelectAttriAdd(EquipAttriView, mSelectAddonType);
			}
		}
		UpdateNormalRate();
	}

	private bool CheckCanInherit(UEIvtrEquip material, UEIvtrEquip equip)
	{
		if (material == null || equip == null)
		{
			return false;
		}
		if (material.EquipMask != equip.EquipMask)
		{
			return false;
		}
		if (material.DBEssence == null || !material.DBEssence.can_be_merged)
		{
			return false;
		}
		List<AddonProp> refineAddonProps = material.GetRefineAddonProps();
		List<AddonProp> refineAddonProps2 = equip.GetRefineAddonProps();
		ClearGemAttri(refineAddonProps);
		ClearGemAttri(refineAddonProps2);
		if (refineAddonProps.Count == 0 || refineAddonProps2.Count == 0)
		{
			return false;
		}
		for (int i = 0; i < refineAddonProps.Count; i++)
		{
			for (int j = 0; j < refineAddonProps2.Count; j++)
			{
				if (CheckAttriCanInherit(refineAddonProps[i], refineAddonProps2[j]))
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool CheckAttriCanInherit(AddonProp materialAddon, AddonProp equipAddon)
	{
		if (materialAddon == null || equipAddon == null)
		{
			return false;
		}
		if (!UEPropUtil.CanPropInherit(materialAddon.type))
		{
			return false;
		}
		if (materialAddon.type != equipAddon.type)
		{
			return false;
		}
		if (GetAddonHighValue(mSelectItem, equipAddon) > GetAddonValue(equipAddon))
		{
			return true;
		}
		return false;
	}

	public void InheritBack(bool success, bool isChecked, int EquipIndex, int MaterialIndex)
	{
		if (EquipIndex == mSelectSlot && ((isChecked && SwitchInheritBtn.IsChecked()) || MaterialIndex == mMaterialIndex))
		{
			if (isChecked)
			{
				InheritSpecialBack(success);
			}
			else
			{
				InheritNormalBack(success);
			}
		}
		else if (EquipIndex == mSelectSlot)
		{
			SelectItem();
			ClearMaterial();
		}
		else if (MaterialIndex == mMaterialIndex)
		{
			ClearMaterial();
		}
	}

	private void InheritSpecialBack(bool success)
	{
		mRefresh = true;
		if (success)
		{
			bool isPlay = false;
			if (SpecialSelectItem != null)
			{
				UEGlobal.AddUIEffect(SpecialSuccessEffect, SpecialSelectItem.transform);
			}
			PlayAttriSliderTween(SpecialEquipAttriView, SuccessSpecialTween, ref isPlay);
			if (!isPlay)
			{
				RefreshSpecialItem(true);
			}
		}
		else
		{
			RefreshSpecialItem(true);
		}
	}

	private void InheritNormalBack(bool success)
	{
		if (success)
		{
			bool isPlay = false;
			PlayAttriSliderTween(EquipAttriView, null, ref isPlay);
			if (SucPlayTween != null)
			{
				if (!isPlay)
				{
					SucPlayTween.onFinished.Clear();
					EventDelegate item = new EventDelegate(SuccessNormalTween);
					SucPlayTween.onFinished.Add(item);
					isPlay = true;
				}
				SucPlayTween.Play(true);
			}
			if (!isPlay)
			{
				SelectItem();
				ClearMaterial();
			}
			if (EffectNode != null)
			{
				UEGlobal.AddUIEffect(EffectPath, EffectNode);
			}
		}
		else
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("MERGE_EQUIP_RESULT_FAIL"));
			SelectItem();
			ClearMaterial();
		}
	}

	private void SuccessNormalTween()
	{
		if (SucPlayTween != null)
		{
			SucPlayTween.ResetTween(true);
		}
		StopEffectFly();
		SelectItem();
		ClearMaterial();
	}

	private void SuccessSpecialTween()
	{
		StopEffectFly();
		RefreshSpecialItem(true);
	}

	private void InheritBtnOnClick()
	{
		int addonIndex = -1;
		if (!FindSelectAttriIndex(ref addonIndex))
		{
			return;
		}
		int mode;
		int materialIndex;
		uint materialId;
		int specialItemNum;
		if (SwitchInheritBtn.IsChecked())
		{
			mode = 1;
			materialIndex = 0;
			materialId = 0u;
			specialItemNum = GetSpecialItemNeedNum();
		}
		else
		{
			if (mMaterialEquip == null || mMaterialIndex == -1)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("MERGE_EQUIP_ERR"));
				return;
			}
			mode = 0;
			materialIndex = mMaterialIndex;
			materialId = mMaterialEquip.Tid;
			specialItemNum = 0;
		}
		UEC2SCmd.InheritEquip(mode, mSelectSlot, mSelectItem.Tid, materialIndex, materialId, addonIndex, specialItemNum);
	}

	private bool FindSelectAttriIndex(ref int addonIndex)
	{
		if (!SwitchInheritBtn.IsChecked() && (mSelectItem == null || mMaterialEquip == null || mMaterialIndex == -1))
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("MERGE_EQUIP_NORMAL_NO_MATERIAL"));
			return false;
		}
		addonIndex = -1;
		if (mSelectItem != null && mSelectSlot >= 0)
		{
			if (mAllEquipAddon != null)
			{
				for (int i = 0; i < mAllEquipAddon.Count; i++)
				{
					if (mAllEquipAddon[i].type == mSelectAddonType)
					{
						addonIndex = i;
						break;
					}
				}
			}
			if (addonIndex < 0)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("EQUIP_INHERIT_ERR_ADDON"));
				return false;
			}
			return true;
		}
		return false;
	}

	private void PackCloseBtnOnClick()
	{
		if (PackNode != null)
		{
			PackNode.Show(false);
		}
		if (NormalInheritNode != null)
		{
			NormalInheritNode.Show(true);
		}
		if (SpecialInheritNode != null)
		{
			SpecialInheritNode.Show(false);
		}
		if (SwitchInheritBtn != null)
		{
			SwitchInheritBtn.Show(true);
		}
		UpdateNormalRate();
		ShowInheritNode();
	}

	public void SwitchInheritHandler(bool isCheck)
	{
		if (isCheck)
		{
			List<AddonProp> refineAddonProps = mSelectItem.GetRefineAddonProps();
			if (refineAddonProps.Count == 0)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("MERGE_EQUIP_ERR_NO_ADDON"));
				if (SwitchInheritBtn != null)
				{
					SwitchInheritBtn.SetChecked(false);
				}
				return;
			}
			if (SpecialInheritNode != null)
			{
				SpecialInheritNode.Show(true);
			}
			if (SpecialItemNode != null)
			{
				SpecialItemNode.Show(true);
			}
			if (NormalInheritNode != null)
			{
				NormalInheritNode.Show(false);
			}
			ClearMaterial();
			UpdateSpecialEquip();
		}
		else
		{
			if (SpecialInheritNode != null)
			{
				SpecialInheritNode.Show(false);
			}
			if (SpecialItemNode != null)
			{
				SpecialItemNode.Show(false);
			}
			if (NormalInheritNode != null)
			{
				NormalInheritNode.Show(true);
			}
			ClearMaterial();
			UpdateMaterial();
			UpdateEquipAttri();
			UpdateNormalRate();
		}
	}

	private void UpdateSpecialEquip()
	{
		if (SpecialSelectItem != null)
		{
			SpecialSelectItem.SetItem(mSelectItem);
		}
		UpdateSpecialMaterial();
		UpdateSpecialRate();
		UpdateSpecialEquipAttri();
		CheckCanSelectSpecialView();
	}

	private void UpdateSpecialRate()
	{
		if (SpecialRateLabel != null)
		{
			SpecialRateLabel.gameObject.SetActive(true);
			SpecialRateLabel.text = GetRateDes();
			SpecialRateLabel.color = GetRateColor();
		}
	}

	private void UpdateSpecialEquipAttri()
	{
		EquipAddon = ((mSelectItem == null) ? new List<AddonProp>() : mSelectItem.GetRefineAddonProps());
		ClearGemAttri(EquipAddon);
		if (SpecialEquipAttriView != null)
		{
			ClearInheritEffectNode();
			mInheritEffectNodes = new InheritEffectNode[EquipAddon.Count];
			SpecialEquipAttriView.Init(EquipAddon.Count, EquipAttriCellCreate, SpecialEquipAttriCellSelect);
			SpecialEquipAttriView.UpdateView();
			ClearViewSelectAttri(SpecialEquipAttriView);
		}
	}

	private void ClearInheritEffectNode()
	{
		if (mInheritEffectNodes == null)
		{
			return;
		}
		for (int i = 0; i < mInheritEffectNodes.Length; i++)
		{
			if (mInheritEffectNodes[i] != null)
			{
				mInheritEffectNodes[i].SetState(InheritEffectNode.EffectState.IDLE);
				mInheritEffectNodes[i] = null;
			}
		}
	}

	private void StopEffectFly()
	{
		if (mInheritEffectNodes == null)
		{
			return;
		}
		for (int i = 0; i < mInheritEffectNodes.Length; i++)
		{
			if (mInheritEffectNodes[i] != null)
			{
				mInheritEffectNodes[i].mFireEffect = false;
			}
		}
	}

	private void UpdateSpecialMaterial()
	{
		if (CheckAllAddonFull() && SpecialItemNode != null)
		{
			SpecialItemNode.Show(false);
			return;
		}
		int itemNum = UEGlobal.GetHostPackSet().GetItemNum((uint)mMergeEquipConfig.special_item_id);
		int specialItemNeedNum = GetSpecialItemNeedNum();
		if (SpecialItemNum != null)
		{
			SpecialItemNum.text = itemNum.ToString();
		}
		if (SpecialItemNeedNum != null)
		{
			SpecialItemNeedNum.text = specialItemNeedNum.ToString();
			SpecialItemNeedNum.color = ((itemNum < specialItemNeedNum) ? Color.red : Color.green);
		}
	}

	private void SpecialEquipAttriCellSelect(DlgGridCell cell, int index)
	{
		DlgEquipInheritAttri dlgEquipInheritAttri = cell as DlgEquipInheritAttri;
		if (dlgEquipInheritAttri != null && !dlgEquipInheritAttri.GetIsFull())
		{
			mSelectAddonType = EquipAddon[index].type;
			ShowViewSelectAttriAdd(SpecialEquipAttriView, mSelectAddonType);
		}
		UpdateSpecialMaterial();
	}

	private void CheckCanSelectSpecialView()
	{
		if (!(SpecialEquipAttriView != null))
		{
			return;
		}
		if (mSelectAddonType != 0)
		{
			for (int i = 0; i < SpecialEquipAttriView.GetCellCount(); i++)
			{
				DlgEquipInheritAttri dlgEquipInheritAttri = SpecialEquipAttriView.GetCell(i) as DlgEquipInheritAttri;
				if (dlgEquipInheritAttri != null && dlgEquipInheritAttri.GetCanCheck() && dlgEquipInheritAttri.GetAttributeType() == mSelectAddonType)
				{
					ShowViewSelectAttriAdd(SpecialEquipAttriView, mSelectAddonType);
					UpdateSpecialMaterial();
					return;
				}
			}
		}
		for (int j = 0; j < SpecialEquipAttriView.GetCellCount(); j++)
		{
			DlgEquipInheritAttri dlgEquipInheritAttri2 = SpecialEquipAttriView.GetCell(j) as DlgEquipInheritAttri;
			if (dlgEquipInheritAttri2 != null && dlgEquipInheritAttri2.GetCanCheck())
			{
				mSelectAddonType = dlgEquipInheritAttri2.GetAttributeType();
				ShowViewSelectAttriAdd(SpecialEquipAttriView, mSelectAddonType);
				UpdateSpecialMaterial();
				break;
			}
		}
	}

	private string GetAddAttriDes(int type, bool isInt, bool isSpecial)
	{
		float num = 0f;
		if (mMergeEquipConfig != null)
		{
			num = mMergeEquipConfig.ptype[type - 1];
			if (isSpecial)
			{
				num *= (float)mMergeEquipConfig.special_add_ratio;
			}
		}
		if (UEGlobal.IsMasterOrResist(type))
		{
			return string.Format(UEGlobal.GetString("MERGE_EQUIP_ADD_ATTRIBUTE_FLOAT"), UEGlobal.GetMasterOrResistFloat((int)num));
		}
		if (isInt)
		{
			return string.Format(UEGlobal.GetString("MERGE_EQUIP_ADD_ATTRIBUTE_INT"), num);
		}
		return string.Format(UEGlobal.GetString("MERGE_EQUIP_ADD_ATTRIBUTE_FLOAT"), (num * 100f).ToString("0.##"));
	}

	public void PackItemSwap(IVTR_TYPE ivtrType1, int slot1, IVTR_TYPE ivtrType2, int slot2)
	{
		if ((ivtrType1 == mSelectIvtrType && slot1 == mSelectSlot) || (ivtrType2 == mSelectIvtrType && slot2 == mSelectSlot))
		{
			UEInventory hostPack = UEGlobal.GetHostPack(mSelectIvtrType);
			if (hostPack != null)
			{
				mSelectItem = hostPack.GetItem(mSelectSlot) as UEIvtrEquip;
				SelectItem();
			}
		}
		else if ((ivtrType1 == IVTR_TYPE.IVTR_EQUIP_PACK && slot1 == mMaterialIndex) || (ivtrType2 == IVTR_TYPE.IVTR_EQUIP_PACK && slot2 == mMaterialIndex))
		{
			ClearMaterial();
		}
		int index = 0;
		bool flag = false;
		if (ivtrType1 == IVTR_TYPE.IVTR_EQUIPMENT)
		{
			index = slot1;
			flag = true;
		}
		if (ivtrType2 == IVTR_TYPE.IVTR_EQUIPMENT)
		{
			index = slot2;
			flag = true;
		}
		if (flag && EquipView != null)
		{
			DlgGridCell cell = EquipView.GetCell(index);
			if (cell != null)
			{
				DlgInventoryItem component = cell.GetComponent<DlgInventoryItem>();
				SetItemCellInfo(component, index);
			}
		}
	}

	private void OnClickSpecialBtn()
	{
		if (mSpecialItem != null)
		{
			UIUtility.ShowIvtrItemHover(mSpecialItem);
		}
	}

	private void ClearViewSelectAttri(DlgGridView view)
	{
		for (int i = 0; i < view.GetCellCount(); i++)
		{
			DlgEquipInheritAttri dlgEquipInheritAttri = view.GetCell(i) as DlgEquipInheritAttri;
			if (dlgEquipInheritAttri != null)
			{
				dlgEquipInheritAttri.ShowSelectInfo(false);
				if (!dlgEquipInheritAttri.GetIsFull())
				{
					dlgEquipInheritAttri.ShowAddAttribute(false, string.Empty);
				}
			}
		}
	}

	private void ShowViewSelectAttriAdd(DlgGridView view, uint addonType)
	{
		for (int i = 0; i < view.GetCellCount(); i++)
		{
			DlgEquipInheritAttri dlgEquipInheritAttri = view.GetCell(i) as DlgEquipInheritAttri;
			if (dlgEquipInheritAttri != null && GetAddonHighValue(mSelectItem, EquipAddon[i]) != GetAddonValue(EquipAddon[i]))
			{
				string addAttri = string.Empty;
				bool flag = dlgEquipInheritAttri.GetAttributeType() == addonType;
				bool full = false;
				dlgEquipInheritAttri.ShowSelectInfo(flag);
				if (flag)
				{
					addAttri = GetAddAttriDes((int)dlgEquipInheritAttri.GetAttributeType(), EquipAddon[i].isInt, SwitchInheritBtn.IsChecked());
				}
				dlgEquipInheritAttri.ShowAddAttribute(flag, addAttri, full);
			}
		}
	}

	private void EffectFly(int index, float last, float second)
	{
		if (mInheritEffectNodes != null && mInheritEffectNodes.Length > index)
		{
			InheritEffectNode inheritEffectNode = mInheritEffectNodes[index];
			if (inheritEffectNode != null)
			{
				inheritEffectNode.mFireEffect = true;
				inheritEffectNode.mInheritEffectNodeBegin.SetActive(true);
				inheritEffectNode.mInheritEffectNodeEnd.transform.localPosition = new Vector3((last - 0.5f) * (float)inheritEffectNode.mSlider.foregroundWidget.width + inheritEffectNode.mSlider.transform.localPosition.x, inheritEffectNode.mSlider.transform.localPosition.y, 0f);
				Vector3 position = inheritEffectNode.mInheritEffectNodeBegin.transform.position;
				Vector3 position2 = inheritEffectNode.mInheritEffectNodeEnd.transform.position;
				Vector3 vector = position2 - position;
				UEUITools.MoveOnRandomBezier(v3: new Vector3(0.5f * vector.x + position.x, position.y, 0f), v4: new Vector3(position2.x, position.y + 0.5f * vector.y, 0f), obj: inheritEffectNode.mInheritEffectNodeBegin, fromPos: position, toPos: position2, flyTime: 0.25f);
				inheritEffectNode.mFlyBegin = Time.realtimeSinceStartup;
				inheritEffectNode.mInheritEffectNodeEndSecond.transform.localPosition = new Vector3((second - 0.5f) * (float)inheritEffectNode.mSlider.foregroundWidget.width + inheritEffectNode.mSlider.transform.localPosition.x, inheritEffectNode.mSlider.transform.localPosition.y, 0f);
			}
		}
	}

	private void PlayAttriSliderTween(DlgGridView view, EventDelegate.Callback callback, ref bool isPlay)
	{
		List<AddonProp> refineAddonProps = mSelectItem.GetRefineAddonProps();
		for (int i = 0; i < view.GetCellCount(); i++)
		{
			DlgEquipInheritAttri dlgEquipInheritAttri = view.GetCell(i) as DlgEquipInheritAttri;
			if (!(dlgEquipInheritAttri != null) || dlgEquipInheritAttri.GetAttributeType() != mSelectAddonType)
			{
				continue;
			}
			float value = dlgEquipInheritAttri.Slider.value;
			UEUITools.ResetTween(dlgEquipInheritAttri, mTweenGroup, true);
			UEUITools.PlayTween(dlgEquipInheritAttri, mTweenGroup);
			for (int j = 0; j < refineAddonProps.Count; j++)
			{
				if (refineAddonProps[j] == null || refineAddonProps[j].type != mSelectAddonType)
				{
					continue;
				}
				float progressValue = GetProgressValue(refineAddonProps[j]);
				if (value != progressValue)
				{
					if (callback != null)
					{
						EventDelegate del = new EventDelegate(callback);
						dlgEquipInheritAttri.Tween.AddOnFinished(del);
						isPlay = true;
					}
					dlgEquipInheritAttri.PlaySliderTween(value, progressValue);
					EffectFly(i, value, progressValue);
				}
				break;
			}
		}
	}

	private int GetSpecialItemNeedNum()
	{
		if (mSelectItem != null)
		{
			int curAddonIntervalLevel = GetCurAddonIntervalLevel(mSelectItem);
			if (curAddonIntervalLevel > 0)
			{
				return mMergeEquipConfig.stage_consume_num[curAddonIntervalLevel - 1];
			}
		}
		return 0;
	}

	private int GetCurAddonIntervalLevel(UEIvtrEquip equip)
	{
		if (!equip.DynaData.equip_advance.CanEquipAdvance())
		{
			return 1;
		}
		List<AddonProp> refineAddonProps = equip.GetRefineAddonProps();
		if (equip.DynaData.equip_advance.CanEquipAdvance() && mEquipTrainConfig != null && mSelectAddonType != 0)
		{
			for (int i = 0; i < refineAddonProps.Count; i++)
			{
				if (refineAddonProps[i].type != mSelectAddonType)
				{
					continue;
				}
				for (int j = 0; j < mEquipTrainConfig.Length; j++)
				{
					float addonValue = GetAddonValue(refineAddonProps[i]);
					float refine_prop_add = mEquipTrainConfig[j].refine_prop_add;
					float highNum = GetHighNum(refineAddonProps[i].refineAddonConf.high, refine_prop_add, refineAddonProps[i].isInt);
					if (!(Math.Abs(addonValue - highNum) < 0.0001f) && addonValue < highNum)
					{
						return j + 1;
					}
				}
			}
		}
		return 0;
	}

	private float GetProgressValue(AddonProp addon)
	{
		float num = GetAddonValue(addon) / GetAddonHighValue(mSelectItem, addon);
		return (!(num > 1f)) ? num : 1f;
	}

	private float GetAddonValue(AddonProp addon)
	{
		return (!addon.isInt) ? addon.floatValue : ((float)addon.intValue);
	}

	private float GetAddonHighValue(UEIvtrEquip equip, AddonProp addon)
	{
		if (mSelectItem == null)
		{
			return 0f;
		}
		float high = addon.refineAddonConf.high;
		float equipMergeStrengthenFactor = equip.GetEquipMergeStrengthenFactor();
		return GetHighNum(high, equipMergeStrengthenFactor, addon.isInt);
	}

	private float GetHighNum(float high, float ratio, bool isInt)
	{
		high *= 1f + ratio;
		if (isInt)
		{
			high = UEMathUtil.FloatToInt(high, 0.001f);
		}
		return high;
	}

	private void ClearGemAttri(List<AddonProp> addon)
	{
		for (int i = 0; i < addon.Count; i++)
		{
			if (addon[i].type == 64)
			{
				addon.RemoveAt(i);
				break;
			}
		}
	}
}
