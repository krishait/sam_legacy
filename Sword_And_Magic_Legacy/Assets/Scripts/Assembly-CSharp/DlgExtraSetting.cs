using System;
using System.Collections.Generic;
using UnityEngine;

// "Sound & FPS" settings tab. UI is built in code (no prefab), like DlgPCKeySetting.
// Two pages: sound/FPS and graphics/interface.
public class DlgExtraSetting : DlgPanel
{
	private class VolumeSlider
	{
		public UISprite Bg;

		public UISprite Fg;

		public UISprite Thumb;

		public UILabel ValueLabel;

		public int Width;

		public float Value;

		public Action<float> OnChanged;

		public Action OnCommit;
	}

	private class SwitchRow
	{
		public GameObject Go;

		public Func<bool> IsOn;
	}

	private class ChoiceRow
	{
		public UILabel[] Labels;

		public Func<int> Getter;
	}

	private const int SLIDER_WIDTH = 340;

	private const float SLIDER_X = 40f;

	private const float LABEL_X = -295f;

	private const int LABEL_WIDTH = 230;

	private const float OPTIONS_LEFT = -170f;

	private const float ROW_STEP = 44f;

	private const float FONT_SCALE = 1.45f;

	private GameObject mRootContainer;

	private GameObject[] mPages;

	private UILabel[] mPageLabels;

	private int mCurPage;

	private UnityEngine.Object mCommonFont;

	private UIAtlas mMainAtlas;

	private List<ChoiceRow> mChoiceRows = new List<ChoiceRow>();

	private VolumeSlider mMusicSlider;

	private VolumeSlider mVoiceSlider;

	private VolumeSlider mSoundSlider;

	private UILabel mLabResolution;

	private List<SwitchRow> mSwitchRows = new List<SwitchRow>();

	private GameObject mSwitchTemplate;

	private int mSwitchGroup = 4;

	private bool mSwitchTemplateSearched;

	public override void OnInit()
	{
		base.OnInit();
		mCommonFont = UIAtlasMan.Instance.GetCommonFont();
		mMainAtlas = UIAtlasMan.Instance.GetAltas(UIAtlasMan.AtlasType.Main);
		Transform transform = base.transform.Find("ExtraSettingRoot");
		if (transform != null)
		{
			UnityEngine.Object.Destroy(transform.gameObject);
		}
		mRootContainer = new GameObject("ExtraSettingRoot");
		mRootContainer.transform.SetParent(base.transform, false);
		mRootContainer.layer = base.gameObject.layer;
		mRootContainer.transform.localPosition = Vector3.zero;
		mRootContainer.transform.localScale = Vector3.one;
		BuildUI();
		ShowPage(0);
		RefreshAllUI();
	}

	public override void OnShow()
	{
		base.OnShow();
		RefreshAllUI();
	}

	public override void OnClose()
	{
		base.OnClose();
		SaveVolumes();
	}

	private GameObject CreateContainer(string name)
	{
		GameObject gameObject = new GameObject(name);
		gameObject.transform.SetParent(mRootContainer.transform, false);
		gameObject.layer = mRootContainer.layer;
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localScale = Vector3.one;
		return gameObject;
	}

	private string L(string key)
	{
		return PCLocalization.GetString(key);
	}

	private void BuildUI()
	{
		mChoiceRows.Clear();
		mSwitchRows.Clear();
		Transform parent = mRootContainer.transform;

		// Page switch buttons
		mPages = new GameObject[2];
		mPageLabels = new UILabel[2];
		mPageLabels[0] = CreateButton(parent, L("EXTRA_PAGE_SOUND"), new Vector3(-130f, 152f, 0f), 250, 38, delegate
		{
			ShowPage(0);
		});
		mPageLabels[1] = CreateButton(parent, L("EXTRA_PAGE_GRAPHICS"), new Vector3(130f, 152f, 0f), 250, 38, delegate
		{
			ShowPage(1);
		});

		// ---------- Page 1: sound & FPS ----------
		mPages[0] = CreateContainer("PageSound");
		Transform p1 = mPages[0].transform;
		float y = 100f;
		string[] fpsTexts = new string[SamClientSettings.FpsValues.Length];
		for (int i = 0; i < fpsTexts.Length; i++)
		{
			fpsTexts[i] = (SamClientSettings.FpsValues[i] > 0) ? SamClientSettings.FpsValues[i].ToString() : L("EXTRA_FPS_UNLIMITED");
		}
		CreateChoiceRow(p1, L("EXTRA_FPS"), y, fpsTexts, 80, 140, () => SamClientSettings.FpsIndex, delegate(int v)
		{
			SamClientSettings.FpsIndex = v;
		});
		y -= ROW_STEP + 5f;
		mMusicSlider = CreateVolumeRow(p1, L("EXTRA_MUSIC_VOLUME"), y, OnMusicChanged);
		y -= ROW_STEP;
		mVoiceSlider = CreateVolumeRow(p1, L("EXTRA_VOICE_VOLUME"), y, OnVoiceChanged);
		y -= ROW_STEP;
		mSoundSlider = CreateVolumeRow(p1, L("EXTRA_SOUND_VOLUME"), y, OnSoundChanged);
		y -= ROW_STEP + 5f;
		CreateToggleRow(p1, L("EXTRA_ROSES_SHORT"), y, true, () => SamClientSettings.DisableRoseEffect, delegate(bool v)
		{
			SamClientSettings.DisableRoseEffect = v;
		});
		y -= ROW_STEP;
		CreateToggleRow(p1, L("EXTRA_BG_SOUND"), y, true, () => SamClientSettings.MuteInBackground, delegate(bool v)
		{
			SamClientSettings.MuteInBackground = v;
		});
		y -= ROW_STEP;
		string[] bgFpsTexts = new string[SamClientSettings.BgFpsValues.Length];
		for (int j = 0; j < bgFpsTexts.Length; j++)
		{
			bgFpsTexts[j] = (SamClientSettings.BgFpsValues[j] > 0) ? SamClientSettings.BgFpsValues[j].ToString() : L("EXTRA_NO_LIMIT");
		}
		CreateChoiceRow(p1, L("EXTRA_BG_FPS"), y, bgFpsTexts, 100, 0, () => SamClientSettings.BgFpsIndex, delegate(int v)
		{
			SamClientSettings.BgFpsIndex = v;
		});

		// ---------- Page 2: graphics & interface ----------
		mPages[1] = CreateContainer("PageGraphics");
		Transform p2 = mPages[1].transform;
		y = 100f;
		if (SamClientSettings.IsDesktop())
		{
			CreateChoiceRow(p2, L("EXTRA_SCREEN_MODE"), y, new string[3]
			{
				L("EXTRA_SCREEN_WINDOW"),
				L("EXTRA_SCREEN_BORDERLESS"),
				L("EXTRA_SCREEN_FULL")
			}, 150, 0, SamClientSettings.GetScreenModeIndex, delegate(int v)
			{
				SamClientSettings.SetScreenModeIndex(v);
				Invoke("RefreshAllUI", 0.3f);
			});
			y -= ROW_STEP;
			CreateLabel(p2, L("EXTRA_RESOLUTION"), new Vector3(LABEL_X, y, 0f), LABEL_WIDTH, 17, Color.white, NGUIText.Alignment.Left);
			CreateButton(p2, "<", new Vector3(OPTIONS_LEFT + 20f, y, 0f), 40, 34, delegate
			{
				SamClientSettings.StepResolution(-1);
				Invoke("RefreshAllUI", 0.3f);
			});
			mLabResolution = CreateLabel(p2, string.Empty, new Vector3(OPTIONS_LEFT + 135f, y, 0f), 170, 18, Color.yellow, NGUIText.Alignment.Center);
			CreateButton(p2, ">", new Vector3(OPTIONS_LEFT + 250f, y, 0f), 40, 34, delegate
			{
				SamClientSettings.StepResolution(1);
				Invoke("RefreshAllUI", 0.3f);
			});
			y -= ROW_STEP;
		}
		// UI scale row removed 2026-11-04: the game layout breaks at anything but 100%.
		if (!SamClientSettings.IsDesktop() || Application.isEditor)
		{
			// Interface offset for phones with a screen cutout.
			CreateChoiceRow(p2, L("EXTRA_NOTCH"), y, new string[3]
			{
				L("EXTRA_NOTCH_SIDE"),
				L("EXTRA_NOTCH_BOTH"),
				L("EXTRA_OFF")
			}, 150, 0, () => SamClientSettings.NotchMode, delegate(int v)
			{
				SamClientSettings.NotchMode = v;
			});
			y -= ROW_STEP;
		}
		CreateChoiceRow(p2, L("EXTRA_ANTI_ALIASING"), y, new string[4]
		{
			L("EXTRA_OFF"),
			"FXAA",
			"MSAA 2x",
			"MSAA 4x"
		}, 95, 0, () => SamClientSettings.AntiAliasing, delegate(int v)
		{
			SamClientSettings.AntiAliasing = v;
		});
		y -= ROW_STEP;
		CreateToggleRow(p2, L("EXTRA_SHOW_STATS"), y, false, () => SamClientSettings.ShowStats, delegate(bool v)
		{
			SamClientSettings.ShowStats = v;
		});
		y -= ROW_STEP;
		string[] playerTexts = new string[SamClientSettings.PlayerShowValues.Length];
		for (int m = 0; m < playerTexts.Length; m++)
		{
			playerTexts[m] = (SamClientSettings.PlayerShowValues[m] > 0) ? SamClientSettings.PlayerShowValues[m].ToString() : L("EXTRA_AUTO");
		}
		CreateChoiceRow(p2, L("EXTRA_PLAYERS_SHOWN"), y, playerTexts, 75, 0, () => SamClientSettings.PlayerShowIndex, delegate(int v)
		{
			SamClientSettings.PlayerShowIndex = v;
		});
		y -= ROW_STEP;
		CreateToggleRow(p2, L("EXTRA_OTHER_EFFECTS"), y, true, () => SamClientSettings.HideOtherEffects, delegate(bool v)
		{
			SamClientSettings.HideOtherEffects = v;
		});
		y -= ROW_STEP;
		CreateToggleRow(p2, L("EXTRA_OTHER_NAMES"), y, true, () => SamClientSettings.HideOtherNames, delegate(bool v)
		{
			SamClientSettings.HideOtherNames = v;
		});
		y -= ROW_STEP;
		CreateToggleRow(p2, L("EXTRA_OWN_NAMES"), y, true, () => SamClientSettings.HideOwnNames, delegate(bool v)
		{
			SamClientSettings.HideOwnNames = v;
		});
		y -= ROW_STEP;
		CreateToggleRow(p2, L("EXTRA_CAMERA_SHAKE"), y, true, () => SamClientSettings.NoCameraShake, delegate(bool v)
		{
			SamClientSettings.NoCameraShake = v;
		});
	}

	private void ShowPage(int page)
	{
		mCurPage = page;
		for (int i = 0; i < mPages.Length; i++)
		{
			if (mPages[i] != null)
			{
				mPages[i].SetActive(i == page);
			}
			if (mPageLabels[i] != null)
			{
				mPageLabels[i].color = (i == page) ? new Color(1f, 0.85f, 0.2f) : Color.white;
			}
		}
		RefreshAllUI();
	}

	// Row of option buttons; the selected one is green. lastWidth > 0 makes the last button wider.
	private void CreateChoiceRow(Transform parent, string title, float y, string[] options, int width, int lastWidth, Func<int> getter, Action<int> setter)
	{
		CreateLabel(parent, title, new Vector3(LABEL_X, y, 0f), LABEL_WIDTH, 17, Color.white, NGUIText.Alignment.Left);
		ChoiceRow row = new ChoiceRow();
		row.Getter = getter;
		row.Labels = new UILabel[options.Length];
		float num = OPTIONS_LEFT;
		for (int i = 0; i < options.Length; i++)
		{
			int idx = i;
			int num2 = (i == options.Length - 1 && lastWidth > 0) ? lastWidth : width;
			row.Labels[i] = CreateButton(parent, options[i], new Vector3(num + (float)num2 * 0.5f, y, 0f), num2, 34, delegate
			{
				setter(idx);
				RefreshAllUI();
			});
			num += (float)(num2 + 8);
		}
		mChoiceRows.Add(row);
	}

	// Takes the on/off switch from the "System" tab prefab (DlgGameSetting.BtnMusic) to reuse its look.
	private GameObject GetSwitchTemplate()
	{
		if (mSwitchTemplateSearched)
		{
			return mSwitchTemplate;
		}
		mSwitchTemplateSearched = true;
		try
		{
			DlgGameSetting dlgGameSetting = null;
			if (UIManager.Instance.IsPhone())
			{
				dlgGameSetting = LoadGameSettingPrefab("Interface&Dialog&Phone&DlgGameSetting");
			}
			if (dlgGameSetting == null)
			{
				dlgGameSetting = LoadGameSettingPrefab("Interface&Dialog&Pad&DlgGameSetting");
			}
			if (dlgGameSetting == null)
			{
				return null;
			}
			DlgButton dlgButton = (dlgGameSetting.BtnMusic != null) ? dlgGameSetting.BtnMusic : dlgGameSetting.BtnSoundEffect;
			if (dlgButton == null)
			{
				return null;
			}
			mSwitchGroup = dlgGameSetting.animGroup;
			GameObject holder = new GameObject("SwitchTemplateHolder");
			holder.SetActive(false);
			holder.transform.SetParent(mRootContainer.transform, false);
			holder.layer = mRootContainer.layer;
			GameObject copy = UnityEngine.Object.Instantiate(dlgButton.gameObject, holder.transform, false);
			copy.name = "SamSwitch";
			copy.transform.localPosition = Vector3.zero;
			// Strip game wrappers (DlgButton etc.): clicks are handled with UIEventListener.
			DlgObject[] componentsInChildren = copy.GetComponentsInChildren<DlgObject>(true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				UnityEngine.Object.DestroyImmediate(componentsInChildren[i]);
			}
			DlgChild[] componentsInChildren2 = copy.GetComponentsInChildren<DlgChild>(true);
			for (int j = 0; j < componentsInChildren2.Length; j++)
			{
				UnityEngine.Object.DestroyImmediate(componentsInChildren2[j]);
			}
			mSwitchTemplate = copy;
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[DlgExtraSetting] switch template error: " + ex.Message);
			mSwitchTemplate = null;
		}
		return mSwitchTemplate;
	}

	private static DlgGameSetting LoadGameSettingPrefab(string path)
	{
		GameObject panelPrefab = UEUITools.GetPanelPrefab(path, true);
		if (panelPrefab == null)
		{
			return null;
		}
		return panelPrefab.GetComponent<DlgGameSetting>();
	}

	// On/Off row. invert = true means the stored flag is "disabled" (e.g. DisableRoseEffect), so "On" shows when it is false.
	private void CreateToggleRow(Transform parent, string title, float y, bool invert, Func<bool> getter, Action<bool> setter)
	{
		GameObject switchTemplate = GetSwitchTemplate();
		if (switchTemplate != null)
		{
			CreateLabel(parent, title, new Vector3(LABEL_X, y, 0f), LABEL_WIDTH, 17, Color.white, NGUIText.Alignment.Left);
			GameObject go = UnityEngine.Object.Instantiate(switchTemplate, parent, false);
			go.name = "Switch_" + title;
			NGUITools.SetLayer(go, parent.gameObject.layer);
			go.SetActive(true);
			Bounds bounds = NGUIMath.CalculateRelativeWidgetBounds(go.transform);
			// Left edge of the switch lines up with the option buttons.
			go.transform.localPosition = new Vector3(OPTIONS_LEFT - bounds.min.x, y - bounds.center.y, 0f);
			// One collider on the root so the click always reaches our listener.
			Collider[] colliders = go.GetComponentsInChildren<Collider>(true);
			for (int i = 0; i < colliders.Length; i++)
			{
				UnityEngine.Object.Destroy(colliders[i]);
			}
			GameObject hit = new GameObject("Hit");
			hit.transform.SetParent(go.transform, false);
			hit.layer = go.layer;
			hit.transform.localPosition = new Vector3(bounds.center.x, bounds.center.y, 0f);
			// Invisible widget on top: NGUI picks the collider with the highest widget depth,
			// a bare collider counts as depth 0 and loses to the window background.
			UIWidget hitWidget = hit.AddComponent<UIWidget>();
			hitWidget.width = Mathf.RoundToInt(Mathf.Max(bounds.size.x, 60f));
			hitWidget.height = Mathf.RoundToInt(Mathf.Max(bounds.size.y, 30f));
			hitWidget.depth = 140;
			BoxCollider boxCollider = hit.AddComponent<BoxCollider>();
			boxCollider.center = Vector3.zero;
			boxCollider.size = new Vector3(hitWidget.width, hitWidget.height, 0f);
			boxCollider.isTrigger = true;
			SwitchRow row = new SwitchRow();
			row.Go = go;
			row.IsOn = () => getter() != invert;
			UIEventListener.Get(hit).onClick = delegate
			{
				bool flag = row.IsOn();
				if (flag)
				{
					UEUITools.ResetTween(go, mSwitchGroup, true);
					UEUITools.PlayTween(go, mSwitchGroup, false);
				}
				else
				{
					UEUITools.ResetTween(go, mSwitchGroup, false);
					UEUITools.PlayTween(go, mSwitchGroup);
				}
				setter(!flag != invert);
			};
			mSwitchRows.Add(row);
			return;
		}
		CreateChoiceRow(parent, title, y, new string[2]
		{
			L("EXTRA_ON"),
			L("EXTRA_OFF")
		}, 120, 0, () => (getter() != invert) ? 0 : 1, delegate(int v)
		{
			bool flag = v == 0;
			setter(flag != invert);
		});
	}

	private VolumeSlider CreateVolumeRow(Transform parent, string title, float y, Action<float> onChanged)
	{
		CreateLabel(parent, title, new Vector3(LABEL_X, y, 0f), LABEL_WIDTH, 17, Color.white, NGUIText.Alignment.Left);
		VolumeSlider slider = new VolumeSlider();
		slider.Width = SLIDER_WIDTH;
		slider.OnChanged = onChanged;
		slider.OnCommit = SaveVolumes;
		float num = SLIDER_X;
		CreateButton(parent, "-", new Vector3(num - (float)SLIDER_WIDTH * 0.5f - 36f, y, 0f), 36, 34, delegate
		{
			StepSlider(slider, -0.05f);
		});
		CreateButton(parent, "+", new Vector3(num + (float)SLIDER_WIDTH * 0.5f + 36f, y, 0f), 36, 34, delegate
		{
			StepSlider(slider, 0.05f);
		});
		slider.ValueLabel = CreateLabel(parent, "100", new Vector3(num + (float)SLIDER_WIDTH * 0.5f + 95f, y, 0f), 60, 18, Color.yellow, NGUIText.Alignment.Center);

		GameObject bgGo = new GameObject("Slider_" + title);
		bgGo.transform.SetParent(parent, false);
		bgGo.layer = parent.gameObject.layer;
		bgGo.transform.localPosition = new Vector3(num, y, 0f);
		bgGo.transform.localScale = Vector3.one;
		slider.Bg = CreateSprite(bgGo, SLIDER_WIDTH, 18, new Color(0.15f, 0.15f, 0.15f, 1f), 125);
		BoxCollider boxCollider = bgGo.AddComponent<BoxCollider>();
		boxCollider.size = new Vector3(SLIDER_WIDTH + 24, 40f, 0f);
		boxCollider.isTrigger = true;

		GameObject fgGo = new GameObject("Fill");
		fgGo.transform.SetParent(bgGo.transform, false);
		fgGo.layer = bgGo.layer;
		fgGo.transform.localPosition = new Vector3((float)(-SLIDER_WIDTH) * 0.5f, 0f, 0f);
		fgGo.transform.localScale = Vector3.one;
		slider.Fg = CreateSprite(fgGo, SLIDER_WIDTH, 14, new Color(0.35f, 0.85f, 0.35f, 1f), 126);
		slider.Fg.pivot = UIWidget.Pivot.Left;
		fgGo.transform.localPosition = new Vector3((float)(-SLIDER_WIDTH) * 0.5f, 0f, 0f);

		GameObject thumbGo = new GameObject("Thumb");
		thumbGo.transform.SetParent(bgGo.transform, false);
		thumbGo.layer = bgGo.layer;
		thumbGo.transform.localScale = Vector3.one;
		slider.Thumb = CreateSprite(thumbGo, 18, 30, new Color(1f, 0.9f, 0.5f, 1f), 127);

		UIEventListener uIEventListener = UIEventListener.Get(bgGo);
		uIEventListener.onPress = delegate(GameObject go, bool pressed)
		{
			SetSliderFromPointer(slider);
			if (!pressed && slider.OnCommit != null)
			{
				slider.OnCommit();
			}
		};
		uIEventListener.onDrag = delegate
		{
			SetSliderFromPointer(slider);
		};
		return slider;
	}

	private void SetSliderFromPointer(VolumeSlider slider)
	{
		if (slider == null || slider.Bg == null)
		{
			return;
		}
		Camera camera = UICamera.currentCamera;
		if (camera == null)
		{
			camera = NGUITools.FindCameraForLayer(slider.Bg.gameObject.layer);
		}
		if (camera == null)
		{
			return;
		}
		Transform cachedTransform = slider.Bg.cachedTransform;
		Plane plane = new Plane(cachedTransform.rotation * Vector3.back, cachedTransform.position);
		Ray ray = camera.ScreenPointToRay(UICamera.lastEventPosition);
		float enter;
		if (plane.Raycast(ray, out enter))
		{
			Vector3 vector = cachedTransform.InverseTransformPoint(ray.GetPoint(enter));
			float value = (vector.x + (float)slider.Width * 0.5f) / (float)slider.Width;
			SetSliderValue(slider, Mathf.Round(Mathf.Clamp01(value) * 100f) / 100f, true);
		}
	}

	private void StepSlider(VolumeSlider slider, float delta)
	{
		float value = Mathf.Round(Mathf.Clamp01(slider.Value + delta) * 100f) / 100f;
		SetSliderValue(slider, value, true);
		SaveVolumes();
	}

	private void SetSliderValue(VolumeSlider slider, float value, bool notify)
	{
		value = Mathf.Clamp01(value);
		slider.Value = value;
		int num = Mathf.RoundToInt(value * (float)slider.Width);
		if (slider.Fg != null)
		{
			slider.Fg.enabled = num >= 6;
			slider.Fg.width = Mathf.Max(6, num);
		}
		if (slider.Thumb != null)
		{
			slider.Thumb.cachedTransform.localPosition = new Vector3((float)num - (float)slider.Width * 0.5f, 0f, 0f);
		}
		if (slider.ValueLabel != null)
		{
			slider.ValueLabel.text = Mathf.RoundToInt(value * 100f).ToString();
		}
		if (notify && slider.OnChanged != null)
		{
			slider.OnChanged(value);
		}
	}

	private void OnMusicChanged(float value)
	{
		UEConfig config = UEGlobal.GetConfig();
		if (config != null)
		{
			if (value > 0f)
			{
				config.SysSet.MusicOpen = true;
				config.SysSet.MusicVolume = value;
			}
			else
			{
				config.SysSet.MusicOpen = false;
			}
			config.ApplyMusicSoundSetting();
		}
	}

	private void OnSoundChanged(float value)
	{
		UEConfig config = UEGlobal.GetConfig();
		if (config != null)
		{
			if (value > 0f)
			{
				config.SysSet.SoundOpen = true;
				config.SysSet.SoundVolume = value;
			}
			else
			{
				config.SysSet.SoundOpen = false;
			}
			config.ApplyMusicSoundSetting();
		}
	}

	private void OnVoiceChanged(float value)
	{
		SamClientSettings.VoiceVolume = value;
	}

	private void SaveVolumes()
	{
		UEConfig config = UEGlobal.GetConfig();
		if (config != null)
		{
			config.SaveSystemSetting();
		}
		SamClientSettings.SaveVoiceVolume();
	}

	public void RefreshAllUI()
	{
		for (int i = 0; i < mChoiceRows.Count; i++)
		{
			ChoiceRow choiceRow = mChoiceRows[i];
			int num = choiceRow.Getter();
			for (int j = 0; j < choiceRow.Labels.Length; j++)
			{
				if (choiceRow.Labels[j] != null)
				{
					choiceRow.Labels[j].color = (j == num) ? Color.green : Color.white;
				}
			}
		}
		UEConfig config = UEGlobal.GetConfig();
		if (config != null)
		{
			if (mMusicSlider != null)
			{
				SetSliderValue(mMusicSlider, config.SysSet.MusicOpen ? config.SysSet.MusicVolume : 0f, false);
			}
			if (mSoundSlider != null)
			{
				SetSliderValue(mSoundSlider, config.SysSet.SoundOpen ? config.SysSet.SoundVolume : 0f, false);
			}
		}
		if (mVoiceSlider != null)
		{
			SetSliderValue(mVoiceSlider, SamClientSettings.VoiceVolume, false);
		}
		for (int k = 0; k < mSwitchRows.Count; k++)
		{
			SwitchRow switchRow = mSwitchRows[k];
			if (switchRow.Go != null && switchRow.Go.activeInHierarchy)
			{
				UEUITools.ResetTween(switchRow.Go, mSwitchGroup, !switchRow.IsOn(), true);
			}
		}
		if (mLabResolution != null)
		{
			mLabResolution.text = Screen.width + " x " + Screen.height;
		}
	}

	private UISprite CreateSprite(GameObject go, int width, int height, Color color, int depth)
	{
		UISprite uISprite = go.AddComponent<UISprite>();
		if (mMainAtlas != null)
		{
			uISprite.atlas = mMainAtlas;
		}
		uISprite.spriteName = "common_btn_normal";
		uISprite.type = UIBasicSprite.Type.Sliced;
		uISprite.width = width;
		uISprite.height = height;
		uISprite.color = color;
		uISprite.depth = depth;
		return uISprite;
	}

	private UILabel CreateLabel(Transform parent, string text, Vector3 pos, int width, int fontSize, Color color, NGUIText.Alignment align)
	{
		GameObject gameObject = new GameObject("Lab_" + text);
		gameObject.transform.SetParent(parent, false);
		gameObject.layer = parent.gameObject.layer;
		gameObject.transform.localPosition = pos;
		gameObject.transform.localScale = Vector3.one;
		UILabel uILabel = gameObject.AddComponent<UILabel>();
		if (mCommonFont != null)
		{
			uILabel.ambigiousFont = mCommonFont;
		}
		uILabel.text = text;
		// Fonts are ~30% bigger than first built (they looked small next to the other settings tabs);
		// a text that no longer fits its width shrinks instead of overlapping the controls.
		fontSize = Mathf.RoundToInt(fontSize * FONT_SCALE);
		uILabel.fontSize = fontSize;
		uILabel.color = color;
		uILabel.width = width;
		uILabel.height = fontSize + 8;
		uILabel.overflowMethod = UILabel.Overflow.ShrinkContent;
		uILabel.alignment = align;
		uILabel.effectStyle = UILabel.Effect.Outline;
		uILabel.effectColor = new Color(0f, 0f, 0f, 0.9f);
		uILabel.effectDistance = new Vector2(1f, 1f);
		uILabel.depth = 130;
		return uILabel;
	}

	private UILabel CreateButton(Transform parent, string text, Vector3 pos, int width, int height, Action onClick)
	{
		GameObject btnGo = new GameObject("Btn_" + text);
		btnGo.transform.SetParent(parent, false);
		btnGo.layer = parent.gameObject.layer;
		btnGo.transform.localPosition = pos;
		btnGo.transform.localScale = Vector3.one;
		UISprite uISprite = btnGo.AddComponent<UISprite>();
		if (mMainAtlas != null)
		{
			uISprite.atlas = mMainAtlas;
		}
		uISprite.spriteName = "common_btn_normal";
		uISprite.type = UIBasicSprite.Type.Sliced;
		uISprite.width = width;
		uISprite.height = height;
		uISprite.depth = 125;
		BoxCollider boxCollider = btnGo.AddComponent<BoxCollider>();
		boxCollider.size = new Vector3(width, height, 0f);
		boxCollider.isTrigger = true;
		UIButton uIButton = btnGo.AddComponent<UIButton>();
		uIButton.tweenTarget = btnGo;
		UIEventListener.Get(btnGo).onClick = delegate
		{
			if (onClick != null)
			{
				onClick();
			}
		};
		GameObject labGo = new GameObject("Label");
		labGo.transform.SetParent(btnGo.transform, false);
		labGo.layer = btnGo.layer;
		labGo.transform.localPosition = Vector3.zero;
		labGo.transform.localScale = Vector3.one;
		UILabel uILabel = labGo.AddComponent<UILabel>();
		if (mCommonFont != null)
		{
			uILabel.ambigiousFont = mCommonFont;
		}
		uILabel.text = text;
		uILabel.fontSize = Mathf.Min(Mathf.RoundToInt(16 * FONT_SCALE), height - 6);
		uILabel.color = Color.white;
		uILabel.width = width - 6;
		uILabel.height = height - 4;
		uILabel.overflowMethod = UILabel.Overflow.ShrinkContent;
		uILabel.alignment = NGUIText.Alignment.Center;
		uILabel.effectStyle = UILabel.Effect.Outline;
		uILabel.effectColor = new Color(0f, 0f, 0f, 0.8f);
		uILabel.depth = 126;
		return uILabel;
	}
}
