using System;
using UnityEngine;

internal class DlgOccupationMap : DlgChild
{
	[Serializable]
	public class OccupationInfoObject
	{
		public GameObject haveOccupation;

		public GameObject notOccupation;

		public UILabel leagueNameLabel;

		public int mapid;
	}

	public OccupationInfoObject[] Occupations;

	private UECounter mCntFreshInfo;

	public const uint FRESH_DELTA_TIME = 1000u;

	public override void OnInit()
	{
		base.OnInit();
		mCntFreshInfo = new UECounter();
		mCntFreshInfo.period = 1000u;
		mCntFreshInfo.Reset(true);
	}

	protected override void Tick()
	{
		base.Tick();
		if (mCntFreshInfo != null)
		{
			int cnt = (int)(Time.deltaTime * 1000f);
			mCntFreshInfo.IncCounter((uint)cnt);
			if (mCntFreshInfo.counter > 800)
			{
				Refresh();
				mCntFreshInfo.Reset();
			}
		}
	}

	public void Refresh()
	{
		for (int i = 0; i < Occupations.Length; i++)
		{
			if (Occupations[i] != null && Occupations[i].leagueNameLabel != null)
			{
				string occupationLeagueName = UEGlobal.GetOccupationLeagueName(Occupations[i].mapid);
				bool flag = !string.IsNullOrEmpty(occupationLeagueName);
				Occupations[i].leagueNameLabel.text = UEGlobal.GetOccupationLeagueName(Occupations[i].mapid);
				if (Occupations[i].haveOccupation != null)
				{
					Occupations[i].haveOccupation.SetActive(flag);
				}
				if ((bool)Occupations[i].notOccupation)
				{
					Occupations[i].notOccupation.SetActive(!flag);
				}
			}
		}
	}
}
