using UEEngine;
using UnityEngine;

public class UEHomeCamCtrl : UECameraCtrl
{
	public enum State
	{
		CAMERA_2D = 0,
		CAMERA_3D = 1
	}

	private const float CAM_MOVE_SPEED = 25f;

	private float mPitch = 15f;

	private float mYaw;

	private float limitMinX;

	private float limitMinZ;

	private float limitMaxX;

	private float limitMaxZ;

	private State state;

	public void Init()
	{
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		if (homelandMan != null)
		{
			UEHomeInstanceConf.HouseInfo currentHouseXML = homelandMan.GetCurrentHouseXML();
			if (currentHouseXML != null)
			{
				Quaternion quaternion = Quaternion.Euler(currentHouseXML.InitCameraDir);
				SetDir(quaternion * Vector3.forward);
				mPitch = currentHouseXML.InitCameraDir.x;
				mYaw = currentHouseXML.InitCameraDir.y;
				mYaw = ClipYawDegree(mYaw);
				UEMathUtil.Clamp(ref mPitch, -89f, 89f);
				limitMinX = currentHouseXML.FirstCellPosXZ[0] + currentHouseXML.cellLength;
				limitMaxX = currentHouseXML.FirstCellPosXZ[0] + currentHouseXML.cellLength * (float)(currentHouseXML.cellXMax - 1);
				limitMinZ = currentHouseXML.FirstCellPosXZ[1] + currentHouseXML.cellLength;
				limitMaxZ = currentHouseXML.FirstCellPosXZ[1] + currentHouseXML.cellLength * (float)(currentHouseXML.cellZMax - 1);
				float x = Mathf.Clamp(currentHouseXML.InitCameraPosXYZ.x, limitMinX, limitMaxX);
				float z = Mathf.Clamp(currentHouseXML.InitCameraPosXYZ.z, limitMinZ, limitMaxZ);
				SetPos(new Vector3(x, currentHouseXML.InitCameraPosXYZ.y, z));
			}
		}
	}

	public override bool Reset()
	{
		Init();
		return base.Reset();
	}

	public bool is3DState()
	{
		return state == State.CAMERA_3D;
	}

	public void ChangeState()
	{
		if (state == State.CAMERA_2D)
		{
			state = State.CAMERA_3D;
		}
		else if (state == State.CAMERA_3D)
		{
			state = State.CAMERA_2D;
			ChangeTo2D();
		}
	}

	private void ChangeTo2D()
	{
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		if (homelandMan != null)
		{
			UEHomeInstanceConf.HouseInfo currentHouseXML = homelandMan.GetCurrentHouseXML();
			if (currentHouseXML != null)
			{
				mPitch = currentHouseXML.InitCameraDir.x;
				UEMathUtil.Clamp(ref mPitch, -89f, 89f);
				Quaternion quaternion = Quaternion.Euler(mPitch, mYaw, 0f);
				SetDestDir(quaternion * Vector3.forward, 500u);
			}
		}
	}

	public override void Tick(uint deltime)
	{
		base.Tick(deltime);
	}

	public void OnCameraPush(UEMsg msg)
	{
		Vector3 pos = base.Pos;
		float num = 0.001f * (float)UEGlobal.GetGame().TickTime * 25f;
		float num2 = UEMathUtil.Fix16ToFloat(msg.param1);
		float num3 = UEMathUtil.Fix16ToFloat(msg.param2);
		pos += base.Right * num * num2;
		pos += base.Dir * num * num3;
		UEMathUtil.Clamp(ref pos.x, limitMinX, limitMaxX);
		UEMathUtil.Clamp(ref pos.z, limitMinZ, limitMaxZ);
		pos.y = base.Pos.y;
		SetPos(pos);
	}

	public void OnCamRotate(UEMsg msg)
	{
		float num = msg.param1;
		float num2 = msg.param2;
		mYaw += num * GetDegreePixcelRatioWidth();
		mYaw = ClipYawDegree(mYaw);
		if (state == State.CAMERA_3D)
		{
			mPitch -= num2 * GetDegreePixcelRatioHeight();
			UEMathUtil.Clamp(ref mPitch, -89f, 89f);
		}
		Quaternion quaternion = Quaternion.Euler(mPitch, mYaw, 0f);
		SetDir(quaternion * Vector3.forward);
	}
}
