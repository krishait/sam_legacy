using System;
using UEEngine;
using UnityEngine;

// A model that flies in circles above the login / role select scene (e.g. a dragon).
// Configured in config/LoginRoleConf.xml with <SkyActor .../> rows (see UELoginRoleConf.SkyActorInfo),
// created and moved by UELogin.
public class LoginSkyActor
{
	private const float REPLAY_CHECK_INTERVAL = 1f;

	private readonly UELoginRoleConf.SkyActorInfo mInfo;

	private UEActorEntity mEntity;

	private bool mStarted;

	private float mAngle;

	private float mTime;

	private float mReplayTimer;

	private LoginSkyActor(UELoginRoleConf.SkyActorInfo info)
	{
		mInfo = info;
		mAngle = info.startAngle * Mathf.Deg2Rad;
	}

	public static LoginSkyActor Create(UELoginRoleConf.SkyActorInfo info)
	{
		if (info == null || string.IsNullOrEmpty(info.model) || UEEngineRoot.Scene == null)
		{
			return null;
		}
		LoginSkyActor actor = new LoginSkyActor(info);
		try
		{
			actor.mEntity = UEEngineRoot.Scene.AddActor("LoginSkyActor");
			actor.mEntity.PathName = info.model;
			actor.mEntity.Load();
			actor.mEntity.Visible = false;
		}
		catch (Exception ex)
		{
			UELogMan.LogError("LoginSkyActor: can't load " + info.model + ": " + ex.Message);
			actor.Release();
			return null;
		}
		return actor;
	}

	public void Tick(float dt)
	{
		if (mEntity == null)
		{
			return;
		}
		if (!mStarted)
		{
			if (!mEntity.IsLoaded())
			{
				return;
			}
			mStarted = true;
			if (mInfo.scale > 0f)
			{
				mEntity.Scale = Vector3.one * mInfo.scale;
			}
			UpdateTransform();
			mEntity.Visible = true;
			PlayLoop();
		}
		float radius = Mathf.Max(1f, mInfo.radius);
		float sign = mInfo.clockwise ? -1f : 1f;
		mAngle += sign * mInfo.speed / radius * dt;
		mTime += dt;
		UpdateTransform();
		mReplayTimer += dt;
		if (mReplayTimer >= REPLAY_CHECK_INTERVAL)
		{
			mReplayTimer = 0f;
			if (!string.IsNullOrEmpty(mInfo.action) && !mEntity.IsActionPlaying(mInfo.action))
			{
				PlayLoop();
			}
		}
	}

	private void UpdateTransform()
	{
		float radius = Mathf.Max(1f, mInfo.radius);
		float sign = mInfo.clockwise ? -1f : 1f;
		float bob = (mInfo.bob != 0f) ? (mInfo.bob * Mathf.Sin(mTime * Mathf.Max(0.01f, mInfo.bobSpeed))) : 0f;
		Vector3 pos = mInfo.center + new Vector3(Mathf.Cos(mAngle) * radius, bob, Mathf.Sin(mAngle) * radius);
		// Direction of flight = tangent of the circle; yawOffset fixes models whose nose is not +Z.
		Vector3 dir = new Vector3(-Mathf.Sin(mAngle), 0f, Mathf.Cos(mAngle)) * sign;
		if (mInfo.yawOffset != 0f)
		{
			dir = Quaternion.Euler(0f, mInfo.yawOffset, 0f) * dir;
		}
		mEntity.Position = pos;
		mEntity.Direction = dir;
	}

	private void PlayLoop()
	{
		if (string.IsNullOrEmpty(mInfo.action))
		{
			return;
		}
		UEActionParam param = new UEActionParam(mInfo.action);
		param.playTime = 0;
		param.restart = true;
		param.playSpeed = (mInfo.animSpeed > 0f) ? mInfo.animSpeed : 1f;
		UEObjectUtil.EntityPlayQueueAction(mEntity, param, false);
	}

	public void Release()
	{
		if (mEntity == null)
		{
			return;
		}
		try
		{
			if (UEEngineRoot.Scene != null)
			{
				UEEngineRoot.Scene.DelEntity(mEntity);
			}
		}
		catch (Exception ex)
		{
			UELogMan.LogError("LoginSkyActor.Release: " + ex.Message);
		}
		mEntity = null;
	}
}
