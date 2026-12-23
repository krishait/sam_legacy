using GNET.Rpcdata;

public class DlgRankFlowerCell : DlgRankCell
{
	public UILabel _value;

	public DlgButton SendFlowerBtn;

	public override void OnInit()
	{
		base.OnInit();
		if (SendFlowerBtn != null)
		{
			SendFlowerBtn.SetOnClickCallback(SendFlowerBtnOnClick);
		}
	}

	private void SendFlowerBtnOnClick()
	{
		DlgFlowerGive dlgFlowerGive = UEGlobal.GetUIMan().OpenDialog<DlgFlowerGive>();
		dlgFlowerGive.SetTarget(roleId, roleName);
	}

	public override void Init(TopItem data, int rank)
	{
		base.Init(data, rank);
		DlgRankFlower dialog = UEGlobal.GetUIMan().GetDialog<DlgRankFlower>();
		if (!(dialog == null))
		{
			if (SendFlowerBtn != null)
			{
				SendFlowerBtn.Show(data.roleid != UEGlobal.GetHostPlayerID() && dialog.IsThisWeekRank());
			}
			if (_lv != null)
			{
				_lv.text = data.show1.ToString();
			}
			if (_value != null)
			{
				_value.text = data.value.ToString();
			}
		}
	}
}
