using GNET.Rpcdata;
using UnityEngine;

public class DlgLeagueJoinCell : DlgScrollCell
{
	public UILabel CampName;

	public UILabel LeagueName;

	public UILabel MemberNum;

	public UILabel ChairmanName;

	public UILabel Level;

	public DlgButton JoinBtn;

	public GameObject AppliedObj;

	public GameObject FullObj;

	public GameObject Back1;

	public GameObject Back2;

	private Color32 mDefaultCampColor = Color.white;

	private LeagueBasicInfo mLeague;

	private bool isFull;

	private UECampBattleMan.CAMP_ENUM mCamp;

	public void Init(LeagueBasicInfo league)
	{
		mLeague = league;
		if (mLeague == null)
		{
			return;
		}
		mCamp = (UECampBattleMan.CAMP_ENUM)league.camp_id;
		if (LeagueName != null)
		{
			LeagueName.text = UEDataUtil.UnmarshalString(mLeague.league_name);
		}
		if (CampName != null)
		{
			CampName.text = UECampBattleMan.GetCampName(mCamp);
			if (mCamp != UECampBattleMan.CAMP_ENUM.NONE_CAMP)
			{
				CampName.color = UECampBattleMan.GetCampColor(mCamp);
			}
			else
			{
				CampName.color = mDefaultCampColor;
			}
		}
		int num = ((UEGlobal.GetLeagueMan() != null) ? UEGlobal.GetLeagueMan().GetMaxAllNum(mLeague.level) : 0);
		isFull = mLeague.member_num >= num;
		if (MemberNum != null)
		{
			MemberNum.text = UIUtility.GetProgressText((int)mLeague.member_num, num);
			MemberNum.color = ((mLeague.member_num >= num) ? Color.red : Color.green);
			if (JoinBtn != null)
			{
				JoinBtn.Show(!isFull);
			}
			if (AppliedObj != null)
			{
				AppliedObj.SetActive(!isFull);
			}
			if (FullObj != null)
			{
				FullObj.SetActive(isFull);
			}
		}
		if (ChairmanName != null)
		{
			ChairmanName.text = UEDataUtil.UnmarshalString(mLeague.chairman_name);
		}
		if (Level != null)
		{
			Level.text = UIUtility.GetLevelText(mLeague.level);
		}
		if (JoinBtn != null)
		{
			JoinBtn.SetOnClickCallback(JoinBtnOnClick);
		}
		if (AppliedObj != null && !isFull)
		{
			uint status = mLeague.status;
			if ((status & 8) != 0)
			{
				AppliedObj.SetActive(true);
				JoinBtn.gameObject.SetActive(false);
			}
			else
			{
				AppliedObj.SetActive(false);
				JoinBtn.gameObject.SetActive(true);
			}
		}
	}

	private void JoinBtnOnClick()
	{
		UECampBattleMan.CAMP_ENUM hostPlayerCamp = UECampBattleMan.GetHostPlayerCamp();
		if (hostPlayerCamp != UECampBattleMan.CAMP_ENUM.NONE_CAMP && hostPlayerCamp != mCamp)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("CAMP_JOIN_LEGAUE_ERRO"));
		}
		else if (mLeague != null)
		{
			if (UEGlobal.GetLeagueMan() != null)
			{
				UEGlobal.GetLeagueMan().RequestJoinLeague(mLeague.league_id);
			}
			TryDisableJoinBtn();
		}
	}

	public void TryDisableJoinBtn()
	{
		UECampBattleMan.CAMP_ENUM hostPlayerCamp = UECampBattleMan.GetHostPlayerCamp();
		if (hostPlayerCamp == UECampBattleMan.CAMP_ENUM.NONE_CAMP || hostPlayerCamp == mCamp)
		{
			if (!isFull)
			{
				AppliedObj.SetActive(true);
			}
			JoinBtn.gameObject.SetActive(false);
		}
	}
}
