using System;
using System.IO;
using UEEngine;
using UnityEngine;

public class DlgSharePictures : DlgPanel
{
	public DlgCheckBox PowerCheckBox;

	public GameObject PowerNode;

	public UILabel PowerLabel;

	public DlgButton QuitBtn;

	public DlgButton ShareBtn;

	public UITexture Texture;

	public UIInput ShareInput;

	private Texture2D screenShot;

	private UEScreenshotUI mShareUI;

	private bool mShowPower;

	public override void OnInit()
	{
		base.OnInit();
		if (QuitBtn != null)
		{
			QuitBtn.SetOnClickCallback(OnQuitClicked);
		}
		if (ShareBtn != null)
		{
			if (SDKMan.GetInstance().CanShare())
			{
				ShareBtn.gameObject.SetActive(true);
				ShareBtn.SetOnClickCallback(OnShareClicked);
			}
			else
			{
				ShareBtn.gameObject.SetActive(false);
			}
		}
		if (ShareInput != null)
		{
			ShareInput.onChange.Add(new EventDelegate(ShareInputChange));
		}
		RefreshPowerState();
		if (PowerLabel != null)
		{
			UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
			if (hostPlayer != null)
			{
				PowerLabel.text = hostPlayer.FightPower.ToString();
			}
			else
			{
				PowerLabel.text = "0";
			}
		}
		if (PowerCheckBox != null)
		{
			PowerCheckBox.SetOnCheckCallback(PowerCheckCallBack);
			mShowPower = PowerCheckBox.IsChecked();
		}
	}

	public void CaptureMainCamera()
	{
		RenderTexture renderTexture = new RenderTexture(Screen.width, Screen.height, 1);
		Camera camera = UEEngineRoot.UECamera.Camera;
		Rect source = new Rect(0f, 0f, Screen.width, Screen.height);
		if (camera != null)
		{
			camera.targetTexture = renderTexture;
			RenderTexture.active = renderTexture;
			camera.Render();
		}
		screenShot = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);
		screenShot.ReadPixels(source, 0, 0);
		screenShot.Apply();
		if (Texture != null)
		{
			Texture.mainTexture = screenShot;
		}
		if (camera != null)
		{
			camera.targetTexture = null;
		}
		RenderTexture.active = null;
		renderTexture.DiscardContents();
		renderTexture.Release();
		UnityEngine.Object.Destroy(renderTexture);
		mShareUI = UEWaterMark.GetShareUI();
		if (mShareUI != null)
		{
			mShareUI.Init();
			mShareUI.SetTexture(screenShot);
			mShareUI.ShowPower(mShowPower);
		}
	}

	public void CaptureByPath(string url)
	{
		if (string.IsNullOrEmpty(url))
		{
			return;
		}
		try
		{
			using (FileStream fileStream = new FileStream(url, FileMode.Open))
			{
				byte[] array = new byte[fileStream.Length];
				fileStream.Read(array, 0, (int)fileStream.Length);
				Texture2D texture2D = new Texture2D(Screen.width, Screen.height);
				texture2D.LoadImage(array);
				mShareUI = UEWaterMark.GetShareUI();
				if (mShareUI != null)
				{
					mShareUI.Init();
					mShareUI.SetTexture(texture2D);
					mShareUI.ShowPower(mShowPower);
				}
				if (Texture != null)
				{
					Texture.mainTexture = texture2D;
				}
			}
		}
		catch (Exception ex)
		{
			UELogMan.LogError("CaptureByPath url=" + url + " exception:" + ex.ToString());
		}
	}

	private void CaptureUICamera()
	{
		UEUITools.CaptureScreenByWay(UEConfig.ScreenShotType.SST_SHARE);
	}

	private void ShareInputChange()
	{
		if (mShareUI != null && ShareInput != null)
		{
			mShareUI.SetShareText(ShareInput.value);
		}
	}

	private void OnQuitClicked()
	{
		Close();
	}

	private void OnShareClicked()
	{
		CaptureUICamera();
		string path;
		if (UEUITools.GetScreenShotPathByWay(UEConfig.ScreenShotType.SST_SHARE, out path))
		{
			SDKMan.GetInstance().Share(string.Empty, string.Empty, path);
		}
		else
		{
			UELogMan.LogError("Cannot Find the Screen Shot File path of " + UEConfig.ScreenShotType.SST_MAINCAMERA);
		}
	}

	private void PowerCheckCallBack(bool isCheck)
	{
		mShowPower = isCheck;
		RefreshPowerState();
	}

	private void RefreshPowerState()
	{
		if (PowerNode != null)
		{
			PowerNode.SetActive(mShowPower);
		}
		if (mShareUI != null)
		{
			mShareUI.ShowPower(mShowPower);
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		if (mShareUI != null)
		{
			mShareUI.Clear();
		}
		if (Texture != null)
		{
			Texture.mainTexture = null;
		}
	}
}
