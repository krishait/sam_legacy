using System.Collections.Generic;
using System.Xml;

public class UEBuffLevelShowConfig : UEXmlConfigBase
{
	public Dictionary<int, BuffLevelShowInfo> _buffLevelShowContainer = new Dictionary<int, BuffLevelShowInfo>();

	public Dictionary<int, BuffLevelShowInfo> _buffBtnShowContainer = new Dictionary<int, BuffLevelShowInfo>();

	public BuffLevelShowInfo GetBuffLevelShowInfo(int buffId)
	{
		BuffLevelShowInfo value = null;
		_buffLevelShowContainer.TryGetValue(buffId, out value);
		return value;
	}

	public BuffLevelShowInfo GetBuffBtnShowInfo(int buffId)
	{
		BuffLevelShowInfo value = null;
		_buffBtnShowContainer.TryGetValue(buffId, out value);
		return value;
	}

	public void GetResPathByProfession(int profession, int branch, ref string levelEffectPath, ref string levelMaxEffectPath, ref string btnEffectPath)
	{
		if (branch == 0)
		{
			branch = 1;
		}
		List<int> list = new List<int>(_buffLevelShowContainer.Keys);
		for (int i = 0; i < list.Count; i++)
		{
			BuffLevelShowInfo value = null;
			_buffLevelShowContainer.TryGetValue(list[i], out value);
			if (value == null)
			{
				continue;
			}
			for (int j = 0; j < value.proBranchList.Count; j++)
			{
				if (value.proBranchList[j].profession == profession && value.proBranchList[j].branch == branch)
				{
					levelEffectPath = value.levelEffectPath;
					levelMaxEffectPath = value.MaxEffectPath;
					btnEffectPath = value.btnEffectPath;
				}
			}
		}
	}

	protected override void ParseData(XmlDocument document)
	{
		_buffLevelShowContainer.Clear();
		_buffBtnShowContainer.Clear();
		XmlElement xmlElement = document["List"];
		foreach (XmlElement item in xmlElement)
		{
			BuffLevelShowInfo buffLevelShowInfo = new BuffLevelShowInfo();
			buffLevelShowInfo.levelBuffId = UEXmlTools.GetInt(item, "levelBuffId");
			int[] intArray = UEXmlTools.GetIntArray(item, "profession");
			int num = intArray.Length / 2;
			for (int i = 0; i < num; i++)
			{
				buffLevelShowInfo.AddProfBranch(intArray[i * 2], intArray[i * 2 + 1]);
			}
			buffLevelShowInfo.maxBuffId = UEXmlTools.GetInt(item, "maxBuffId");
			buffLevelShowInfo.levelEffectPath = item.SelectSingleNode("levelEffectPath").InnerText;
			buffLevelShowInfo.MaxEffectPath = item.SelectSingleNode("levelMaxEffectPath").InnerText;
			buffLevelShowInfo.btnEffectPath = item.SelectSingleNode("btnEffectPath").InnerText;
			if (!_buffLevelShowContainer.ContainsKey(buffLevelShowInfo.levelBuffId))
			{
				_buffLevelShowContainer.Add(buffLevelShowInfo.levelBuffId, buffLevelShowInfo);
			}
			if (!_buffBtnShowContainer.ContainsKey(buffLevelShowInfo.maxBuffId))
			{
				_buffBtnShowContainer.Add(buffLevelShowInfo.maxBuffId, buffLevelShowInfo);
			}
		}
	}
}
