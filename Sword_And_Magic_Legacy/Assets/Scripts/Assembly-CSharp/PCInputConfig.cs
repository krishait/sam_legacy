using System;
using UnityEngine;

public enum PCCameraMode
{
	MMO_HoldRMB = 0,
	Action_Toggle = 1
}

public class PCInputConfig
{
	private static PCInputConfig _instance;

	public static PCInputConfig Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new PCInputConfig();
				_instance.Load();
			}
			return _instance;
		}
	}

	public static event Action OnConfigChanged;

	// Camera Settings
	public PCCameraMode CameraMode = PCCameraMode.MMO_HoldRMB;
	public float MouseSensitivityX = 1.0f;
	public float MouseSensitivityY = 1.0f;
	public bool InvertMouseY = false;
	public KeyCode KeyActionCamToggle = KeyCode.BackQuote; // ~

	// Interface & Touch Controls Settings
	public bool ShowKeyHints = true; // Default: on (Artem 2026-11-08); badges exist on PC only
	public bool HideTouchControls = false; // Default: false (visible)

	// Combat Keybindings
	public KeyCode KeyNormalAttack = KeyCode.F;
	public KeyCode KeyAttack { get { return KeyNormalAttack; } set { KeyNormalAttack = value; } }
	public KeyCode KeySkill1 = KeyCode.Alpha1;
	public KeyCode KeySkill2 = KeyCode.Alpha2;
	public KeyCode KeySkill3 = KeyCode.Alpha3;
	public KeyCode KeySkill4 = KeyCode.Alpha4;
	public KeyCode KeyServantSkill = KeyCode.Alpha5;
	public KeyCode KeyServant { get { return KeyServantSkill; } set { KeyServantSkill = value; } }
	public KeyCode KeyMount = KeyCode.Z;
	public KeyCode KeyTargetSwitch = KeyCode.Tab;
	public KeyCode KeyAutoFight = KeyCode.R;

	// UI Keybindings
	public KeyCode KeyBag = KeyCode.B;
	public KeyCode KeyMap = KeyCode.M;
	public KeyCode KeyQuest = KeyCode.Q; // auto-run to the top quest in the tracker
	public KeyCode KeyVoice = KeyCode.V; // hold to record a voice message

	public void Load()
	{
		CameraMode = (PCCameraMode)PlayerPrefs.GetInt("PC_CameraMode", (int)PCCameraMode.MMO_HoldRMB);
		MouseSensitivityX = PlayerPrefs.GetFloat("PC_MouseSensX", 1.0f);
		MouseSensitivityY = PlayerPrefs.GetFloat("PC_MouseSensY", 1.0f);
		InvertMouseY = PlayerPrefs.GetInt("PC_InvertMouseY", 0) == 1;
		ShowKeyHints = PlayerPrefs.GetInt("PC_ShowKeyHints", 1) == 1;
		HideTouchControls = PlayerPrefs.GetInt("PC_HideTouchControls", 0) == 1;

		KeyActionCamToggle = (KeyCode)PlayerPrefs.GetInt("PC_Key_ActionToggle", (int)KeyCode.BackQuote);
		KeyNormalAttack = (KeyCode)PlayerPrefs.GetInt("PC_Key_Attack", (int)KeyCode.F);
		KeySkill1 = (KeyCode)PlayerPrefs.GetInt("PC_Key_Skill1", (int)KeyCode.Alpha1);
		KeySkill2 = (KeyCode)PlayerPrefs.GetInt("PC_Key_Skill2", (int)KeyCode.Alpha2);
		KeySkill3 = (KeyCode)PlayerPrefs.GetInt("PC_Key_Skill3", (int)KeyCode.Alpha3);
		KeySkill4 = (KeyCode)PlayerPrefs.GetInt("PC_Key_Skill4", (int)KeyCode.Alpha4);
		KeyServantSkill = (KeyCode)PlayerPrefs.GetInt("PC_Key_Servant", (int)KeyCode.Alpha5);
		KeyMount = (KeyCode)PlayerPrefs.GetInt("PC_Key_Mount", (int)KeyCode.Z);
		KeyTargetSwitch = (KeyCode)PlayerPrefs.GetInt("PC_Key_Target", (int)KeyCode.Tab);
		KeyAutoFight = (KeyCode)PlayerPrefs.GetInt("PC_Key_AutoFight", (int)KeyCode.R);
		KeyBag = (KeyCode)PlayerPrefs.GetInt("PC_Key_Bag", (int)KeyCode.B);
		KeyMap = (KeyCode)PlayerPrefs.GetInt("PC_Key_Map", (int)KeyCode.M);
		KeyQuest = (KeyCode)PlayerPrefs.GetInt("PC_Key_Quest", (int)KeyCode.Q);
		KeyVoice = (KeyCode)PlayerPrefs.GetInt("PC_Key_Voice", (int)KeyCode.V);
	}

	public void Save()
	{
		PlayerPrefs.SetInt("PC_CameraMode", (int)CameraMode);
		PlayerPrefs.SetFloat("PC_MouseSensX", MouseSensitivityX);
		PlayerPrefs.SetFloat("PC_MouseSensY", MouseSensitivityY);
		PlayerPrefs.SetInt("PC_InvertMouseY", InvertMouseY ? 1 : 0);
		PlayerPrefs.SetInt("PC_ShowKeyHints", ShowKeyHints ? 1 : 0);
		PlayerPrefs.SetInt("PC_HideTouchControls", HideTouchControls ? 1 : 0);

		PlayerPrefs.SetInt("PC_Key_ActionToggle", (int)KeyActionCamToggle);
		PlayerPrefs.SetInt("PC_Key_Attack", (int)KeyNormalAttack);
		PlayerPrefs.SetInt("PC_Key_Skill1", (int)KeySkill1);
		PlayerPrefs.SetInt("PC_Key_Skill2", (int)KeySkill2);
		PlayerPrefs.SetInt("PC_Key_Skill3", (int)KeySkill3);
		PlayerPrefs.SetInt("PC_Key_Skill4", (int)KeySkill4);
		PlayerPrefs.SetInt("PC_Key_Servant", (int)KeyServantSkill);
		PlayerPrefs.SetInt("PC_Key_Mount", (int)KeyMount);
		PlayerPrefs.SetInt("PC_Key_Target", (int)KeyTargetSwitch);
		PlayerPrefs.SetInt("PC_Key_AutoFight", (int)KeyAutoFight);
		PlayerPrefs.SetInt("PC_Key_Bag", (int)KeyBag);
		PlayerPrefs.SetInt("PC_Key_Map", (int)KeyMap);
		PlayerPrefs.SetInt("PC_Key_Quest", (int)KeyQuest);
		PlayerPrefs.SetInt("PC_Key_Voice", (int)KeyVoice);
		PlayerPrefs.Save();

		if (OnConfigChanged != null)
		{
			OnConfigChanged();
		}
	}

	public void ResetToDefaults()
	{
		CameraMode = PCCameraMode.MMO_HoldRMB;
		MouseSensitivityX = 1.0f;
		MouseSensitivityY = 1.0f;
		InvertMouseY = false;
		KeyActionCamToggle = KeyCode.BackQuote;
		ShowKeyHints = true;
		HideTouchControls = false;

		KeyNormalAttack = KeyCode.F;
		KeySkill1 = KeyCode.Alpha1;
		KeySkill2 = KeyCode.Alpha2;
		KeySkill3 = KeyCode.Alpha3;
		KeySkill4 = KeyCode.Alpha4;
		KeyServantSkill = KeyCode.Alpha5;
		KeyMount = KeyCode.Z;
		KeyTargetSwitch = KeyCode.Tab;
		KeyAutoFight = KeyCode.R;
		KeyBag = KeyCode.B;
		KeyMap = KeyCode.M;
		KeyQuest = KeyCode.Q;
		KeyVoice = KeyCode.V;

		Save();
	}

	public static string GetKeyName(KeyCode code)
	{
		switch (code)
		{
		case KeyCode.BackQuote: return "~";
		case KeyCode.Alpha1: return "1";
		case KeyCode.Alpha2: return "2";
		case KeyCode.Alpha3: return "3";
		case KeyCode.Alpha4: return "4";
		case KeyCode.Alpha5: return "5";
		case KeyCode.Alpha6: return "6";
		case KeyCode.Alpha7: return "7";
		case KeyCode.Alpha8: return "8";
		case KeyCode.Alpha9: return "9";
		case KeyCode.Alpha0: return "0";
		case KeyCode.Keypad1: return "Num 1";
		case KeyCode.Keypad2: return "Num 2";
		case KeyCode.Keypad3: return "Num 3";
		case KeyCode.Keypad4: return "Num 4";
		case KeyCode.Keypad5: return "Num 5";
		case KeyCode.Keypad6: return "Num 6";
		case KeyCode.Keypad7: return "Num 7";
		case KeyCode.Keypad8: return "Num 8";
		case KeyCode.Keypad9: return "Num 9";
		case KeyCode.Keypad0: return "Num 0";
		case KeyCode.Space: return "Space";
		case KeyCode.Tab: return "Tab";
		case KeyCode.Return: return "Enter";
		case KeyCode.LeftControl: return "LCtrl";
		case KeyCode.RightControl: return "RCtrl";
		case KeyCode.LeftShift: return "LShift";
		case KeyCode.RightShift: return "RShift";
		case KeyCode.LeftAlt: return "LAlt";
		case KeyCode.RightAlt: return "RAlt";
		default: return code.ToString();
		}
	}
}
