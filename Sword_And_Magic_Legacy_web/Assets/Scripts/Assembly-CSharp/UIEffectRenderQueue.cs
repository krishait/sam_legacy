using System.Collections.Generic;
using UnityEngine;

public class UIEffectRenderQueue : MonoBehaviour
{
	public const int TRANSPARENT_RENDER_QUEUE_MIN = 3000;

	public bool ResetOnStart = true;

	public int queue = 2000;

	public bool includeChildren;

	private Renderer[] mChildRenderers;

	private List<Material> mMaterials = new List<Material>();

	private void Start()
	{
		if (ResetOnStart)
		{
			ResetQueue(true);
		}
	}

	public bool Changed()
	{
		bool result = false;
		if (mChildRenderers == null || mChildRenderers.Length == 0)
		{
			result = true;
		}
		else
		{
			for (int i = 0; i < mChildRenderers.Length; i++)
			{
				if (mChildRenderers[i] == null)
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	[ContextMenu("Execute")]
	public bool ResetQueue(bool forceReset = false)
	{
		if (includeChildren)
		{
			if (forceReset || Changed())
			{
				mChildRenderers = base.gameObject.GetComponentsInChildren<Renderer>();
			}
			if (mChildRenderers == null || mChildRenderers.Length <= 0)
			{
				return false;
			}
			for (int i = 0; i < mChildRenderers.Length; i++)
			{
				if (mChildRenderers[i] != null)
				{
					Material[] materials = mChildRenderers[i].materials;
					for (int j = 0; j < materials.Length; j++)
					{
						mMaterials.Add(materials[j]);
					}
					SetRenderQueue(materials, queue);
				}
			}
		}
		else if (null != base.gameObject.GetComponent<Renderer>())
		{
			Material[] components = base.gameObject.GetComponent<Renderer>().GetComponents<Material>();
			for (int k = 0; k < components.Length; k++)
			{
				mMaterials.Add(components[k]);
			}
			SetRenderQueue(components, queue);
		}
		return true;
	}

	private void SetRenderQueue(Material[] matArray, int queue)
	{
		if (matArray == null)
		{
			return;
		}
		for (int i = 0; i < matArray.Length; i++)
		{
			if (null != matArray[i] && matArray[i].renderQueue >= 3000)
			{
				matArray[i].renderQueue = queue;
			}
		}
	}

	private void OnDestroy()
	{
		mChildRenderers = null;
		if (mMaterials == null)
		{
			return;
		}
		for (int i = 0; i < mMaterials.Count; i++)
		{
			if (mMaterials[i] != null)
			{
				Object.Destroy(mMaterials[i]);
				mMaterials[i] = null;
			}
		}
		mMaterials = null;
	}
}
