using System.Collections.Generic;
using UnityEngine;

public class DlgApocalypseMaze : DlgPanel
{
	private enum MoveGridEnum
	{
		Center = 0,
		Left = 1,
		Top = 2,
		Right = 3,
		Down = 4,
		Count = 5
	}

	public UILabel playerLife_Label;

	public UILabel playerMazeMoney_Label;

	public UISlider playerLife_Slider;

	public UISprite ticketItem_Sprite;

	public UILabel ticketInfo_Label;

	public DlgButton ticketQuickBuy_Btn;

	public DlgButton ticketItem_Btn;

	public DlgScrollView buffInfo_View;

	public GameObject buffInfo_Empty;

	public DlgGridView apocalypseMaze_GridView;

	public UIWidget playerMove_Node;

	public UISprite[] playerMove_Icons;

	public DlgScrollView awardItem_View;

	public DlgButton floors_Btn;

	public UILabel floor_Label;

	public DlgButton awardPanel_Btn;

	public DlgButton description_Btn;

	public TweenPosition TweenPos;

	public int moveIconTweenGroup1 = 5;

	private UEHostApocalypseMaze mApocalypseMazeMan;

	private UEHostApocalypseMaze.MazeFloorInfo mCurFloorInfo;

	private UEHostApocalypseMaze.GridMoveInfo[] mMoveGridInfos;

	private UEHostApocalypseMaze.MazeBuffInfo[] mPlayerBuffInfos;

	private List<UEIvtrItem> mAwardItems;

	private uint mRefreshPeroid = 500u;

	private UECounter mRefreshCounter = new UECounter();

	private bool mIsPlayAni;

	private int mTargetIndex;

	private Vector3 mTargetPosition;

	public override void OnInit()
	{
		base.OnInit();
		InitDataAndUI();
	}

	public override void OnShow()
	{
		base.OnShow();
		CheckMazeState();
	}

	protected override void Tick()
	{
		base.Tick();
		uint cnt = (uint)(Time.deltaTime * 1000f);
		if (mRefreshCounter.IncCounter(cnt))
		{
			mRefreshCounter.Reset();
			RefreshTicketInfo();
			RefreshPlayerInfo();
		}
	}

	public void InitDataAndUI()
	{
		InitData();
		InitBtnsAndUI();
		ResetMoveNodeAni();
	}

	private void InitData()
	{
		mApocalypseMazeMan = UEGlobal.GetApocalypseMazeMan();
		mRefreshCounter.period = mRefreshPeroid;
		mRefreshCounter.Reset();
	}

	private void InitBtnsAndUI()
	{
		if (playerLife_Label != null)
		{
			playerLife_Label.text = string.Empty;
		}
		if (playerMazeMoney_Label != null)
		{
			playerMazeMoney_Label.text = string.Empty;
		}
		if (ticketItem_Sprite != null)
		{
			ticketItem_Sprite.spriteName = string.Empty;
		}
		if (ticketInfo_Label != null)
		{
			ticketInfo_Label.text = string.Empty;
		}
		if (ticketItem_Btn != null)
		{
			ticketItem_Btn.SetOnClickCallback(OnTicketItemBtnClick);
		}
		if (ticketQuickBuy_Btn != null)
		{
			ticketQuickBuy_Btn.SetOnClickCallback(OnTicketQuickBuyBtnClick);
		}
		if (buffInfo_View != null)
		{
			buffInfo_View.Init(0, null);
			buffInfo_View.UpdateView();
		}
		if (buffInfo_Empty != null)
		{
			buffInfo_Empty.gameObject.SetActive(false);
		}
		if (apocalypseMaze_GridView != null)
		{
			apocalypseMaze_GridView.Init(0, null);
			apocalypseMaze_GridView.UpdateView();
		}
		if (playerMove_Node != null)
		{
			playerMove_Node.gameObject.SetActive(false);
		}
		if (mApocalypseMazeMan != null)
		{
			if (playerMove_Icons != null)
			{
				for (int i = 0; i < playerMove_Icons.Length; i++)
				{
					if (playerMove_Icons[i] != null)
					{
						if (i == 0)
						{
							UEUITools.SetSpriteName(playerMove_Icons[i], mApocalypseMazeMan.GetHostSelfIconPath());
						}
						else
						{
							UEUITools.SetSpriteName(playerMove_Icons[i], mApocalypseMazeMan.GetMoveMarkIconPath());
						}
					}
				}
			}
		}
		else
		{
			for (int j = 0; j < playerMove_Icons.Length; j++)
			{
				if (playerMove_Icons[j] != null)
				{
					playerMove_Icons[j].spriteName = string.Empty;
				}
			}
		}
		if (awardItem_View != null)
		{
			awardItem_View.Init(0, null);
			awardItem_View.UpdateView();
		}
		if (floors_Btn != null)
		{
			floors_Btn.SetOnClickCallback(OnFloorsBtnClick);
		}
		if (floor_Label != null)
		{
			floor_Label.text = string.Empty;
		}
		if (awardPanel_Btn != null)
		{
			awardPanel_Btn.SetOnClickCallback(OnAwardBtnClick);
		}
		if (description_Btn != null)
		{
			description_Btn.SetOnClickCallback(OnDescriptionBtnClick);
		}
	}

	public void SetPanelEmpty()
	{
		if (playerLife_Label != null)
		{
			playerLife_Label.text = string.Empty;
		}
		if (playerMazeMoney_Label != null)
		{
			playerMazeMoney_Label.text = string.Empty;
		}
		if (playerLife_Slider != null)
		{
			playerLife_Slider.value = 0f;
		}
		if (ticketItem_Sprite != null)
		{
			ticketItem_Sprite.spriteName = string.Empty;
		}
		if (ticketInfo_Label != null)
		{
			ticketInfo_Label.text = string.Empty;
		}
		if (buffInfo_View != null)
		{
			buffInfo_View.Init(0, null);
			buffInfo_View.UpdateView();
		}
		if (apocalypseMaze_GridView != null)
		{
			apocalypseMaze_GridView.Init(0, null);
			apocalypseMaze_GridView.UpdateView();
		}
		if (playerMove_Node != null)
		{
			playerMove_Node.gameObject.SetActive(false);
		}
		if (mApocalypseMazeMan != null)
		{
			if (playerMove_Icons != null)
			{
				for (int i = 0; i < playerMove_Icons.Length; i++)
				{
					if (playerMove_Icons[i] != null)
					{
						if (i == 0)
						{
							UEUITools.SetSpriteName(playerMove_Icons[i], mApocalypseMazeMan.GetHostSelfIconPath());
						}
						else
						{
							UEUITools.SetSpriteName(playerMove_Icons[i], mApocalypseMazeMan.GetMoveMarkIconPath());
						}
					}
				}
			}
		}
		else
		{
			for (int j = 0; j < playerMove_Icons.Length; j++)
			{
				if (playerMove_Icons[j] != null)
				{
					playerMove_Icons[j].spriteName = string.Empty;
				}
			}
		}
		if (awardItem_View != null)
		{
			awardItem_View.Init(0, null);
			awardItem_View.UpdateView();
		}
		if (floor_Label != null)
		{
			floor_Label.text = string.Empty;
		}
	}

	private void ResetMoveNodeAni()
	{
		mIsPlayAni = false;
		UEUITools.ResetTween(this, moveIconTweenGroup1, true);
		if (TweenPos != null)
		{
			TweenPos.enabled = false;
		}
	}

	public void CheckMazeState()
	{
		if (mApocalypseMazeMan == null)
		{
			mApocalypseMazeMan = UEGlobal.GetApocalypseMazeMan();
		}
		if (mApocalypseMazeMan != null)
		{
			if (mApocalypseMazeMan.IsNeedToSelectLayer())
			{
				mApocalypseMazeMan.ChooseLayer();
				Close();
			}
			else
			{
				RefreshPanel();
			}
		}
	}

	public void RefreshPanel()
	{
		ResetMoveNodeAni();
		if (mApocalypseMazeMan != null)
		{
			mCurFloorInfo = mApocalypseMazeMan.curFloorInfo;
			if (mCurFloorInfo != null)
			{
				RefreshMaze();
				RefreshPlayerInfo();
				RefreshTicketInfo();
				RefreshBuffInfo();
				RefreshAwardInfo();
				RefreshFloorInfo();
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

	private void RefreshMaze()
	{
		if (mCurFloorInfo != null)
		{
			if (apocalypseMaze_GridView != null)
			{
				apocalypseMaze_GridView.Init(mCurFloorInfo.gridInfos.Count, OnCreateMazeCell, OnSelectMazeCell);
				apocalypseMaze_GridView.UpdateView();
			}
			UpdatePlayerMoveIcons(mCurFloorInfo.curGridIndex);
		}
	}

	private void OnCreateMazeCell(DlgGridCell cell, int index)
	{
		DlgApocalypseMazeCell dlgApocalypseMazeCell = cell as DlgApocalypseMazeCell;
		if (dlgApocalypseMazeCell != null && mCurFloorInfo != null && mCurFloorInfo.gridInfos.Count > index && index >= 0)
		{
			dlgApocalypseMazeCell.SetMazeGridInfo(index);
		}
	}

	private void OnSelectMazeCell(DlgGridCell cell, int index)
	{
		if (mIsPlayAni)
		{
			return;
		}
		DlgApocalypseMazeCell dlgApocalypseMazeCell = cell as DlgApocalypseMazeCell;
		if (!(apocalypseMaze_GridView != null) || !(dlgApocalypseMazeCell != null) || mCurFloorInfo == null || mCurFloorInfo.gridInfos.Count <= index || index < 0 || mCurFloorInfo.gridInfos[index] == null)
		{
			return;
		}
		UEHostApocalypseMaze.MazeGridInfo mazeGridInfo = mCurFloorInfo.gridInfos[index];
		if (mApocalypseMazeMan != null && mazeGridInfo != null && mCurFloorInfo != null && mApocalypseMazeMan.IsPositionCanMove(index) && mCurFloorInfo.curGridIndex != index)
		{
			if (mazeGridInfo.isPass)
			{
				MoveHostPosition(mCurFloorInfo.curGridIndex, index);
			}
			else if (mApocalypseMazeMan != null)
			{
				mApocalypseMazeMan.EnterGrid(index, true);
			}
		}
	}

	public void UpdatePlayerMoveIcons(int positionIndex)
	{
		if (playerMove_Node == null || playerMove_Node.gameObject == null || playerMove_Node.transform == null)
		{
			return;
		}
		if (!playerMove_Node.gameObject.activeSelf)
		{
			playerMove_Node.gameObject.SetActive(true);
		}
		if (apocalypseMaze_GridView != null)
		{
			DlgGridCell cell = apocalypseMaze_GridView.GetCell(positionIndex);
			if (cell != null)
			{
				playerMove_Node.transform.position = cell.transform.position;
			}
		}
		if (mApocalypseMazeMan == null || positionIndex < 0 || playerMove_Icons == null)
		{
			return;
		}
		mMoveGridInfos = mApocalypseMazeMan.GetMoveGridInfos(positionIndex);
		if (mMoveGridInfos == null || mMoveGridInfos.Length < 5)
		{
			return;
		}
		for (int i = 1; i < mMoveGridInfos.Length; i++)
		{
			if (playerMove_Icons.Length <= i || !(playerMove_Icons[i] != null))
			{
				continue;
			}
			if (mMoveGridInfos[i] != null)
			{
				if (playerMove_Icons[i].gameObject != null && playerMove_Icons[i].gameObject.activeSelf != mMoveGridInfos[i].isPositionValid)
				{
					playerMove_Icons[i].gameObject.SetActive(mMoveGridInfos[i].isPositionValid);
				}
			}
			else if (playerMove_Icons[i].gameObject != null && playerMove_Icons[i].gameObject.activeSelf)
			{
				playerMove_Icons[i].gameObject.SetActive(false);
			}
		}
	}

	private void MoveHostPosition(int startPosition, int endPosition)
	{
		if (playerMove_Icons == null || !(playerMove_Node != null) || mApocalypseMazeMan == null || !(apocalypseMaze_GridView != null) || !mApocalypseMazeMan.IsPositionCanMove(endPosition))
		{
			return;
		}
		DlgGridCell cell = apocalypseMaze_GridView.GetCell(endPosition);
		if (cell == null)
		{
			return;
		}
		ResetMoveNodeAni();
		mTargetPosition = cell.transform.position;
		mTargetIndex = endPosition;
		mIsPlayAni = true;
		for (int i = 0; i < playerMove_Icons.Length; i++)
		{
			if (i != 0)
			{
				playerMove_Icons[i].gameObject.SetActive(false);
			}
			else
			{
				playerMove_Icons[i].gameObject.SetActive(true);
			}
		}
		if (TweenPos != null)
		{
			TweenPos.from = playerMove_Node.transform.position;
			TweenPos.to = mTargetPosition;
			TweenPos.worldSpace = true;
			TweenPos.ForceResetToBeginning(true);
			TweenPos.PlayForward();
		}
		UEUITools.PlayTween(this, moveIconTweenGroup1, true, "TweenGroup2Finish");
	}

	private void TweenGroup1Finish()
	{
	}

	private void TweenGroup2Finish()
	{
		UpdatePlayerMoveIcons(mTargetIndex);
		ResetMoveNodeAni();
		if (mApocalypseMazeMan != null)
		{
			mApocalypseMazeMan.MovePosition(mTargetIndex);
		}
		if (TweenPos != null)
		{
			TweenPos.enabled = false;
		}
	}

	public void RefreshPlayerInfo()
	{
		if (mApocalypseMazeMan != null)
		{
			long num = 0L;
			long num2 = 0L;
			if (mApocalypseMazeMan.curFloorInfo != null)
			{
				num2 = mApocalypseMazeMan.curFloorInfo.curPlayerHp;
			}
			UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
			if (playerLife_Label != null)
			{
				if (hostPlayer != null)
				{
					num = hostPlayer.MaxHP;
				}
				playerLife_Label.text = string.Format(UEGlobal.GetString("APOCAL_PLAYER_LIFE"), num2);
			}
			if (playerMazeMoney_Label != null)
			{
				int hostMazeMoney = mApocalypseMazeMan.GetHostMazeMoney();
				if (hostMazeMoney >= 0)
				{
					playerMazeMoney_Label.text = hostMazeMoney.ToString();
				}
				else
				{
					playerMazeMoney_Label.text = 0.ToString();
				}
			}
			if (playerLife_Slider != null)
			{
				float value = ((num <= 0 || num2 < 0) ? 0f : ((float)num2 / (float)num));
				value = Mathf.Clamp01(value);
				playerLife_Slider.value = value;
			}
		}
		else
		{
			if (playerLife_Label != null)
			{
				playerLife_Label.text = string.Empty;
			}
			if (playerMazeMoney_Label != null)
			{
				playerMazeMoney_Label.text = string.Empty;
			}
			if (playerLife_Slider != null)
			{
				playerLife_Slider.value = 0f;
			}
		}
	}

	public void RefreshAwardInfo()
	{
		if (mApocalypseMazeMan != null)
		{
			mAwardItems = mApocalypseMazeMan.GetCurFloorAwardItem();
			if (mAwardItems != null && mAwardItems.Count > 0)
			{
				if (awardItem_View != null)
				{
					awardItem_View.Init(mAwardItems.Count, CreateAwardItemCell, SelectAwardItemCell);
					awardItem_View.UpdateView();
				}
			}
			else if (awardItem_View != null)
			{
				awardItem_View.Init(0, null);
				awardItem_View.UpdateView();
			}
		}
		else if (awardItem_View != null)
		{
			awardItem_View.Init(0, null);
			awardItem_View.UpdateView();
		}
	}

	private void CreateAwardItemCell(DlgGridCell cell, int index)
	{
		if (cell != null)
		{
			DlgInventoryItem component = cell.GetComponent<DlgInventoryItem>();
			if (component != null && mAwardItems != null && mAwardItems.Count > index && index >= 0 && mAwardItems[index] != null)
			{
				component.SetItem(mAwardItems[index], 1);
			}
		}
	}

	private void SelectAwardItemCell(DlgGridCell cell, int index)
	{
		DlgInventoryItem component = cell.GetComponent<DlgInventoryItem>();
		if (component != null && mAwardItems != null && mAwardItems.Count > index && index >= 0 && mAwardItems[index] != null)
		{
			UIUtility.ShowIvtrItemHover(mAwardItems[index]);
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

	public void RefreshFloorInfo()
	{
		if (floor_Label != null)
		{
			if (mApocalypseMazeMan != null && mApocalypseMazeMan.curFloorInfo != null && mApocalypseMazeMan.curFloorInfo.curFloor >= 0)
			{
				floor_Label.text = mApocalypseMazeMan.GetLayerName(mApocalypseMazeMan.curFloorInfo.curFloor, true);
			}
			else
			{
				floor_Label.text = string.Empty;
			}
		}
	}

	public void RefreshBuffInfo()
	{
		if (mApocalypseMazeMan != null && mApocalypseMazeMan.curFloorInfo != null)
		{
			if (buffInfo_View != null && buffInfo_Empty != null)
			{
				mPlayerBuffInfos = mApocalypseMazeMan.GetHostMazeBuffInfo();
				if (mPlayerBuffInfos != null && mPlayerBuffInfos.Length > 0)
				{
					buffInfo_View.Init(mPlayerBuffInfos.Length, OnCreateBuffInfoCell, OnSelectBuffInfoCell);
					buffInfo_View.UpdateView();
					buffInfo_Empty.gameObject.SetActive(false);
				}
				else
				{
					buffInfo_View.Init(0, null);
					buffInfo_View.UpdateView();
					buffInfo_Empty.gameObject.SetActive(true);
				}
			}
		}
		else
		{
			if (buffInfo_View != null)
			{
				buffInfo_View.Init(0, null);
				buffInfo_View.UpdateView();
			}
			if (buffInfo_Empty != null)
			{
				buffInfo_Empty.gameObject.SetActive(true);
			}
		}
	}

	private void OnCreateBuffInfoCell(DlgGridCell cell, int index)
	{
		DlgApocalypseMazePlayerBuffCell dlgApocalypseMazePlayerBuffCell = cell as DlgApocalypseMazePlayerBuffCell;
		if (dlgApocalypseMazePlayerBuffCell != null && mPlayerBuffInfos != null && mPlayerBuffInfos.Length > index && index >= 0)
		{
			dlgApocalypseMazePlayerBuffCell.SetBuffInfo(mPlayerBuffInfos[index]);
		}
	}

	public void OnSelectBuffInfoCell(DlgGridCell cell, int index)
	{
	}

	private void OnFloorsBtnClick()
	{
		UIManager.Instance.OpenDialog<DlgApocalypseFloorSelection>();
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

	private void OnAwardBtnClick()
	{
		UIManager.Instance.OpenDialog<DlgApocalypseAwardHelp>();
	}

	private void OnDescriptionBtnClick()
	{
		UIManager.Instance.OpenDialog<DlgApocalypseHelp>();
	}
}
