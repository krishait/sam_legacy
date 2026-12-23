using System.Collections.Generic;

public abstract class UERedPointBase
{
	private List<DlgButton> mRelatedBtns;

	public UERedPointBase()
	{
		mRelatedBtns = new List<DlgButton>();
	}

	public abstract bool CanShow();

	public List<DlgButton> GetRedPointBtns()
	{
		mRelatedBtns.Clear();
		SetRedPointBtns();
		return mRelatedBtns;
	}

	protected void AddBtn(DlgButton btn)
	{
		if (mRelatedBtns != null && btn != null && btn.IsShowInHierarchy())
		{
			mRelatedBtns.Add(btn);
		}
	}

	protected abstract void SetRedPointBtns();

	public virtual DlgButton.RedPointType GetRedPointType()
	{
		return DlgButton.RedPointType.Red;
	}
}
