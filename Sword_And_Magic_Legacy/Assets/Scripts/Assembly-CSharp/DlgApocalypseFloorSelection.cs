using System.Collections.Generic;
using UnityEngine;

public class DlgApocalypseFloorSelection : DlgPanel
{
	public UILabel floorDescription_Label;

	public DlgScrollView floorSelections_View;

	public UISprite ticketItem_Sprite;

	public UILabel ticketInfo_Label;

	public DlgButton ticketQuickBuy_Btn;

	public DlgButton ticketItem_Btn;

	public int LockLayerDisplayNum = 5;

	public Color[] ColorSelections;

	public string texturePath1;

	public string texturePath2;

	public string texturePath3;

	public UITexture targettexture1;

	public UITexture targettexture2;

	public UITexture targettexture3;

	private UEHostApocalypseMaze _apocalypseMazeMan;

	private uint mRefreshPeroid = 500u;

	private UECounter mRefreshCounter = new UECounter();

	private int mPlayerPassFloor;

	private List<int> mChooseFloor;

	private int mLockLayerStartIndex;

	private UEHostApocalypseMaze mApocalypseMazeMan
	{
		get
		{
			if (_apocalypseMazeMan == null)
			{
				_apocalypseMazeMan = UEGlobal.GetApocalypseMazeMan();
			}
			return _apocalypseMazeMan;
		}
	}

	public override void OnInit()
	{
		base.OnInit();
		mPlayerPassFloor = 0;
		mChooseFloor = null;
		mRefreshCounter.period = mRefreshPeroid;
		mRefreshCounter.Reset();
		if (ticketItem_Btn != null)
		{
			ticketItem_Btn.SetOnClickCallback(OnTicketItemBtnClick);
		}
		if (ticketQuickBuy_Btn != null)
		{
			ticketQuickBuy_Btn.SetOnClickCallback(OnTicketQuickBuyBtnClick);
		}
		LoadTargetTexture();
		SetPanelEmpty();
	}

	public override void OnShow()
	{
		base.OnShow();
		RefreshTicketInfo();
		ShowFloorInfo();
	}

	protected override void Tick()
	{
		base.Tick();
		uint cnt = (uint)(Time.deltaTime * 1000f);
		if (mRefreshCounter.IncCounter(cnt))
		{
			mRefreshCounter.Reset();
			RefreshTicketInfo();
		}
	}

	private void SetPanelEmpty()
	{
		if (floorDescription_Label != null)
		{
			floorDescription_Label.text = string.Empty;
		}
		if (floorSelections_View != null)
		{
			floorSelections_View.Init(0, null);
			floorSelections_View.UpdateView();
		}
		if (ticketItem_Sprite != null)
		{
			ticketItem_Sprite.spriteName = string.Empty;
		}
		if (ticketInfo_Label != null)
		{
			ticketInfo_Label.text = string.Empty;
		}
	}

	public void ShowFloorInfo()
	{
		UEHostApocalypseMaze apocalypseMazeMan = UEGlobal.GetApocalypseMazeMan();
		if (apocalypseMazeMan != null)
		{
			mPlayerPassFloor = apocalypseMazeMan.GetHostPassMaxFloor();
			mChooseFloor = apocalypseMazeMan.GetCanGoFloors(LockLayerDisplayNum);
			if (mChooseFloor != null && mChooseFloor.Count > 0)
			{
				ShowFloors(mChooseFloor, mPlayerPassFloor, LockLayerDisplayNum);
			}
			else
			{
				SetPanelEmpty();
			}
		}
		else
		{
			SetPanelEmpty();
		}
	}

	public void ShowFloors(List<int> floors, int passFloor, int lockLayerNum = 0)
	{
		if (floors == null || floors.Count <= 0)
		{
			floorSelections_View.Init(0, null);
			floorSelections_View.UpdateView();
			return;
		}
		int count = floors.Count;
		if (count < lockLayerNum)
		{
			floorSelections_View.Init(0, null);
			floorSelections_View.UpdateView();
			return;
		}
		mPlayerPassFloor = passFloor;
		mChooseFloor = floors;
		if (lockLayerNum <= 0)
		{
			mLockLayerStartIndex = int.MaxValue;
		}
		else
		{
			mLockLayerStartIndex = count - lockLayerNum;
		}
		if (floorDescription_Label != null)
		{
			string text = string.Empty;
			if (mApocalypseMazeMan != null)
			{
				text = mApocalypseMazeMan.GetLayerName(mPlayerPassFloor, true);
			}
			if (mPlayerPassFloor >= 0)
			{
				floorDescription_Label.text = text;
			}
			else
			{
				floorDescription_Label.text = string.Empty;
			}
		}
		if (floorSelections_View != null)
		{
			if (mChooseFloor != null && mChooseFloor.Count > 0)
			{
				floorSelections_View.Init(mChooseFloor.Count, OnCreateFloorCell, OnSelectFloorCell);
				floorSelections_View.UpdateView();
			}
			else
			{
				floorSelections_View.Init(0, null);
				floorSelections_View.UpdateView();
			}
		}
	}

	private void OnCreateFloorCell(DlgGridCell cell, int index)
	{
		DlgApocalypseMazeFloorSelectionCell dlgApocalypseMazeFloorSelectionCell = cell as DlgApocalypseMazeFloorSelectionCell;
		if (dlgApocalypseMazeFloorSelectionCell != null && mChooseFloor != null && mChooseFloor.Count > index && index >= 0)
		{
			string floorName = string.Empty;
			if (mApocalypseMazeMan != null)
			{
				floorName = mApocalypseMazeMan.GetLayerName(mChooseFloor[index]);
			}
			if (index >= mLockLayerStartIndex)
			{
				dlgApocalypseMazeFloorSelectionCell.SetFloorNumber(floorName, true, ColorSelections);
			}
			else
			{
				dlgApocalypseMazeFloorSelectionCell.SetFloorNumber(floorName, false, ColorSelections);
			}
		}
	}

	private void OnSelectFloorCell(DlgGridCell cell, int index)
	{
		DlgApocalypseMazeFloorSelectionCell dlgApocalypseMazeFloorSelectionCell = cell as DlgApocalypseMazeFloorSelectionCell;
		if (dlgApocalypseMazeFloorSelectionCell != null && mChooseFloor != null && mChooseFloor.Count > index && index >= 0 && index < mLockLayerStartIndex)
		{
			UEHostApocalypseMaze apocalypseMazeMan = UEGlobal.GetApocalypseMazeMan();
			if (apocalypseMazeMan != null)
			{
				apocalypseMazeMan.SelectMazeLayer(mChooseFloor[index], true);
			}
		}
	}

	private void PopUpCall(DlgMsgBox.MB_BUTTON whichBtn, object info1, object info2, object info3)
	{
		if (whichBtn != DlgMsgBox.MB_BUTTON.OK)
		{
			return;
		}
		int num = (int)info1;
		if (num > 0)
		{
			UEHostApocalypseMaze apocalypseMazeMan = UEGlobal.GetApocalypseMazeMan();
			if (apocalypseMazeMan != null)
			{
				apocalypseMazeMan.SelectMazeLayer(num, true);
			}
		}
	}

	public void RefreshTicketInfo()
	{
		if (mApocalypseMazeMan != null)
		{
			APOCALYPSE_MAZE_CONFIG apocalypseMazeConfig = UEDataUtil.GetApocalypseMazeConfig();
			if (apocalypseMazeConfig == null)
			{
				return;
			}
			UEIvtrItem ivrtInfo = UEDataUtil.GetIvrtInfo(apocalypseMazeConfig.cost_item_id);
			int num = 0;
			UEHostPackSet hostPackSet = UEGlobal.GetHostPackSet();
			if (hostPackSet != null)
			{
				num = hostPackSet.GetItemNum(apocalypseMazeConfig.cost_item_id);
			}
			if (num <= 0)
			{
				if (ticketQuickBuy_Btn != null)
				{
					ticketQuickBuy_Btn.Show(true);
				}
			}
			else if (ticketQuickBuy_Btn != null)
			{
				ticketQuickBuy_Btn.Show(false);
			}
			if (ticketItem_Sprite != null && ivrtInfo != null)
			{
				UEUITools.SetSpriteName(ticketItem_Sprite, ivrtInfo.GetIconName());
			}
			if (ticketInfo_Label != null)
			{
				ticketInfo_Label.text = string.Format(UEGlobal.GetString("APOCAL_COST_ITEM_TEXT"), num);
			}
		}
		else
		{
			if (ticketItem_Sprite != null)
			{
				ticketItem_Sprite.spriteName = string.Empty;
			}
			if (ticketInfo_Label != null)
			{
				ticketInfo_Label.text = string.Empty;
			}
		}
	}

	private void OnTicketQuickBuyBtnClick()
	{
		if (mApocalypseMazeMan != null)
		{
			mApocalypseMazeMan.BuyTicket(true);
		}
	}

	private void OnTicketItemBtnClick()
	{
		if (mApocalypseMazeMan != null)
		{
			APOCALYPSE_MAZE_CONFIG apocalypseMazeConfig = UEDataUtil.GetApocalypseMazeConfig();
			if (apocalypseMazeConfig != null)
			{
				UIUtility.ShowIvtrItemHover(apocalypseMazeConfig.cost_item_id);
			}
		}
	}

	public void LoadTargetTexture()
	{
		if (!string.IsNullOrEmpty(texturePath1))
		{
			UEGlobal.GetUIAsset(texturePath1, OnTexture1Loaded);
		}
		if (!string.IsNullOrEmpty(texturePath2))
		{
			UEGlobal.GetUIAsset(texturePath2, OnTexture2Loaded);
		}
		if (!string.IsNullOrEmpty(texturePath3))
		{
			UEGlobal.GetUIAsset(texturePath3, OnTexture3Loaded);
		}
	}

	private void OnTexture1Loaded(string str, object obj)
	{
		Texture texture = obj as Texture;
		if (targettexture1 != null && texture != null)
		{
			targettexture1.mainTexture = texture;
			targettexture1.RemoveFromPanel();
			targettexture1.MarkAsChanged();
		}
	}

	private void OnTexture1Loaded2(string str, object obj)
	{
		Texture texture = obj as Texture;
		if (targettexture1 != null && texture != null)
		{
			targettexture1.mainTexture = texture;
		}
	}

	private void OnTexture2Loaded(string str, object obj)
	{
		Texture texture = obj as Texture;
		if (targettexture2 != null && texture != null)
		{
			targettexture2.mainTexture = texture;
			targettexture2.RemoveFromPanel();
			targettexture2.MarkAsChanged();
		}
	}

	private void OnTexture2Loaded2(string str, object obj)
	{
		Texture texture = obj as Texture;
		if (targettexture2 != null && texture != null)
		{
			targettexture2.mainTexture = texture;
		}
	}

	private void OnTexture3Loaded(string str, object obj)
	{
		Texture texture = obj as Texture;
		if (targettexture3 != null && texture != null)
		{
			targettexture3.mainTexture = texture;
			targettexture3.RemoveFromPanel();
			targettexture3.MarkAsChanged();
		}
	}

	private void OnTexture3Loaded2(string str, object obj)
	{
		Texture texture = obj as Texture;
		if (targettexture3 != null && texture != null)
		{
			targettexture3.mainTexture = texture;
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (targettexture1 != null)
		{
			targettexture1.mainTexture = null;
		}
		if (!string.IsNullOrEmpty(texturePath1))
		{
			UEUITools.ReleaseAsset(texturePath1, OnTexture1Loaded2);
		}
		if (targettexture2 != null)
		{
			targettexture2.mainTexture = null;
		}
		if (!string.IsNullOrEmpty(texturePath2))
		{
			UEUITools.ReleaseAsset(texturePath2, OnTexture2Loaded2);
		}
		if (targettexture3 != null)
		{
			targettexture3.mainTexture = null;
		}
		if (!string.IsNullOrEmpty(texturePath3))
		{
			UEUITools.ReleaseAsset(texturePath3, OnTexture3Loaded2);
		}
	}
}
