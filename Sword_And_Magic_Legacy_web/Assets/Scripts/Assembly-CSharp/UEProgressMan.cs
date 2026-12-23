using System.Collections.Generic;
using UEEngine;

public class UEProgressMan
{
	public delegate void FullDelegate();

	public enum DlgProgressType
	{
		Default = 0,
		Gather = 1,
		Operateing = 2,
		UseItem = 3,
		Skill = 4,
		Transport = 5,
		BackTown = 6,
		CoupleTrans = 7,
		Count = 8
	}

	private Dictionary<DlgProgressType, UEProgressDescriptorBase> mDescriptors = new Dictionary<DlgProgressType, UEProgressDescriptorBase>();

	public UEProgressDescriptorBase GetDescriptorByType(DlgProgressType type)
	{
		if (mDescriptors.ContainsKey(type))
		{
			return mDescriptors[type];
		}
		return null;
	}

	public UEProgressDescriptorBase GetCurShowProgress()
	{
		UEProgressDescriptorBase result = null;
		for (int i = 0; i < 8; i++)
		{
			if (mDescriptors.ContainsKey((DlgProgressType)i) && mDescriptors[(DlgProgressType)i].IsActive())
			{
				result = mDescriptors[(DlgProgressType)i];
			}
		}
		return result;
	}

	public string GetDefaultTile(DlgProgressType type)
	{
		string empty = string.Empty;
		switch (type)
		{
		case DlgProgressType.Gather:
			return UEGlobal.GetString("PROGRESS_GATHER");
		case DlgProgressType.Operateing:
			return UEGlobal.GetString("PROGRESS_OPERATE");
		case DlgProgressType.Skill:
			return UEGlobal.GetString("PROGRESS_SKILL");
		case DlgProgressType.UseItem:
			return UEGlobal.GetString("PROGRESS_USEITEM");
		case DlgProgressType.Transport:
			return UEGlobal.GetString("PROGRESS_TRANSPORT");
		case DlgProgressType.BackTown:
			return UEGlobal.GetString("PROGRESS_BACKTOWN");
		case DlgProgressType.CoupleTrans:
			return UEGlobal.GetString("PROGRESS_COUPLE_TRANS");
		default:
			return UEGlobal.GetString("PROGRESS_DEFAULT");
		}
	}

	public void Show(DlgProgressType type, float cur, float max, bool hideIfFull = true, bool froward = true, FullDelegate callback = null)
	{
		UEProgressDescriptorBase uEProgressDescriptorBase = AddDescriptor(type);
		uEProgressDescriptorBase.Show(cur, max, hideIfFull, froward, callback);
		UEGlobal.GetUIMan().OpenDialog<DlgProgressBar>();
		UELogMan.LogError("show Dlgprogress, type=" + type);
	}

	public void Show(DlgProgressType type, float cur, float max, string title, bool hideIfFull = true, bool froward = true, FullDelegate callback = null)
	{
		UEProgressDescriptorBase uEProgressDescriptorBase = AddDescriptor(type);
		uEProgressDescriptorBase.Show(cur, max, title, hideIfFull, froward, callback);
		UEGlobal.GetUIMan().OpenDialog<DlgProgressBar>();
	}

	public void Hide(DlgProgressType type)
	{
		UEProgressDescriptorBase descriptorByType = GetDescriptorByType(type);
		if (descriptorByType != null)
		{
			descriptorByType.Hide();
		}
	}

	private UEProgressDescriptorBase AddDescriptor(DlgProgressType type)
	{
		UEProgressDescriptorBase uEProgressDescriptorBase;
		if (!mDescriptors.ContainsKey(type))
		{
			uEProgressDescriptorBase = new UEProgressDescriptorBase(type);
			mDescriptors[type] = uEProgressDescriptorBase;
		}
		else
		{
			uEProgressDescriptorBase = mDescriptors[type];
		}
		return uEProgressDescriptorBase;
	}

	public void Tick(float detailTime)
	{
		Dictionary<DlgProgressType, UEProgressDescriptorBase>.Enumerator enumerator = mDescriptors.GetEnumerator();
		while (enumerator.MoveNext())
		{
			UEProgressDescriptorBase value = enumerator.Current.Value;
			if (value != null && value.IsActive())
			{
				value.Tick(detailTime);
			}
		}
	}
}
