using System;
using GNET.Rpcdata;
using UnityEngine;

public class DlgJoinTheCamp : DlgPanel
{
	[Serializable]
	public class CampJoinCell
	{
		public UILabel CampNameLabel;

		public UIProgressBar BoomProgress;

		public DlgButton JoinBtn;

		public DlgContainer AwardRoot;

		public DlgGridView AwardGridView;

		public UITexture MapTexture;

		public string Path;

		private UECampBattleMan.CAMP_ENUM mCamp;

		private UECampBattleMan mCampBattleMan;

		private bool IsInitJoinAward;

		public void Init(UECampBattleMan.CAMP_ENUM initCamp)
		{
			mCamp = initCamp;
			if (JoinBtn != null)
			{
				JoinBtn.SetOnClickCallback(OnJoninBtnClick);
			}
			mCampBattleMan = UEGlobal.GetCampBattleMan();
			if (mCampBattleMan != null)
			{
				if (CampNameLabel != null)
				{
					CampNameLabel.text = UECampBattleMan.GetCampName(mCamp);
				}
				IsInitJoinAward = false;
				if (MapTexture != null)
				{
					UEGlobal.GetUIAsset(Path, TextureLoaded);
				}
			}
		}

		private void TextureLoaded(string str, object obj)
		{
			if (obj != null)
			{
				MapTexture.mainTexture = obj as Texture;
			}
		}

		public UECampBattleMan.CAMP_ENUM GetCamp()
		{
			return mCamp;
		}

		public void SetBoom(uint boom, uint maxBoom, bool ShowPrize)
		{
			if (mCamp == UECampBattleMan.CAMP_ENUM.NONE_CAMP || mCampBattleMan == null)
			{
				return;
			}
			if (BoomProgress != null)
			{
				BoomProgress.value = (float)boom / (float)maxBoom;
			}
			if (!(AwardRoot != null))
			{
				return;
			}
			if (ShowPrize)
			{
				AwardRoot.Show();
				if (AwardGridView != null && !IsInitJoinAward)
				{
					AwardGridView.Init(mCampBattleMan.GetJoinAwards().Count, OnJoinAwardCreate, OnJoinAwardSelect);
					AwardGridView.UpdateView();
					IsInitJoinAward = true;
				}
			}
			else
			{
				AwardRoot.Hide();
			}
		}

		private void OnJoinAwardCreate(DlgGridCell cell, int index)
		{
			DlgAwardCell dlgAwardCell = cell as DlgAwardCell;
			if (dlgAwardCell != null)
			{
				UECampBattleMan.CampAward campAward = mCampBattleMan.GetJoinAwards()[index];
				dlgAwardCell.InitAward(AwardType.Item, campAward.ItemNum, campAward.ItemId);
			}
		}

		private void OnJoinAwardSelect(DlgGridCell cell, int index)
		{
			UECampBattleMan.CampAward campAward = mCampBattleMan.GetJoinAwards()[index];
			UEIvtrItem ivrtInfo = UEDataUtil.GetIvrtInfo(campAward.ItemId);
			ivrtInfo.Count = campAward.ItemNum;
			UIUtility.ShowIvtrItemHover(ivrtInfo);
		}

		private void OnJoninBtnClick()
		{
			if (mCampBattleMan != null)
			{
				mCampBattleMan.JoinCamp(mCamp);
			}
		}

		public void Release()
		{
			if (MapTexture != null)
			{
				MapTexture.mainTexture = null;
				UEUITools.ReleaseAsset(Path, TextureLoaded);
			}
		}
	}

	public CampJoinCell CampA;

	public CampJoinCell CampB;

	public DlgContainer WaitingRoot;

	public DlgContainer ContentRoot;

	public override void OnInit()
	{
		base.OnInit();
		if (WaitingRoot != null)
		{
			WaitingRoot.Show();
		}
		if (ContentRoot != null)
		{
			ContentRoot.Hide();
		}
		UEC2SDlv.GetAllCampBoomInfo();
		if (CampA != null)
		{
			CampA.Init(UECampBattleMan.CAMP_ENUM.CAMP_A);
		}
		if (CampB != null)
		{
			CampB.Init(UECampBattleMan.CAMP_ENUM.CAMP_B);
		}
	}

	public void SetBoomInfo(CampBoomInfo boomInfo1, CampBoomInfo boomInfo2)
	{
		UECampBattleMan campBattleMan = UEGlobal.GetCampBattleMan();
		if (campBattleMan != null && CampA != null && CampB != null)
		{
			bool awardA = false;
			bool awardB = false;
			UECampBattleMan.CAMP_ENUM camp_id = (UECampBattleMan.CAMP_ENUM)boomInfo1.camp_id;
			UECampBattleMan.CAMP_ENUM camp_id2 = (UECampBattleMan.CAMP_ENUM)boomInfo2.camp_id;
			if (camp_id == UECampBattleMan.CAMP_ENUM.CAMP_A)
			{
				campBattleMan.CampABoom = boomInfo1.boom;
			}
			if (camp_id == UECampBattleMan.CAMP_ENUM.CAMP_B)
			{
				campBattleMan.CampBBoom = boomInfo1.boom;
			}
			if (camp_id2 == UECampBattleMan.CAMP_ENUM.CAMP_A)
			{
				campBattleMan.CampABoom = boomInfo2.boom;
			}
			if (camp_id2 == UECampBattleMan.CAMP_ENUM.CAMP_B)
			{
				campBattleMan.CampBBoom = boomInfo2.boom;
			}
			if (camp_id == CampA.GetCamp() && camp_id2 == CampB.GetCamp())
			{
				campBattleMan.CanGetJoinAward(boomInfo1.boom, boomInfo2.boom, ref awardA, ref awardB);
				CampA.SetBoom(boomInfo1.boom, campBattleMan.GetMaxBoom(), awardA);
				CampB.SetBoom(boomInfo2.boom, campBattleMan.GetMaxBoom(), awardB);
			}
			else if (camp_id == CampB.GetCamp() && camp_id2 == CampA.GetCamp())
			{
				campBattleMan.CanGetJoinAward(boomInfo2.boom, boomInfo1.boom, ref awardA, ref awardB);
				CampA.SetBoom(boomInfo2.boom, campBattleMan.GetMaxBoom(), awardA);
				CampB.SetBoom(boomInfo1.boom, campBattleMan.GetMaxBoom(), awardB);
			}
		}
	}

	public void ShowContent()
	{
		if (WaitingRoot != null)
		{
			WaitingRoot.Hide();
		}
		if (ContentRoot != null)
		{
			ContentRoot.Show();
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		if (CampA != null)
		{
			CampA.Release();
		}
		if (CampB != null)
		{
			CampB.Release();
		}
	}
}
