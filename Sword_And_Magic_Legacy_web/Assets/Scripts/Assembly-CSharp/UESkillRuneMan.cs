using System.Collections.Generic;
using UEEngine;

public class UESkillRuneMan
{
	public class SelfBranchSkillData
	{
		public class SkillPair
		{
			public ushort skill_id;

			public byte base_level;
		}

		public int branch;

		public Dictionary<int, SkillPair> skill_pairs = new Dictionary<int, SkillPair>();

		public ushort[] active_rune_skill = new ushort[4];

		public SkillPair GetSkill(int skillId)
		{
			SkillPair value;
			skill_pairs.TryGetValue(skillId, out value);
			return value;
		}

		public byte GetSkillLevel(int skillId)
		{
			SkillPair skill = GetSkill(skillId);
			if (skill != null)
			{
				return skill.base_level;
			}
			return 0;
		}

		public void AddSkill(ushort skillId, byte baseLevel)
		{
			SkillPair skillPair = new SkillPair();
			skillPair.skill_id = skillId;
			skillPair.base_level = baseLevel;
			skill_pairs.Add(skillId, skillPair);
		}

		public bool IsRuneActive(int skillId, int skillType)
		{
			if (skillType >= 0 && skillType < active_rune_skill.Length && active_rune_skill[skillType] == skillId)
			{
				return true;
			}
			return false;
		}
	}

	public class BranchSkillData
	{
		private UESkillRune[] mSkillRunes = new UESkillRune[19];

		public SkillShortcutSet SkillShowcutSet;

		public BranchSkillData(int branch)
		{
			UESkillShortcutConfig config = UEGlobal.GetXmlConfigMan().GetConfig<UESkillShortcutConfig>(UEXmlConfigMan.ConfigType.SkillShortcut);
			if (config != null)
			{
				SkillShowcutSet = config.GetSkillShortcutByProfessionAndBranch(UEGlobal.GetHostPlayer().Profession, branch);
			}
			if (SkillShowcutSet == null)
			{
				for (int i = 0; i < mSkillRunes.Length; i++)
				{
					mSkillRunes[i] = null;
				}
				return;
			}
			for (int j = 0; j < mSkillRunes.Length; j++)
			{
				UESkillRune uESkillRune = new UESkillRune
				{
					branch = branch
				};
				if (j < 3)
				{
					uESkillRune.SetIsRune(false);
					uESkillRune.btnId = 0;
					uESkillRune.runePos = 0;
					SkillMacro skillMacro = SkillShowcutSet.GetSkillMacro(uESkillRune.btnId);
					if (skillMacro == null)
					{
						continue;
					}
					RuneSkill runeSkill = skillMacro.GetRuneSkill(0);
					if (runeSkill == null)
					{
						continue;
					}
					if (runeSkill.skillCellList.Count >= 3)
					{
						uESkillRune.SetRuneSkill(runeSkill);
					}
					else
					{
						UELogMan.LogError("runeSkill.skillCellList.Count < 3");
					}
				}
				else
				{
					int num = j - 3;
					int num2 = num / 4;
					int num3 = num % 4;
					uESkillRune.SetIsRune(num3 != 0);
					uESkillRune.skillType = num2;
					uESkillRune.runePos = num3;
					uESkillRune.btnId = num2 + 1;
					SkillMacro skillMacro2 = SkillShowcutSet.GetSkillMacro(uESkillRune.btnId);
					if (skillMacro2 == null)
					{
						continue;
					}
					RuneSkill runeSkill2 = skillMacro2.GetRuneSkill(uESkillRune.runePos);
					if (runeSkill2 == null)
					{
						continue;
					}
					if (runeSkill2.skillCellList.Count >= 1)
					{
						uESkillRune.SetRuneSkill(runeSkill2);
					}
					else
					{
						UELogMan.LogError("runeSkill.skillCellList.Count < 1");
					}
				}
				mSkillRunes[j] = uESkillRune;
			}
		}

		public UESkillRune GetSkillRuneBySkillId(int skillId)
		{
			for (int i = 0; i < mSkillRunes.Length; i++)
			{
				if (mSkillRunes[i].GetSkillID() == skillId)
				{
					return mSkillRunes[i];
				}
			}
			return null;
		}

		public UESkillRune GetSkillRune(int index)
		{
			if (index < mSkillRunes.Length)
			{
				return mSkillRunes[index];
			}
			return null;
		}

		public int GetActivedRunePos(int btnId)
		{
			for (int i = 0; i < mSkillRunes.Length; i++)
			{
				if (mSkillRunes[i] != null && mSkillRunes[i].btnId == btnId && mSkillRunes[i].IsActived())
				{
					return mSkillRunes[i].runePos;
				}
			}
			return 0;
		}
	}

	public class DefaultSkillUpgrade
	{
		public int skillId { get; set; }

		public SkillExpTypes.SKILL_LEARN skillLearn { get; set; }

		public DefaultSkillUpgrade(int skillId)
		{
			this.skillId = skillId;
			skillLearn = UESkillUtility.GetSkillLearn((uint)skillId);
		}
	}

	public const int SKILL_RUNE_COUNT = 19;

	private Dictionary<int, SelfBranchSkillData> mSelfBranchDataDic = new Dictionary<int, SelfBranchSkillData>();

	private Dictionary<int, BranchSkillData> mSkillDataDic = new Dictionary<int, BranchSkillData>();

	private Dictionary<int, List<DefaultSkillUpgrade>> mSkillUpgradeDic = new Dictionary<int, List<DefaultSkillUpgrade>>();

	public bool Init()
	{
		return true;
	}

	public void OnCmdBranchData(UEGSS2CBranchData branchData)
	{
		SelfBranchSkillData selfBranchSkillData = new SelfBranchSkillData();
		selfBranchSkillData.branch = branchData.branch;
		for (int i = 0; i < branchData.skill_pairs.Length; i++)
		{
			selfBranchSkillData.AddSkill(branchData.skill_pairs[i].skill_id, branchData.skill_pairs[i].base_level);
		}
		selfBranchSkillData.active_rune_skill = branchData.active_rune_skill;
		if (mSelfBranchDataDic.ContainsKey(branchData.branch))
		{
			mSelfBranchDataDic.Remove(branchData.branch);
		}
		mSelfBranchDataDic.Add(branchData.branch, selfBranchSkillData);
		InitUIData();
		if (!mSkillUpgradeDic.ContainsKey(branchData.branch))
		{
			int[] array = new int[5];
			List<DefaultSkillUpgrade> list = new List<DefaultSkillUpgrade>();
			for (int j = 0; j < array.Length; j++)
			{
				array[j] = GetDefaultSkillID(branchData.branch, j);
				list.Add(new DefaultSkillUpgrade(array[j]));
			}
			mSkillUpgradeDic.Add(branchData.branch, list);
		}
	}

	public void InitUIData()
	{
		if (mSkillDataDic.Count <= 0)
		{
			mSkillDataDic.Add(0, new BranchSkillData(0));
			mSkillDataDic.Add(1, new BranchSkillData(1));
			mSkillDataDic.Add(2, new BranchSkillData(2));
		}
	}

	public int UpgradeCostMoney(int branch, int slot, ref int levelInc, ref long moneyAmount)
	{
		List<DefaultSkillUpgrade> value = new List<DefaultSkillUpgrade>();
		if (mSkillUpgradeDic.TryGetValue(branch, out value) && UEGlobal.GetHostUser() != null)
		{
			int num = UEGlobal.GetHostUser().SkillRuneMan.GetSkillLevel(branch, value[slot].skillId) + levelInc;
			UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
			if (hostPlayer != null)
			{
				if (num >= hostPlayer.Level)
				{
					return 1;
				}
				if (num <= 0)
				{
					return -1;
				}
				if (moneyAmount < value[slot].skillLearn.upgradeMoney[num - 1])
				{
					return 2;
				}
				if (num < hostPlayer.Level && moneyAmount >= value[slot].skillLearn.upgradeMoney[num - 1])
				{
					levelInc++;
					moneyAmount -= value[slot].skillLearn.upgradeMoney[num - 1];
					return 0;
				}
			}
		}
		return -1;
	}

	public bool IsSkillLocked(int branch, int skillId)
	{
		SelfBranchSkillData value;
		if (mSelfBranchDataDic.TryGetValue(branch, out value))
		{
			return value.GetSkillLevel(skillId) == 0;
		}
		return true;
	}

	public bool IsRuneActived(int branch, int skillId, int skillType)
	{
		SelfBranchSkillData value;
		if (mSelfBranchDataDic.TryGetValue(branch, out value))
		{
			return value.IsRuneActive(skillId, skillType);
		}
		return true;
	}

	public int GetSkillLevel(int branch, int skillId)
	{
		SelfBranchSkillData branchSkillData = GetBranchSkillData(branch);
		if (branchSkillData != null)
		{
			return branchSkillData.GetSkillLevel(skillId);
		}
		return 0;
	}

	public void LearnSkill(ushort skillId, byte baseLevel)
	{
		SelfBranchSkillData branchSkillData = GetBranchSkillData();
		if (branchSkillData == null)
		{
			return;
		}
		SelfBranchSkillData.SkillPair skill = branchSkillData.GetSkill(skillId);
		if (skill != null)
		{
			skill.base_level = baseLevel;
			DlgSkillActive dialog = UEGlobal.GetUIMan().GetDialog<DlgSkillActive>();
			if (dialog != null)
			{
				dialog.playLevelUpSound();
			}
			return;
		}
		UESkillRune uESkillRune = ((UEGlobal.GetSkillRuneMan() == null) ? null : UEGlobal.GetSkillRuneMan().GetSkillRuneBySkillID(UEGlobal.GetHostPlayer().Branch, skillId));
		if (uESkillRune != null)
		{
			UEPlayer hostPlayer = UEGlobal.GetHostPlayer();
			if (hostPlayer != null && hostPlayer.ChangedShapeConf == null && uESkillRune.IsRune() && baseLevel == 1)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("RUNE_SKILL_GET"), DlgTipMan.MessageType.SPECIAL);
				DlgSkillActive dialog2 = UEGlobal.GetUIMan().GetDialog<DlgSkillActive>();
				if (dialog2 != null)
				{
					dialog2.playUnlockSound();
				}
			}
		}
		branchSkillData.AddSkill(skillId, baseLevel);
	}

	public SelfBranchSkillData GetBranchSkillData(int branch = -1)
	{
		if (branch < 0)
		{
			branch = UEGlobal.GetHostPlayer().Branch;
		}
		SelfBranchSkillData value;
		mSelfBranchDataDic.TryGetValue(branch, out value);
		return value;
	}

	public void ActivateRuneSkill(int skillType, ushort skillId)
	{
		if (skillType >= 0 && skillType < 4)
		{
			SelfBranchSkillData branchSkillData = GetBranchSkillData();
			if (branchSkillData != null)
			{
				branchSkillData.active_rune_skill[skillType] = skillId;
			}
		}
	}

	public int GetActivedRunePos(int btnId, int branch = -1)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null && !hostPlayer.IsUsingShapedSkill())
		{
			if (branch < 0)
			{
				branch = UEGlobal.GetHostPlayer().Branch;
			}
			BranchSkillData value;
			if (mSkillDataDic.TryGetValue(branch, out value))
			{
				return value.GetActivedRunePos(btnId);
			}
		}
		return 0;
	}

	public UESkillRune GetSkillRune(int branch, int index)
	{
		BranchSkillData value;
		if (mSkillDataDic.TryGetValue(branch, out value))
		{
			return value.GetSkillRune(index);
		}
		return null;
	}

	public UESkillRune GetSkillRuneBySkillID(int branch, int skillId)
	{
		BranchSkillData value;
		if (mSkillDataDic.TryGetValue(branch, out value))
		{
			return value.GetSkillRuneBySkillId(skillId);
		}
		return null;
	}

	public bool UnlockSkills()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return false;
		}
		bool result = false;
		for (int i = 0; i < 19; i++)
		{
			UESkillRune uESkillRune = ((UEGlobal.GetSkillRuneMan() == null) ? null : UEGlobal.GetSkillRuneMan().GetSkillRune(hostPlayer.Branch, i));
			if (uESkillRune == null)
			{
				UELogMan.LogError("skillRune == null, _branch == " + hostPlayer.Branch);
			}
			else if (!uESkillRune.IsRune() && uESkillRune.CanUnlock())
			{
				UEC2SCmd.CmdUnlockSkill(uESkillRune.GetSkillID());
				result = true;
			}
		}
		return result;
	}

	public int GetBtnUnlockLevel(int branch, int btnID)
	{
		int activedRuneDefaultSkillID = GetActivedRuneDefaultSkillID(branch, btnID);
		if (activedRuneDefaultSkillID > 0)
		{
			return UESkillUtility.GetUnlockLevel(activedRuneDefaultSkillID);
		}
		return -1;
	}

	public int GetActivedRuneDefaultSkillID(int branch, int btnID)
	{
		BranchSkillData value;
		if (mSkillDataDic != null && mSkillDataDic.TryGetValue(branch, out value) && value != null && value.SkillShowcutSet != null)
		{
			SkillMacro skillMacro = value.SkillShowcutSet.GetSkillMacro(btnID);
			if (skillMacro != null)
			{
				int activedRunePos = value.GetActivedRunePos(btnID);
				RuneSkill runeSkill = skillMacro.GetRuneSkill(activedRunePos);
				if (runeSkill != null)
				{
					return runeSkill.defaultSkillId;
				}
			}
		}
		return -1;
	}

	public int GetDefaultSkillID(int branch, int btnID)
	{
		BranchSkillData value;
		if (mSkillDataDic != null && mSkillDataDic.TryGetValue(branch, out value) && value != null && value.SkillShowcutSet != null)
		{
			SkillMacro skillMacro = value.SkillShowcutSet.GetSkillMacro(btnID);
			if (skillMacro != null)
			{
				RuneSkill runeSkill = skillMacro.GetRuneSkill(0);
				if (runeSkill != null)
				{
					return runeSkill.defaultSkillId;
				}
			}
		}
		return -1;
	}

	public void Tick(uint deltaTime)
	{
	}

	public bool CanUnlockOrUpgradeRune()
	{
		if (UEGlobal.GetHostPlayer() == null)
		{
			return false;
		}
		for (int i = 0; i < 19; i++)
		{
			int num = i;
			if (i >= 1)
			{
				num += 2;
			}
			UESkillRune uESkillRune = ((UEGlobal.GetSkillRuneMan() == null) ? null : UEGlobal.GetSkillRuneMan().GetSkillRune(UEGlobal.GetHostPlayer().Branch, num));
			if (uESkillRune != null && uESkillRune.CanUnlockOrUpgrade())
			{
				return true;
			}
		}
		return false;
	}
}
