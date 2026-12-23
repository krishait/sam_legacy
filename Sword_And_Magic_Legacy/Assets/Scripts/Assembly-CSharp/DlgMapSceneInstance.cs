using UnityEngine;

public class DlgMapSceneInstance : DlgBase
{
	public UISprite _sp;

	public UILabel _nameLabel;

	public UILabel _OccupationLabel;

	public Vector3 TransPostion;

	public int SceneId;

	public int NeedLv;

	public string MapName;

	private UECounter mCntFreshInfo;

	public const uint FRESH_DELTA_TIME = 2000u;

	public void SetName(string str)
	{
		_nameLabel.text = str;
		MapName = str;
	}

	public new void Init()
	{
		DlgButton component = base.gameObject.GetComponent<DlgButton>();
		if (component != null)
		{
			component.SetOnClickCallback(OnClickWorldMap);
		}
		mCntFreshInfo = new UECounter();
		mCntFreshInfo.period = 2000u;
		mCntFreshInfo.Reset(true);
	}

	protected override void Tick()
	{
		base.Tick();
		if (mCntFreshInfo != null)
		{
			int cnt = (int)(Time.deltaTime * 1000f);
			mCntFreshInfo.IncCounter((uint)cnt);
			if (mCntFreshInfo.counter > 500)
			{
				RefreshOccupationInfo();
				mCntFreshInfo.Reset();
			}
		}
	}

	private void RefreshOccupationInfo()
	{
		if (_OccupationLabel != null)
		{
			bool flag = false;
			string empty = string.Empty;
			empty = UEGlobal.GetOccupationLeagueName(SceneId);
			if (!string.IsNullOrEmpty(empty))
			{
				_OccupationLabel.text = empty;
			}
			else
			{
				_OccupationLabel.text = string.Empty;
			}
		}
	}

	private void OnClickWorldMap()
	{
		if (UEGlobal.CheckChangeScene(SceneId))
		{
			string text = string.Format(UEGlobal.GetString("JUMP_MAP_MSG"), MapName);
			string tittle = UEGlobal.GetString("JUMP_MAP_TITLE");
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, text, tittle, JumpMap, SceneId);
		}
	}

	private void JumpMap(DlgMsgBox.MB_BUTTON whichBtn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (whichBtn == DlgMsgBox.MB_BUTTON.OK)
		{
			int num = (int)info1;
			if (UEGlobal.CheckChangeScene(num))
			{
				UEC2SCmd.UEGSC2STransport(num, 0);
				UEGlobal.GetUIMan().CloseDialog<DlgMap>();
			}
		}
	}
}
