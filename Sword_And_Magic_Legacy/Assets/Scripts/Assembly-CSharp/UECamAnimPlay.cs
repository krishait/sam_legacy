using UEEngine;
using UnityEngine;

public class UECamAnimPlay
{
	public string AnimPathName;

	public UEObject RelativeObject;

	public bool ShowCoverDlg;

	public bool HideElsePlayer;

	public void Reset()
	{
		AnimPathName = string.Empty;
		RelativeObject = null;
	}

	private GameObject GetCamAnimPlayObj()
	{
		GameObject gameObject = null;
		if (RelativeObject != null)
		{
			return (UEGlobal.GetCamera() == null) ? null : UEGlobal.GetCamera().GetEntityRelativeObj();
		}
		return (UEGlobal.GetCamera() == null) ? null : UEGlobal.GetCamera().CameraMain;
	}

	public void PlayAnim(bool restart = false)
	{
		GameObject camAnimPlayObj = GetCamAnimPlayObj();
		if (!string.IsNullOrEmpty(AnimPathName))
		{
			UEObjectAnimation.PlayAnimByPathName(AnimPathName, camAnimPlayObj, restart);
		}
	}

	public void StopAnim()
	{
		GameObject camAnimPlayObj = GetCamAnimPlayObj();
		if (!string.IsNullOrEmpty(AnimPathName))
		{
			UEObjectAnimation.StopAnimByPathName(AnimPathName, camAnimPlayObj);
		}
	}

	public bool IsAnimPlaying()
	{
		GameObject camAnimPlayObj = GetCamAnimPlayObj();
		return UEObjectAnimation.IsAnimationPlay(camAnimPlayObj, AnimPathName);
	}

	public void GetCamPosDir(ref Vector3 pos, ref Vector3 dir)
	{
		if (!IsAnimPlaying())
		{
			return;
		}
		if (RelativeObject == null)
		{
			GameObject cameraMain = UEGlobal.GetCamera().CameraMain;
			if ((bool)cameraMain)
			{
				pos = cameraMain.transform.position;
				dir = cameraMain.transform.rotation * Vector3.forward;
			}
			return;
		}
		GameObject camAnimPlayObj = GetCamAnimPlayObj();
		if (camAnimPlayObj != null)
		{
			Vector3 pos2 = RelativeObject.GetPos();
			Vector3 position = camAnimPlayObj.transform.position;
			Quaternion identity = Quaternion.identity;
			identity.eulerAngles = new Vector3(0f, RelativeObject.ObjTransform.eulerAngles.y, 0f);
			position = identity * position;
			Vector3 forward = camAnimPlayObj.transform.forward;
			forward = identity * forward;
			forward.Normalize();
			Vector3 end = pos2 + position;
			UECollision.AnimCameraTrace(pos2, position, ref end);
			pos = end;
			dir = Quaternion.LookRotation(forward) * Vector3.forward;
		}
	}
}
