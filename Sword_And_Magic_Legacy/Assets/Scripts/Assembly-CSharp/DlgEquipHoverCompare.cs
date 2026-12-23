using System.Collections.Generic;
using UnityEngine;

public class DlgEquipHoverCompare : DlgChild
{
	private class PropCompareStruct
	{
		public string desc;

		public bool isInt;

		public uint type;

		public int curIntValue;

		public int destIntValue;

		public float curFloatValue;

		public float destFloatValue;
	}

	public UILabel _fightPoint;

	public DlgScrollView _scrollView;

	public GameObject _recommend;

	public UEIvtrEquip CurItem;

	public UEIvtrEquip DestItem;

	private List<string> mCompProps = new List<string>();

	public void Init(UEIvtrEquip curItem, UEIvtrEquip destItem)
	{
		CurItem = curItem;
		DestItem = destItem;
		if (CurItem != null)
		{
			if (_fightPoint != null)
			{
				int num = ((destItem != null) ? destItem.GetFinalFightPower(false) : 0);
				_fightPoint.text = GetCompareString(UEGlobal.GetString("FIGHT_POWER"), curItem.GetFinalFightPower(true), num, true, true);
			}
			mCompProps.Clear();
			AddAllCompareDesc();
			if (_scrollView != null)
			{
				_scrollView.Init(mCompProps.Count, OnCreateCellCallback);
				_scrollView.UpdateView();
			}
		}
	}

	private void OnCreateCellCallback(DlgGridCell cell, int index)
	{
		UILabel cellComponent = cell.GetCellComponent<UILabel>(0);
		if (cellComponent != null)
		{
			cellComponent.text = mCompProps[index];
		}
	}

	private void AddCompareString(string desc, float cur, float dest, bool isInt)
	{
		string compareString = GetCompareString(desc, cur, dest, isInt, false);
		if (!string.IsNullOrEmpty(compareString))
		{
			mCompProps.Add(compareString);
		}
	}

	private string GetCompareString(string desc, float cur, float dest, bool isInt, bool showNoDiff)
	{
		float num = cur - dest;
		if (!showNoDiff && num == 0f)
		{
			return null;
		}
		string text = null;
		text = (isInt ? num.ToString("0.##") : num.ToString("0.##"));
		string text2;
		string text3;
		if (num > 0f)
		{
			text2 = "[00ff00]";
			text3 = "+" + text;
		}
		else if (num < 0f)
		{
			text2 = "[ff0000]";
			text3 = string.Empty + text;
		}
		else
		{
			text2 = string.Empty;
			text3 = "+" + text;
		}
		if (!isInt)
		{
			text3 += "%";
		}
		return text2 + desc + text3;
	}

	private void AddAllCompareDesc()
	{
		List<PropCompareStruct> list = new List<PropCompareStruct>();
		Dictionary<uint, AddonProp> allPropDic = CurItem.GetAllPropDic(true);
		Dictionary<uint, AddonProp> dictionary = ((DestItem == null) ? new Dictionary<uint, AddonProp>() : DestItem.GetAllPropDic(false));
		Dictionary<uint, AddonProp>.Enumerator enumerator = dictionary.GetEnumerator();
		while (enumerator.MoveNext())
		{
			PropCompareStruct propCompareStruct = new PropCompareStruct();
			AddonProp value;
			if (allPropDic.TryGetValue(enumerator.Current.Key, out value))
			{
				propCompareStruct.desc = enumerator.Current.Value.GetPropTypeDesc();
				propCompareStruct.isInt = enumerator.Current.Value.isInt;
				propCompareStruct.type = enumerator.Current.Value.type;
				propCompareStruct.curIntValue = value.intValue;
				propCompareStruct.curFloatValue = value.floatValue;
				propCompareStruct.destIntValue = enumerator.Current.Value.intValue;
				propCompareStruct.destFloatValue = enumerator.Current.Value.floatValue;
			}
			else
			{
				propCompareStruct.desc = enumerator.Current.Value.GetPropTypeDesc();
				propCompareStruct.isInt = enumerator.Current.Value.isInt;
				propCompareStruct.type = enumerator.Current.Value.type;
				propCompareStruct.curIntValue = 0;
				propCompareStruct.curFloatValue = 0f;
				propCompareStruct.destIntValue = enumerator.Current.Value.intValue;
				propCompareStruct.destFloatValue = enumerator.Current.Value.floatValue;
			}
			list.Add(propCompareStruct);
		}
		enumerator = allPropDic.GetEnumerator();
		while (enumerator.MoveNext())
		{
			AddonProp value2;
			if (!dictionary.TryGetValue(enumerator.Current.Key, out value2))
			{
				PropCompareStruct propCompareStruct2 = new PropCompareStruct();
				propCompareStruct2.desc = enumerator.Current.Value.GetPropTypeDesc();
				propCompareStruct2.isInt = enumerator.Current.Value.isInt;
				propCompareStruct2.type = enumerator.Current.Value.type;
				propCompareStruct2.curIntValue = enumerator.Current.Value.intValue;
				propCompareStruct2.curFloatValue = enumerator.Current.Value.floatValue;
				propCompareStruct2.destIntValue = 0;
				propCompareStruct2.destFloatValue = 0f;
				list.Add(propCompareStruct2);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].type != 57)
			{
				if (UEGlobal.IsMasterOrResist((int)list[i].type))
				{
					AddCompareString(list[i].desc, UEGlobal.GetMasterOrResistFloat(list[i].curIntValue), UEGlobal.GetMasterOrResistFloat(list[i].destIntValue), false);
				}
				else if (list[i].isInt)
				{
					AddCompareString(list[i].desc, list[i].curIntValue, list[i].destIntValue, true);
				}
				else
				{
					AddCompareString(list[i].desc, list[i].curFloatValue * 100f, list[i].destFloatValue * 100f, false);
				}
			}
		}
	}

	public override void OnHide()
	{
		base.OnHide();
	}

	public override void OnShow()
	{
		base.OnShow();
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mCompProps = null;
	}
}
