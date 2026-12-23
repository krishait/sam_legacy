using System;
using UnityEngine;

[Serializable]
public class ChunkInfo
{
	public int mIndex = -1;

	public Vector2 mOffset;

	public Vector2 MaxChunk;

	public string ChunkName = string.Empty;

	public TerrainDataInfo mParent;

	public ChunkInfo(TerrainDataInfo parent)
	{
		mParent = parent;
	}
}
