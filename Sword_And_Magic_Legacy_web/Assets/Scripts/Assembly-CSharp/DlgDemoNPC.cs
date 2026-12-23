using UEEngine;
using UENPCDef;
using UnityEngine;

public class DlgDemoNPC : DlgDemoObject
{
	protected NPC_ACTION mDefaultAction = NPC_ACTION.ACT_FIGHT_STAND;

	protected override bool IsObjectLoaded()
	{
		return mEntity != null && mEntity.IsLoaded();
	}

	public void SetServantId(int tid, float scale, float yOffset)
	{
		DATA_TYPE dt;
		SERVANT_CONFIG sERVANT_CONFIG = UEGlobal.GetDataMan().GetData((uint)tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as SERVANT_CONFIG;
		if (sERVANT_CONFIG != null)
		{
			SetScale(scale);
			SetOffset(new Vector3(0f, yOffset, 0f));
			LoadDemoNpc(sERVANT_CONFIG.model_path);
		}
	}

	public void LoadDemoNpc(uint modePath)
	{
		if (mEntity != null)
		{
			if (mEntity.PathName == UEGlobal.GetDataMan().GetPathByID(modePath))
			{
				return;
			}
			Release();
		}
		mEntity = UEEngineRoot.Scene.AddActor("DlgDemoNpc");
		mEntity.OnLoadResource = OnServantLoaded;
		mEntity.PathName = UEGlobal.GetDataMan().GetPathByID(modePath);
		mEntity.Load();
		mEntity.Visible = false;
		Init(mEntity);
	}

	protected virtual void OnServantLoaded(UEEntityMessageParam obj)
	{
		PlayAction(mDefaultAction);
	}

	public void SetDefaultAction(NPC_ACTION action)
	{
		mDefaultAction = action;
	}

	private void PlayAction(NPC_ACTION act, bool queue = false, bool restart = false, float clipsec = 0f, float speedratio = 1f)
	{
		if (mEntity == null)
		{
			return;
		}
		string nPCActionName = UEGlobal.GetActionNames().GetNPCActionName(act);
		if (!string.IsNullOrEmpty(nPCActionName))
		{
			if (!restart && mEntity.IsActionPlaying(nPCActionName))
			{
				mEntity.ResetActionAnimSpeed(nPCActionName, speedratio);
				return;
			}
			UEActionParam param = new UEActionParam(nPCActionName);
			param.playTime = 0;
			param.restart = restart;
			param.clipTime = clipsec;
			param.playSpeed = speedratio;
			UEObjectUtil.EntityPlayQueueAction(mEntity, param, queue);
		}
	}

	protected override void PlayDefaultAction()
	{
		base.PlayDefaultAction();
		PlayAction(mDefaultAction, false, true);
	}
}
