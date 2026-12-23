namespace UEDialog
{
	public class TweenScaleForFitContent : TweenScale
	{
		private bool mIsUpdateFitContentGrid = true;

		private DlgGridFitContent mFitContent;

		protected override void OnUpdate(float factor, bool isFinished)
		{
			base.OnUpdate(factor, isFinished);
			if (!mIsUpdateFitContentGrid)
			{
				return;
			}
			if (mFitContent == null)
			{
				mFitContent = NGUITools.FindInParents<DlgGridFitContent>(base.gameObject);
				if (mFitContent == null)
				{
					mIsUpdateFitContentGrid = false;
					return;
				}
			}
			mFitContent.repositionNow = true;
		}
	}
}
