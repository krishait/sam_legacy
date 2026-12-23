using UnityEngine;

public class UI3DController : MonoBehaviour
{
	private const float SCALE_RATIO = 0.003f;

	public Camera _targetCamera;

	public bool _faceToCamera = true;

	public bool _keepScale = true;

	public float _scale = 1f;

	public void LateUpdate()
	{
		if (_targetCamera == null)
		{
			if (UEEngine.UEEngineRoot.UECamera != null && UEEngine.UEEngineRoot.UECamera.Camera != null)
			{
				_targetCamera = UEEngine.UEEngineRoot.UECamera.Camera;
			}
			else
			{
				_targetCamera = Camera.main;
			}
		}
		if (!(_targetCamera == null))
		{
			if (_faceToCamera)
			{
				base.transform.rotation = _targetCamera.transform.rotation;
			}
			if (_keepScale)
			{
				float distanceToPoint = new Plane(-_targetCamera.transform.forward, base.transform.position).GetDistanceToPoint(_targetCamera.transform.position);
				base.transform.localScale = Vector3.one * distanceToPoint * _scale * 0.003f;
			}
		}
	}
}
