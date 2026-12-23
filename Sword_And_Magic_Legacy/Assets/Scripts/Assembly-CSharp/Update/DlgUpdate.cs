using System.Collections.Generic;
using UnityEngine;

namespace Update
{
	public class DlgUpdate : DlgPanel
	{
		public class InfoParam
		{
			public UpdateSession Session;

			public string CenterNotice = string.Empty;

			public string BottomNotice = string.Empty;

			public int LocalVersion;

			public int ServerVersion;

			public int LocalSepVersion;

			public int ServerSepVersion;

			public int CurrentSize;

			public int TotalSize;

			public bool ShowMessage;

			public string MessageTitle = string.Empty;

			public string MessageTest = string.Empty;

			public DlgUpdateMsgBox.MB_STYLE MStyle;

			public DlgUpdateMsgBox.DelegateMsgBox Delegate;

			public object Info1;

			public int ExpressionType;

			public UPDATE_MESSAGE_TYPE MessageType;

			public string BreakPointKey = string.Empty;

			public string BreakPointData = string.Empty;

			public string ShowText = string.Empty;

			public string ButtonNO;

			public string ButtonYes;

			public string ButtonOK;

			public string ButtonCancel;

			public string ButtonOKCenter;
		}

		public const float MEGABYTE = 1048576f;

		public const float KILOBYTE = 1024f;

		public DlgContainer Connecting;

		public UILabel LabelCenterNotice;

		public UILabel LabelBottomNotice;

		public UILabel LabelLocalVersion;

		public UILabel LabelServerVersion;

		public DlgContainer Updating;

		public UILabel LabelProgress;

		public UISlider SliderProgress;

		public TweenAlpha LogoAlpha;

		public DlgButton ButtonStart;

		public DlgContainer InitTween;

		public DlgUpdateMsgBox MessageBox;

		public UILabel ShowText;

		public UILabel ButtonNO;

		public UILabel ButtonYes;

		public UILabel ButtonOK;

		public UILabel ButtonCancel;

		public UILabel ButtonOKCenter;

		public float MinChangeTime = 3f;

		public float MinUpdateChangeTime = 5f;

		protected TweenAlpha mStartAlpha;

		private bool mBeginInit;

		private bool mBeginLogoAlpha;

		private Dictionary<string, string> mSendDic = new Dictionary<string, string>();

		public override void OnCreate()
		{
			mBeginInit = false;
			mBeginLogoAlpha = false;
			if (null != SliderProgress)
			{
				SliderProgress.value = 0f;
			}
			if (Updating != null)
			{
				LogoAlpha = UEMonoTools.GetComponentInChildrenByName<TweenAlpha>(Updating.gameObject, "IcoLogo");
			}
		}

		public static string GetSizeString(int numbytes)
		{
			float num = numbytes;
			if (num > 1048576f)
			{
				return (num / 1048576f).ToString("f1") + "MB";
			}
			if (num > 1024f)
			{
				return (num / 1024f).ToString("f1") + "KB";
			}
			return num + "B";
		}

		private string GetSpeedString(int numbytes)
		{
			float num = numbytes;
			if (num > 1048576f)
			{
				return (num / 1048576f).ToString("f2") + "MB/s";
			}
			if (num > 1024f)
			{
				return num / 1024f + "KB/s";
			}
			return num + "B/s";
		}

		public override void OnClose()
		{
			base.OnClose();
			mSendDic.Clear();
		}

		public void SetInfoParam(InfoParam info)
		{
			if (info != null)
			{
				SetSessionInfo(info);
				SetMessageInfo(info);
				SetBreakDataInfo(info);
				SetShowText(info);
			}
		}

		private void SetSessionInfo(InfoParam info)
		{
			if (info.Session == UpdateSession.Connecting)
			{
				Connecting.Show();
				Updating.Hide();
				InitTween.Hide();
				if (LabelLocalVersion != null)
				{
					LabelLocalVersion.gameObject.SetActive(false);
				}
				if (LabelServerVersion != null)
				{
					LabelServerVersion.gameObject.SetActive(false);
				}
				SetCenterNotice(true, info);
			}
			else if (info.Session == UpdateSession.Updating)
			{
				Connecting.Hide();
				Updating.Show();
				InitTween.Hide();
				if (LabelLocalVersion != null)
				{
					LabelLocalVersion.gameObject.SetActive(true);
				}
				if (LabelServerVersion != null)
				{
					LabelServerVersion.gameObject.SetActive(true);
				}
				SetCenterNotice(false, info);
				SetUpdatingInfo(info);
			}
			else if (info.Session == UpdateSession.Login)
			{
				if (!mBeginLogoAlpha)
				{
					mBeginLogoAlpha = true;
					if (LogoAlpha != null)
					{
						LogoAlpha.enabled = true;
					}
				}
				Connecting.Hide();
				Updating.Show();
				InitTween.Show();
				if (LabelLocalVersion != null)
				{
					LabelLocalVersion.gameObject.SetActive(false);
				}
				if (LabelServerVersion != null)
				{
					LabelServerVersion.gameObject.SetActive(false);
				}
				SetUpdatingInfo(info);
				SetCenterNotice(true, info);
				if (!mBeginInit)
				{
					mBeginInit = true;
					UEMainFrame.Get().StartInit();
				}
			}
			else
			{
				Connecting.Hide();
				Updating.Show();
				InitTween.Hide();
				SetCenterNotice(false, null);
			}
		}

		private void SetConnectingInfo(InfoParam info)
		{
			if (null != LabelCenterNotice)
			{
				LabelCenterNotice.text = info.CenterNotice;
			}
		}

		private void SetUpdatingInfo(InfoParam info)
		{
			if (null != LabelProgress)
			{
				string text = ((info.TotalSize != 0) ? (GetSizeString(info.CurrentSize) + " / " + GetSizeString(info.TotalSize)) : string.Empty);
				LabelProgress.text = text;
			}
			if (null != SliderProgress)
			{
				float value = ((info.TotalSize != 0) ? ((float)info.CurrentSize / (float)info.TotalSize) : 1f);
				SliderProgress.value = value;
			}
			if (null != LabelBottomNotice)
			{
				LabelBottomNotice.text = info.BottomNotice;
			}
			if (null != LabelLocalVersion)
			{
				LabelLocalVersion.gameObject.SetActive(info.LocalVersion > 0);
				string text2 = UEUpdate.Get().GetText("LOCAL_VERSION");
				if (!string.IsNullOrEmpty(text2))
				{
					LabelLocalVersion.text = string.Format(text2, info.LocalSepVersion + "." + info.LocalVersion);
				}
			}
			if (null != LabelServerVersion)
			{
				LabelServerVersion.gameObject.SetActive(info.ServerVersion > 0);
				string text3 = UEUpdate.Get().GetText("SERVER_VERSION");
				if (!string.IsNullOrEmpty(text3))
				{
					LabelServerVersion.text = string.Format(text3, info.ServerSepVersion + "." + info.ServerVersion);
				}
			}
		}

		private void SetCenterNotice(bool show, InfoParam info)
		{
			if (null != LabelCenterNotice)
			{
				if (info != null)
				{
					LabelCenterNotice.text = info.CenterNotice;
				}
				LabelCenterNotice.gameObject.SetActive(show);
			}
		}

		private void SetContainerVisible(DlgContainer con, bool bshow)
		{
			if (!(null == con))
			{
				if (bshow)
				{
					con.Show();
				}
				else
				{
					con.Hide();
				}
			}
		}

		private void SetMessageInfo(InfoParam info)
		{
			if (!(null == MessageBox) && info.MessageType != UPDATE_MESSAGE_TYPE.UPDATE_NONE)
			{
				if (info.ShowMessage)
				{
					ShowMessageBox(info);
				}
				else
				{
					MessageBox.Hide();
				}
				info.MessageType = UPDATE_MESSAGE_TYPE.UPDATE_NONE;
			}
		}

		private void ShowMessageBox(InfoParam info)
		{
			if (null != ButtonNO)
			{
				ButtonNO.text = info.ButtonNO;
			}
			if (null != ButtonYes)
			{
				ButtonYes.text = info.ButtonYes;
			}
			if (null != ButtonOK)
			{
				ButtonOK.text = info.ButtonOK;
			}
			if (null != ButtonCancel)
			{
				ButtonCancel.text = info.ButtonCancel;
			}
			if (null != ButtonOKCenter)
			{
				ButtonOKCenter.text = info.ButtonOKCenter;
			}
			MessageBox.Init(info.MessageTitle, info.MessageTest, info.MStyle, false, info.Delegate, info.Info1);
			MessageBox.Show();
		}

		private void SetBreakDataInfo(InfoParam info)
		{
			if (!string.IsNullOrEmpty(info.BreakPointKey) && !mSendDic.ContainsKey(info.BreakPointKey))
			{
				mSendDic.Add(info.BreakPointKey, info.BreakPointData);
				SDKMan.GetInstance().DataBreakPoint(info.BreakPointKey, info.BreakPointData);
				info.BreakPointKey = string.Empty;
				info.BreakPointData = string.Empty;
			}
		}

		private void SetShowText(InfoParam info)
		{
			if (!(null == ShowText))
			{
				ShowText.text = info.ShowText;
			}
		}

		public void OnStartButtonClick()
		{
			UEMainFrame.Get().StartInit();
		}

		private bool IsWIFI()
		{
			if (Application.internetReachability == NetworkReachability.ReachableViaLocalAreaNetwork)
			{
				return true;
			}
			return false;
		}
	}
}
