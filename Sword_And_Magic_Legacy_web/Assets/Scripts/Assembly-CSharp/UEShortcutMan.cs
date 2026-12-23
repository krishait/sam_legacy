using System.Collections.Generic;

public class UEShortcutMan
{
	public const int SC_NUM_NORMAL = 5;

	public const int SC_NUM_CHANGED = 5;

	private static UEShortcutMan mInstance = new UEShortcutMan();

	private UEShortcutSet mNormalSCSet;

	private UEShortcutSet mChangedSCSet;

	private UEShortcutSkill mServantShortCut;

	protected UEShortcutMan()
	{
	}

	public static UEShortcutMan Get()
	{
		return mInstance;
	}

	public void Init()
	{
		Release();
		mNormalSCSet = new UEShortcutSet();
		mNormalSCSet.Init(5);
		mChangedSCSet = new UEShortcutSet();
		mChangedSCSet.Init(5);
		mServantShortCut = new UEShortcutSkillServant();
	}

	public void Release()
	{
		mNormalSCSet = null;
		mChangedSCSet = null;
	}

	public UEShortcutSet GetNormalSCSet()
	{
		return mNormalSCSet;
	}

	public UEShortcutSet GetChangedSCSet()
	{
		return mChangedSCSet;
	}

	public UEShortcutSkill GetServantShortCut()
	{
		return mServantShortCut;
	}

	public void UpdateShortcuts(int dwDeltaTime)
	{
	}

	public void UpdateRemovedItemSC(uint tidItem, int iIvtr, int iSlot, ref int aExcSlots, int iNumExcSlot = 0)
	{
	}

	public void UpdateMovedItemSC(MoveIvtrItem moveItem)
	{
	}

	public void UpdateMovedItemSC(List<MoveIvtrItem> vecMoveItems)
	{
	}

	public void UpdateZeroItemSC(uint tidItem1, int iIvtr, int iSlot)
	{
	}

	public void UpdateInvalidSkill(UESkill skill)
	{
		if (mNormalSCSet != null)
		{
			mNormalSCSet.UpdateInvalidSkill(skill);
		}
		if (mChangedSCSet != null)
		{
			mChangedSCSet.UpdateInvalidSkill(skill);
		}
	}

	public void Tick()
	{
		if (mNormalSCSet != null)
		{
			mNormalSCSet.Tick();
		}
		if (mChangedSCSet != null)
		{
			mChangedSCSet.Tick();
		}
		if (mServantShortCut != null)
		{
			mServantShortCut.Tick();
		}
	}

	public void CreateNormalSkillShortcut(int slot)
	{
		if (mNormalSCSet != null)
		{
			UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
			if (hostPlayer != null)
			{
				UESkillShortcutConfig config = UEGlobal.GetXmlConfigMan().GetConfig<UESkillShortcutConfig>(UEXmlConfigMan.ConfigType.SkillShortcut);
				SkillShortcutSet skillShortcutByProfessionAndBranch = config.GetSkillShortcutByProfessionAndBranch(hostPlayer.Profession, hostPlayer.Branch);
				mNormalSCSet.CreateSkillShortcut(slot, skillShortcutByProfessionAndBranch);
			}
		}
	}

	public void CreateChangedSkillShortcut(int slot, SkillShortcutSet skillShortcut)
	{
		if (mChangedSCSet != null)
		{
			mChangedSCSet.CreateSkillShortcut(slot, skillShortcut);
		}
	}

	public void SetShortcutTime(int skillId, bool isStart)
	{
		if (mNormalSCSet != null)
		{
			mNormalSCSet.SetShortcutTime(skillId, isStart);
		}
		if (mChangedSCSet != null)
		{
			mChangedSCSet.SetShortcutTime(skillId, isStart);
		}
		if (mServantShortCut != null)
		{
			mServantShortCut.SetShortcutTime(skillId, isStart);
		}
	}
}
