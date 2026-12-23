using UnityEngine;

public class DlgPerFuseViewPort : Dlg3DViewPort
{
	public GameObject Parent;

	public GameObject RotateCollider;

	public GameObject EffectNode;

	private string effect_path;

	public override void OnInit()
	{
		base.OnInit();
		if (EffectNode != null)
		{
			UEMonoTools.SetChildIdentity(Parent.gameObject, EffectNode.gameObject);
		}
	}

	public void AddEffect(string effect)
	{
		if (effect != null && !effect.Equals(effect_path))
		{
			effect_path = effect;
			UEMonoTools.DestroyAllChildren(EffectNode, false);
			UEGlobal.AddUIEffect(effect_path, EffectNode.transform);
		}
	}

	public void DelectEffect()
	{
		UEMonoTools.DestroyAllChildren(EffectNode, false);
	}

	public void SetPosition(Vector3 localPostion)
	{
		if (EffectNode != null)
		{
			EffectNode.transform.localPosition = localPostion;
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		InitViewPort();
		AddEffect(effect_path);
	}

	public override void OnHide()
	{
		base.OnHide();
		DelectEffect();
	}

	public override void Close()
	{
		base.Close();
		DelectEffect();
		effect_path = null;
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		DelectEffect();
		effect_path = null;
	}
}
