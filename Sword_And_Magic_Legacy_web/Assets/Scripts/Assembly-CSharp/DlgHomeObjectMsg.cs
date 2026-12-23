using System;
using UnityEngine;

public class DlgHomeObjectMsg : DlgPanel
{
	public UILabel _content;

	public DlgButton _yesBtn;

	public DlgButton _noBtn;

	public object mtag;

	private Action<bool, object> _mbtnCallBack;

	private object mObj;

	private UECounter mCounter;

	private bool mIsBillboardTrigger;

	public override void OnInit()
	{
		base.OnInit();
		mCounter = new UECounter();
		mCounter.period = 1000u;
	}

	public void Init(string msg, Action<bool, object> btnCallBack, bool isBillboardTrigger, object tag, object obj = null)
	{
		_mbtnCallBack = btnCallBack;
		if (_content != null)
		{
			_content.text = msg;
		}
		if (_yesBtn != null)
		{
			_yesBtn.SetOnClickCallback(YesBtnOnlick);
		}
		if (_noBtn != null)
		{
			_noBtn.SetOnClickCallback(NoBtnOnlick);
		}
		mtag = tag;
		mObj = obj;
		mIsBillboardTrigger = isBillboardTrigger;
		UEGlobal.GetUIMan().CloseDialog<DlgHomeObjectMsgShare>();
	}

	public void YesBtnOnlick()
	{
		_mbtnCallBack(true, mObj);
	}

	public void NoBtnOnlick()
	{
		_mbtnCallBack(false, mObj);
		Close();
	}

	public bool IsBillboardTrigger()
	{
		return mIsBillboardTrigger;
	}

	protected override void Tick()
	{
		base.Tick();
		if (mObj == null || mIsBillboardTrigger)
		{
			return;
		}
		uint cnt = (uint)(Time.deltaTime * 1000f);
		if (mCounter == null || !mCounter.IncCounter(cnt))
		{
			return;
		}
		mCounter.Reset();
		UEWorld curWorld = UEGlobal.GetCurWorld();
		if (curWorld != null && mtag != null)
		{
			uint regionId = (uint)mtag;
			if (!curWorld.CheckInRegionById(regionId))
			{
				Close();
			}
		}
	}
}
