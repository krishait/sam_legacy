using UnityEngine;

public class MoveAlongCircle : MoveAlongBase
{
	public float R;

	public Vector3 Center;

	public override void Reset()
	{
		base.Reset();
	}

	protected override void ApplyDelta(float delta)
	{
		delta *= 360f;
		Quaternion quaternion = Quaternion.Euler(-mTarget.forward * GetSpeed() * delta);
		SetRotation(GetRotation() * quaternion);
		SetPosition(Center + mTarget.up * R);
	}
}
