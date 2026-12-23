using System;
using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class DlgTipMan : DlgPanel
{
	[Serializable]
	public class TipProperty
	{
		public Color msgColor;

		public int bgWidth;

		public Color bgColor;

		public int tweenGroupID;

		public bool IgnoreSameMsg = true;

		public string[] ExceptDialogs;

		public string[] ShowObjNames;

		public string[] HideObjNames;

		public string iconName;
	}

	[Serializable]
	public class ItemQualitySetting
	{
		public bool ChangeTextColor;

		public bool ChangeBgColor;

		public Color[] qualityColors = new Color[8];

		public int[] qualityTweenGroup = new int[8];
	}

	public enum MessageType
	{
		ERROR = 0,
		SUCCES = 1,
		SPECIAL = 2
	}

	public class PlayerPropInc
	{
		public float num;

		public bool isPercent;

		public bool isSpeed;

		public string name;

		public string icon;

		public string GetMsg()
		{
			if (isSpeed)
			{
				string text = string.Format(UEGlobal.GetString("SPEED_UNIT"), num);
			}
			else if (isPercent)
			{
				string text = UEGlobal.GetMasterOrResistString((int)num);
			}
			else
			{
				string text = num.ToString();
			}
			return name + "[00FF00]+" + num + "[-]";
		}
	}

	private const int MAX_PROP_NUM = 3;

	private const string PROP_SPACE = "    ";

	public GameObject CellRoot;

	public int MaxCount = 5;

	public float StayTime = 3f;

	public float AlphaChangeTime = 1f;

	public float CellDistY = 54f;

	public TipProperty ErrorProperty;

	public TipProperty SuccessProperty;

	public TipProperty ItemProperty;

	public TipProperty EquipProperty;

	public ItemQualitySetting ItemQuality;

	public TipProperty MoneyProperty;

	public TipProperty BindCashProperty;

	public TipProperty CashProperty;

	public TipProperty StrengthProperty;

	public TipProperty AchievePointProperty;

	public TipProperty FlowerProperty;

	public TipProperty ReputationProperty;

	private GameObject mPromptCellPrefab;

	private Queue<DlgTipCell> mCellQueue = new Queue<DlgTipCell>();

	private UIResPool mResPool;

	public override void OnInit()
	{
		base.OnInit();
		mPromptCellPrefab = GetDialog<DlgTipCell>().gameObject;
		mPromptCellPrefab.transform.parent = base.transform;
		mPromptCellPrefab.SetActive(false);
		mResPool = new UIResPool(base.gameObject, mPromptCellPrefab, MaxCount);
	}

	public int GetTipCount()
	{
		int num = 0;
		if (mCellQueue != null)
		{
			Queue<DlgTipCell>.Enumerator enumerator = mCellQueue.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.IsShow())
				{
					num++;
				}
			}
		}
		return num;
	}

	private void ShowTip(string msg, TipProperty property)
	{
		if (string.IsNullOrEmpty(msg))
		{
			UELogMan.LogError("msg cannot be null or empty !");
		}
		else
		{
			if (property == null)
			{
				return;
			}
			if (property.ExceptDialogs != null && property.ExceptDialogs.Length > 0)
			{
				for (int i = 0; i < property.ExceptDialogs.Length; i++)
				{
					if (!string.IsNullOrEmpty(property.ExceptDialogs[i]))
					{
						DlgPanel dialog = UEGlobal.GetUIMan().GetDialog(property.ExceptDialogs[i]);
						if (dialog != null && dialog.IsShow())
						{
							Hide();
							return;
						}
					}
				}
			}
			CreateMessage(msg, property);
		}
	}

	public void ShowMoneyTip(long amount)
	{
		DlgLottery dialog = UEGlobal.GetUIMan().GetDialog<DlgLottery>();
		if (!(dialog != null))
		{
			ShowTip(GetResMsg(amount), MoneyProperty);
		}
	}

	public void ShowBindCashTip(long amount)
	{
		DlgLottery dialog = UEGlobal.GetUIMan().GetDialog<DlgLottery>();
		if (!(dialog != null))
		{
			ShowTip(GetResMsg(amount), BindCashProperty);
		}
	}

	public void ShowCashTip(long amount)
	{
		DlgLottery dialog = UEGlobal.GetUIMan().GetDialog<DlgLottery>();
		if (!(dialog != null))
		{
			ShowTip(GetResMsg(amount), CashProperty);
		}
	}

	public void ShowStrengthTip(long amount)
	{
		ShowTip(GetResMsg(amount), StrengthProperty);
	}

	public void ShowAchievePointTip(long amount)
	{
		ShowTip(GetResMsg(amount), AchievePointProperty);
	}

	private string GetResMsg(long amount)
	{
		return string.Format(UEGlobal.GetString("NOTYFY_RES"), amount);
	}

	public void ShowItemTip(UEIvtrItem item, int count)
	{
		if (item == null || count < 1)
		{
			return;
		}
		string arg = ((ItemQuality == null || !ItemQuality.ChangeTextColor) ? item.GetLinkName() : item.GetLinkNameWithColor());
		string msg = null;
		if (count == 1)
		{
			msg = string.Format(UEGlobal.GetString("NOTYFY_ITEM_ONE"), arg, count);
		}
		else if (item.Count > 1)
		{
			msg = string.Format(UEGlobal.GetString("NOTYFY_ITEM_MUL"), arg, count);
		}
		if (ItemProperty != null && EquipProperty != null)
		{
			if (ItemQuality != null && ItemQuality.ChangeBgColor)
			{
				ItemProperty.bgColor = ItemQuality.qualityColors[item.Quality];
				EquipProperty.bgColor = ItemQuality.qualityColors[item.Quality];
			}
			if (ItemQuality != null && ItemQuality.ChangeBgColor)
			{
				ItemProperty.tweenGroupID = ItemQuality.qualityTweenGroup[item.Quality];
				EquipProperty.tweenGroupID = ItemQuality.qualityTweenGroup[item.Quality];
			}
			if (item.IsEquipment())
			{
				ShowTip(msg, EquipProperty);
			}
			else
			{
				ShowTip(msg, ItemProperty);
			}
		}
	}

	public void ShowFlowerTip(string msg)
	{
		ShowTip(msg, FlowerProperty);
	}

	public void ShowReputationTip(int amount, string iconName)
	{
		ReputationProperty.iconName = iconName;
		ShowTip(GetResMsg(amount), ReputationProperty);
	}

	public void ShowErrorTip(string msg)
	{
		ShowTip(msg, ErrorProperty);
	}

	public void ShowSuccessTip(string msg)
	{
		ShowTip(msg, SuccessProperty);
	}

	protected void CreateMessage(string msg, TipProperty property)
	{
		DlgTipCell dlgTipCell = null;
		if (mCellQueue != null && mCellQueue.Count > 0)
		{
			dlgTipCell = mCellQueue.ToArray()[mCellQueue.Count - 1];
		}
		if (property.IgnoreSameMsg && dlgTipCell != null && dlgTipCell.GetMsg() == msg)
		{
			dlgTipCell.Init(msg, property.msgColor, property.bgWidth, property.bgColor, property.tweenGroupID, property.ShowObjNames, property.HideObjNames, StayTime, AlphaChangeTime, property.iconName);
			dlgTipCell.Show();
			dlgTipCell.StartToChange();
			return;
		}
		if (mCellQueue.Count >= MaxCount)
		{
			DlgTipCell dlgTipCell2 = mCellQueue.Dequeue();
			if (dlgTipCell2 != null)
			{
				mResPool.ReleaseRes(dlgTipCell2.gameObject);
			}
		}
		Queue<DlgTipCell>.Enumerator enumerator = mCellQueue.GetEnumerator();
		while (enumerator.MoveNext())
		{
			enumerator.Current.transform.localPosition += new Vector3(0f, CellDistY, 0f);
		}
		DlgTipCell dlgTipCell3 = CreateCell(msg, property.msgColor, property.bgWidth, property.bgColor, property.tweenGroupID, property.ShowObjNames, property.HideObjNames, property.iconName);
		UEMonoTools.SetChildIdentity(CellRoot, dlgTipCell3.gameObject);
		dlgTipCell3.Show();
		dlgTipCell3.StartToChange();
		mCellQueue.Enqueue(dlgTipCell3);
	}

	protected DlgTipCell CreateCell(string msg, Color msgColor, int bgWidth, Color bgColor, int tweenGroupID, string[] ShowObjNames, string[] HideObjNames, string iconName)
	{
		DlgTipCell dlgTipCell = null;
		if (mResPool != null)
		{
			GameObject res = mResPool.GetRes();
			res.SetActive(true);
			dlgTipCell = res.GetComponent<DlgTipCell>();
			dlgTipCell.Init(msg, msgColor, bgWidth, bgColor, tweenGroupID, ShowObjNames, HideObjNames, StayTime, AlphaChangeTime, iconName);
		}
		return dlgTipCell;
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mCellQueue = null;
	}
}
