using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class DlgElsePlayerBuff : DlgChild
{
	public delegate void BackButtonDelegate(bool back);

	public const int MAX_BUFF_COUNT = 5;

	private bool _IsShowTip;

	private UECounter _TipCounter;

	private float _TipShowTime;

	public GameObject BuffContainer;

	public GameObject TipContainer;

	public DlgGridView BuffGridView;

	public DlgScrollView BuffTipScroll;

	private List<DlgBuffCell> _BuffCells = new List<DlgBuffCell>();

	private List<DlgBuffScrollCell> _SrollList = new List<DlgBuffScrollCell>();

	private List<BuffInfo> _bufflist = new List<BuffInfo>();

	public override void OnInit()
	{
		base.OnInit();
		_BuffCells.Clear();
		BuffGridView.Init(5, OnBuffCellCreate, OnBuffCellSelect);
		BuffGridView.UpdateView();
		BuffTipScroll.Init(5, OnScrollCellCreate);
		BuffTipScroll.UpdateView();
		SetBuffInfo(null);
	}

	protected override void Tick()
	{
		base.Tick();
		if (_IsShowTip && _TipCounter != null && UEEngineRoot.RealTime.RealTime - _TipShowTime > (float)_TipCounter.period)
		{
			SetShowTip(false);
		}
	}

	public void SetBuffInfo(List<BuffInfo> bufflist)
	{
		GetShowBuff(bufflist);
		SetBuff();
	}

	protected void GetShowBuff(List<BuffInfo> bufflist)
	{
		_bufflist.Clear();
		if (bufflist == null)
		{
			return;
		}
		for (int i = 0; i < bufflist.Count; i++)
		{
			if (bufflist[i].CanBuffDisplay())
			{
				_bufflist.Add(bufflist[i]);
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
		if (_bufflist.Count > 0)
		{
			BuffContainer.SetActive(true);
		}
		for (int i = 0; i < 5; i++)
		{
			if (i < _bufflist.Count)
			{
				UpdateBuffInfo(_bufflist[i], i);
			}
			else
			{
				UpdateBuffInfo(null, i);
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
		for (int i = 0; i < 5; i++)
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
		TipContainer.SetActive(false);
		BuffContainer.SetActive(false);
	}

	protected void ResetType(bool showtip)
	{
		_IsShowTip = showtip;
		SetBuff();
	}

	public void SetShow(bool show)
	{
		base.gameObject.SetActive(show);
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
			_TipShowTime = UEEngineRoot.RealTime.RealTime;
			_TipCounter = new UECounter();
			_TipCounter.period = 10u;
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
		_bufflist = null;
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
		_BuffCells = null;
		_SrollList = null;
		_bufflist = null;
	}
}
