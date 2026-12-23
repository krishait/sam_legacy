using UEEngine;
using UnityEngine;

public class SkillATTParam
{
	public UEEntity targetEntity;

	public Vector3 targetPos;

	public SkillATTParam(UEEntity entity, Vector3 pos)
	{
		targetEntity = entity;
		targetPos = pos;
	}

	public long GetTargetID()
	{
		if (targetEntity == null)
		{
			return 0L;
		}
		return targetEntity.ID;
	}
}
