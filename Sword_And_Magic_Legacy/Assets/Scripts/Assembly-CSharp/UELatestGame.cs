using System.Collections.Generic;

public class UELatestGame
{
	private List<UIDataWhatsNew> mLstUIDataWhatsNew;

	private List<UIDataWhatsNew> mLstDisplayWhatsNew = new List<UIDataWhatsNew>();

	public bool Init()
	{
		mLstUIDataWhatsNew = new List<UIDataWhatsNew>();
		List<UIDataWhatsNew> lstWhatsNew = UIDataUtil.GetLstWhatsNew();
		if (lstWhatsNew != null)
		{
			for (int i = 0; i < lstWhatsNew.Count; i++)
			{
				if (lstWhatsNew[i].isshow)
				{
					mLstUIDataWhatsNew.Add(lstWhatsNew[i]);
					if (lstWhatsNew[i].DoesCurrentTimeDisplay())
					{
						mLstDisplayWhatsNew.Add(lstWhatsNew[i]);
					}
				}
			}
		}
		return true;
	}

	public void Release()
	{
		mLstUIDataWhatsNew.Clear();
		mLstDisplayWhatsNew.Clear();
	}

	public void NewsReAssignment()
	{
		if (mLstDisplayWhatsNew == null || mLstDisplayWhatsNew.Count == 0)
		{
			return;
		}
		mLstDisplayWhatsNew.Clear();
		for (int i = 0; i < mLstUIDataWhatsNew.Count; i++)
		{
			if (!mLstUIDataWhatsNew[i].DoesCurrentTimeDisplay())
			{
				RemoveNews(mLstUIDataWhatsNew[i]);
			}
			else
			{
				mLstDisplayWhatsNew.Add(mLstUIDataWhatsNew[i]);
			}
		}
	}

	private void RemoveNews(UIDataWhatsNew news)
	{
		if (mLstDisplayWhatsNew.Contains(news))
		{
			mLstDisplayWhatsNew.Remove(news);
		}
	}

	public bool DoesAllNewsDisplay()
	{
		bool result = false;
		for (int i = 0; i < mLstUIDataWhatsNew.Count; i++)
		{
			if (mLstUIDataWhatsNew[i].DoesCurrentTimeDisplay())
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public string[] GetTitleNames()
	{
		string[] array = new string[mLstDisplayWhatsNew.Count];
		for (int i = 0; i < mLstDisplayWhatsNew.Count; i++)
		{
			array[i] = mLstDisplayWhatsNew[i].descTitle;
		}
		return array;
	}

	public UIDataWhatsNew GetWhatsNewDataByIndex(int index)
	{
		if (index < 0 || index >= mLstDisplayWhatsNew.Count)
		{
			return null;
		}
		return mLstDisplayWhatsNew[index];
	}

	public void Tick(uint delTime)
	{
	}
}
