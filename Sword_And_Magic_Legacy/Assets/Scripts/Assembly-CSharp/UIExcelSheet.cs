using System;
using System.Collections.Generic;
using System.Xml;
using UEEngine;

public class UIExcelSheet
{
	public const int TITLE_LINE_NUM = 4;

	public int index;

	public string name;

	private UIDataType mType;

	public Dictionary<int, UIDataBase> DataDict { get; set; }

	public UIExcelSheet(UIDataType type)
	{
		mType = type;
		DataDict = new Dictionary<int, UIDataBase>();
	}

	private string[] GetInnerTexts(XmlNode eachRow, XmlNamespaceManager nsMgr)
	{
		XmlNodeList xmlNodeList = eachRow.SelectNodes("ns:Cell", nsMgr);
		string[] array = new string[xmlNodeList.Count];
		for (int i = 0; i < xmlNodeList.Count; i++)
		{
			XmlNode xmlNode = xmlNodeList[i];
			XmlNode xmlNode2 = xmlNode.SelectSingleNode("ns:Data", nsMgr);
			if (xmlNode2 != null && !string.IsNullOrEmpty(xmlNode2.InnerText))
			{
				array[i] = xmlNode2.InnerText.Trim();
			}
		}
		return array;
	}

	private bool ExistContent(string[] innerTexts)
	{
		if (innerTexts == null)
		{
			return false;
		}
		for (int i = 0; i < innerTexts.Length; i++)
		{
			if (!string.IsNullOrEmpty(innerTexts[i]))
			{
				return true;
			}
		}
		return false;
	}

	private bool LoadUseReflection(XmlNodeList rows, XmlNamespaceManager nsMgr)
	{
		List<string> list = new List<string>();
		string[] innerTexts = GetInnerTexts(rows[1], nsMgr);
		if (innerTexts != null)
		{
			list.AddRange(innerTexts);
		}
		List<string> list2 = new List<string>();
		innerTexts = GetInnerTexts(rows[2], nsMgr);
		if (innerTexts != null)
		{
			list2.AddRange(innerTexts);
		}
		if (list.Count != list2.Count)
		{
			UELogMan.LogError(string.Concat("Load Xml Error : names.Count != types.Count, type == ", mType, ", names.Count == ", list.Count, ", types.Count == ", list2.Count));
			return false;
		}
		int count = list.Count;
		for (int i = 4; i < rows.Count; i++)
		{
			innerTexts = GetInnerTexts(rows[i], nsMgr);
			if (!ExistContent(innerTexts))
			{
				continue;
			}
			UIDataBase uIDataBase = UIDataMan.CreateTypeData(mType);
			if (uIDataBase == null)
			{
				continue;
			}
			if (innerTexts.Length >= count)
			{
				uIDataBase.id = -1;
				for (int j = 0; j < count; j++)
				{
					try
					{
						if (j < list.Count)
						{
							string text = null;
							if (j >= 0 && j < innerTexts.Length)
							{
								text = innerTexts[j];
							}
							uIDataBase.SetField(list[j], list2[j], innerTexts[j]);
						}
						else
						{
							UELogMan.LogError("type == " + mType.ToString() + " j == " + j + ", names.Count == " + list.Count + ", types.Count == " + list2.Count);
						}
					}
					catch (Exception ex)
					{
						UELogMan.LogError(string.Concat("Load Xml Error : type == ", mType, ", row == ", i + 1, ", col == ", j + 1, "\n", ex.ToString()));
					}
				}
				if (uIDataBase.id >= 0)
				{
					if (DataDict.ContainsKey(uIDataBase.id))
					{
						UELogMan.LogError(string.Concat(mType, " already contains key : ", uIDataBase.id));
					}
					else
					{
						DataDict.Add(uIDataBase.id, uIDataBase);
					}
				}
				continue;
			}
			UELogMan.LogError(string.Concat("Load (", mType, ".xml) Error : Exist empty value , row == ", i + 1, ", id = ", innerTexts[0]));
			return false;
		}
		return true;
	}

	public bool LoadData(XmlNodeList rows, XmlNamespaceManager nsMgr)
	{
		for (int i = 4; i < rows.Count; i++)
		{
			string[] innerTexts = GetInnerTexts(rows[i], nsMgr);
			if (!LoadLine(innerTexts))
			{
			}
		}
		return true;
	}

	private bool LoadLine(string[] lineDatas)
	{
		if (!ExistContent(lineDatas))
		{
			return false;
		}
		UIDataBase uIDataBase = UIDataMan.CreateTypeData(mType);
		if (uIDataBase != null)
		{
			uIDataBase.LoadData(lineDatas);
			if (uIDataBase.id >= 0)
			{
				if (DataDict.ContainsKey(uIDataBase.id))
				{
					UELogMan.LogError(string.Concat(mType, " already contains key : ", uIDataBase.id));
					return false;
				}
				DataDict.Add(uIDataBase.id, uIDataBase);
			}
		}
		return true;
	}

	public UIDataBase GetData(int id)
	{
		UIDataBase value;
		DataDict.TryGetValue(id, out value);
		return value;
	}

	public bool LoadData(string[] lineDatas, int index)
	{
		if (index >= 4)
		{
			return LoadLine(lineDatas);
		}
		return true;
	}
}
