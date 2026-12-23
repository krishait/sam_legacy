using System;
using System.Collections.Generic;
using UnityEngine;

public class DlgPCKeySetting : DlgPanel
{
	private GameObject mRootContainer;
	private UnityEngine.Object mCommonFont;
	private UIAtlas mMainAtlas;

	// Camera Mode UI
	private UILabel mLabModeMMO;
	private UILabel mLabModeAction;

	// Sensitivity UI
	private UILabel mLabSensX;
	private UILabel mLabSensY;
	private UILabel mLabInvertY;

	// Interface & Touch Controls UI
	private UILabel mLabKeyHints;
	private UILabel mLabTouchControls;

	private struct KeybindRow
	{
		public string ActionId;
		public string LocKey;
		public UILabel ActionLabel;
		public UILabel KeyLabel;
		public UIButton Button;
	}

	private List<KeybindRow> mRows = new List<KeybindRow>();
	private int mRebindingIndex = -1;

	private static DlgPCKeySetting sRebindingDlg;

	private static float sRebindEscTime = -10f;

	// True while waiting for a key (and right after Esc cancelled it), so Esc doesn't also close windows.
	public static bool IsRebinding
	{
		get
		{
			return (sRebindingDlg != null && sRebindingDlg.mRebindingIndex >= 0) || Time.unscaledTime - sRebindEscTime < 0.5f;
		}
	}

	public override void OnInit()
	{
		base.OnInit();

		mCommonFont = UIAtlasMan.Instance.GetCommonFont();
		mMainAtlas = UIAtlasMan.Instance.GetAltas(UIAtlasMan.AtlasType.Main);

		Transform oldContainer = transform.Find("PCSettingRoot");
		if (oldContainer != null)
		{
			Destroy(oldContainer.gameObject);
		}

		mRootContainer = new GameObject("PCSettingRoot");
		mRootContainer.transform.SetParent(transform, false);
		mRootContainer.layer = gameObject.layer;
		mRootContainer.transform.localPosition = Vector3.zero;
		mRootContainer.transform.localScale = Vector3.one;

		BuildUI();
		RefreshAllUI();
	}

	public override void OnShow()
	{
		base.OnShow();
		mRebindingIndex = -1;
		RefreshAllUI();
	}

	public override void OnClose()
	{
		base.OnClose();
		mRebindingIndex = -1;
		PCInputConfig.Instance.Save();
	}

	private void BuildUI()
	{
		mRows.Clear();

		// Header Title
		CreateLabel(mRootContainer.transform, PCLocalization.GetString("PC_SETTINGS_TITLE"), new Vector3(0f, 150f, 0f), 600, 20, new Color(1f, 0.85f, 0.2f), NGUIText.Alignment.Center);

		// --- Section 1: Camera Mode ---
		CreateLabel(mRootContainer.transform, PCLocalization.GetString("PC_CAM_MODE"), new Vector3(-320f, 110f, 0f), 140, 17, Color.white, NGUIText.Alignment.Left);
		mLabModeMMO = CreateButton(mRootContainer.transform, PCLocalization.GetString("PC_MODE_MMO"), new Vector3(-100f, 110f, 0f), 220, 32, OnClickModeMMO);
		mLabModeAction = CreateButton(mRootContainer.transform, PCLocalization.GetString("PC_MODE_ACTION"), new Vector3(150f, 110f, 0f), 220, 32, OnClickModeAction);

		// --- Section 2: Mouse Sensitivity & Invert ---
		CreateLabel(mRootContainer.transform, PCLocalization.GetString("PC_SENS_X"), new Vector3(-320f, 68f, 0f), 130, 16, Color.white, NGUIText.Alignment.Left);
		CreateButton(mRootContainer.transform, "-", new Vector3(-180f, 68f, 0f), 32, 28, OnSensXMinus);
		mLabSensX = CreateLabel(mRootContainer.transform, "1.0", new Vector3(-140f, 68f, 0f), 45, 17, Color.yellow, NGUIText.Alignment.Center);
		CreateButton(mRootContainer.transform, "+", new Vector3(-100f, 68f, 0f), 32, 28, OnSensXPlus);

		CreateLabel(mRootContainer.transform, PCLocalization.GetString("PC_SENS_Y"), new Vector3(-5f, 68f, 0f), 130, 16, Color.white, NGUIText.Alignment.Left);
		CreateButton(mRootContainer.transform, "-", new Vector3(100f, 68f, 0f), 32, 28, OnSensYMinus);
		mLabSensY = CreateLabel(mRootContainer.transform, "1.0", new Vector3(140f, 68f, 0f), 45, 17, Color.yellow, NGUIText.Alignment.Center);
		CreateButton(mRootContainer.transform, "+", new Vector3(180f, 68f, 0f), 32, 28, OnSensYPlus);

		CreateLabel(mRootContainer.transform, PCLocalization.GetString("PC_INVERT_Y"), new Vector3(258f, 68f, 0f), 95, 16, Color.white, NGUIText.Alignment.Left);
		mLabInvertY = CreateButton(mRootContainer.transform, PCLocalization.GetString("PC_OFF"), new Vector3(350f, 68f, 0f), 75, 28, OnToggleInvertY);

		// --- Section 2.5: UI & Touch Controls Settings ---
		CreateLabel(mRootContainer.transform, PCLocalization.GetString("PC_SHOW_KEY_HINTS"), new Vector3(-320f, 32f, 0f), 150, 16, Color.white, NGUIText.Alignment.Left);
		mLabKeyHints = CreateButton(mRootContainer.transform, PCLocalization.GetString("PC_OFF"), new Vector3(-130f, 32f, 0f), 110, 26, OnToggleKeyHints);

		CreateLabel(mRootContainer.transform, PCLocalization.GetString("PC_TOUCH_CONTROLS"), new Vector3(35f, 32f, 0f), 140, 16, Color.white, NGUIText.Alignment.Left);
		mLabTouchControls = CreateButton(mRootContainer.transform, PCLocalization.GetString("PC_TOUCH_VISIBLE"), new Vector3(255f, 32f, 0f), 160, 26, OnToggleTouchControls);

		// --- Section 3: Keybindings Grid (2 columns) ---
		CreateLabel(mRootContainer.transform, PCLocalization.GetString("PC_KEYBINDINGS_HEADER"), new Vector3(-320f, -2f, 0f), 200, 17, new Color(0.4f, 0.9f, 1f), NGUIText.Alignment.Left);

		// 7 rows per column, 26 px apart
		string[] col1Ids = { "Attack", "Skill1", "Skill2", "Skill3", "Skill4", "Servant", "Quest" };
		string[] col1Loc = { "PC_ACTION_ATTACK", "PC_ACTION_SKILL1", "PC_ACTION_SKILL2", "PC_ACTION_SKILL3", "PC_ACTION_SKILL4", "PC_ACTION_SERVANT", "PC_ACTION_QUEST" };
		string[] col2Ids = { "Mount", "Target", "AutoFight", "Bag", "Map", "ActionToggle", "Voice" };
		string[] col2Loc = { "PC_ACTION_MOUNT", "PC_ACTION_TARGET", "PC_ACTION_AUTOFIGHT", "PC_ACTION_BAG", "PC_ACTION_MAP", "PC_ACTION_ACTIONTOGGLE", "PC_ACTION_VOICE" };

		// Column 1 (Left: Combat)
		for (int i = 0; i < col1Ids.Length; i++)
		{
			float y = -26f - i * 26f;
			AddKeybindRow(col1Ids[i], col1Loc[i], new Vector3(-320f, y, 0f), new Vector3(-135f, y, 0f));
		}

		// Column 2 (Right: General & Navigation)
		for (int i = 0; i < col2Ids.Length; i++)
		{
			float y = -26f - i * 26f;
			AddKeybindRow(col2Ids[i], col2Loc[i], new Vector3(45f, y, 0f), new Vector3(240f, y, 0f));
		}

		// Bottom Buttons
		CreateButton(mRootContainer.transform, PCLocalization.GetString("PC_BTN_RESET"), new Vector3(-130f, -262f, 0f), 220, 30, OnResetDefaults);
		CreateButton(mRootContainer.transform, PCLocalization.GetString("PC_BTN_SAVE"), new Vector3(150f, -262f, 0f), 220, 30, OnSaveSettings);
	}

	private void AddKeybindRow(string actionId, string locKey, Vector3 labelPos, Vector3 btnPos)
	{
		UILabel actLabel = CreateLabel(mRootContainer.transform, PCLocalization.GetString(locKey) + ":", labelPos, 190, 16, Color.white, NGUIText.Alignment.Left);
		int rowIndex = mRows.Count;
		UILabel btnLabel = CreateButton(mRootContainer.transform, "Key", btnPos, 130, 26, () => OnStartRebind(rowIndex));

		KeybindRow row = new KeybindRow();
		row.ActionId = actionId;
		row.LocKey = locKey;
		row.ActionLabel = actLabel;
		row.KeyLabel = btnLabel;
		mRows.Add(row);
	}

	private void OnStartRebind(int index)
	{
		mRebindingIndex = index;
		sRebindingDlg = this;
		RefreshAllUI();
	}

	protected override void Tick()
	{
		base.Tick();
		if (mRebindingIndex >= 0)
		{
			if (Input.anyKeyDown)
			{
				if (Input.GetKeyDown(KeyCode.Escape))
				{
					sRebindEscTime = Time.unscaledTime;
					mRebindingIndex = -1;
					RefreshAllUI();
					return;
				}

				foreach (KeyCode code in Enum.GetValues(typeof(KeyCode)))
				{
					if (Input.GetKeyDown(code))
					{
						if (code == KeyCode.Return || code == KeyCode.Mouse0)
						{
							continue;
						}
						ApplyRebind(mRebindingIndex, code);
						mRebindingIndex = -1;
						RefreshAllUI();
						break;
					}
				}
			}
		}
	}

	private void ApplyRebind(int index, KeyCode newKey)
	{
		if (index < 0 || index >= mRows.Count) return;
		string actionId = mRows[index].ActionId;
		PCInputConfig cfg = PCInputConfig.Instance;

		switch (actionId)
		{
		case "Attack": cfg.KeyNormalAttack = newKey; break;
		case "Skill1": cfg.KeySkill1 = newKey; break;
		case "Skill2": cfg.KeySkill2 = newKey; break;
		case "Skill3": cfg.KeySkill3 = newKey; break;
		case "Skill4": cfg.KeySkill4 = newKey; break;
		case "Servant": cfg.KeyServantSkill = newKey; break;
		case "Mount": cfg.KeyMount = newKey; break;
		case "Target": cfg.KeyTargetSwitch = newKey; break;
		case "AutoFight": cfg.KeyAutoFight = newKey; break;
		case "Bag": cfg.KeyBag = newKey; break;
		case "Map": cfg.KeyMap = newKey; break;
		case "ActionToggle": cfg.KeyActionCamToggle = newKey; break;
		case "Quest": cfg.KeyQuest = newKey; break;
		case "Voice": cfg.KeyVoice = newKey; break;
		}

		cfg.Save();
	}

	private KeyCode GetKeyForAction(string actionId)
	{
		PCInputConfig cfg = PCInputConfig.Instance;
		switch (actionId)
		{
		case "Attack": return cfg.KeyNormalAttack;
		case "Skill1": return cfg.KeySkill1;
		case "Skill2": return cfg.KeySkill2;
		case "Skill3": return cfg.KeySkill3;
		case "Skill4": return cfg.KeySkill4;
		case "Servant": return cfg.KeyServantSkill;
		case "Mount": return cfg.KeyMount;
		case "Target": return cfg.KeyTargetSwitch;
		case "AutoFight": return cfg.KeyAutoFight;
		case "Bag": return cfg.KeyBag;
		case "Map": return cfg.KeyMap;
		case "ActionToggle": return cfg.KeyActionCamToggle;
		case "Quest": return cfg.KeyQuest;
		case "Voice": return cfg.KeyVoice;
		default: return KeyCode.None;
		}
	}

	public void RefreshAllUI()
	{
		PCInputConfig cfg = PCInputConfig.Instance;

		if (mLabModeMMO != null)
		{
			bool isMMO = cfg.CameraMode == PCCameraMode.MMO_HoldRMB;
			mLabModeMMO.color = isMMO ? Color.green : Color.white;
		}
		if (mLabModeAction != null)
		{
			bool isAction = cfg.CameraMode == PCCameraMode.Action_Toggle;
			mLabModeAction.color = isAction ? Color.green : Color.white;
		}

		if (mLabSensX != null) mLabSensX.text = cfg.MouseSensitivityX.ToString("F1");
		if (mLabSensY != null) mLabSensY.text = cfg.MouseSensitivityY.ToString("F1");
		if (mLabInvertY != null)
		{
			mLabInvertY.text = cfg.InvertMouseY ? PCLocalization.GetString("PC_ON") : PCLocalization.GetString("PC_OFF");
			mLabInvertY.color = cfg.InvertMouseY ? Color.green : Color.white;
		}

		if (mLabKeyHints != null)
		{
			mLabKeyHints.text = cfg.ShowKeyHints ? PCLocalization.GetString("PC_ON") : PCLocalization.GetString("PC_OFF");
			mLabKeyHints.color = cfg.ShowKeyHints ? Color.green : Color.white;
		}

		if (mLabTouchControls != null)
		{
			mLabTouchControls.text = cfg.HideTouchControls ? PCLocalization.GetString("PC_TOUCH_HIDDEN") : PCLocalization.GetString("PC_TOUCH_VISIBLE");
			mLabTouchControls.color = cfg.HideTouchControls ? Color.yellow : Color.white;
		}

		for (int i = 0; i < mRows.Count; i++)
		{
			if (mRows[i].KeyLabel != null)
			{
				if (mRebindingIndex == i)
				{
					mRows[i].KeyLabel.text = "[ " + PCLocalization.GetString("PC_PRESS_KEY") + " ]";
					mRows[i].KeyLabel.color = Color.yellow;
				}
				else
				{
					KeyCode code = GetKeyForAction(mRows[i].ActionId);
					mRows[i].KeyLabel.text = "[ " + PCInputConfig.GetKeyName(code) + " ]";
					mRows[i].KeyLabel.color = new Color(0.3f, 0.9f, 1f);
				}
			}
		}
	}

	private void OnClickModeMMO()
	{
		PCInputConfig.Instance.CameraMode = PCCameraMode.MMO_HoldRMB;
		PCInputConfig.Instance.Save();
		RefreshAllUI();
	}

	private void OnClickModeAction()
	{
		PCInputConfig.Instance.CameraMode = PCCameraMode.Action_Toggle;
		PCInputConfig.Instance.Save();
		RefreshAllUI();
	}

	private void OnSensXMinus()
	{
		PCInputConfig cfg = PCInputConfig.Instance;
		cfg.MouseSensitivityX = Mathf.Clamp(cfg.MouseSensitivityX - 0.1f, 0.2f, 3.0f);
		cfg.Save();
		RefreshAllUI();
	}

	private void OnSensXPlus()
	{
		PCInputConfig cfg = PCInputConfig.Instance;
		cfg.MouseSensitivityX = Mathf.Clamp(cfg.MouseSensitivityX + 0.1f, 0.2f, 3.0f);
		cfg.Save();
		RefreshAllUI();
	}

	private void OnSensYMinus()
	{
		PCInputConfig cfg = PCInputConfig.Instance;
		cfg.MouseSensitivityY = Mathf.Clamp(cfg.MouseSensitivityY - 0.1f, 0.2f, 3.0f);
		cfg.Save();
		RefreshAllUI();
	}

	private void OnSensYPlus()
	{
		PCInputConfig cfg = PCInputConfig.Instance;
		cfg.MouseSensitivityY = Mathf.Clamp(cfg.MouseSensitivityY + 0.1f, 0.2f, 3.0f);
		cfg.Save();
		RefreshAllUI();
	}

	private void OnToggleInvertY()
	{
		PCInputConfig cfg = PCInputConfig.Instance;
		cfg.InvertMouseY = !cfg.InvertMouseY;
		cfg.Save();
		RefreshAllUI();
	}

	private void OnToggleKeyHints()
	{
		PCInputConfig cfg = PCInputConfig.Instance;
		cfg.ShowKeyHints = !cfg.ShowKeyHints;
		cfg.Save();
		RefreshAllUI();
	}

	private void OnToggleTouchControls()
	{
		PCInputConfig cfg = PCInputConfig.Instance;
		cfg.HideTouchControls = !cfg.HideTouchControls;
		cfg.Save();
		RefreshAllUI();
	}

	private void OnResetDefaults()
	{
		PCInputConfig.Instance.ResetToDefaults();
		PCInputConfig.Instance.Save();
		RefreshAllUI();
	}

	private void OnSaveSettings()
	{
		PCInputConfig.Instance.Save();
		RefreshAllUI();
		UEGlobal.ShowNotify(PCLocalization.GetString("PC_SETTINGS_SAVED"));
	}

	private const float FONT_SCALE = 1.45f;

	private UILabel CreateLabel(Transform parent, string text, Vector3 pos, int width, int fontSize, Color color, NGUIText.Alignment align)
	{
		GameObject go = new GameObject("Lab_" + text);
		go.transform.SetParent(parent, false);
		go.layer = parent.gameObject.layer;
		go.transform.localPosition = pos;
		go.transform.localScale = Vector3.one;

		UILabel label = go.AddComponent<UILabel>();
		if (mCommonFont != null)
		{
			label.ambigiousFont = mCommonFont;
		}
		label.text = text;
		// Fonts are ~30% bigger than first built (they looked small next to the other settings tabs);
		// a text that no longer fits its width shrinks instead of overlapping the controls.
		fontSize = Mathf.RoundToInt(fontSize * FONT_SCALE);
		label.fontSize = fontSize;
		label.color = color;
		label.width = width;
		label.height = fontSize + 8;
		label.overflowMethod = UILabel.Overflow.ShrinkContent;
		label.alignment = align;
		label.effectStyle = UILabel.Effect.Outline;
		label.effectColor = new Color(0f, 0f, 0f, 0.9f);
		label.effectDistance = new Vector2(1f, 1f);
		label.depth = 130;
		return label;
	}

	private UILabel CreateButton(Transform parent, string text, Vector3 pos, int width, int height, Action onClick)
	{
		GameObject btnGo = new GameObject("Btn_" + text);
		btnGo.transform.SetParent(parent, false);
		btnGo.layer = parent.gameObject.layer;
		btnGo.transform.localPosition = pos;
		btnGo.transform.localScale = Vector3.one;

		UISprite sprite = btnGo.AddComponent<UISprite>();
		if (mMainAtlas != null)
		{
			sprite.atlas = mMainAtlas;
		}
		sprite.spriteName = "common_btn_normal";
		sprite.type = UIBasicSprite.Type.Sliced;
		sprite.width = width;
		sprite.height = height;
		sprite.depth = 125;

		BoxCollider box = btnGo.AddComponent<BoxCollider>();
		box.size = new Vector3(width, height, 0f);
		box.isTrigger = true;

		UIButton btn = btnGo.AddComponent<UIButton>();
		btn.tweenTarget = btnGo;

		UIEventListener.Get(btnGo).onClick = (go) =>
		{
			if (onClick != null) onClick();
		};

		GameObject labGo = new GameObject("Label");
		labGo.transform.SetParent(btnGo.transform, false);
		labGo.layer = btnGo.layer;
		labGo.transform.localPosition = Vector3.zero;
		labGo.transform.localScale = Vector3.one;

		UILabel label = labGo.AddComponent<UILabel>();
		if (mCommonFont != null)
		{
			label.ambigiousFont = mCommonFont;
		}
		label.text = text;
		label.fontSize = Mathf.Min(Mathf.RoundToInt(16 * FONT_SCALE), height - 6);
		label.color = Color.white;
		label.width = width - 6;
		label.height = height - 4;
		label.overflowMethod = UILabel.Overflow.ShrinkContent;
		label.alignment = NGUIText.Alignment.Center;
		label.effectStyle = UILabel.Effect.Outline;
		label.effectColor = new Color(0f, 0f, 0f, 0.8f);
		label.depth = 126;

		return label;
	}
}
