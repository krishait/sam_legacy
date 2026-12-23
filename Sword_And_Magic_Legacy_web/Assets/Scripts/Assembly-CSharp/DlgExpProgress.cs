using System.Text;
using UnityEngine;

internal class DlgExpProgress : DlgPanel
{
	public UISlider ExpProgress;

	public GameObject _InMain;

	public GameObject _InOther;

	public GameObject _ExpFullLevel;

	public UILabel Explabel_Main;

	public UILabel Explabel_Other;

	public UILabel Explabel_FullLevel;

	public DlgButton ExChangeBtn;

	public DlgButton ExpHelpBtn;

	public int linkOperateId = 162;

	public bool Once;

	private float mProgressValue = -1f;

	private StringBuilder builder = new StringBuilder();

	private UECounter tickCounter = new UECounter();

	public override void OnInit()
	{
		base.OnInit();
		tickCounter.period = 500u;
		if (ExChangeBtn != null)
		{
			ExChangeBtn.SetOnClickCallback(ExChangeBtnOnclick);
		}
		if (ExpHelpBtn != null)
		{
			ExpHelpBtn.SetOnClickCallback(ExpHelpBtnOnclick);
		}
	}

	public void ExpHelpBtnOnclick()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgExpHelp>();
	}

	public void ExChangeBtnOnclick()
	{
		if (UEGlobal.GetLinkOperateMan().LinkOperate(linkOperateId, string.Empty))
		{
			DlgExchange dialog = UEGlobal.GetUIMan().GetDialog<DlgExchange>();
			if (dialog != null)
			{
				dialog.SelectShop(8965);
			}
			if (UEGlobal.GetRedPointMan() != null)
			{
				UEGlobal.GetRedPointMan().ShowNewRedPoint(UERedPointMan.RedPointNewType.FullExpExchange, false);
			}
		}
	}

	public void ShowLabelInMain(bool main)
	{
		if (main)
		{
			if (_InMain != null && _InOther != null)
			{
				_InMain.SetActive(true);
				_InOther.SetActive(false);
			}
		}
		else if (_InMain != null && _InOther != null)
		{
			_InMain.SetActive(false);
			_InOther.SetActive(true);
		}
	}

	public void SetExChangeBtnActive(bool isactive)
	{
		if (ExChangeBtn != null)
		{
			ExChangeBtn.gameObject.SetActive(isactive);
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (!tickCounter.IncCounter((uint)(Time.deltaTime * 1000f)))
		{
			return;
		}
		tickCounter.Reset();
		if (!(ExpProgress != null))
		{
			return;
		}
		long needExp = 0L;
		long curExp = 0L;
		float exp = UEPlayerUtil.GetExp(out curExp, out needExp);
		DlgCommonExp dialog = UEGlobal.GetUIMan().GetDialog<DlgCommonExp>();
		if (dialog != null && dialog.gameObject.activeInHierarchy)
		{
			if (dialog._largeExp != null && !dialog._largeExp.IsPlaying)
			{
				if (Once)
				{
					Hide();
				}
				ExpProgress.value = exp;
			}
		}
		else
		{
			if (Once)
			{
				Hide();
			}
			ExpProgress.value = exp;
		}
		if (Explabel_Main != null && Explabel_Main.gameObject.activeInHierarchy)
		{
			if (mProgressValue != ExpProgress.value)
			{
				mProgressValue = ExpProgress.value;
				string text = ((float)(int)(mProgressValue * 1000f) / 10f).ToString("0.0") + "%";
				if (!Explabel_Main.text.Equals(text))
				{
					Explabel_Main.text = text;
				}
			}
		}
		else
		{
			if (!(_InOther != null) || !_InOther.gameObject.activeInHierarchy)
			{
				return;
			}
			if (Explabel_Other != null && Explabel_Other.gameObject.activeInHierarchy)
			{
				float num = (float)(int)(ExpProgress.value * 10000f) / 100f;
				builder.Length = 0;
				builder.Append("Exp:");
				builder.Append(curExp.ToString());
				builder.Append("/");
				builder.Append(needExp.ToString());
				builder.Append("(");
				builder.Append(num.ToString("0.00"));
				builder.Append("%)");
				string text2 = builder.ToString();
				if (!Explabel_Other.text.Equals(text2))
				{
					Explabel_Other.text = text2;
				}
			}
			if (!(_ExpFullLevel != null) || !(Explabel_FullLevel != null))
			{
				return;
			}
			UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
			if (hostPlayer == null)
			{
				return;
			}
			bool flag = false;
			if (hostPlayer.Level >= UEGlobal.GetPlayerMaxLevelLimit())
			{
				long needExp2 = 0L;
				long curExp2 = 0L;
				UEPlayerUtil.GetExp(out curExp2, out needExp2);
				if (curExp2 == needExp2)
				{
					SetExChangeBtnActive(true);
					flag = true;
				}
				else
				{
					SetExChangeBtnActive(false);
				}
			}
			else
			{
				SetExChangeBtnActive(false);
			}
			_ExpFullLevel.SetActive(flag);
			Explabel_Other.gameObject.SetActive(!flag);
			Explabel_FullLevel.text = hostPlayer.StoreExp.ToString();
		}
	}
}
