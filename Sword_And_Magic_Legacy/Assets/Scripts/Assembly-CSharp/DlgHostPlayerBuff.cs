using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class DlgHostPlayerBuff : DlgChild
{
	public delegate void BackButtonDelegate(bool back);

	public const int MAX_BUFF_COUNT = 10;

	public const int HALF_BUFF_COUNT = 5;

	private bool _IsShowTip;

	private UECounter _TipCounter;

	private float _TipShowTime;

	public GameObject BuffContainer;

	public GameObject TipContainer;

	public DlgGridView BuffGridView;

	public DlgScrollView BuffTipScroll;

	private List<BuffInfo> _bufflist = new List<BuffInfo>();

	public bool isEmpty()
	{
		if ((BuffContainer == null || !BuffContainer.activeInHierarchy) && (TipContainer == null || !TipContainer.activeInHierarchy))
		{
			return true;
		}
		return false;
	}

	public override void OnInit()
	{
		base.OnInit();
		BuffGridView.Init(10, OnBuffCellCreate, OnBuffCellSelect);
		BuffGridView.UpdateView();
		BuffTipScroll.Init(10, OnScrollCellCreate);
		BuffTipScroll.UpdateView();
		RefreshBuffUI();
	}

	protected override void Tick()
	{
		base.Tick();
		if (_IsShowTip && _TipCounter != null && UEEngineRoot.RealTime.RealTime - _TipShowTime > (float)_TipCounter.period)
		{
			SetShowTip(false);
		}
	}

	public override void OnShow()
	{
		base.OnShow();
	}

	public void RefreshBuffUI()
	{
		if (UEGlobal.GetHostPlayer() == null || UEGlobal.GetHostPlayer().LstBuffInfo == null)
		{
			return;
		}
		_bufflist.Clear();
		for (int i = 0; i < UEGlobal.GetHostPlayer().LstBuffInfo.Count; i++)
		{
			BuffInfo buffInfo = UEGlobal.GetHostPlayer().LstBuffInfo[i];
			if (buffInfo != null && buffInfo.CanBuffDisplay())
			{
				_bufflist.Add(buffInfo);
			}
		}
		SetBuff();
	}

	protected void GetShowBuff(List<BuffInfo> bufflist)
	{
		_bufflist.Clear();
		if (bufflist == null)
		{
			return;
		}
		UEBuffLevelShowConfig config = UEGlobal.GetXmlConfigMan().GetConfig<UEBuffLevelShowConfig>(UEXmlConfigMan.ConfigType.BuffLevelShow);
		for (int i = 0; i < bufflist.Count; i++)
		{
			if (config != null)
			{
				BuffLevelShowInfo buffLevelShowInfo = config.GetBuffLevelShowInfo(bufflist[i].id);
				if (buffLevelShowInfo == null && bufflist[i].icon_id != 1)
				{
					_bufflist.Add(bufflist[i]);
				}
			}
		}
	}

	protected void SetBuff()
	{
		ClearInfo();
		if (_IsShowTip)
		{
			SetTipBuffInfo();
		}
		else
		{
			SetNormalBuffInfo();
		}
	}

	protected void SetNormalBuffInfo()
	{
		List<BuffInfo> list = new List<BuffInfo>();
		List<BuffInfo> list2 = new List<BuffInfo>();
		for (int i = 0; i < _bufflist.Count; i++)
		{
			if (_bufflist[i].BuffType == BuffInfo.BUFF_TYPE.DEBUFF)
			{
				list2.Add(_bufflist[i]);
			}
			else
			{
				list.Add(_bufflist[i]);
			}
		}
		if (_bufflist.Count > 0)
		{
			BuffContainer.SetActive(true);
		}
		BuffInfo buffInfo = null;
		int num = 0;
		for (int j = 0; j < 10; j++)
		{
			if (j < 5)
			{
				buffInfo = ((j >= list.Count) ? null : list[j]);
				UpdateBuffInfo(buffInfo, j);
				continue;
			}
			num = j - 5;
			buffInfo = ((num >= list2.Count) ? null : list2[num]);
			if (list.Count == 0)
			{
				UpdateBuffInfo(buffInfo, num);
				UpdateBuffInfo(null, j);
			}
			else
			{
				UpdateBuffInfo(buffInfo, j);
			}
		}
	}

	protected void SetTipBuffInfo()
	{
		if (_bufflist.Count == 0)
		{
			ResetType(false);
			return;
		}
		for (int i = 0; i < 10; i++)
		{
			if (i < _bufflist.Count)
			{
				UpdateTipBuffInfo(_bufflist[i], i);
			}
			else
			{
				UpdateTipBuffInfo(null, i);
			}
		}
		TipContainer.SetActive(true);
	}

	public void ClearInfo()
	{
		if (TipContainer != null)
		{
			TipContainer.SetActive(false);
		}
		if (BuffContainer != null)
		{
			BuffContainer.SetActive(false);
		}
	}

	protected void ResetType(bool showtip)
	{
		_IsShowTip = showtip;
		SetBuff();
	}

	protected void UpdateBuffInfo(BuffInfo info, int index)
	{
		DlgBuffCell dlgBuffCell = BuffGridView.GetCell(index) as DlgBuffCell;
		if (!(null == dlgBuffCell))
		{
			dlgBuffCell.SetInfo(info);
		}
	}

	protected void UpdateTipBuffInfo(BuffInfo info, int index)
	{
		DlgBuffScrollCell dlgBuffScrollCell = BuffTipScroll.GetCell(index) as DlgBuffScrollCell;
		if (!(null == dlgBuffScrollCell))
		{
			dlgBuffScrollCell.SetInfo(info);
		}
	}

	public void SetShowTip(bool show)
	{
		if (show)
		{
			_IsShowTip = true;
			_TipCounter = new UECounter();
			_TipCounter.period = 10u;
			_TipShowTime = UEEngineRoot.RealTime.RealTime;
			_TipCounter.Reset(true);
		}
		else
		{
			_IsShowTip = false;
			_TipCounter = null;
			_TipShowTime = 0f;
		}
		ResetType(_IsShowTip);
		if (BuffTipScroll != null)
		{
			BuffTipScroll.ScrollToTop();
		}
	}

	public override void Close()
	{
		base.Close();
		ClearInfo();
		_bufflist.Clear();
	}

	public void OnClickButtons(GameObject button)
	{
	}

	private void OnBuffCellCreate(DlgGridCell cell, int index)
	{
		SetBuff();
	}

	private void OnBuffCellSelect(DlgGridCell cell, int index)
	{
		SetShowTip(true);
	}

	private void OnDeBuffCellSelect(DlgGridCell cell, int index)
	{
		SetShowTip(true);
	}

	private void OnScrollCellCreate(DlgGridCell cell, int index)
	{
		SetBuff();
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		_bufflist = null;
	}
}
