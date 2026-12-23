using UnityEngine;

public class EventParamPerform
{
	public long idTarget;

	public Vector3 castPos;

	public int iSkillLvl;

	public uint dwDuration;

	public ushort wChargeTime;

	public ushort wChargeMax;

	public byte nPerform;

	public byte nPerfCycleCount;

	public Vector3 movePos;

	public UESkill skill;

	public void SetParam(long _idTarget, Vector3 _vCastPos, int _iSkillLvl, byte _nPerform, uint _dwDuration, ushort _wChargeTime, ushort _wChargeMax, byte _nPerfCycleCount, Vector3 _movePos, UESkill _skill)
	{
		idTarget = _idTarget;
		castPos = _vCastPos;
		iSkillLvl = _iSkillLvl;
		dwDuration = _dwDuration;
		wChargeTime = _wChargeTime;
		wChargeMax = _wChargeMax;
		nPerform = _nPerform;
		nPerfCycleCount = _nPerfCycleCount;
		movePos = _movePos;
		skill = _skill;
	}
}
