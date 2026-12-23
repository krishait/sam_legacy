using System;
using System.Reflection;
using UEEngine;

public class UIDataBase
{
	public int id;

	public UIDataType dataType;

	protected string[] mData;

	protected int mCurIdx;

	public bool SetField(string fieldName, string fieldType, string fieldValue)
	{
		object value = null;
		try
		{
			if (string.IsNullOrEmpty(fieldType))
			{
				UELogMan.LogError("fieldValue error : fieldName == " + fieldName + ", fieldType is empty !!! fieldValue == " + fieldValue);
				return false;
			}
			bool flag = string.IsNullOrEmpty(fieldValue);
			switch (fieldType.ToLower())
			{
			case "string":
				value = ((!flag && !fieldValue.Equals("null")) ? fieldValue : string.Empty);
				break;
			case "int":
			{
				int result2;
				if (flag || !int.TryParse(fieldValue, out result2))
				{
					result2 = 0;
				}
				value = result2;
				break;
			}
			case "float":
			{
				float result;
				if (flag || !float.TryParse(fieldValue, out result))
				{
					result = 0f;
				}
				value = result;
				break;
			}
			default:
				value = fieldValue;
				break;
			}
		}
		catch (Exception ex)
		{
			UELogMan.LogError("fieldValue error : fieldName == " + fieldName + ", fieldType == " + fieldType + ", fieldValue == " + fieldValue + ", " + ex.ToString());
		}
		FieldInfo field = GetType().GetField(fieldName);
		if (field == null)
		{
			UELogMan.LogError("cannot find field " + fieldName + " in class " + GetType().ToString());
			return false;
		}
		field.SetValue(this, Convert.ChangeType(value, field.FieldType));
		return true;
	}

	public bool LoadData(string[] data)
	{
		mData = data;
		mCurIdx = 0;
		ReadBase();
		ReadData();
		return true;
	}

	private void ReadBase()
	{
		id = ReadInt();
	}

	protected virtual bool ReadData()
	{
		return true;
	}

	protected int ReadInt()
	{
		int result;
		if (int.TryParse(GetNextValue(), out result))
		{
			return result;
		}
		return 0;
	}

	protected uint ReadUInt()
	{
		uint result;
		if (uint.TryParse(GetNextValue(), out result))
		{
			return result;
		}
		return 0u;
	}

	protected string ReadString()
	{
		return GetNextValue();
	}

	protected string ReadStringByID()
	{
		uint result;
		if (uint.TryParse(GetNextValue(), out result))
		{
			string textByID = UIDataMan.GetTextByID(dataType, result);
			if (!string.IsNullOrEmpty(textByID))
			{
				return textByID;
			}
			return result.ToString();
		}
		return string.Empty;
	}

	protected float ReadFloat()
	{
		float result;
		if (float.TryParse(GetNextValue(), out result))
		{
			return result;
		}
		return -1f;
	}

	private string GetNextValue()
	{
		if (mData != null)
		{
			mCurIdx++;
			int num = mCurIdx - 1;
			if (num >= 0 && num < mData.Length)
			{
				if (!string.IsNullOrEmpty(mData[num]) && !mData[num].Equals("null"))
				{
					return mData[num];
				}
			}
			else
			{
				UELogMan.LogError(GetType().ToString() + ", id == " + id + ", UIData load error , index == " + num + ", mData.Length == " + mData.Length + ", mData == " + CommonUtility.ConvertListToString(mData));
			}
		}
		return string.Empty;
	}
}
