using UEEngine;
using UEPlayerDef;
using UnityEngine;

public class DlgMaidDemoPlayer : DlgDemoObject
{
	protected PLAYER_ACTION mDefaultAction;

	public UEMaid maid;

	public GameObject EffectRoot;

	public string EFFECT_PATH = "Effect&UI&Prefabs&UI_RenWuJiaoXiao";

	public int cameraFieldOfView = 11;

	public override void OnInit()
	{
		base.OnInit();
		DlgRoot.Instance.Camera3DViewport.fieldOfView = cameraFieldOfView;
	}

	public void Init(MaidInfo info)
	{
		UEMaidObjMan maidObjMan = UEGlobal.GetMaidObjMan();
		if (maidObjMan != null)
		{
			maid = maidObjMan.CreateDemoMaid(info);
			if (maid != null && maid.PlayerEntity != null)
			{
				Init(maid.PlayerEntity);
				maid.PlayerEntity.Visible = false;
			}
		}
		UEMonoTools.DestroyAllChildren(EffectRoot, false);
		if (EffectRoot != null)
		{
			UEGlobal.AddUIEffect(EFFECT_PATH, EffectRoot.transform);
		}
	}

	protected override bool IsObjectLoaded()
	{
		if (maid == null)
		{
			return false;
		}
		return maid.IsResReady(UEMODEL_TYPE.ENTITY) && maid.IsResReady(UEMODEL_TYPE.SKIN);
	}

	public override void Release()
	{
		maid.Release();
	}

	protected override GameObject GetGameObject()
	{
		return maid.ObjTransform.gameObject;
	}

	public void SetDefaultAction(PLAYER_ACTION action)
	{
		mDefaultAction = action;
	}

	protected override void PlayDefaultAction()
	{
		base.PlayDefaultAction();
		if (maid != null)
		{
			maid.PlayAction(mDefaultAction);
		}
	}

	protected override void Tick()
	{
		if (maid != null)
		{
			maid.Tick((uint)(Time.deltaTime * 1000f));
			if (IsObjectLoaded())
			{
				PlayDefaultAction();
			}
		}
		base.Tick();
	}

	public override void OnClose()
	{
		base.OnClose();
		DlgRoot.Instance.Reset3DViewCam();
	}
}
