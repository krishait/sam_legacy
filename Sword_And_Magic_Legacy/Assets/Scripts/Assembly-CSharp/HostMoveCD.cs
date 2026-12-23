using UnityEngine;

public class HostMoveCD
{
	public Vector3 Center;

	public Vector3 Extents;

	public Vector3 VelDirH;

	public Vector3 ClipVel;

	public Vector3 ActualVel;

	public Vector3 TPNormal;

	public float MoveDist;

	public float Speed;

	public float TimeSec;

	public float Gravity;

	public float SlopeThresh;

	public float StepHeight;

	public bool Blocked;

	public bool OnSurface;

	public bool CanStay;

	public HostMoveCD()
	{
		Gravity = 9.81f;
		SlopeThresh = 0.707f;
		StepHeight = 0.5f;
	}

	public void ResetCDInfo()
	{
		TPNormal = Vector3.zero;
		Blocked = false;
		OnSurface = false;
		CanStay = false;
	}
}
