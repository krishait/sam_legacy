using System;
using System.Collections.Generic;
using System.IO;
using UEEngine;
using UnityEngine;

public class SkillsMan
{
	public const string DATA_PATH = "Data&skills";

	public const bool SHOW_LOG = false;

	private Dictionary<uint, int>[] mSkillMaps = new Dictionary<uint, int>[5];

	protected List<SkillExpTypes.SKILL_DATA_BASE>[] mDataSkills = new List<SkillExpTypes.SKILL_DATA_BASE>[5];

	public SkillsMan()
	{
		for (int i = 0; i < 5; i++)
		{
			mSkillMaps[i] = new Dictionary<uint, int>();
			mDataSkills[i] = new List<SkillExpTypes.SKILL_DATA_BASE>();
		}
	}

	public bool IsPassiveSkill(uint id)
	{
		if (GetEssence(id) != null)
		{
			return GetEssence(id).type == 3;
		}
		return false;
	}

	public SkillExpTypes.SKILL_ESSENCE GetEssence(uint id)
	{
		return GetData(SkillExpTypes.SDATA_TYPE.SDT_SKILL_ESSENCE, id) as SkillExpTypes.SKILL_ESSENCE;
	}

	public SkillExpTypes.SKILL_PROCESS GetProcess(uint id)
	{
		return GetData(SkillExpTypes.SDATA_TYPE.SDT_SKILL_PROCESS, id) as SkillExpTypes.SKILL_PROCESS;
	}

	public SkillExpTypes.SKILL_EFFECT GetEffect(uint id)
	{
		return GetData(SkillExpTypes.SDATA_TYPE.SDT_SKILL_EFFECT, id) as SkillExpTypes.SKILL_EFFECT;
	}

	public SkillExpTypes.SKILL_BUFF GetBuff(uint id)
	{
		return GetData(SkillExpTypes.SDATA_TYPE.SDT_SKILL_BUFF, id) as SkillExpTypes.SKILL_BUFF;
	}

	public SkillExpTypes.SKILL_LEARN GetLearn(uint id)
	{
		return GetData(SkillExpTypes.SDATA_TYPE.SDT_SKILL_LEARN, id) as SkillExpTypes.SKILL_LEARN;
	}

	public SkillExpTypes.SKILL_DATA_BASE GetData(SkillExpTypes.SDATA_TYPE type, uint id)
	{
		int value;
		if (!mSkillMaps[(int)type].TryGetValue(id, out value))
		{
			UELogMan.LogError(string.Concat("cannot find skill data, type == ", type, ", ID == ", id));
			return null;
		}
		return mDataSkills[(int)type][value];
	}

	public bool LoadData(string path)
	{
		TextAsset textAsset = UEEngineRoot.ResMgr.GetAsset(path) as TextAsset;
		if (textAsset == null)
		{
			return false;
		}
		using (MemoryStream memoryStream = new MemoryStream(textAsset.bytes))
		{
			using (BinaryReader binaryReader = new BinaryReader(memoryStream))
			{
				int num = binaryReader.ReadInt32();
				int num2 = binaryReader.ReadInt32();
				for (SkillExpTypes.SDATA_TYPE sDATA_TYPE = SkillExpTypes.SDATA_TYPE.SDT_SKILL_ESSENCE; sDATA_TYPE < SkillExpTypes.SDATA_TYPE.SDT_MAX; sDATA_TYPE++)
				{
					if (ReadData(binaryReader, memoryStream, sDATA_TYPE))
					{
						LoadDataMap(sDATA_TYPE);
					}
				}
				memoryStream.Close();
				binaryReader.Close();
			}
		}
		textAsset = null;
		UEEngineRoot.ResMgr.ReleaseAsset(path, true);
		return true;
	}

	private bool ReadData(BinaryReader br, Stream stream, SkillExpTypes.SDATA_TYPE type)
	{
		try
		{
			mDataSkills[(int)type].Clear();
			int num = br.ReadInt32();
			int num2 = br.ReadInt32();
			long num3 = stream.Position;
			for (int i = 0; i < num2; i++)
			{
				SkillExpTypes.SKILL_DATA_BASE sKILL_DATA_BASE = CreateSkillData(type);
				sKILL_DATA_BASE.ReadData(br);
				mDataSkills[(int)type].Add(sKILL_DATA_BASE);
				num3 += num;
				stream.Seek(num3, SeekOrigin.Begin);
			}
			return true;
		}
		catch (Exception ex)
		{
			UELogMan.LogError(string.Concat("Skill data load error: type == ", type, "\n", ex.ToString()));
		}
		return false;
	}

	private void LoadDataMap(SkillExpTypes.SDATA_TYPE type)
	{
		Dictionary<uint, int> dictionary = mSkillMaps[(int)type];
		List<SkillExpTypes.SKILL_DATA_BASE> list = mDataSkills[(int)type];
		for (int i = 0; i < list.Count; i++)
		{
			SkillExpTypes.SKILL_DATA_BASE sKILL_DATA_BASE = list[i];
			if (!dictionary.ContainsKey(sKILL_DATA_BASE.id))
			{
				dictionary.Add(sKILL_DATA_BASE.id, i);
				continue;
			}
			UELogMan.LogError(string.Concat("skill data id conflict: type == ", type, ", id == ", sKILL_DATA_BASE.id));
		}
	}

	public SkillExpTypes.SKILL_DATA_BASE CreateSkillData(SkillExpTypes.SDATA_TYPE type)
	{
		switch (type)
		{
		case SkillExpTypes.SDATA_TYPE.SDT_SKILL_ESSENCE:
			return new SkillExpTypes.SKILL_ESSENCE();
		case SkillExpTypes.SDATA_TYPE.SDT_SKILL_PROCESS:
			return new SkillExpTypes.SKILL_PROCESS();
		case SkillExpTypes.SDATA_TYPE.SDT_SKILL_EFFECT:
			return new SkillExpTypes.SKILL_EFFECT();
		case SkillExpTypes.SDATA_TYPE.SDT_SKILL_BUFF:
			return new SkillExpTypes.SKILL_BUFF();
		case SkillExpTypes.SDATA_TYPE.SDT_SKILL_LEARN:
			return new SkillExpTypes.SKILL_LEARN();
		default:
			return null;
		}
	}
}
