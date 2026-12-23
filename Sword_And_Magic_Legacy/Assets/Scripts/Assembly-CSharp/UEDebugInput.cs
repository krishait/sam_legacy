using System.Collections.Generic;
using UEPlatform;
using UnityEngine;

public class UEDebugInput : MonoBehaviour
{
	private List<DlgPanel> mHideDlgList = new List<DlgPanel>();

	public string testmsg = "wrtw*#img=provocate_1#*";

	private bool death;

	private RenderTexture middleTex;

	private Material m_deadMaterial;

	protected Material deadMaterial
	{
		get
		{
			if (m_deadMaterial == null)
			{
				Shader shader = UEMacroConf.GetShader("shader&ImageEffect&DeadGrayEffect");
				m_deadMaterial = new Material(shader);
				m_deadMaterial.hideFlags = HideFlags.HideAndDontSave;
			}
			return m_deadMaterial;
		}
	}

	private void Start()
	{
	}

	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (death)
		{
			Graphics.Blit(source, middleTex, deadMaterial);
			Graphics.Blit(middleTex, destination);
		}
	}

	private void Update()
	{
		if (!Platform.UseDebugSet)
		{
			return;
		}
		if (Input.GetKeyDown(KeyCode.T))
		{
			death = !death;
		}
		if (Input.GetKeyDown(KeyCode.BackQuote) && Platform.UseDebugSet)
		{
			DlgConsole dialog = UEGlobal.GetUIMan().GetDialog<DlgConsole>();
			if (dialog == null)
			{
				UEGameRun gameRun = UEGlobal.GetGameRun();
				if (gameRun != null)
				{
					gameRun.PostMessage(100, 0);
				}
			}
			else if (!dialog.IsShow())
			{
				dialog.Show();
			}
			else
			{
				UEGlobal.GetUIMan().CloseDialog<DlgConsole>();
			}
		}
		if (Input.GetKeyDown(KeyCode.Space))
		{
			UEGameRun gameRun2 = UEGlobal.GetGameRun();
			if (gameRun2 != null)
			{
				gameRun2.PostMessage(201, 0);
			}
		}
		if (Input.GetKeyDown(KeyCode.F12))
		{
			DlgRoot.Instance.gameObject.SetActive(!DlgRoot.Instance.gameObject.activeSelf);
		}
		if (Input.GetKeyDown(KeyCode.F11))
		{
			UEHeadDlgMan.Root.gameObject.SetActive(!UEHeadDlgMan.Root.gameObject.activeSelf);
		}
		if (Input.GetKeyDown(KeyCode.F10))
		{
			UEBubbleDecal.DecalRoot.gameObject.SetActive(!UEBubbleDecal.DecalRoot.gameObject.activeSelf);
		}
		if (Input.GetKeyDown(KeyCode.F9))
		{
			UEPKWatchMan pKWatchMan = UEGlobal.GetPKWatchMan();
			if (pKWatchMan != null)
			{
				pKWatchMan.SetPKWatch(!pKWatchMan.PKWatchOn);
				if (pKWatchMan.PKWatchOn)
				{
					HideDlgsButPkWatch();
				}
				else
				{
					ShowDlgsBugPKWatch();
				}
			}
		}
		if (Input.GetKeyDown(KeyCode.F6))
		{
			UEGlobal.GetConfig().SetGeneralSettingLvl(-1);
		}
		if (!CanCastSkill())
		{
			return;
		}
		int num = -1;
		if (Input.GetKey(KeyCode.F1))
		{
			num = 0;
		}
		else if (Input.GetKey(KeyCode.F2))
		{
			num = 1;
		}
		else if (Input.GetKey(KeyCode.F3))
		{
			num = 2;
		}
		else if (Input.GetKey(KeyCode.F4))
		{
			num = 3;
		}
		else if (Input.GetKey(KeyCode.F5))
		{
			num = 4;
		}
		if (num >= 0 && num <= 4)
		{
			UEGameRun gameRun3 = UEGlobal.GetGameRun();
			if (gameRun3 != null)
			{
				gameRun3.PostMessage(210, 0, num);
			}
		}
	}

	private bool CanCastSkill()
	{
		if (UEMainFrame.Get() == null)
		{
			return false;
		}
		if (UEMainFrame.Get().ClientState != UEMainFrame.CLIENT_STATE.GAMEGAME)
		{
			return false;
		}
		if (UEGlobal.GetHostPlayer() == null)
		{
			return false;
		}
		if (!UEGlobal.GetHostPlayer().CanDo(UEHostPlayer.CANDO_WORK.CASTSKILL))
		{
			return false;
		}
		return true;
	}

	public void HideDlgsButPkWatch()
	{
		mHideDlgList.Clear();
		List<DlgPanel> allShownPanels = UEGlobal.GetUIMan().GetAllShownPanels();
		for (int i = 0; i < allShownPanels.Count; i++)
		{
			DlgPanel dlgPanel = allShownPanels[i];
			if (!dlgPanel.name.Contains("DlgPKWatch") && dlgPanel != null && dlgPanel.IsShow())
			{
				mHideDlgList.Add(dlgPanel);
				dlgPanel.Show(false);
			}
		}
	}

	public void ShowDlgsBugPKWatch()
	{
		for (int i = 0; i < mHideDlgList.Count; i++)
		{
			DlgPanel dlgPanel = mHideDlgList[i];
			if (dlgPanel != null)
			{
				dlgPanel.Show(true);
			}
		}
		mHideDlgList.Clear();
	}
}
