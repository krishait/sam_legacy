using System.Collections.Generic;
using System.Xml;

public class UIExcel
{
	private UIDataType mType;

	private List<UIExcelSheet> mLstSheet = new List<UIExcelSheet>();

	public int SheetCount
	{
		get
		{
			return mLstSheet.Count;
		}
	}

	public UIExcel(UIDataType type)
	{
		mType = type;
	}

	public UIDataBase GetData(int id, int sheetIndex)
	{
		if (sheetIndex >= 0 && sheetIndex < mLstSheet.Count && mLstSheet[sheetIndex] != null)
		{
			return mLstSheet[sheetIndex].GetData(id);
		}
		return null;
	}

	public string GetSheetName(int sheetIndex)
	{
		if (sheetIndex >= 0 && sheetIndex < mLstSheet.Count && mLstSheet[sheetIndex] != null)
		{
			return mLstSheet[sheetIndex].name;
		}
		return null;
	}

	public UIExcelSheet GetSheet(int sheetIndex)
	{
		if (sheetIndex >= 0 && sheetIndex < mLstSheet.Count)
		{
			return mLstSheet[sheetIndex];
		}
		return null;
	}

	public Dictionary<int, UIDataBase> GetDataDic(int sheetIndex)
	{
		if (sheetIndex >= 0 && sheetIndex < mLstSheet.Count && mLstSheet[sheetIndex] != null)
		{
			return mLstSheet[sheetIndex].DataDict;
		}
		return null;
	}

	public List<T> GetDataList<T>(int sheetIndex = 0) where T : UIDataBase
	{
		List<T> list = new List<T>();
		Dictionary<int, UIDataBase> dataDic = GetDataDic(sheetIndex);
		if (dataDic != null)
		{
			Dictionary<int, UIDataBase>.Enumerator enumerator = dataDic.GetEnumerator();
			while (enumerator.MoveNext())
			{
				list.Add(enumerator.Current.Value as T);
			}
		}
		return list;
	}

	public List<List<T>> GetDataLists<T>() where T : UIDataBase
	{
		List<List<T>> list = new List<List<T>>();
		for (int i = 0; i < SheetCount; i++)
		{
			list.Add(GetDataList<T>(i));
		}
		return list;
	}

	public bool LoadData(XmlNodeList sheets, XmlNamespaceManager nsMgr)
	{
		bool flag = true;
		for (int i = 0; i < sheets.Count; i++)
		{
			XmlNode xmlNode = sheets[i];
			UIExcelSheet uIExcelSheet = new UIExcelSheet(mType);
			XmlNodeList rows = xmlNode.SelectNodes("ns:Table/ns:Row", nsMgr);
			if (!uIExcelSheet.LoadData(rows, nsMgr) && flag)
			{
				flag = false;
			}
			uIExcelSheet.index = i;
			XmlElement xmlElement = xmlNode as XmlElement;
			XmlAttribute attributeNode = xmlElement.GetAttributeNode("ss:Name");
			if (attributeNode != null)
			{
				uIExcelSheet.name = attributeNode.Value;
			}
			mLstSheet.Add(uIExcelSheet);
		}
		return flag;
	}

	public bool LoadData(List<string> lines)
	{
		if (lines != null)
		{
			int num = 0;
			UIExcelSheet uIExcelSheet = null;
			int num2 = 0;
			for (int i = 0; i < lines.Count; i++)
			{
				if (!string.IsNullOrEmpty(lines[i]))
				{
					string[] array = lines[i].Split('\t');
					string sheetName;
					if (IsSheetName(array, out sheetName))
					{
						num2++;
						uIExcelSheet = new UIExcelSheet(mType);
						uIExcelSheet.index = num2 - 1;
						uIExcelSheet.name = GetSheetName(sheetName);
						num = 0;
						mLstSheet.Add(uIExcelSheet);
					}
					else if (uIExcelSheet != null)
					{
						uIExcelSheet.LoadData(array, num);
						num++;
					}
				}
			}
		}
		return true;
	}

	private string GetSheetName(string sheetName)
	{
		uint result;
		if (uint.TryParse(sheetName, out result))
		{
			string textByID = UIDataMan.GetTextByID(mType, result);
			if (!string.IsNullOrEmpty(textByID))
			{
				return textByID;
			}
			return result.ToString();
		}
		return sheetName;
	}

	private bool IsSheetName(string[] lineText, out string sheetName)
	{
		sheetName = null;
		if (lineText != null && lineText.Length == 1 && !string.IsNullOrEmpty(lineText[0]) && lineText[0].StartsWith("<") && lineText[0].EndsWith(">"))
		{
			sheetName = lineText[0].Substring(1, lineText[0].Length - 2);
			return true;
		}
		return false;
	}
}
