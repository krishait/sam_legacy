using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using AnimationOrTween;
using UEEngine;
using UEPlatform;
using UnityEngine;

public class UEUITools
{
	public enum SpriteSetType
	{
		None = 0,
		Always = 1,
		ResizeIfAtlasChanged = 2
	}

	public const int DYNAMIC_SPRITE_MAX_FRAME_NUM = 20;

	public const string PATH_SELF_MARK = "#PATH_SELF";

	private const int TEXTURE_CACHE_MAX_NUM = 24;

	private const int TEXTURE_CACHE_REMOVE_NUM = 16;

	private static Dictionary<string, Texture> msWwwTextureCache = new Dictionary<string, Texture>();

	private static Dictionary<string, string> msPlatfromTextCache = new Dictionary<string, string>();

	private static int msScreenOriWidth = -1;

	private static int msScreenOriHeight = -1;

	private static int mScreenSafeWidth = -1;

	private static int mScreenSafeHeight = -1;

	public static Vector3 GetWorldPos(Vector2 touchOrMousePos)
	{
		Camera cameraByLayer = DlgRoot.Instance.GetCameraByLayer(DlgCamLayer.UI_2D);
		if (cameraByLayer == null)
		{
			return Vector3.zero;
		}
		return cameraByLayer.ScreenToWorldPoint(touchOrMousePos);
	}

	public static Vector2 GetScreenPos(Vector3 worldPos)
	{
		Camera cameraByLayer = DlgRoot.Instance.GetCameraByLayer(DlgCamLayer.UI_2D);
		if (cameraByLayer == null)
		{
			return Vector3.zero;
		}
		return cameraByLayer.WorldToScreenPoint(worldPos);
	}

	public static bool IsScreenPosOnUIRect(Vector2 screenPos, UIRect uiRect)
	{
		if (UICamera.currentCamera == null || uiRect == null)
		{
			return false;
		}
		Vector3 vector = UICamera.currentCamera.ScreenToWorldPoint(screenPos);
		Vector3 vector2 = uiRect.worldCorners[0];
		Vector3 vector3 = uiRect.worldCorners[2];
		if (vector.x > vector2.x && vector.x < vector3.x && vector.y > vector2.y && vector.y < vector3.y)
		{
			return true;
		}
		return false;
	}

	public static bool PlayTween(GameObject parent, int groupId, bool playForward = true, bool continueIfPlaying = false)
	{
		UIPlayTween uIPlayTween = GetUIPlayTween(parent, groupId, playForward, continueIfPlaying);
		if (uIPlayTween != null)
		{
			uIPlayTween.Play(playForward, true);
			return true;
		}
		return false;
	}

	public static void StopTween(GameObject parent, int groupId)
	{
		UIPlayTween uIPlayTween = GetUIPlayTween(parent, groupId, true, false);
		if (uIPlayTween != null)
		{
			uIPlayTween.StopAll();
		}
	}

	public static void ResetTween(GameObject parent, int groupId, bool isBegin, bool isForceReset = false)
	{
		UIPlayTween uIPlayTween = GetUIPlayTween(parent, groupId, true, false);
		if (uIPlayTween != null)
		{
			uIPlayTween.StopAll();
			uIPlayTween.ResetTween(isBegin, isForceReset);
		}
	}

	public static bool PlayTween(MonoBehaviour parent, int groupId, bool playForward = true, string callback = null, bool continueIfPlaying = false)
	{
		if (parent != null)
		{
			UIPlayTween uIPlayTween = GetUIPlayTween(parent.gameObject, groupId, playForward, continueIfPlaying);
			if (uIPlayTween != null)
			{
				uIPlayTween.onFinished.Clear();
				uIPlayTween.onFinished.Add(new EventDelegate(parent, callback));
				return uIPlayTween.Play(playForward, true);
			}
		}
		return false;
	}

	public static void ResetTween(MonoBehaviour parent, int groupId, bool isBegin, bool isForceReset = false)
	{
		if (parent != null)
		{
			UIPlayTween uIPlayTween = GetUIPlayTween(parent.gameObject, groupId, true, false);
			if (uIPlayTween != null)
			{
				uIPlayTween.StopAll();
				uIPlayTween.ResetTween(isBegin, isForceReset);
			}
		}
	}

	private static UIPlayTween GetUIPlayTween(GameObject parent, int groupId, bool playForward, bool continueIfPlaying)
	{
		if (parent != null)
		{
			UIPlayTween orAddComponent = UEMonoTools.GetOrAddComponent<UIPlayTween>(parent);
			if (orAddComponent != null)
			{
				orAddComponent.enabled = true;
				orAddComponent.tweenGroup = groupId;
				orAddComponent.includeChildren = true;
				orAddComponent.trigger = Trigger.None;
				orAddComponent.playDirection = Direction.Forward;
				if (continueIfPlaying)
				{
					orAddComponent.resetOnPlay = false;
					orAddComponent.resetIfDisabled = false;
				}
				else
				{
					orAddComponent.resetOnPlay = true;
					orAddComponent.resetIfDisabled = true;
				}
				orAddComponent.ifDisabledOnPlay = EnableCondition.DoNothing;
				orAddComponent.disableWhenFinished = DisableCondition.DoNotDisable;
				return orAddComponent;
			}
		}
		return null;
	}

	public static void SnapSprite(UISprite sprite, bool keepScale = false)
	{
		if (!(sprite != null))
		{
			return;
		}
		UISpriteData atlasSprite = sprite.GetAtlasSprite();
		if (atlasSprite != null)
		{
			Vector3 localScale = sprite.transform.localScale;
			sprite.SetDimensions(atlasSprite.width, atlasSprite.height);
			sprite.SetDirty();
			sprite.MakePixelPerfect();
			if (keepScale)
			{
				sprite.transform.localScale = localScale;
			}
		}
	}

	public static void SnapTexure(UITexture texture)
	{
		if (texture != null)
		{
			Texture mainTexture = texture.mainTexture;
			texture.SetDimensions(mainTexture.width, mainTexture.height);
			texture.SetDirty();
		}
	}

	public static Vector3[] RandomPoints(Vector3 fromPoint, Vector3 toPoint)
	{
		Vector3[] array = new Vector3[10];
		Vector3 vector = fromPoint;
		Vector3 vector2 = fromPoint;
		if (fromPoint.x < toPoint.x)
		{
			vector.x = UnityEngine.Random.Range(fromPoint.x, toPoint.x);
			vector2.x = UnityEngine.Random.Range(fromPoint.x, toPoint.x);
		}
		else
		{
			vector.x = UnityEngine.Random.Range(toPoint.x, fromPoint.x);
			vector2.x = UnityEngine.Random.Range(toPoint.x, fromPoint.x);
		}
		if (fromPoint.y < toPoint.y)
		{
			vector.y = UnityEngine.Random.Range(fromPoint.y, toPoint.y);
			vector2.y = UnityEngine.Random.Range(fromPoint.y, toPoint.y);
		}
		else
		{
			vector.y = UnityEngine.Random.Range(toPoint.y, fromPoint.y);
			vector2.y = UnityEngine.Random.Range(toPoint.y, fromPoint.y);
		}
		array[0] = fromPoint;
		array[1] = vector;
		array[2] = vector2;
		array[3] = toPoint;
		for (int i = 1; i <= array.Length; i++)
		{
			array[i - 1] = Bezier.GetPoint(fromPoint, vector, vector2, toPoint, 0.1f * (float)i);
		}
		return array;
	}

	public static void MoveOnRandomBezier(GameObject obj, Vector3 fromPos, Vector3 toPos, Vector3 v3, Vector3 v4, float flyTime, float delayTime = 0f, iTween.EaseType tweenType = iTween.EaseType.linear)
	{
		Vector3[] array = new Vector3[10];
		for (int i = 1; i <= array.Length; i++)
		{
			array[i - 1] = Bezier.GetPoint(fromPos, v3, v4, toPos, 0.1f * (float)i);
		}
		iTween.MoveTo(obj, iTween.Hash("path", array, "delay", delayTime, "orienttopath", false, "time", flyTime, "easetype", tweenType));
	}

	public static GameObject GetPanelPrefab(string resPath, bool fromBundle)
	{
		GameObject gameObject = CommonUtility.GetAsset(resPath, fromBundle) as GameObject;
		if (null != gameObject)
		{
			if (null == gameObject)
			{
				return gameObject;
			}
			UIResConfig component = gameObject.GetComponent<UIResConfig>();
			if (null != component)
			{
				component.Load();
			}
			if (UEEngineRoot.Root != null && UEEngineRoot.ResMgrImp != null)
			{
				UEEngineRoot.ResMgr.ReleaseAsset(resPath, true);
			}
		}
		return gameObject;
	}

	public static GameObject GetPrefab(string resPath)
	{
		GameObject gameObject = CommonUtility.GetAsset(resPath) as GameObject;
		if (null != gameObject)
		{
			UIResConfig component = gameObject.GetComponent<UIResConfig>();
			if (null != component)
			{
				component.Load();
			}
		}
		return gameObject;
	}

	public static bool GetAsset(string resPath, Action<string, object> callback)
	{
		return UEEngineRoot.ResMgr.GetAsset(resPath, callback);
	}

	public static void ReleaseAsset(string resPath, Action<string, object> func, bool releaseImmediately = true)
	{
		UEEngineRoot.ResMgr.ReleaseAssetCallback(resPath, func);
		UEEngineRoot.ResMgr.ReleaseAsset(resPath);
		if (releaseImmediately && UEGlobal.GetXmlConfigMan() != null)
		{
			UEClientSpecialConf config = UEXmlConfigMan.GetInstance().GetConfig<UEClientSpecialConf>(UEXmlConfigMan.ConfigType.UEClientSpecialConf);
			if (config != null && config.CleanUpMemeryOnRleaseUIAsset)
			{
				UEEngineRoot.Root.CleaningUpMemory();
			}
		}
	}

	public static void SetGameObjectGray(GameObject go, bool gray)
	{
		UIWidget[] componentsInChildren = go.GetComponentsInChildren<UIWidget>(true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].SetGray(gray);
		}
	}

	public static void MakeDynamicSprite(UISprite sprite, float ainmDeltaTime)
	{
		if (!(sprite != null) || !(sprite.atlas != null) || string.IsNullOrEmpty(sprite.spriteName))
		{
			return;
		}
		if (sprite.atlas.GetSprite(sprite.spriteName) == null)
		{
			UELogMan.LogError("cant find " + sprite.spriteName);
		}
		else
		{
			int animIndex;
			string spriteNamePre;
			if (!sprite.spriteName.Contains("_") || !GetAnimSpriteInfo(sprite.spriteName, out animIndex, out spriteNamePre))
			{
				return;
			}
			List<string> list = new List<string>();
			list.Add(sprite.spriteName);
			int num = animIndex + 1;
			string name = spriteNamePre + num;
			bool flag = true;
			while (true)
			{
				UISpriteData sprite2 = sprite.atlas.GetSprite(name);
				if (sprite2 == null)
				{
					if (num >= 20)
					{
						UELogMan.LogError("curAnimIndex >= DYNAMIC_SPRITE_MAX_FRAME_NUM : " + spriteNamePre);
						break;
					}
					if (flag)
					{
						flag = false;
						num = 0;
					}
					else
					{
						num++;
					}
				}
				else
				{
					if (num == animIndex)
					{
						break;
					}
					list.Add(sprite2.name);
					num++;
				}
				name = spriteNamePre + num;
			}
			if (list.Count > 0)
			{
				UIChangeSpriteAnim orAddComponent = UEMonoTools.GetOrAddComponent<UIChangeSpriteAnim>(sprite.gameObject);
				if (orAddComponent != null)
				{
					orAddComponent._ainmDeltaTime = ainmDeltaTime;
					orAddComponent._animSpriteNames = list.ToArray();
					orAddComponent.Reset();
				}
			}
		}
	}

	public static bool GetAnimSpriteInfo(string spriteName, out int animIndex, out string spriteNamePre)
	{
		animIndex = -1;
		spriteNamePre = string.Empty;
		string[] array = spriteName.Split('_');
		if (array != null && array.Length > 0)
		{
			string text = array[array.Length - 1];
			if (int.TryParse(text, out animIndex))
			{
				spriteNamePre = spriteName.TrimEnd(text.ToCharArray());
				return true;
			}
		}
		return false;
	}

	public static string GetHierarchy(GameObject gameObject)
	{
		return NGUITools.GetHierarchy(gameObject).Replace("\"", string.Empty);
	}

	public static string GetGameObjectPath(GameObject gameObject, GameObject root, bool isAbsolute = true)
	{
		string text = GetHierarchy(gameObject).Replace("\"", string.Empty);
		if (!isAbsolute)
		{
			string text2 = GetHierarchy(root).Replace("\"", string.Empty);
			if (text.Equals(text2))
			{
				return "#PATH_SELF";
			}
			if (text.StartsWith(text2))
			{
				int length = text2.Length;
				text = text.Substring(length + 1, text.Length - length - 1);
			}
		}
		return text.Replace("\\", "/");
	}

	public static GameObject FindGameObjectByChildPath(GameObject gameObject, string path)
	{
		if (gameObject == null || string.IsNullOrEmpty(path))
		{
			return null;
		}
		if (path.Equals("#PATH_SELF"))
		{
			return gameObject;
		}
		Transform transform = gameObject.transform.Find(path);
		if (transform != null)
		{
			return transform.gameObject;
		}
		return null;
	}

	public static void SetSpriteName(UISprite sprite, string spriteName, SpriteSetType resizeType = SpriteSetType.None)
	{
		if (!(sprite != null) || string.IsNullOrEmpty(spriteName))
		{
			return;
		}
		UIAtlas atlasBySpriteName = UIAtlasMan.Instance.GetAtlasBySpriteName(spriteName);
		if (atlasBySpriteName != null)
		{
			bool flag = sprite.atlas != atlasBySpriteName;
			if (flag)
			{
				sprite.atlas = atlasBySpriteName;
			}
			sprite.spriteName = spriteName;
			switch (resizeType)
			{
			case SpriteSetType.Always:
				SnapSprite(sprite);
				break;
			case SpriteSetType.ResizeIfAtlasChanged:
				if (flag)
				{
					SnapSprite(sprite);
				}
				break;
			}
		}
		else
		{
			sprite.atlas = null;
			sprite.spriteName = null;
		}
	}

	public static List<string> GetSymbols(string text)
	{
		List<string> list = new List<string>();
		if (text != null)
		{
			int num = 0;
			int length = text.Length;
			while (num < length)
			{
				char c = text[num];
				if (c == '[')
				{
					int sub = 0;
					bool bold = false;
					bool italic = false;
					bool underline = false;
					bool strike = false;
					bool ignoreColor = false;
					int index = num;
					if (NGUIText.ParseSymbol(text, ref index, null, false, ref sub, ref bold, ref italic, ref underline, ref strike, ref ignoreColor))
					{
						list.Add(text.Substring(num, index - num));
						text = text.Remove(num, index - num);
						length = text.Length;
						continue;
					}
				}
				num++;
			}
		}
		return list;
	}

	public static string GetInheritSimbol(string text)
	{
		string text2 = string.Empty;
		List<string> symbols = GetSymbols(text);
		if (symbols != null && symbols.Count > 0)
		{
			text2 = symbols[symbols.Count - 1];
			for (int num = symbols.Count - 2; num >= 0; num--)
			{
				text2 = symbols[num] + text2;
			}
		}
		return text2;
	}

	public static void SetBtnsOnClickCallback(DlgButton[] btns, DlgButton.ButtonDelegate callback)
	{
		if (btns == null || callback == null)
		{
			return;
		}
		for (int i = 0; i < btns.Length; i++)
		{
			if (btns[i] != null)
			{
				btns[i].SetOnClickCallback(callback);
			}
		}
	}

	public static float GetScreenSize()
	{
		float result = -1f;
		if (Screen.dpi != 0f)
		{
			result = Mathf.Sqrt(Screen.height * Screen.height + Screen.width * Screen.width) / Screen.dpi;
		}
		return result;
	}

	public static string RemoveNewLine(string str)
	{
		if (string.IsNullOrEmpty(str))
		{
			return str;
		}
		string text = str.Replace("\\n", string.Empty);
		return text.Replace(Environment.NewLine, string.Empty);
	}

	public static void CaptureScreen(Rect rect)
	{
		string text = UEEngineRoot.PersistentDataPath + "/ScreenShot";
		if (File.Exists(text))
		{
			ScreenCapture.CaptureScreenshot(text + "ScreenShotFull.png", 0);
		}
		else
		{
			Directory.CreateDirectory(text);
			ScreenCapture.CaptureScreenshot(text + "/ScreenShotFull.png", 0);
		}
		byte[] data = File.ReadAllBytes(text);
		Texture2D texture2D = new Texture2D((int)rect.width, (int)rect.height, TextureFormat.RGB24, false);
		texture2D.LoadImage(data);
	}

	public static Texture2D CaptureScreenshot2(Rect rect)
	{
		Texture2D texture2D = new Texture2D((int)rect.width, (int)rect.height, TextureFormat.RGB24, false);
		texture2D.ReadPixels(rect, 0, 0);
		texture2D.Apply();
		byte[] bytes = texture2D.EncodeToPNG();
		string text = UEEngineRoot.PersistentDataPath + "/Screenshot.png";
		File.WriteAllBytes(text, bytes);
		Debug.Log(string.Format("截屏了一张图片: {0}", text));
		return texture2D;
	}

	public static void CaptureScreenByWay(UEConfig.ScreenShotType type)
	{
		UEScreenShotParam param = new UEScreenShotParam
		{
			ShotRect = new Rect(0f, 0f, Screen.width, Screen.height),
			UICamera = null,
			MainCamera = null,
			WMType = UEWaterMarkType.WMT_FIXED,
			ShotType = type
		};
		switch (type)
		{
		case UEConfig.ScreenShotType.SST_FULL:
			param.UICamera = DlgRoot.Instance.GetCameraByLayer(DlgCamLayer.UI_2D);
			param.MainCamera = UEEngineRoot.UECamera.Camera;
			param.Shotfilename = "ScreenShotFull.jpg";
			break;
		case UEConfig.ScreenShotType.SST_MAINCAMERA:
			param.MainCamera = UEEngineRoot.UECamera.Camera;
			param.Shotfilename = "ScreenShotCamera.jpg";
			break;
		case UEConfig.ScreenShotType.SST_WATERMARK:
			param.WMType = UEWaterMarkType.WMT_FLEX;
			param.Shotfilename = "ScreenShotOnlyWaterMark.jpg";
			break;
		case UEConfig.ScreenShotType.SST_SHARE:
			param.WMType = UEWaterMarkType.WMT_SHARE;
			param.Shotfilename = "ScreenShotShare.jpg";
			break;
		}
		CaptureCamera(param);
	}

	public static bool GetScreenShotPathByWay(UEConfig.ScreenShotType type, out string path)
	{
		string text = UEWaterMark.ScreenShotPath;
		switch (type)
		{
		case UEConfig.ScreenShotType.SST_FULL:
			text += "/ScreenShotFull.jpg";
			break;
		case UEConfig.ScreenShotType.SST_MAINCAMERA:
			text += "/ScreenShotCamera.jpg";
			break;
		case UEConfig.ScreenShotType.SST_WATERMARK:
			text += "/ScreenShotOnlyWaterMark.jpg";
			break;
		case UEConfig.ScreenShotType.SST_SHARE:
			text += "/ScreenShotShare.jpg";
			break;
		}
		if (File.Exists(text))
		{
			path = text;
			return true;
		}
		path = null;
		return false;
	}

	public static void CaptureCamera(UEScreenShotParam param)
	{
		try
		{
			RenderTexture renderTexture = new RenderTexture((int)param.ShotRect.width, (int)param.ShotRect.height, 1);
			if (param.MainCamera != null)
			{
				param.MainCamera.targetTexture = renderTexture;
				param.MainCamera.Render();
			}
			if (param.UICamera != null)
			{
				param.UICamera.targetTexture = renderTexture;
				param.UICamera.Render();
			}
			Camera camera = UEWaterMark.GetCamera(param.WMType);
			if (camera != null)
			{
				camera.targetTexture = renderTexture;
				camera.Render();
			}
			RenderTexture.active = renderTexture;
			Texture2D texture2D = new Texture2D((int)param.ShotRect.width, (int)param.ShotRect.height, TextureFormat.RGB24, false);
			texture2D.ReadPixels(param.ShotRect, 0, 0);
			texture2D.Apply();
			if (param.MainCamera != null)
			{
				param.MainCamera.targetTexture = null;
			}
			if (param.UICamera != null)
			{
				param.UICamera.targetTexture = null;
			}
			if (camera != null)
			{
				camera.targetTexture = null;
			}
			RenderTexture.active = null;
			renderTexture.DiscardContents();
			renderTexture.Release();
			UnityEngine.Object.Destroy(renderTexture);
			byte[] bytes = texture2D.EncodeToJPG();
			string screenShotPath = UEWaterMark.ScreenShotPath;
			if (!File.Exists(screenShotPath))
			{
				Directory.CreateDirectory(screenShotPath);
			}
			screenShotPath = screenShotPath + "/" + param.Shotfilename;
			File.WriteAllBytes(screenShotPath, bytes);
			UnityEngine.Object.Destroy(texture2D);
		}
		catch (Exception ex)
		{
			UELogMan.LogException(ex);
		}
	}

	public static void CopyText(string text)
	{
		UEPlatformUtil.Get().CopyTextToSystemClipboard(text);
	}

	public static IEnumerator LoadTextureFromUrl(string url, UITexture texture)
	{
		if (texture == null || string.IsNullOrEmpty(url))
		{
			yield break;
		}
		Texture cachedTexture;
		if (msWwwTextureCache != null && msWwwTextureCache.TryGetValue(url, out cachedTexture))
		{
			texture.mainTexture = cachedTexture;
			if (!(cachedTexture != null))
			{
			}
			yield break;
		}
		WWW www = new WWW(url);
		yield return www;
		if (www.bytes != null)
		{
		}
		Texture tex = www.texture;
		www.Dispose();
		www = null;
		texture.mainTexture = tex;
		if (msWwwTextureCache == null || msWwwTextureCache.ContainsKey(url))
		{
			yield break;
		}
		if (msWwwTextureCache.Count >= 24)
		{
			string[] array = new string[msWwwTextureCache.Keys.Count];
			msWwwTextureCache.Keys.CopyTo(array, 0);
			for (int i = 0; i < 16; i++)
			{
				msWwwTextureCache.Remove(array[i]);
			}
			Resources.UnloadUnusedAssets();
		}
		msWwwTextureCache.Add(url, tex);
	}

	public static string GetColorString(Color32 col)
	{
		return string.Format("[{0:xx}{1:xx}{2:xx}]", col.r, col.g, col.b);
	}

	public static Color32 CovertStringToColor(string clr)
	{
		int offset = (clr.StartsWith("[") ? 1 : 0);
		return NGUIText.ParseColor32(clr, offset);
	}

	public static string GetTextByPlatfrom(string src)
	{
		try
		{
			if (!string.IsNullOrEmpty(src))
			{
				string text = src.Trim();
				if (text.StartsWith("##"))
				{
					string value = null;
					if (msPlatfromTextCache != null && msPlatfromTextCache.TryGetValue(src, out value))
					{
						return value;
					}
					string text2 = text.Substring(2, text.Length - 2);
					string[] array = text2.Split('^');
					string text3 = string.Empty;
					string text4 = string.Empty;
					bool flag = false;
					if (array != null)
					{
						for (int i = 0; i < array.Length; i++)
						{
							if (string.IsNullOrEmpty(array[i]))
							{
								continue;
							}
							string text5 = array[i].Trim();
							if (text5.StartsWith("DEFAULT:", StringComparison.CurrentCultureIgnoreCase))
							{
								string text6 = text5.Substring(8, text5.Length - 8);
								text3 = text6;
								continue;
							}
							int num = text5.IndexOf(':');
							string text7 = text5.Substring(0, num);
							bool flag2 = false;
							string value2;
							string text8;
							if (text7.Contains("&"))
							{
								int num2 = text5.IndexOf('&');
								value2 = text7.Substring(0, num2);
								text8 = text7.Substring(num2 + 1, text7.Length - num2 - 1);
								flag2 = true;
							}
							else
							{
								value2 = text7;
								text8 = string.Empty;
								flag2 = false;
							}
							GAME_ID gAME_ID = (GAME_ID)Enum.Parse(typeof(GAME_ID), value2);
							int num3 = (int)gAME_ID;
							string text9 = num3.ToString();
							string gameID = SDKMan.GetInstance().GetGameID();
							string channelID = SDKMan.GetInstance().GetChannelID();
							bool flag3 = text9.Equals(gameID, StringComparison.CurrentCultureIgnoreCase);
							bool flag4 = !flag2 || text8.Equals(channelID, StringComparison.CurrentCultureIgnoreCase);
							if (flag3 && flag4)
							{
								string text10 = text5.Substring(num + 1, text5.Length - num - 1);
								text4 = text10;
								flag = true;
							}
						}
					}
					value = ((!flag) ? text3 : text4);
					if (msPlatfromTextCache != null)
					{
						msPlatfromTextCache.Add(src, value);
					}
					return value;
				}
			}
		}
		catch (Exception ex)
		{
			UELogMan.LogError("GetTextByPlatfrom error, e == " + ex.ToString());
			return src;
		}
		return src;
	}

	public static string StripSymbols(string text)
	{
		if (UEFunctionSwtich.Get().CheckFuncSwitch(UEFunctionSwtich.FUNC_TYPE.FUNC_COLORFUAL_CHAT))
		{
			return NGUIText.StripSymbols(text);
		}
		string text2 = text;
		string text3 = null;
		while (true)
		{
			text3 = NGUIText.StripSymbols(text2);
			if (string.IsNullOrEmpty(text2) || text2.Equals(text3))
			{
				break;
			}
			text2 = text3;
		}
		return text3;
	}

	public static void InitScreenWidthAndHeight()
	{
		GetScreenOriWidth();
		GetScreenOriHeight();
	}

	public static int GetScreenOriWidth()
	{
		if (msScreenOriWidth < 0)
		{
			msScreenOriWidth = Mathf.RoundToInt((float)GetScreenOriHeight() * GetScreenRate());
		}
		return msScreenOriWidth;
	}

	public static int GetScreenOriHeight()
	{
		if (msScreenOriHeight < 0)
		{
			if (UEPlatformUtil.Get().GetDeviceScreenHeight() < UEPlatformUtil.Get().GetDeviceScreenWidth())
			{
				msScreenOriHeight = UEPlatformUtil.Get().GetDeviceScreenHeight();
				UELogMan.LogMsg("GetScreenOriHeight < android " + msScreenOriHeight);
			}
			else
			{
				msScreenOriHeight = UEPlatformUtil.Get().GetDeviceScreenWidth();
				UELogMan.LogMsg("GetScreenOriHeight > android " + msScreenOriHeight);
			}
		}
		return msScreenOriHeight;
	}

	public static float GetScreenRate()
	{
		return (float)Screen.width / (float)Screen.height;
	}

	public static float GetScreenOrAspectRatio(int width, int height)
	{
		return (float)width / (float)height;
	}

	public static void ResetScreenSafeWidthHeight()
	{
		if (mScreenSafeHeight > 0 || mScreenSafeWidth > 0)
		{
			mScreenSafeWidth = -1;
			mScreenSafeHeight = -1;
		}
	}

	public static void ResetScreenOriWidthHeight()
	{
		msScreenOriWidth = -1;
		msScreenOriHeight = -1;
	}

	public static int GetScreenSafeWidth()
	{
		mScreenSafeWidth = UEPlatformUtil.Get().GetScreenSafeWidth();
		return mScreenSafeWidth;
	}

	public static int GetScreenSafeHeight()
	{
		mScreenSafeHeight = UEPlatformUtil.Get().GetScreenSafeHeight();
		return mScreenSafeHeight;
	}

	public static bool IsFullPath(string path)
	{
		return path.Contains(".");
	}
}
