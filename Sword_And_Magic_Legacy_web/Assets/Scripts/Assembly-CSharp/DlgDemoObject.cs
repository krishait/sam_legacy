using UEEngine;
using UnityEngine;

public class DlgDemoObject : Dlg3DViewPort
{
	public GameObject _parent;

	public GameObject _rotateCollider;

	protected Vector3 mOffset = Vector3.zero;

	protected UEActorEntity mEntity;

	protected bool mWaitForModelLoaded;

	protected bool mReleaseEntityOnClose = true;

	public void Init(UEActorEntity entity, bool releaseEntityOnClose = true)
	{
		mEntity = entity;
		mWaitForModelLoaded = true;
		mReleaseEntityOnClose = releaseEntityOnClose;
	}

	public override void OnClose()
	{
		if (mEntity != null)
		{
			if (mReleaseEntityOnClose)
			{
				Release();
			}
			else
			{
				mEntity.Visible = false;
				OnCacheEntity();
			}
		}
		base.OnClose();
	}

	protected virtual void OnCacheEntity()
	{
		mEntity.Parent = null;
	}

	protected override void Tick()
	{
		base.Tick();
		if (mEntity != null && mWaitForModelLoaded && IsObjectLoaded())
		{
			mWaitForModelLoaded = false;
			UEMonoTools.SetChildIdentity(_parent, GetGameObject(), false);
			GetGameObject().transform.localPosition += mOffset;
			mEntity.Visible = true;
			SetRotateOnDrag();
		}
	}

	protected virtual GameObject GetGameObject()
	{
		if (mEntity != null)
		{
			return mEntity.GameObject;
		}
		return null;
	}

	public void SetOffset(Vector3 offset)
	{
		mOffset = offset;
	}

	protected virtual bool IsObjectLoaded()
	{
		return false;
	}

	public void SetRotateOnDrag()
	{
		UEMonoTools.RemoveComponentsInChildren<MeshCollider>(base.transform.gameObject);
		if (_rotateCollider.GetComponent<BoxCollider>() == null)
		{
			UELogMan.LogError("_rotateCollider.GetComponent<BoxCollider>() == null");
		}
		if (_rotateCollider != null)
		{
			_rotateCollider.SetActive(true);
			SpinWithMouse orAddComponent = UEMonoTools.GetOrAddComponent<SpinWithMouse>(_rotateCollider);
			orAddComponent.target = GetGameObject().transform;
		}
	}

	public override void ResetLayer()
	{
		base.ResetLayer();
		if (_rotateCollider != null)
		{
			DlgRoot.SetViewByCamera(_rotateCollider.gameObject, DlgCamLayer.UI_2D);
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		PlayDefaultAction();
	}

	protected virtual void PlayDefaultAction()
	{
	}

	public void SetScale(float scale)
	{
		if (_parent != null && scale != 0f)
		{
			_parent.transform.localScale = Vector3.one * scale;
		}
	}

	public virtual void Release()
	{
		if (UEEngineRoot.Scene != null)
		{
			UEEngineRoot.Scene.DelEntity(mEntity);
		}
	}
}
