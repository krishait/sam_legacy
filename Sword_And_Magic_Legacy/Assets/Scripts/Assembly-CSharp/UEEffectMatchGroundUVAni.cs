using UnityEngine;

public class UEEffectMatchGroundUVAni : MonoBehaviour
{
	public float scale = 1f;

	public float rotationY;

	public bool isRotate;

	private Vector2[] uvNew;

	private Vector2[] _workingUV;

	private MeshFilter _meshFilter;

	private bool _isPlayUVAniByUEEffect;

	private void Awake()
	{
		_meshFilter = GetComponent<MeshFilter>();
	}

	private bool InitMesh()
	{
		if (_meshFilter == null)
		{
			_meshFilter = GetComponent<MeshFilter>();
		}
		if (_meshFilter == null || _meshFilter.sharedMesh == null)
		{
			enabled = false;
			return false;
		}

		Mesh shared = _meshFilter.sharedMesh;
		if (!shared.isReadable)
		{
			Debug.LogWarningFormat("UEEffectMatchGroundUVAni: Mesh '{0}' on '{1}' is not readable! Disabling component.", shared.name, gameObject.name);
			enabled = false;
			return false;
		}

		Mesh meshInstance = new Mesh();
		meshInstance.name = shared.name + "_UVAni";
		meshInstance.vertices = shared.vertices;
		meshInstance.triangles = shared.triangles;
		meshInstance.uv = shared.uv;
		_meshFilter.sharedMesh = meshInstance;

		uvNew = meshInstance.uv;
		_workingUV = new Vector2[uvNew.Length];
		return true;
	}

	private void Update()
	{
		if (_isPlayUVAniByUEEffect)
		{
			return;
		}

		if (uvNew == null && !InitMesh())
		{
			return;
		}

		if (uvNew == null || uvNew.Length == 0)
		{
			return;
		}

		scale = Mathf.Clamp01(scale);
		float num = (scale > 0.0001f) ? Mathf.Sqrt(1f / scale) : 1f;
		float num2 = (num - 1f) * 0.5f;

		if (_workingUV == null || _workingUV.Length != uvNew.Length)
		{
			_workingUV = new Vector2[uvNew.Length];
		}

		Quaternion rot = Quaternion.identity;
		if (isRotate)
		{
			rot = Quaternion.Euler(0f, rotationY, 0f);
		}

		for (int i = 0; i < uvNew.Length; i++)
		{
			float ux = 0f - num2 + uvNew[i].x * num;
			float uy = 0f - num2 + uvNew[i].y * num;
			if (isRotate)
			{
				Vector3 vector2 = new Vector3(ux - 0.5f, 0f, uy - 0.5f);
				Vector3 vector3 = rot * vector2;
				ux = vector3.x + 0.5f;
				uy = vector3.z + 0.5f;
			}
			_workingUV[i].x = ux;
			_workingUV[i].y = uy;
		}
		_meshFilter.sharedMesh.uv = _workingUV;
	}

	public void AlreadyPlayedByUEEffect()
	{
		_isPlayUVAniByUEEffect = true;
	}
}
