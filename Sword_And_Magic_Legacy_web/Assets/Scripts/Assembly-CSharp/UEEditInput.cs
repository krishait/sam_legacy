using System.Collections.Generic;

public class UEEditInput
{
	protected Dictionary<UEEditItemType, List<UEEditItemBase>> mItemSet;

	protected UIInput mInput;

	public UEEditInput(UIInput input)
	{
		mInput = input;
		mItemSet = new Dictionary<UEEditItemType, List<UEEditItemBase>>();
	}

	public void SetInput(UIInput input)
	{
		mInput = input;
	}

	public int GetItemCount(UEEditItemType type)
	{
		List<UEEditItemBase> value;
		if (!mItemSet.TryGetValue(type, out value))
		{
			return 0;
		}
		if (value != null)
		{
			if (value.Count > 0)
			{
				List<UEEditItemBase> list = new List<UEEditItemBase>();
				for (int i = 0; i < value.Count; i++)
				{
					if (!mInput.value.Contains(value[i].Name))
					{
						list.Add(value[i]);
					}
				}
				if (list.Count > 0)
				{
					for (int j = 0; j < list.Count; j++)
					{
						value.Remove(list[j]);
					}
				}
			}
			return value.Count;
		}
		return 0;
	}

	public int GetAllLinkItemCount()
	{
		return GetItemCount(UEEditItemType.IvtrItem) + GetItemCount(UEEditItemType.InputCoord) + GetItemCount(UEEditItemType.HomeInputCoord);
	}

	public void AddItem(UEEditItemBase item)
	{
		List<UEEditItemBase> value;
		if (!mItemSet.TryGetValue(item.EditType, out value))
		{
			value = new List<UEEditItemBase>();
			mItemSet.Add(item.EditType, value);
		}
		if (!value.Contains(item))
		{
			value.Add(item);
		}
		AppendItemText(item.Name);
	}

	private void AppendItemText(string strText)
	{
		if (mInput != null)
		{
			mInput.value += strText;
		}
	}

	public string GetLinkText(ref string text)
	{
		string text2 = GetText();
		if (text != null)
		{
			text = string.Empty + text2;
		}
		if (mItemSet != null)
		{
			List<UEEditItemType> list = new List<UEEditItemType>(mItemSet.Keys);
			for (int i = 0; i < list.Count; i++)
			{
				List<UEEditItemBase> value;
				if (!mItemSet.TryGetValue(list[i], out value) || value == null || value.Count <= 0)
				{
					continue;
				}
				for (int j = 0; j < value.Count; j++)
				{
					if (value[j] != null)
					{
						text2 = text2.Replace(value[j].Name, value[j].GetText());
					}
				}
			}
		}
		return text2;
	}

	public string GetText()
	{
		if (mInput == null)
		{
			return string.Empty;
		}
		string input = UEUITools.StripSymbols(mInput.value);
		return UEGlobal.FilterBadWords(input);
	}

	public void SetText(string strText)
	{
		if (mInput != null)
		{
			mInput.value = strText;
		}
	}

	public void SetFocus(bool isFocus)
	{
		if (mInput != null)
		{
			mInput.isSelected = isFocus;
		}
	}

	public bool IsEmpty()
	{
		if (mInput == null)
		{
			return true;
		}
		if (string.IsNullOrEmpty(mInput.value))
		{
			return true;
		}
		if (string.IsNullOrEmpty(mInput.value.Trim()))
		{
			return true;
		}
		return false;
	}

	public void Clear()
	{
		if (mInput != null)
		{
			mInput.value = string.Empty;
		}
		if (mItemSet != null)
		{
			mItemSet.Clear();
		}
	}
}
