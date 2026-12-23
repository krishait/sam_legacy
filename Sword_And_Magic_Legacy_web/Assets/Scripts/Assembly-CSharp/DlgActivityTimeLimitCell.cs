using System.Collections.Generic;
using UnityEngine;

public class DlgActivityTimeLimitCell : DlgGridCell
{
	public UILabel NameLabel;

	public UILabel DesLabel;

	public GameObject BtnRoot;

	public DlgButton ChackBtn;

	public DlgButton GetPrizeBtn;

	public GameObject StateRoot;

	public UILabel DoneLabel;

	public UILabel DoingLabel;

	public UITexture BackTexture;

	public UILabel OpenLvLabel;

	public DlgGridView PrizeGridview;

	private uint mTaskID;

	private string mPath;

	private uint mOpenLv;

	private List<uint> mPrizes;

	public void Init(int index, uint taskID, List<uint> prizes, string path, uint openLv)
	{
		mTaskID = taskID;
		mPath = path;
		mOpenLv = openLv;
		mPrizes = prizes;
		if (ChackBtn != null)
		{
			ChackBtn.SetOnClickCallback(OnClickChack);
		}
		if (GetPrizeBtn != null)
		{
			GetPrizeBtn.SetOnClickCallback(OnClickGetAward);
		}
		if (OpenLvLabel != null)
		{
			OpenLvLabel.text = string.Format("Lv\n{0}", openLv);
		}
		UEPlayer hostPlayer = UEGlobal.GetHostPlayer();
		UETaskMan taskMan = UEGlobal.GetTaskMan();
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (hostTaskMan == null || taskMan == null || hostPlayer == null)
		{
			return;
		}
		UETaskDef.UETask taskTempByID = UEGlobal.GetTaskMan().GetTaskTempByID(taskID);
		if (taskTempByID != null)
		{
			if (NameLabel != null)
			{
				NameLabel.text = taskMan.GetTaskNameStringByID(taskTempByID.taskName, taskID);
			}
			if (DesLabel != null)
			{
				DesLabel.text = taskMan.GetTaskDesc(taskID);
			}
			if (BackTexture != null)
			{
				UEGlobal.GetUIAsset(path, OnTextureLoaded);
			}
			UEHostTask.TaskState taskState = hostTaskMan.GetTaskState(taskID);
			UETaskDef.UETask taskTempByID2 = taskMan.GetTaskTempByID(taskID);
			if (taskState == UEHostTask.TaskState.OnSelf_CanGetPrize)
			{
				StateRoot.SetActive(false);
				BtnRoot.SetActive(true);
				GetPrizeBtn.gameObject.SetActive(true);
				ChackBtn.gameObject.SetActive(false);
			}
			else if (taskState == UEHostTask.TaskState.NotSelf_Acceptable || taskState == UEHostTask.TaskState.OnSelf_CannotGetPrize_CanTracing)
			{
				StateRoot.SetActive(false);
				BtnRoot.SetActive(true);
				GetPrizeBtn.gameObject.SetActive(false);
				ChackBtn.gameObject.SetActive(true);
			}
			else if (taskState == UEHostTask.TaskState.OnSelf_CannotGetPrize_Tracing)
			{
				StateRoot.SetActive(true);
				BtnRoot.SetActive(false);
				DoneLabel.gameObject.SetActive(false);
				DoingLabel.gameObject.SetActive(true);
			}
			else if (taskState == UEHostTask.TaskState.NotOnSelf_Unacceptable_Completed && taskTempByID2.maxFinishCount != 0)
			{
				StateRoot.SetActive(true);
				BtnRoot.SetActive(false);
				DoneLabel.gameObject.SetActive(true);
				DoingLabel.gameObject.SetActive(false);
			}
			else
			{
				StateRoot.SetActive(false);
				BtnRoot.SetActive(false);
				DoneLabel.gameObject.SetActive(false);
				DoingLabel.gameObject.SetActive(false);
			}
			if (PrizeGridview != null && mPrizes != null)
			{
				PrizeGridview.Init(mPrizes.Count, PrizeCellCreate, PrizeCellSelect);
				PrizeGridview.UpdateView();
			}
		}
	}

	private void PrizeCellCreate(DlgGridCell cell, int index)
	{
		DlgInventoryItem cellComponent = cell.GetCellComponent<DlgInventoryItem>(0);
		if (cellComponent != null)
		{
			cellComponent.SetItem(mPrizes[index]);
		}
	}

	private void PrizeCellSelect(DlgGridCell cell, int index)
	{
		UIUtility.ShowIvtrItemHover(mPrizes[index]);
	}

	public void OnClickChack()
	{
		UEHostTask.TrackTask(mTaskID);
	}

	public void OnClickGetAward()
	{
		UEC2SCmd.UEGSC2STaskNotify(1, mTaskID);
		DlgActivityTimeLimit dialog = UEGlobal.GetUIMan().GetDialog<DlgActivityTimeLimit>();
		if (dialog != null)
		{
			DlgPanel.CloseAll();
		}
	}

	private void OnTextureLoaded(string str, object obj)
	{
		if (obj == null)
		{
			return;
		}
		UEPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (!(BackTexture != null) || hostPlayer == null)
		{
			return;
		}
		BackTexture.mainTexture = obj as Texture;
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (hostTaskMan != null)
		{
			UEHostTask.TaskState taskState = hostTaskMan.GetTaskState(mTaskID);
			if (taskState == UEHostTask.TaskState.NotOnSelf_Unacceptable_NotCompleted || taskState == UEHostTask.TaskState.NotOnSelf_Unacceptable_Completed || hostPlayer.Level < mOpenLv)
			{
				BackTexture.SetGray(true);
			}
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (BackTexture != null)
		{
			BackTexture.mainTexture = null;
			UEUITools.ReleaseAsset(mPath, OnTextureLoaded);
		}
	}
}
