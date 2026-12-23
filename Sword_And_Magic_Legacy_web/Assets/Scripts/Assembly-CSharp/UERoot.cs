using System;
using System.IO;
using UEEngine;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UERoot : MonoBehaviour
{
	public static AssetBundle s_ShaderBundle = null;
	public static readonly System.Collections.Generic.Dictionary<string, Shader> s_ShaderCache = new System.Collections.Generic.Dictionary<string, Shader>(StringComparer.OrdinalIgnoreCase);

	public static void PopulateShaderCache(AssetBundle bundle)
	{
		if (bundle == null) return;
		try
		{
			Shader[] allShaders = bundle.LoadAllAssets<Shader>();
			for (int i = 0; i < allShaders.Length; i++)
			{
				Shader s = allShaders[i];
				if (s == null) continue;
				s_ShaderCache[s.name] = s;
				if (s.name.StartsWith("Hidden/"))
				{
					s_ShaderCache[s.name.Substring(7)] = s;
				}
				int slash = s.name.LastIndexOf('/');
				if (slash >= 0)
				{
					string shortName = s.name.Substring(slash + 1);
					s_ShaderCache[shortName] = s;
					s_ShaderCache[shortName + ".shader"] = s;
				}
				else
				{
					s_ShaderCache[s.name + ".shader"] = s;
				}
			}
			Debug.Log("[UERoot] Populated Shader Cache with " + s_ShaderCache.Count + " entries from " + allShaders.Length + " shaders.");
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[UERoot] Error caching shaders: " + ex.Message);
		}
	}

	public static void LoadShaderBundle()
	{
		if (s_ShaderBundle != null && s_ShaderCache.Count == 0)
		{
			PopulateShaderCache(s_ShaderBundle);
		}
	}

	private void Awake()
	{
		System.Threading.Thread.CurrentThread.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;
		System.Threading.Thread.CurrentThread.CurrentUICulture = System.Globalization.CultureInfo.InvariantCulture;
		System.Globalization.CultureInfo.DefaultThreadCurrentCulture = System.Globalization.CultureInfo.InvariantCulture;
		System.Globalization.CultureInfo.DefaultThreadCurrentUICulture = System.Globalization.CultureInfo.InvariantCulture;
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		UEMainFrame.CreateInstance();
		UEMainFrame.Get().Awake();
	}

	private void OnEnable()
	{
		SceneManager.sceneLoaded += OnLevelFinishedLoading;
	}

	private void OnDisable()
	{
		SceneManager.sceneLoaded -= OnLevelFinishedLoading;
	}

	private void Start()
	{
		UEMainFrame uEMainFrame = UEMainFrame.Get();
		if (uEMainFrame != null)
		{
			uEMainFrame.Start();
		}
		else
		{
			UELogMan.LogError("mainframe is null!");
		}
	}

	private void Update()
	{
		UEMainFrame uEMainFrame = UEMainFrame.Get();
		if (uEMainFrame != null)
		{
			uEMainFrame.Update();
		}
		else
		{
			UELogMan.LogError("mainframe is null!");
		}
		UEGame game = UEGlobal.GetGame();
		if (game != null)
		{
		}
	}

	protected void OnDestroy()
	{
		UEMainFrame uEMainFrame = UEMainFrame.Get();
		if (uEMainFrame != null)
		{
			uEMainFrame.OnDestroy();
		}
		else
		{
			UELogMan.LogError("mainframe is null!");
		}
	}

	protected void OnApplicationPause(bool paused)
	{
		if (paused)
		{
			PlayerPrefs.Save();
		}
		UEMainFrame uEMainFrame = UEMainFrame.Get();
		if (uEMainFrame != null)
		{
			uEMainFrame.OnApplicationPause(paused);
		}
		else
		{
			UELogMan.LogError("mainframe is null!");
		}
	}

	protected void OnApplicationQuit()
	{
		PlayerPrefs.Save();
	}

	protected void OnApplicationFocus(bool focus)
	{
		UEMainFrame uEMainFrame = UEMainFrame.Get();
		if (uEMainFrame != null)
		{
			uEMainFrame.OnApplicationFocus(focus);
		}
		else
		{
			UELogMan.LogError("mainframe is null!");
		}
	}

	protected void LateUpdate()
	{
		UEMainFrame uEMainFrame = UEMainFrame.Get();
		if (uEMainFrame != null)
		{
			uEMainFrame.LateUpdate();
		}
		else
		{
			UELogMan.LogError("mainframe is null!");
		}
	}

	protected void OnLevelFinishedLoading(Scene scene, LoadSceneMode mode)
	{
		if (scene.isLoaded)
		{
			GameObject[] rootObjs = scene.GetRootGameObjects();
			for (int k = 0; k < rootObjs.Length; k++)
			{
				if (rootObjs[k] != null)
				{
					UEGameObjectUtil.FixObjectShaders(rootObjs[k]);
				}
			}
		}
		Renderer[] allRenderers = UnityEngine.Object.FindObjectsOfType<Renderer>();
		for (int i = 0; i < allRenderers.Length; i++)
		{
			if (allRenderers[i] != null)
			{
				UEGameObjectUtil.FixObjectShaders(allRenderers[i].gameObject);
			}
		}

		UEMainFrame uEMainFrame = UEMainFrame.Get();
		if (uEMainFrame != null)
		{
			uEMainFrame.OnLevelWasLoaded();
		}
		else
		{
			UELogMan.LogError("mainframe is null!");
		}
	}

	public void OnReceiveLowMemoryWarning()
	{
		UEGame game = UEGlobal.GetGame();
		if (game != null)
		{
			game.OnReceiveLowMemoryWarning();
		}
	}
}
