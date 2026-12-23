public class SkillCastParam
{
	public int iShortcutSlot;

	public sbyte idxEvadeSkillPerform;

	public bool bDist3D;

	public bool bUpdateDirBeforeCast;

	public bool bCanBuffSkill;

	public bool bCheckVehicleLimit;

	public bool bItemSkillCanUseWhenTransformed;

	public bool bBczMoveBlocked;

	public SkillCastParam()
	{
		SetDefault();
	}

	public SkillCastParam(bool _bDist3D, bool _bUpdateDirBeforeCast, bool _bCanBuffSkill, bool _bCheckVehicleLimit, sbyte _idxEvadeSkillPerform = -1, int _iShortcutSlot = -1, bool _bItemSkillCanUseWhenTransformed = false)
	{
		bDist3D = _bDist3D;
		bUpdateDirBeforeCast = _bUpdateDirBeforeCast;
		bCanBuffSkill = _bCanBuffSkill;
		bCheckVehicleLimit = _bCheckVehicleLimit;
		idxEvadeSkillPerform = _idxEvadeSkillPerform;
		iShortcutSlot = _iShortcutSlot;
		bItemSkillCanUseWhenTransformed = _bItemSkillCanUseWhenTransformed;
	}

	public void SetDefault()
	{
		iShortcutSlot = -1;
		idxEvadeSkillPerform = -1;
		bDist3D = false;
		bUpdateDirBeforeCast = true;
		bCanBuffSkill = true;
		bCheckVehicleLimit = true;
		bItemSkillCanUseWhenTransformed = false;
		bBczMoveBlocked = false;
	}
}
