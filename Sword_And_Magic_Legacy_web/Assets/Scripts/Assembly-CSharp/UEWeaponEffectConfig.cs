using System.Reflection;
using UEEngine;
using UnityEngine;

[Obfuscation(Exclude = true)]
public class UEWeaponEffectConfig : MonoBehaviour
{
	[SerializeField]
	public string EffectPath;

	private GameObject mCCObj;

	private bool mDestroy;

	private void Start()
	{
		if (!string.IsNullOrEmpty(EffectPath))
		{
			UEEngineRoot.ResMgr.GetAsset(EffectPath, OnLoadEffect);
		}
	}

	private void OnDestroy()
	{
		mDestroy = true;
		if (!(null == mCCObj))
		{
			Object.Destroy(mCCObj);
			if (UEEngineRoot.ResMgr != null && !UEEngineRoot.ResMgr.ReleaseAssetCallback(EffectPath, OnLoadEffect))
			{
				UEEngineRoot.ResMgr.ReleaseAsset(EffectPath);
			}
		}
	}

	private void OnLoadEffect(string name, object obj)
	{
		if (mDestroy)
		{
			return;
		}
		GameObject gameObject = obj as GameObject;
		if (null == gameObject)
		{
			UEEngineRoot.ResMgr.ReleaseAsset(EffectPath);
			return;
		}
		mCCObj = Object.Instantiate(gameObject);
		if (null == mCCObj)
		{
			UEEngineRoot.ResMgr.ReleaseAsset(EffectPath);
			return;
		}
		// Claude: weapon effects were the one path that skipped the shader fix-up (magenta particles in the editor).
		UEGameObjectUtil.FixObjectShaders(mCCObj);
		UEGameObjectUtil.SetLayer(mCCObj, 9);
		mCCObj.transform.parent = base.gameObject.transform;
		mCCObj.transform.localPosition = Vector3.zero;
		mCCObj.transform.localRotation = Quaternion.identity;
	}
}
