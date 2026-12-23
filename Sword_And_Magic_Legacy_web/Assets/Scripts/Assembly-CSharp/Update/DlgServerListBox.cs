namespace Update
{
	public class DlgServerListBox : DlgPanel
	{
		public const float MEGABYTE = 1048576f;

		public const float KILOBYTE = 1024f;

		public DlgUpdateMsgBox MessageBox;

		public void SetInfoParam(DlgUpdate.InfoParam info)
		{
			if (info != null)
			{
				SetMessageInfo(info);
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

		private void SetMessageInfo(DlgUpdate.InfoParam info)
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

		private void ShowMessageBox(DlgUpdate.InfoParam info)
		{
			if (info.MessageType == UPDATE_MESSAGE_TYPE.UPDATE_HINT)
			{
				if (info.Delegate != null)
				{
					info.Delegate(DlgUpdateMsgBox.MB_BUTTON.OK);
				}
			}
			else
			{
				MessageBox.Init(info.MessageTitle, info.MessageTest, info.MStyle, false, info.Delegate, info.Info1);
				MessageBox.Show();
			}
		}

		public void OnStartButtonClick()
		{
		}
	}
}
