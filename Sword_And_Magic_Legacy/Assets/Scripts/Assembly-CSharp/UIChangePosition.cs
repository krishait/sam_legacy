using UEEngine;
using UnityEngine;

public class UIChangePosition : UIChangeBase
{
	public bool isLocal = true;

	public Vector3 fromPostion;

	public Vector3 toPostion;

	public override void ChangeTarget(float t)
	{
		if (target != null)
		{
			if (isLocal)
			{
				target.localPosition = Vector3.Lerp(fromPostion, toPostion, t);
			}
			else
			{
				target.position = Vector3.Lerp(fromPostion, toPostion, t);
			}
		}
		else
		{
			UELogMan.LogWarning("target is null !");
		}
	}
}
