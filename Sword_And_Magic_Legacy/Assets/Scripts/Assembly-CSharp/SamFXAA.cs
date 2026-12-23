using UnityEngine;

// FXAA image effect on the main game camera (setting in DlgExtraSetting).
[RequireComponent(typeof(Camera))]
public class SamFXAA : MonoBehaviour
{
	private static Shader sShader;

	private static bool sShaderSearched;

	private Material mMaterial;

	public static Shader GetShader()
	{
		if (!sShaderSearched)
		{
			sShaderSearched = true;
			sShader = Resources.Load<Shader>("SamFXAA");
			if (sShader == null)
			{
				sShader = Shader.Find("Hidden/SamFXAA");
			}
			if (sShader == null || !sShader.isSupported)
			{
				Debug.LogWarning("[SamFXAA] shader not found or not supported");
				sShader = null;
			}
		}
		return sShader;
	}

	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (mMaterial == null)
		{
			Shader shader = GetShader();
			if (shader != null)
			{
				mMaterial = new Material(shader);
				mMaterial.hideFlags = HideFlags.HideAndDontSave;
			}
		}
		if (mMaterial == null)
		{
			Graphics.Blit(source, destination);
			return;
		}
		Graphics.Blit(source, destination, mMaterial);
	}

	private void OnDestroy()
	{
		if (mMaterial != null)
		{
			Object.Destroy(mMaterial);
			mMaterial = null;
		}
	}
}
