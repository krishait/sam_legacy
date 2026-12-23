using System.Collections.Generic;

namespace UEWelfare
{
	public class AwardData
	{
		private UIDataBatchAward mUIData;

		private List<Award> mAwards = new List<Award>();

		public void InitAward(int id)
		{
			mUIData = ((UEGlobal.GetWelfareMan() == null) ? null : UEGlobal.GetWelfareMan().GetUIDataBatchAwardByID(id));
			if (mUIData != null)
			{
				for (int i = 0; i < mUIData.awards.Count; i++)
				{
					AddAward(mUIData.awards[i].awardId, mUIData.awards[i].mount, mUIData.awards[i].prof);
				}
			}
		}

		private void AddAward(int award_id, int award_mount, int award_prof)
		{
			if (award_id != 0)
			{
				Award award = new Award();
				award.awardID = award_id;
				award.awardAmount = award_mount;
				award.awardProf = award_prof;
				mAwards.Add(award);
			}
		}

		public List<Award> GetProfAwards(int prof)
		{
			List<Award> list = new List<Award>();
			for (int i = 0; i < mAwards.Count; i++)
			{
				if (mAwards[i].awardProf == 0 || prof == mAwards[i].awardProf)
				{
					list.Add(mAwards[i]);
				}
			}
			return list;
		}

		public string GetName()
		{
			if (mUIData != null)
			{
				return UEUITools.GetTextByPlatfrom(mUIData.name);
			}
			return string.Empty;
		}

		public int GetID()
		{
			if (mUIData != null)
			{
				return mUIData.id;
			}
			return -1;
		}

		public int GetAwardCountByType(AwardType awardType)
		{
			int num = 0;
			if (mAwards != null)
			{
				for (int i = 0; i < mAwards.Count; i++)
				{
					if (mAwards[i] != null && mAwards[i].GetAwardType() == awardType)
					{
						num++;
					}
				}
			}
			return num;
		}

		public string GetIcon()
		{
			if (mUIData != null)
			{
				return UIUtility.GetIconName((uint)mUIData.ico_path_id);
			}
			return string.Empty;
		}
	}
}
