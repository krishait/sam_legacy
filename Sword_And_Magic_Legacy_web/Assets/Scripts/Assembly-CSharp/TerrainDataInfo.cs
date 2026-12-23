using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

[ExecuteInEditMode]
[Obfuscation(Exclude = true)]
public class TerrainDataInfo : MonoBehaviour
{
	[SerializeField]
	[HideInInspector]
	public int mChunkXCount;

	[HideInInspector]
	[SerializeField]
	public int mChunkZCount;

	[HideInInspector]
	[SerializeField]
	public Vector2 MaxChunk = new Vector2(16f, 16f);

	[HideInInspector]
	[SerializeField]
	public Vector2 SizePerVert = Vector2.zero;

	[HideInInspector]
	[SerializeField]
	public List<ChunkInfo> mChunkList = new List<ChunkInfo>();

	public int LightMapIndex;

	private void Awake()
	{
	}

	private bool mLightmapApplied = false;

	private void Start()
	{
		ApplyLightmap();
	}

	private void Update()
	{
		if (!mLightmapApplied && LightmapSettings.lightmaps != null && LightmapSettings.lightmaps.Length > 0)
		{
			ApplyLightmap();
		}
	}

	public void ApplyLightmap()
	{
		for (int i = 0; i < base.transform.childCount; i++)
		{
			Transform child = base.transform.GetChild(i);
			MeshRenderer component = child.GetComponent<MeshRenderer>();
			if (component != null)
			{
				component.lightmapIndex = LightMapIndex;
				component.lightmapScaleOffset = new Vector4(1f, 1f, 0f, 0f);
			}
		}
		if (LightmapSettings.lightmaps != null && LightmapSettings.lightmaps.Length > 0)
		{
			mLightmapApplied = true;
		}
	}

	public void UpdatePos()
	{
		if (!base.gameObject.transform.position.Equals(Vector3.zero))
		{
			base.gameObject.transform.position = Vector3.zero;
		}
		if (!base.gameObject.transform.rotation.Equals(Quaternion.identity))
		{
			base.gameObject.transform.rotation = Quaternion.identity;
		}
	}

	public void Clear()
	{
		mChunkList.Clear();
	}

	public void AddChunk(int index, Vector3 pos, string name)
	{
		ChunkInfo chunkInfo = new ChunkInfo(this);
		chunkInfo.ChunkName = name;
		chunkInfo.mIndex = index;
		chunkInfo.MaxChunk = MaxChunk;
		chunkInfo.mOffset = new Vector2(pos.x, pos.z);
		mChunkList.Add(chunkInfo);
	}

	public float GetXPosInOffset(float data)
	{
		if (GetTerrainXSize() == 0f)
		{
			return 0f;
		}
		return data - GetTerrainXSize() / 2f;
	}

	public float GetZPosInOffset(float data)
	{
		if (GetTerrainZSize() == 0f)
		{
			return 0f;
		}
		return GetTerrainZSize() / 2f - data - MaxChunk.y;
	}

	public float GetTerrainXSize()
	{
		return (float)mChunkXCount * MaxChunk.x;
	}

	public float GetTerrainZSize()
	{
		return (float)mChunkZCount * MaxChunk.y;
	}
}
