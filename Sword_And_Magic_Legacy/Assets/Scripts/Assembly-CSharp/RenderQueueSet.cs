using UnityEngine;

public class RenderQueueSet : MonoBehaviour
{
	public bool ResetOnStart = true;

	public int queue = 2000;

	public bool setChild;

	private Renderer[] mChildRenderers;

	private void Start()
	{
		if (ResetOnStart)
		{
			ResetQueue();
		}
	}

	[ContextMenu("Execute")]
	public void ResetQueue()
	{
		if (setChild)
		{
			if (mChildRenderers == null)
			{
				mChildRenderers = base.gameObject.GetComponentsInChildren<Renderer>();
			}
			if (mChildRenderers.Length <= 0)
			{
				return;
			}
			for (int i = 0; i < mChildRenderers.Length; i++)
			{
				if (mChildRenderers[i] != null)
				{
					SetRenderQueue(mChildRenderers[i].materials, queue);
				}
			}
		}
		else if (null != base.gameObject.GetComponent<Renderer>())
		{
			SetRenderQueue(base.gameObject.GetComponent<Renderer>().materials, queue);
		}
	}

	private void SetRenderQueue(Material[] matArray, int queue)
	{
		if (matArray == null)
		{
			return;
		}
		for (int i = 0; i < matArray.Length; i++)
		{
			if (null != matArray[i])
			{
				matArray[i].renderQueue = queue;
			}
		}
	}
}
