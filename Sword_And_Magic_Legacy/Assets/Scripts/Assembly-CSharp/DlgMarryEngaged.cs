using UnityEngine;

public class DlgMarryEngaged : DlgPanel
{
	public UILabel NameLabel;

	public UISprite ProgressSp;

	public UILabel ProgressLabel;

	public GameObject SenderNode;

	public GameObject SenderWaitNode;

	public DlgButton SenderEngagedBtn;

	public GameObject RecipientNode;

	public DlgButton RecRefuseBtn;

	public DlgButton RecAgreeBtn;

	public DlgButton ItemHoverBtn;

	public GameObject SuccessNode;

	public GameObject EffectNode;

	public string EffectPath = "Effect&UI&Prefabs&UI_DingHun";

	private bool mIsSender;

	private long mPlayerId;

	private int mRpc;

	private bool mSuccess;

	private bool mHaveSend;

	private bool mShowProgress;

	private int mTimeOut;

	private float mTickTime;

	private int mBeginTime;

	public override void OnInit()
	{
		base.OnInit();
		if (SenderEngagedBtn != null)
		{
			SenderEngagedBtn.SetOnClickCallback(OnEngagedClick);
		}
		if (RecRefuseBtn != null)
		{
			RecRefuseBtn.SetOnClickCallback(OnRefuseClick);
		}
		if (RecAgreeBtn != null)
		{
			RecAgreeBtn.SetOnClickCallback(OnAgreeClick);
		}
		if (ItemHoverBtn != null)
		{
			ItemHoverBtn.SetOnClickCallback(OnHoverClick);
		}
		MARRIED_CONFIG marryConfig = UEDataUtil.GetMarryConfig();
		if (marryConfig != null)
		{
			mTimeOut = marryConfig.engage_timeout;
		}
		mSuccess = false;
		mHaveSend = false;
		mShowProgress = false;
	}

	public override void OnShow()
	{
		base.OnShow();
		if (mShowProgress)
		{
			mTickTime = UEGlobal.GetGame().GetServGMTTime() - mBeginTime;
		}
	}

	public void SetInfo(bool isSender, long playerId, int hRpc = 0)
	{
		mIsSender = isSender;
		mPlayerId = playerId;
		mRpc = hRpc;
		mSuccess = false;
		mShowProgress = !isSender;
		mTickTime = 0f;
		mBeginTime = UEGlobal.GetGame().GetServGMTTime();
		RefreshUI();
	}

	public void SendSuccess()
	{
		mHaveSend = true;
		if (ProgressLabel != null)
		{
			ProgressLabel.gameObject.SetActive(true);
			ProgressLabel.text = "100%";
		}
		if (ProgressSp != null)
		{
			ProgressSp.gameObject.SetActive(true);
			ProgressSp.fillAmount = 1f;
		}
		if (SenderWaitNode != null)
		{
			SenderWaitNode.SetActive(true);
		}
		if (SenderEngagedBtn != null)
		{
			SenderEngagedBtn.Show(false);
		}
		mBeginTime = UEGlobal.GetGame().GetServGMTTime();
		mShowProgress = true;
		mTickTime = 0f;
		UEUITools.PlayTween(this, 1);
	}

	public void EngageSuccess(long spouseId)
	{
		mPlayerId = spouseId;
		mSuccess = true;
		RefreshUI();
		if (EffectNode != null)
		{
			UEGlobal.AddUIEffect(EffectPath, EffectNode.transform);
		}
		UEUITools.PlayTween(this, 2);
		mShowProgress = false;
	}

	private void RefreshUI()
	{
		if (NameLabel != null)
		{
			NameLabel.text = UEGlobal.GetPlayerName(mPlayerId, false);
		}
		if (SuccessNode != null)
		{
			SuccessNode.SetActive(mSuccess);
		}
		if (mSuccess)
		{
			if (SenderNode != null)
			{
				SenderNode.SetActive(false);
			}
			if (RecipientNode != null)
			{
				RecipientNode.SetActive(false);
			}
			if (ProgressSp != null)
			{
				ProgressSp.gameObject.SetActive(false);
			}
			if (ProgressLabel != null)
			{
				ProgressLabel.gameObject.SetActive(false);
			}
			return;
		}
		if (SenderNode != null)
		{
			SenderNode.SetActive(mIsSender);
		}
		if (RecipientNode != null)
		{
			RecipientNode.SetActive(!mIsSender);
		}
		if (mIsSender && !mHaveSend)
		{
			if (ProgressLabel != null)
			{
				ProgressLabel.gameObject.SetActive(false);
			}
			if (ProgressSp != null)
			{
				ProgressSp.gameObject.SetActive(false);
			}
			if (SenderWaitNode != null)
			{
				SenderWaitNode.SetActive(false);
			}
			if (SenderEngagedBtn != null)
			{
				SenderEngagedBtn.Show(true);
			}
		}
		else
		{
			if (ProgressLabel != null)
			{
				ProgressLabel.gameObject.SetActive(true);
			}
			if (ProgressSp != null)
			{
				ProgressSp.gameObject.SetActive(true);
			}
			if (SenderWaitNode != null)
			{
				SenderWaitNode.SetActive(true);
			}
			if (SenderEngagedBtn != null)
			{
				SenderEngagedBtn.Show(false);
			}
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (!mShowProgress)
		{
			return;
		}
		mTickTime += Time.deltaTime;
		if (mTickTime > (float)mTimeOut)
		{
			if (!mIsSender)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("ENGAGE_ERRO_TIMEOUT_RECIVER"));
			}
			Close();
			return;
		}
		float num = 1f - mTickTime / (float)mTimeOut;
		if (ProgressSp != null)
		{
			ProgressSp.fillAmount = num;
		}
		if (ProgressLabel != null)
		{
			ProgressLabel.text = (int)(num * 100f) + "%";
		}
	}

	private void OnEngagedClick()
	{
		UEHostMarry hostMerry = UEGlobal.GetHostMerry();
		if (hostMerry == null || hostMerry.CanDoMarryOp())
		{
			UEHostMarry hostMerry2 = UEGlobal.GetHostMerry();
			if (!mHaveSend && hostMerry2 != null && hostMerry2.CanEngaged(mPlayerId, true))
			{
				UEC2SCmd.Engaged(mPlayerId);
				UEGlobal.ShowNotify(UEGlobal.GetString("ENGAGE_SEND"));
			}
		}
	}

	private void OnRefuseClick()
	{
		UEHostMarry hostMerry = UEGlobal.GetHostMerry();
		if (hostMerry == null || hostMerry.CanDoMarryOp())
		{
			UEC2SDlv.EngagedRqst(1, mRpc);
			Close();
		}
	}

	private void OnAgreeClick()
	{
		UEHostMarry hostMerry = UEGlobal.GetHostMerry();
		if (hostMerry == null || hostMerry.CanDoMarryOp())
		{
			UEC2SDlv.EngagedRqst(0, mRpc);
			Close();
		}
	}

	private void OnHoverClick()
	{
		MARRIED_CONFIG marryConfig = UEDataUtil.GetMarryConfig();
		if (marryConfig != null)
		{
			UIUtility.ShowIvtrItemHover((uint)marryConfig.engage_item_id);
		}
	}
}
