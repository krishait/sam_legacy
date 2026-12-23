using UnityEngine;

public class DlgLeagueActivityCellBase : DlgGridCell
{
	public UILabel Name;

	public UILabel Value;

	public UILabel Rank;

	public GameObject SelfObj;

	public GameObject OtherObj;

	private UELeagueActivityBase.ActivityInfoBase mInfo;

	public void Init(UELeagueActivityBase.ActivityInfoBase info)
	{
		mInfo = info;
		if (mInfo == null)
		{
			return;
		}
		if (Value != null)
		{
			Value.text = mInfo.GetValue().ToString();
		}
		if (Rank != null)
		{
			Rank.text = (base.Index + 1).ToString();
		}
		if (mInfo.GetActivity() != null && SelfObj != null && OtherObj != null)
		{
			if (mInfo.GetID() == mInfo.GetActivity().GetSelfID())
			{
				SelfObj.SetActive(true);
				OtherObj.SetActive(false);
			}
			else
			{
				SelfObj.SetActive(false);
				OtherObj.SetActive(true);
			}
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (Name != null && mInfo != null)
		{
			Name.text = mInfo.GetName();
		}
	}
}
