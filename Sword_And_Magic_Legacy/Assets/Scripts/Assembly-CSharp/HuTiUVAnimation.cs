using System.Collections.Generic;
using UnityEngine;

public class HuTiUVAnimation : MonoBehaviour
{
	private Material[] mMaterials;

	private float mOffsetY;

	private void Awake()
	{
		Init();
	}

	private void Start()
	{
		Init();
	}

	private void OnEnable()
	{
		Init();
	}

	public void Init()
	{
		if (mMaterials != null && mMaterials.Length > 0)
		{
			return;
		}
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>(true);
		for (int idx = 0; idx < componentsInChildren.Length; idx++)
		{
			Renderer r = componentsInChildren[idx];
			if (r != null)
			{
				r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
				r.receiveShadows = false;
			}
		}
		List<Material> list = new List<Material>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			Renderer renderer = componentsInChildren[i];
			if (renderer == null || renderer is ParticleSystemRenderer)
			{
				continue;
			}
			Material[] sharedMaterials = renderer.sharedMaterials;
			if (sharedMaterials == null)
			{
				continue;
			}
			bool flag = false;
			for (int j = 0; j < sharedMaterials.Length; j++)
			{
				Material material = sharedMaterials[j];
				if (material != null && material.HasProperty("_MainTex"))
				{
					string text = (material.name ?? string.Empty).ToLowerInvariant();
					string text2 = ((material.shader != null) ? material.shader.name.ToLowerInvariant() : string.Empty);
					if (text.Contains("huti") || text2.Contains("displacement"))
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				continue;
			}
			Material[] materials = renderer.materials;
			if (materials == null)
			{
				continue;
			}
			for (int k = 0; k < materials.Length; k++)
			{
				Material material2 = materials[k];
				if (material2 != null && material2.HasProperty("_MainTex"))
				{
					string text3 = (material2.name ?? string.Empty).ToLowerInvariant();
					string text4 = ((material2.shader != null) ? material2.shader.name.ToLowerInvariant() : string.Empty);
					if (text3.Contains("huti") || text4.Contains("displacement"))
					{
						list.Add(material2);
					}
				}
			}
		}
		mMaterials = list.ToArray();
	}

	private void Update()
	{
		if (mMaterials == null || mMaterials.Length == 0)
		{
			return;
		}
		mOffsetY = (mOffsetY - Time.deltaTime) % 1f;
		for (int i = 0; i < mMaterials.Length; i++)
		{
			if (mMaterials[i] != null)
			{
				mMaterials[i].SetTextureOffset("_MainTex", new Vector2(0f, mOffsetY));
			}
		}
	}
}
