public class DlgApocalypseMazePlayerBuffCell : DlgScrollCell
{
	public UILabel NameLabel;

	public UILabel DestLabel;

	public UILabel BuffLevelLabel;

	public UISprite Icon;

	private UEHostApocalypseMaze.MazeBuffInfo mBuffInfo;

	private SkillExpTypes.SKILL_BUFF mBuffData;

	public override void OnInit()
	{
		base.OnInit();
	}

	public void SetBuffInfo(UEHostApocalypseMaze.MazeBuffInfo info)
	{
		SetCellEmpty();
		mBuffInfo = info;
		if (mBuffInfo == null)
		{
			return;
		}
		mBuffData = UEBuff.GetBuffById(info.buffId);
		DataMan dataMan = UEGlobal.GetDataMan();
		if (mBuffData != null && dataMan != null)
		{
			if (NameLabel != null)
			{
				NameLabel.text = mBuffData.name;
			}
			if (DestLabel != null)
			{
				DestLabel.text = dataMan.GetSkillTextByID((uint)mBuffData.buffdes);
			}
			if (Icon != null)
			{
				UEUITools.SetSpriteName(Icon, UIUtility.GetIconName(mBuffData.icon));
			}
			if (BuffLevelLabel != null)
			{
				BuffLevelLabel.text = ((mBuffInfo.buffCount < 1) ? string.Empty : mBuffInfo.buffCount.ToString());
			}
		}
		else
		{
			SetCellEmpty();
		}
	}

	private void SetCellEmpty()
	{
		if (Icon != null)
		{
			Icon.spriteName = string.Empty;
		}
		if (NameLabel != null)
		{
			NameLabel.text = string.Empty;
		}
		if (DestLabel != null)
		{
			DestLabel.text = string.Empty;
		}
		if (BuffLevelLabel != null)
		{
			BuffLevelLabel.text = string.Empty;
		}
	}
}
