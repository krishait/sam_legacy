using UnityEngine;

public class UIChangeScale : UIChangeBase
{
	public Vector3 fromScale = Vector3.one;

	public Vector3 toScale = Vector3.one;

	public override void ChangeTarget(float t)
	{
		target.localScale = Vector3.Lerp(fromScale, toScale, t);
	}
}
