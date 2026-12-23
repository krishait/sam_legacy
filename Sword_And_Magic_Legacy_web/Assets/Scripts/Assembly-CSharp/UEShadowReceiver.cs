using UnityEngine;

public class UEShadowReceiver : MonoBehaviour
{
	public Mesh _mesh;

	private Renderer _meshRenderer;

	private bool _isExcludedReceiver;

	private Mesh _flippedMesh;

	private void Awake()
	{
		_meshRenderer = GetComponent<Renderer>();
		if (_meshRenderer == null)
		{
			_meshRenderer = GetComponentInChildren<Renderer>();
		}
		string objName = gameObject.name;
		if (!string.IsNullOrEmpty(objName))
		{
			if (objName.StartsWith("sub_Terrain", System.StringComparison.OrdinalIgnoreCase) || _mesh == null)
			{
				MeshFilter mf = GetComponent<MeshFilter>();
				if (mf != null && mf.sharedMesh != null && !mf.sharedMesh.name.StartsWith("Combined Mesh", System.StringComparison.OrdinalIgnoreCase))
				{
					_mesh = mf.sharedMesh;
				}
			}
			if (objName.IndexOf("shuye", System.StringComparison.OrdinalIgnoreCase) >= 0)
			{
				_isExcludedReceiver = true;
			}
		}
		if (!_isExcludedReceiver && _meshRenderer != null)
		{
			Material[] mats = _meshRenderer.sharedMaterials;
			if (mats != null && mats.Length > 0)
			{
				bool hasOpaqueSubmesh = false;
				for (int i = 0; i < mats.Length; i++)
				{
					Material mat = mats[i];
					if (mat != null && mat.renderQueue < 2450 && !mat.HasProperty("_Cutoff"))
					{
						hasOpaqueSubmesh = true;
						break;
					}
				}
				if (!hasOpaqueSubmesh)
				{
					_isExcludedReceiver = true;
				}
			}
		}
	}

	public bool IsSubMeshValid(int subMeshIndex)
	{
		if (_meshRenderer == null)
		{
			return true;
		}
		Material[] mats = _meshRenderer.sharedMaterials;
		if (mats == null || mats.Length == 0)
		{
			return true;
		}
		int idx = Mathf.Clamp(subMeshIndex, 0, mats.Length - 1);
		Material mat = mats[idx];
		if (mat == null)
		{
			return true;
		}
		return mat.renderQueue < 2450 && !mat.HasProperty("_Cutoff");
	}

	private Bounds _worldBounds;

	private bool _hasWorldBounds;

	public Bounds GetWorldBounds()
	{
		if (!_hasWorldBounds)
		{
			Mesh m = GetMesh();
			if (m != null)
			{
				Bounds b = m.bounds;
				Vector3 c = b.center;
				Vector3 e = b.extents;
				Matrix4x4 mat = transform.localToWorldMatrix;
				Vector3 worldCenter = mat.MultiplyPoint3x4(c);
				Vector3 worldExtents = new Vector3(
					Mathf.Abs(mat.m00) * e.x + Mathf.Abs(mat.m01) * e.y + Mathf.Abs(mat.m02) * e.z,
					Mathf.Abs(mat.m10) * e.x + Mathf.Abs(mat.m11) * e.y + Mathf.Abs(mat.m12) * e.z,
					Mathf.Abs(mat.m20) * e.x + Mathf.Abs(mat.m21) * e.y + Mathf.Abs(mat.m22) * e.z
				);
				_worldBounds = new Bounds(worldCenter, worldExtents * 2f);
				_hasWorldBounds = true;
			}
			else if (_meshRenderer != null)
			{
				_worldBounds = _meshRenderer.bounds;
				_hasWorldBounds = true;
			}
			else
			{
				_worldBounds = new Bounds(transform.position, Vector3.one * 10f);
			}
		}
		return _worldBounds;
	}

	private void Start()
	{
		AddReceiver();
	}

	public void Reset()
	{
		_hasWorldBounds = false;
		RemoveReceiver();
		AddReceiver();
	}

	public bool IsRendererVisible()
	{
		if (_meshRenderer != null)
		{
			return _meshRenderer.isVisible;
		}
		return false;
	}

	public bool IsInRegion(Bounds region)
	{
		if (_isExcludedReceiver)
		{
			return false;
		}
		if (gameObject == null || !gameObject.activeInHierarchy)
		{
			return false;
		}
		if (_meshRenderer != null && !_meshRenderer.enabled)
		{
			return false;
		}
		return GetWorldBounds().Intersects(region);
	}

	public bool isSkinRender()
	{
		SkinnedMeshRenderer skinnedMeshRenderer = _meshRenderer as SkinnedMeshRenderer;
		if (skinnedMeshRenderer != null)
		{
			return true;
		}
		return false;
	}

	public Mesh GetMesh()
	{
		return _mesh;
	}

	public Mesh GetMeshForShadow()
	{
		if (_mesh == null)
		{
			return null;
		}
		Vector3 s = transform.lossyScale;
		if (s.x * s.y * s.z >= 0f)
		{
			return _mesh;
		}
		if (_flippedMesh == null)
		{
			try
			{
				_flippedMesh = Object.Instantiate(_mesh);
				_flippedMesh.name = _mesh.name + "_FlippedShadow";
				int subCount = _flippedMesh.subMeshCount;
				for (int sIdx = 0; sIdx < subCount; sIdx++)
				{
					int[] tris = _flippedMesh.GetTriangles(sIdx);
					for (int t = 0; t + 2 < tris.Length; t += 3)
					{
						int tmp = tris[t + 1];
						tris[t + 1] = tris[t + 2];
						tris[t + 2] = tmp;
					}
					_flippedMesh.SetTriangles(tris, sIdx);
				}
			}
			catch (System.Exception)
			{
				_flippedMesh = _mesh;
			}
		}
		return _flippedMesh;
	}

	private void OnEnable()
	{
		AddReceiver();
	}

	private void OnDisable()
	{
		RemoveReceiver();
	}

	private void OnDestroy()
	{
		RemoveReceiver();
		if (_flippedMesh != null)
		{
			Object.Destroy(_flippedMesh);
			_flippedMesh = null;
		}
	}

	private void AddReceiver()
	{
		UEShadowReceiverMan.AddReceiver(this);
	}

	private void RemoveReceiver()
	{
		UEShadowReceiverMan.RemoveReceiver(this);
	}
}
