using UnityEngine;

public class DlgWelfareBase : DlgPanel
{
	public UILabel ActivityName;

	public UILabel ActivityTitle1;

	public UILabel ActivityTitle2;

	public UILabel ActivityDesc1;

	public UILabel ActivityDesc2;

	public UILabel ActivityDesc3;

	public UILabel ActivityDesc4;

	public UILabel ActivityDesc5;

	public UISprite ActivityBg;

	public UITexture ActivityBgTexture;

	protected UEWelfareBase mWelfare;

	protected UEWelfareActivity mActivity;

	public void InitActivity(UEWelfareBase welfare)
	{
		mWelfare = welfare;
		if (mWelfare != null)
		{
			OnInitActivity();
			mWelfare.SetOnInfoChangeCallback(OnActivityInfoChanged);
		}
	}

	protected virtual void OnInitActivity()
	{
		ChangeWelfareType();
		if (mWelfare != null)
		{
			if (ActivityName != null)
			{
				ActivityName.text = mWelfare.GetName();
			}
			if (ActivityTitle1 != null)
			{
				ActivityTitle1.text = mWelfare.GetTitle1();
			}
			if (ActivityTitle2 != null)
			{
				ActivityTitle2.text = mWelfare.GetTitle2();
			}
			if (ActivityDesc1 != null)
			{
				ActivityDesc1.text = mWelfare.GetDesc1();
			}
			if (ActivityBg != null)
			{
				UEUITools.SetSpriteName(ActivityBg, GetWelfareBg());
			}
			if (ActivityBgTexture != null && ActivityBgTexture.mainTexture == null && !string.IsNullOrEmpty(GetWelfareBg()))
			{
				UEGlobal.GetUIAsset(GetWelfareBg(), OnTextureLoaded);
			}
		}
	}

	protected virtual void ChangeWelfareType()
	{
		mActivity = mWelfare as UEWelfareActivity;
	}

	protected virtual string GetWelfareBg()
	{
		if (mWelfare != null)
		{
			return mWelfare.GetBgIcon(false);
		}
		return string.Empty;
	}

	public override void OnClose()
	{
		base.OnClose();
		// Unsubscribe this window only. ClearInfoChangeCallBack() left the delegate in place,
		// so closed/destroyed windows kept being called (e.g. the reward preview after closing).
		if (mWelfare != null)
		{
			mWelfare.RemoveInfoChangeCallback(OnActivityInfoChanged);
		}
		if (ActivityBgTexture != null && mWelfare != null && !string.IsNullOrEmpty(GetWelfareBg()))
		{
			UEUITools.ReleaseAsset(GetWelfareBg(), OnTextureLoaded);
			ActivityBgTexture.mainTexture = null;
		}
	}

	private void OnTextureLoaded(string str, object obj)
	{
		if (obj != null && ActivityBgTexture != null)
		{
			ActivityBgTexture.mainTexture = obj as Texture;
		}
	}

	protected virtual void OnActivityInfoChanged()
	{
		OnInitActivity();
	}

	public UEWelfareBase GetActivity()
	{
		return mWelfare;
	}

	protected override void Tick()
	{
		base.Tick();
		RefreshTimeDesc();
	}

	protected void RefreshTimeDesc()
	{
		if (mWelfare != null)
		{
			if (ActivityDesc2 != null)
			{
				ActivityDesc2.text = mWelfare.GetDesc2();
			}
			if (ActivityDesc3 != null)
			{
				ActivityDesc3.text = mWelfare.GetDesc3();
			}
			if (ActivityDesc4 != null)
			{
				ActivityDesc4.text = mWelfare.GetDesc4();
			}
			if (ActivityDesc5 != null)
			{
				ActivityDesc5.text = mWelfare.GetDesc5();
			}
		}
	}
}
