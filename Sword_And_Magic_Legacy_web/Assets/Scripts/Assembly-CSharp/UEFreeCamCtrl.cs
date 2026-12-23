using UEEngine;
using UnityEngine;

public class UEFreeCamCtrl : UECameraCtrl
{
	public const uint PUSH_FORWARD = 1u;

	public const uint PUSH_BACK = 2u;

	public const uint PUSH_LEFT = 4u;

	public const uint PUSH_RIGHT = 8u;

	public const uint PUSH_UP = 16u;

	public const uint PUSH_DOWN = 32u;

	private const float CAM_MOVE_SPEED = 6f;

	private float mPitch = 15f;

	private float mYaw;

	public override bool Reset()
	{
		UECamera camera = UEGlobal.GetCamera();
		if (camera != null)
		{
			mPitch = camera.Camera.transform.eulerAngles.x;
			mYaw = camera.Camera.transform.eulerAngles.y;
			Quaternion quaternion = Quaternion.Euler(mPitch, mYaw, 0f);
			SetDir(quaternion * Vector3.forward);
			SetPos(camera.Camera.transform.position);
		}
		return base.Reset();
	}

	public override void Tick(uint deltime)
	{
		base.Tick(deltime);
	}

	public void OnCameraPush(UEMsg msg)
	{
		Vector3 pos = base.Pos;
		float num = 0.001f * (float)UEGlobal.GetGame().TickTime * 6f;
		uint param = (uint)msg.param1;
		if ((param & 1) != 0)
		{
			pos += base.Dir * num;
		}
		else if ((param & 2) != 0)
		{
			pos -= base.Dir * num;
		}
		if ((param & 4) != 0)
		{
			pos -= base.Right * num;
		}
		else if ((param & 8) != 0)
		{
			pos += base.Right * num;
		}
		if ((param & 0x10) != 0)
		{
			pos += base.Up * num;
		}
		else if ((param & 0x20) != 0)
		{
			pos -= base.Up * num;
		}
		SetPos(pos);
	}

	public void OnCamRotate(UEMsg msg)
	{
		float num = msg.param1;
		float num2 = msg.param2;
		mYaw += num * GetDegreePixcelRatioWidth();
		mYaw = ClipYawDegree(mYaw);
		mPitch -= num2 * GetDegreePixcelRatioHeight();
		UEMathUtil.Clamp(ref mPitch, -89f, 89f);
		Quaternion quaternion = Quaternion.Euler(mPitch, mYaw, 0f);
		SetDir(quaternion * Vector3.forward);
	}
}
