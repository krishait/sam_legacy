using UnityEngine;

public class ObjLookAtCamera : MonoBehaviour
{
	public bool isOnlyYAxis;

	private Transform _cameraTransform;

	private Transform _transform;

	private void OnEnable()
	{
		_transform = base.transform;
		if (null != Camera.main)
		{
			_cameraTransform = Camera.main.transform;
		}
		else if (null != Camera.current)
		{
			_cameraTransform = Camera.current.transform;
		}
		if (null == _cameraTransform)
		{
			base.enabled = false;
		}
	}

	private void LateUpdate()
	{
		if (isOnlyYAxis)
		{
			float x = _transform.eulerAngles.x;
			float y = _cameraTransform.eulerAngles.y + 180f;
			float z = _transform.eulerAngles.z;
			_transform.eulerAngles = new Vector3(x, y, z);
		}
		else
		{
			float x2 = 0f - _cameraTransform.eulerAngles.x;
			float y2 = _cameraTransform.eulerAngles.y + 180f;
			float z2 = 0f - _cameraTransform.eulerAngles.z;
			_transform.eulerAngles = new Vector3(x2, y2, z2);
		}
	}

	public void SetCameraTransform(Transform cameraTransform)
	{
		_cameraTransform = cameraTransform;
	}
}
