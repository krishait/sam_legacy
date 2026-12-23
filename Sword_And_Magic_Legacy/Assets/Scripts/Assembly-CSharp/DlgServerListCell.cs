using UnityEngine;

public class DlgServerListCell : DlgScrollCell
{
	public GameObject NormalServer;

	public GameObject NewServer;

	public GameObject ResentServer;

	public UILabel NormalServerName;

	public UILabel NewServerName;

	public GameObject Hot;

	public GameObject Normal;

	public GameObject NoPing;

	public void Clear()
	{
		NormalServer.SetActive(false);
		NewServer.SetActive(false);
		ResentServer.SetActive(false);
		Hot.SetActive(false);
		Normal.SetActive(false);
		NoPing.SetActive(false);
	}

	public void SetInfo(UEServerInfo info)
	{
		if (info == null)
		{
			Clear();
			return;
		}
		if (info.IsNew)
		{
			NormalServer.SetActive(false);
			NewServer.SetActive(true);
		}
		else
		{
			NormalServer.SetActive(true);
			NewServer.SetActive(false);
		}
		if (info.IsResentServer)
		{
			ResentServer.SetActive(true);
		}
		else
		{
			ResentServer.SetActive(false);
		}
		SetName(info.ServerName, info.IsNew);
		SetSevState(info.SevState);
	}

	private void SetSevState(SERVER_STATE state)
	{
		Hot.SetActive(false);
		Normal.SetActive(false);
		NoPing.SetActive(false);
		switch (state)
		{
		case SERVER_STATE.HOT:
			Hot.SetActive(true);
			break;
		case SERVER_STATE.NORMAL:
			Normal.SetActive(true);
			break;
		case SERVER_STATE.MAINTAIN:
			NoPing.SetActive(true);
			break;
		}
	}

	private void SetName(string name, bool isnew)
	{
		NormalServerName.text = string.Empty;
		NewServerName.text = string.Empty;
		if (isnew)
		{
			NewServerName.text = name;
		}
		else
		{
			NormalServerName.text = name;
		}
	}
}
