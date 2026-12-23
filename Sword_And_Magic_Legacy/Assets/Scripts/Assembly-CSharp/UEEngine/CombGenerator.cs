using System.Collections.Generic;

namespace UEEngine
{
	internal class CombGenerator
	{
		public bool Solvable;

		public bool Over;

		private List<int> mLstData;

		private int mM;

		private int mN;

		public CombGenerator(int nn, int mm)
		{
			Set(nn, mm);
		}

		public void GetNextComb(List<int> lstData)
		{
			lstData.Clear();
			for (int i = 0; i < mLstData.Count; i++)
			{
				lstData.Add(mLstData[i]);
			}
			if (Over)
			{
				return;
			}
			int num = mN - 1;
			int num2 = mN - 1;
			while (num2 >= 0 && mLstData[num2] == mM - mN + num2)
			{
				num = num2 - 1;
				num2--;
			}
			if (num == -1)
			{
				Over = true;
				return;
			}
			mLstData[num]++;
			int num3 = mLstData[num] + 1;
			for (int j = num + 1; j < mN; j++)
			{
				mLstData[j] = num3;
				num3++;
			}
		}

		public void Set(int nn, int mm)
		{
			mN = nn;
			mM = mm;
			if (mN <= 0 || mM <= 0 || mN > mM)
			{
				Solvable = false;
				if (mLstData != null)
				{
					mLstData.Clear();
				}
				return;
			}
			mLstData = new List<int>(mN);
			for (int i = 0; i < mN; i++)
			{
				mLstData.Add(i);
			}
			Over = false;
			Solvable = true;
		}
	}
}
