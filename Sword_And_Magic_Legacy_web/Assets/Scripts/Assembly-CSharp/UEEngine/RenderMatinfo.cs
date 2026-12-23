using UnityEngine;

namespace UEEngine
{
	public struct RenderMatinfo
	{
		public Renderer MRender;

		public Material[] Mats;

		public void Destroy()
		{
			if (Mats == null)
			{
				return;
			}
			for (int i = 0; i < Mats.Length; i++)
			{
				if (Mats[i] != null)
				{
					UEGameObjectUtil.Destroy(Mats[i]);
				}
			}
			Mats = null;
		}
	}
}
