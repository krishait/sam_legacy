using UEEngine;
using UnityEngine;

public class UEScnSkillAffectedObjBase : MonoBehaviour
{
	public virtual void Start()
	{
	}

	public virtual void OnEvent(UEScnSkillAffectedObjParam param)
	{
	}

	public virtual void OnDestroy()
	{
	}

	public virtual Material GetMaterial()
	{
		return null;
	}
}
