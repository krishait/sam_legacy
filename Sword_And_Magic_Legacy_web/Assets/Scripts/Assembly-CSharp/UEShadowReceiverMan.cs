using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class UEShadowReceiverMan : MonoBehaviour
{
	private static Dictionary<UEShadowReceiver, int> _ShadowReceivers = new Dictionary<UEShadowReceiver, int>();

	public static bool isShadowReceiverChanged = false;

	private static List<UEShadowReceiver> result = new List<UEShadowReceiver>();

	private static List<UEShadowReceiver> nullReceivers = new List<UEShadowReceiver>();

	public static void Clear()
	{
		nullReceivers.Clear();
		Dictionary<UEShadowReceiver, int>.Enumerator enumerator = _ShadowReceivers.GetEnumerator();
		while (enumerator.MoveNext())
		{
			UEShadowReceiver key = enumerator.Current.Key;
			if (key == null)
			{
				nullReceivers.Add(key);
			}
		}
		for (int i = 0; i < nullReceivers.Count; i++)
		{
			_ShadowReceivers.Remove(nullReceivers[i]);
		}
		result.Clear();
		nullReceivers.Clear();
		isShadowReceiverChanged = true;
	}

	public static void AddReceiver(UEShadowReceiver receiver)
	{
		if (receiver != null && !_ShadowReceivers.ContainsKey(receiver))
		{
			_ShadowReceivers.Add(receiver, 0);
			isShadowReceiverChanged = true;
		}
	}

	public static void RemoveReceiver(UEShadowReceiver receiver)
	{
		if (receiver != null && _ShadowReceivers.ContainsKey(receiver))
		{
			_ShadowReceivers.Remove(receiver);
			isShadowReceiverChanged = true;
		}
	}

	public static List<UEShadowReceiver> GetShadowReceiverMesh(Bounds region)
	{
		result.Clear();
		nullReceivers.Clear();
		Dictionary<UEShadowReceiver, int>.Enumerator enumerator = _ShadowReceivers.GetEnumerator();
		while (enumerator.MoveNext())
		{
			UEShadowReceiver key = enumerator.Current.Key;
			if (key == null)
			{
				nullReceivers.Add(key);
			}
		}
		for (int i = 0; i < nullReceivers.Count; i++)
		{
			_ShadowReceivers.Remove(nullReceivers[i]);
		}
		nullReceivers.Clear();
		if (_ShadowReceivers.Count == 0)
		{
			UEShadowReceiver[] found = Object.FindObjectsOfType<UEShadowReceiver>();
			if (found != null)
			{
				for (int j = 0; j < found.Length; j++)
				{
					if (found[j] != null && !_ShadowReceivers.ContainsKey(found[j]))
					{
						_ShadowReceivers.Add(found[j], 0);
					}
				}
			}
		}
		Dictionary<UEShadowReceiver, int>.Enumerator enumerator2 = _ShadowReceivers.GetEnumerator();
		while (enumerator2.MoveNext())
		{
			UEShadowReceiver key2 = enumerator2.Current.Key;
			if (key2 != null && key2.IsInRegion(region))
			{
				result.Add(key2);
			}
		}
		isShadowReceiverChanged = false;
		return result;
	}

	public static void CreateMeshForShadow(Vector3 pos, Vector3 size, Vector3 dir, Mesh receiverMesh)
	{
		List<CombineInstance> list = new List<CombineInstance>();
		List<UEShadowReceiver> shadowReceiverMesh = GetShadowReceiverMesh(new Bounds(pos, size));
		if (shadowReceiverMesh != null)
		{
			Quaternion q = new Quaternion
			{
				eulerAngles = new Vector3(-90f, 0f, 0f)
			};
			Matrix4x4 matrix4x = default(Matrix4x4);
			matrix4x.SetTRS(new Vector3(0f, 0f, 0f), q, new Vector3(1f, 1f, 1f));
			for (int i = 0; i < shadowReceiverMesh.Count; i++)
			{
				UEShadowReceiver uEShadowReceiver = shadowReceiverMesh[i];
				CombineInstance item = default(CombineInstance);
				Mesh mesh = uEShadowReceiver.GetMesh();
				if (!(mesh == null))
				{
					item.mesh = mesh;
					if (uEShadowReceiver.isSkinRender())
					{
						item.transform = uEShadowReceiver.transform.localToWorldMatrix * matrix4x;
					}
					else
					{
						item.transform = uEShadowReceiver.transform.localToWorldMatrix;
					}
					list.Add(item);
				}
			}
		}
		if (receiverMesh != null)
		{
			receiverMesh.Clear();
		}
		else
		{
			receiverMesh = new Mesh();
			Object.DontDestroyOnLoad(receiverMesh);
		}
		receiverMesh.CombineMeshes(list.ToArray());
	}
}
