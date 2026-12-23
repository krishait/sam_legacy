using System;
using System.Text.RegularExpressions;
using UEEngine;
using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.Rendering;

public class UEMacroConf
{
	private static bool IsChinese(string CString)
	{
		return Regex.IsMatch(CString, "^[\\u4e00-\\u9fa5]+$");
	}

	public static void ChineseWarning(string path)
	{
	}

	public static void WriteBundleLog(string msg)
	{
	}

	public static void RayTraceTerrainHitUV(Vector3 hit, Rect TerrainRect, UERayTrace pTraceRt)
	{
	}

	public static bool IsUnityEditor()
	{
		return Application.isEditor;
	}

	public static void ProcessAndroidSkinPathName(ref string path)
	{
		path = path.Replace(".prefab", "_Android.prefab");
	}

	public static Shader GetShader(string shaderName)
	{
		if (string.IsNullOrEmpty(shaderName))
		{
			return null;
		}

		// In Unity Editor, prefer project source shaders compiled for the current host graphics API (D3D11/Metal)
		if (Application.isEditor)
		{
			string edLab = UEShaderMap.GetShaderLabName(shaderName);
			if (!string.IsNullOrEmpty(edLab))
			{
				Shader edShader = Shader.Find(edLab);
				if (edShader != null && edShader.isSupported) return edShader;
			}
			Shader direct = Shader.Find(shaderName);
			if (direct != null && direct.isSupported) return direct;
		}

		// 0. Check preloaded Shader AssetBundle Cache (fastest and most reliable on mobile)
		if (UERoot.s_ShaderCache != null && UERoot.s_ShaderCache.Count > 0)
		{
			Shader cached;
			if (UERoot.s_ShaderCache.TryGetValue(shaderName, out cached) && cached != null && cached.isSupported)
			{
				return cached;
			}
			string lab = UEShaderMap.GetShaderLabName(shaderName);
			if (!string.IsNullOrEmpty(lab) && UERoot.s_ShaderCache.TryGetValue(lab, out cached) && cached != null && cached.isSupported)
			{
				return cached;
			}
			int slash = Math.Max(shaderName.LastIndexOf('/'), shaderName.LastIndexOf('&'));
			if (slash >= 0)
			{
				string shortN = shaderName.Substring(slash + 1);
				if (UERoot.s_ShaderCache.TryGetValue(shortN, out cached) && cached != null && cached.isSupported)
				{
					return cached;
				}
			}
		}

		Shader shader = null;

		// 1. Try UEShaderMap direct lookup
		string shaderLabName = UEShaderMap.GetShaderLabName(shaderName);
		if (!string.IsNullOrEmpty(shaderLabName))
		{
			shader = Shader.Find(shaderLabName);
			if (shader != null && shader.isSupported)
			{
				return shader;
			}
		}

		// 2. On Windows/Desktop, if an Android variant was requested, try the non-Android version first
		if (shaderName.EndsWith("_Android", StringComparison.OrdinalIgnoreCase) || 
		    shaderName.EndsWith("_android", StringComparison.OrdinalIgnoreCase))
		{
			string nonAndroidName = shaderName.Substring(0, shaderName.Length - 8);
			string nonAndroidLab = UEShaderMap.GetShaderLabName(nonAndroidName);
			if (!string.IsNullOrEmpty(nonAndroidLab))
			{
				shader = Shader.Find(nonAndroidLab);
				if (shader != null && shader.isSupported)
				{
					return shader;
				}
			}
			shader = Shader.Find(nonAndroidName);
			if (shader != null && shader.isSupported)
			{
				return shader;
			}
		}

		// 3. Try preloaded Shader AssetBundle
		if (UERoot.s_ShaderBundle != null)
		{
			string cleanName = shaderName;
			int lastSep = Math.Max(cleanName.LastIndexOf('&'), cleanName.LastIndexOf('/'));
			if (lastSep >= 0)
			{
				cleanName = cleanName.Substring(lastSep + 1);
			}
			shader = UERoot.s_ShaderBundle.LoadAsset<Shader>(cleanName);
			if (shader == null)
			{
				shader = UERoot.s_ShaderBundle.LoadAsset<Shader>(cleanName + ".shader")
				      ?? UERoot.s_ShaderBundle.LoadAsset<Shader>(cleanName.ToLowerInvariant());
			}
			if (shader != null && shader.isSupported)
			{
				return shader;
			}
		}

		// 4. Try Resource Manager if active
		if (UEEngineRoot.ResMgr != null && UEEngineRoot.ResMgr.HasAsset(shaderName))
		{
			shader = UEEngineRoot.ResMgr.GetAsset(shaderName) as Shader;
			if (shader != null && shader.isSupported)
			{
				return shader;
			}
		}

		// 5. Try direct Shader.Find
		shader = Shader.Find(shaderName);
		if (shader != null && shader.isSupported)
		{
			return shader;
		}

		// 6. Try relative path resolution via Resources load path
		string resPath = UEEngineFileUtil.GetResourcesLoadPathByName(shaderName);
		if (!string.IsNullOrEmpty(resPath))
		{
			int slash = resPath.LastIndexOf('/');
			string simpleName = (slash >= 0) ? resPath.Substring(slash + 1) : resPath;
			shader = Shader.Find(simpleName);
			if (shader == null || !shader.isSupported)
			{
				shader = Shader.Find("Hidden/" + simpleName);
			}
			if (shader == null || !shader.isSupported)
			{
				shader = Shader.Find("UE/" + simpleName);
			}
			if (shader != null && shader.isSupported)
			{
				return shader;
			}
		}

		// 7. Try Resources.Load
		shader = Resources.Load<Shader>(UEEngineFileUtil.GetResourcesLoadPathByName(shaderName));
		if (shader != null && shader.isSupported)
		{
			return shader;
		}

		return shader;
	}

	public static void SetAdvancedSkinRenderer(SkinnedMeshRenderer smr)
	{
		smr.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion;
		smr.skinnedMotionVectors = false;
		smr.reflectionProbeUsage = ReflectionProbeUsage.Off;
		smr.lightProbeUsage = LightProbeUsage.Off;
	}

	public static string GetMemeryInfo()
	{
		string text = "memery: \n";
		string text2 = text;
		text = text2 + "useHeapSize:" + Profiler.usedHeapSizeLong / 1024 / 1024 + "M\n";
		text2 = text;
		text = text2 + "GetmonoHeapSize:" + Profiler.GetMonoHeapSizeLong() / 1024 / 1024 + "M\n";
		text2 = text;
		text = text2 + "GetmonoUsedSize:" + Profiler.GetMonoUsedSizeLong() / 1024 / 1024 + "M\n";
		text2 = text;
		return text2 + "GCTotalMemory:" + GC.GetTotalMemory(false) / 1024 / 1024 + "M\n";
	}
}
