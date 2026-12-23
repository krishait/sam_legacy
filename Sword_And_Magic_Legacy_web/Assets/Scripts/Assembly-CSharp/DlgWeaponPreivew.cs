using UEEngine;
using UnityEngine;

public class DlgWeaponPreivew : Dlg3DViewPort
{
	public GameObject _rotateCollider;

	public Transform _modelRoot_single;

	public Transform _modelRoot_Dancer;

	public Transform _modelDoubleRoot;

	public Transform _modelRoot_left;

	public Transform _modelRoot_right;

	private GameObject _weapon1;

	private GameObject _weapon2;

	private uint _weaponTid;

	private uint mHorcruxId;

	private int _effectLV;

	private UEEffect _weaponEnhanceEffect1;

	private UEEffect _weaponEnhanceEffect2;

	private Texture _weaponEffectTexL;

	private Texture _weaponEffectTexR;

	private Texture _weaponDistortTexL;

	private Texture _weaponDistortTexR;

	private string _weaponEffectTexResNameL = string.Empty;

	private string _weaponEffectTexResNameR = string.Empty;

	private string _weaponDistortTexResNameL = string.Empty;

	private string _weaponDistortTexResNameR = string.Empty;

	private string _weaponResPathL = string.Empty;

	private string _weaponResPathR = string.Empty;

	private UEWeaponEnhanceConf.WeaponEnhanceSetting _settingData;

	private bool _waitForLoadEffect;

	private int profession;

	// Claude: extra vertical offset (world units) of the shown model, used for Animus previews whose
	// aura model has its origin at the feet
	private float _modelYOffset;

	private int gender;

	public override void OnInit()
	{
		base.OnInit();
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			profession = hostPlayer.Profession;
			gender = hostPlayer.Gender;
			SetRotateOnDrag();
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		InitViewPort();
		DlgRoot.Instance.Camera3DViewport.cullingMask = 513 | (1 << 18);
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		DlgRoot.Instance.Reset3DViewCam();
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	protected override void Tick()
	{
		base.Tick();
		if (!_waitForLoadEffect || !IsWeaponEnhanceTexResReady())
		{
			return;
		}
		if (!UEPlayerUtil.DoHaveDoubleWeapon(profession) && _weapon1 != null)
		{
			if (_settingData != null)
			{
				UEPlayerUtil.HandelWeaponEnhanceData(_weapon1, profession, _weaponEffectTexR, _weaponDistortTexR, _settingData.RightWeapon, _effectLV, ref _weaponEnhanceEffect1, ref _weaponEnhanceEffect2);
				_waitForLoadEffect = false;
			}
		}
		else if (UEPlayerUtil.DoHaveDoubleWeapon(profession) && _weapon1 != null && _weapon2 != null && _settingData != null)
		{
			UEPlayerUtil.HandelWeaponEnhanceData(_weapon1, profession, _weaponEffectTexR, _weaponDistortTexR, _settingData.RightWeapon, _effectLV, ref _weaponEnhanceEffect1, ref _weaponEnhanceEffect2);
			UEPlayerUtil.HandelWeaponEnhanceData(_weapon2, profession, _weaponEffectTexL, _weaponDistortTexL, _settingData.LeftWeapon, _effectLV, ref _weaponEnhanceEffect2, ref _weaponEnhanceEffect1);
			_waitForLoadEffect = false;
		}
	}

	public void SetProfession(int prof)
	{
		profession = prof;
	}

	public void SetGender(int gender)
	{
		this.gender = gender;
	}

	public void SetModelYOffset(float yOffset)
	{
		if (_modelYOffset == yOffset)
		{
			return;
		}
		_modelYOffset = yOffset;
		if (_weapon1 != null && _weapon1.transform.parent != null)
		{
			SetWeaponObj(_weapon1, _weapon1.transform.parent);
		}
		if (_weapon2 != null && _weapon2.transform.parent != null)
		{
			SetWeaponObj(_weapon2, _weapon2.transform.parent);
		}
	}

	public void RefreshUIByWeapon(uint weaponTid, int lv)
	{
		if (_weaponTid != weaponTid)
		{
			ShowEffect(0);
			mHorcruxId = 0u;
			ShowWeapon(weaponTid);
		}
		ShowEffect(lv);
	}

	public void RefreshUIByHorcrux(uint horcruxId, int lv)
	{
		if (mHorcruxId != horcruxId)
		{
			ShowEffect(0);
			mHorcruxId = horcruxId;
			_weaponTid = 0u;
			string modelpahtL = string.Empty;
			string modelpathR = string.Empty;
			UEHostHorcrux hostHorcruxMan = UEGlobal.GetHostHorcruxMan();
			if (hostHorcruxMan != null)
			{
				hostHorcruxMan.GetHostModelPath(mHorcruxId, ref modelpahtL, ref modelpathR);
			}
			if (!UEPlayerUtil.DoHaveDoubleWeapon(profession))
			{
				modelpahtL = string.Empty;
			}
			SetWeaponModelPath(modelpahtL, modelpathR);
		}
		ShowEffect(lv);
	}

	private void ShowWeapon(uint weaponTid)
	{
		if (_weaponTid == weaponTid)
		{
			return;
		}
		_weaponTid = weaponTid;
		EQUIPMENT_ESSENCE equipEssence = UEDataUtil.GetEquipEssence(_weaponTid);
		if (equipEssence != null)
		{
			uint idpath = ((gender != 0) ? equipEssence.file_model_female : equipEssence.file_model_male);
			string pathByID = UEGlobal.GetDataMan().GetPathByID(idpath);
			string modelPathL = string.Empty;
			if (UEPlayerUtil.DoHaveDoubleWeapon(profession))
			{
				uint idpath2 = ((gender != 0) ? equipEssence.file_model_female_l : equipEssence.file_model_male_l);
				modelPathL = UEGlobal.GetDataMan().GetPathByID(idpath2);
			}
			SetWeaponModelPath(modelPathL, pathByID);
		}
	}

	private void SetWeaponModelPath(string modelPathL, string modelPathR)
	{
		if (modelPathR != _weaponResPathR)
		{
			if (_weapon1 != null)
			{
				UEMonoTools.Destroy(_weapon1);
				_weapon1 = null;
			}
			_weaponResPathR = modelPathR;
			if (!string.IsNullOrEmpty(_weaponResPathR) && UEGlobal.CanLoadUIModel(UEConfig.UIModelID.WEPON_FLASH))
			{
				UEEngineRoot.ResMgr.GetAsset(_weaponResPathR, GetWeaponObjCallBackR);
			}
		}
		if (modelPathL != _weaponResPathL)
		{
			if (_weapon2 != null)
			{
				UEMonoTools.Destroy(_weapon2);
				_weapon2 = null;
			}
			_weaponResPathL = modelPathL;
			if (!string.IsNullOrEmpty(_weaponResPathL) && UEGlobal.CanLoadUIModel(UEConfig.UIModelID.WEPON_FLASH))
			{
				UEEngineRoot.ResMgr.GetAsset(_weaponResPathL, GetWeaponObjCallBackL);
			}
		}
	}

	private void GetWeaponObjCallBackL(string resName, object res)
	{
		_weapon2 = UEMonoTools.Instantiate(res as Object) as GameObject;
		if (_weapon2 != null && _modelRoot_left != null)
		{
			SetWeaponObj(_weapon2, _modelRoot_left.transform);
		}
	}

	private void GetWeaponObjCallBackR(string resName, object res)
	{
		_weapon1 = UEMonoTools.Instantiate(res as Object) as GameObject;
		if (!(_weapon1 != null))
		{
			return;
		}
		if (UEPlayerUtil.DoHaveDoubleWeapon(profession))
		{
			if (_modelRoot_right != null)
			{
				SetWeaponObj(_weapon1, _modelRoot_right.transform);
			}
		}
		else if (profession == 4)
		{
			if (_modelRoot_Dancer != null)
			{
				SetWeaponObj(_weapon1, _modelRoot_Dancer.transform);
			}
		}
		else if (_modelRoot_single != null)
		{
			SetWeaponObj(_weapon1, _modelRoot_single.transform);
		}
	}

	private void SetWeaponObj(GameObject weapon, Transform root)
	{
		weapon.transform.parent = root;
		weapon.transform.localPosition = Vector3.zero;
		weapon.transform.localRotation = Quaternion.identity;
		weapon.transform.localScale = Vector3.one;
		if (_modelYOffset != 0f)
		{
			weapon.transform.position += new Vector3(0f, _modelYOffset, 0f);
		}
		ParticleSystem[] psList = weapon.GetComponentsInChildren<ParticleSystem>(true);
		for (int i = 0; i < psList.Length; i++)
		{
			if (psList[i] != null)
			{
				psList[i].gameObject.SetActive(true);
				if (!psList[i].isPlaying)
				{
					psList[i].Play(true);
				}
			}
		}
		if (weapon.GetComponent<HuTiUVAnimation>() == null)
		{
			weapon.AddComponent<HuTiUVAnimation>();
		}
	}

	private void ShowEffect(int lv)
	{
		if (_effectLV == lv)
		{
			return;
		}
		_effectLV = lv;
		if (_weaponEnhanceEffect1 != null)
		{
			_weaponEnhanceEffect1.Destroy();
			_weaponEnhanceEffect1 = null;
		}
		if (_weaponEnhanceEffect2 != null)
		{
			_weaponEnhanceEffect2.Destroy();
			_weaponEnhanceEffect2 = null;
		}
		_settingData = UEGlobal.GetWeaponEnhanceSetting(profession, _effectLV);
		if (_settingData != null)
		{
			if (_settingData.LeftWeapon != null)
			{
				string text = "Texture&TexForWeapon&" + _settingData.LeftWeapon.effectTex;
				string text2 = "Texture&TexForWeapon&" + _settingData.LeftWeapon.distortTex;
				if (!_weaponEffectTexResNameL.Equals(text))
				{
					if (!string.IsNullOrEmpty(_weaponEffectTexResNameL))
					{
						UEEngineRoot.ResMgr.ReleaseAssetCallback(_weaponEffectTexResNameL, GetWeaponEffectTexCallBackL);
						_weaponEffectTexResNameL = string.Empty;
					}
					_weaponEffectTexL = null;
					_weaponEffectTexResNameL = text;
					UEEngineRoot.ResMgr.GetAsset(_weaponEffectTexResNameL, GetWeaponEffectTexCallBackL);
				}
				if (!_weaponDistortTexResNameL.Equals(text2))
				{
					if (!string.IsNullOrEmpty(_weaponDistortTexResNameL))
					{
						UEEngineRoot.ResMgr.ReleaseAssetCallback(_weaponDistortTexResNameL, GetWeaponDistortTexCallBackL);
						_weaponDistortTexResNameL = string.Empty;
					}
					_weaponDistortTexL = null;
					_weaponDistortTexResNameL = text2;
					UEEngineRoot.ResMgr.GetAsset(_weaponDistortTexResNameL, GetWeaponDistortTexCallBackL);
				}
			}
			if (_settingData.RightWeapon != null)
			{
				string text3 = "Texture&TexForWeapon&" + _settingData.RightWeapon.effectTex;
				string text4 = "Texture&TexForWeapon&" + _settingData.RightWeapon.distortTex;
				if (!_weaponEffectTexResNameR.Equals(text3))
				{
					if (!string.IsNullOrEmpty(_weaponEffectTexResNameR))
					{
						UEEngineRoot.ResMgr.ReleaseAssetCallback(_weaponEffectTexResNameR, GetWeaponEffectTexCallBackR);
						_weaponEffectTexResNameR = string.Empty;
					}
					_weaponEffectTexR = null;
					_weaponEffectTexResNameR = text3;
					UEEngineRoot.ResMgr.GetAsset(_weaponEffectTexResNameR, GetWeaponEffectTexCallBackR);
				}
				if (!_weaponDistortTexResNameR.Equals(text4))
				{
					if (!string.IsNullOrEmpty(_weaponDistortTexResNameR))
					{
						UEEngineRoot.ResMgr.ReleaseAssetCallback(_weaponDistortTexResNameR, GetWeaponDistortTexCallBackR);
						_weaponDistortTexResNameR = string.Empty;
					}
					_weaponDistortTexR = null;
					_weaponDistortTexResNameR = text4;
					UEEngineRoot.ResMgr.GetAsset(_weaponDistortTexResNameR, GetWeaponDistortTexCallBackR);
				}
			}
			_waitForLoadEffect = true;
		}
		else
		{
			_waitForLoadEffect = false;
		}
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
			SpinWithMouse orAddComponent = UEMonoTools.GetOrAddComponent<SpinWithMouse>(_rotateCollider);
			if (UEPlayerUtil.DoHaveDoubleWeapon(profession))
			{
				orAddComponent.target = _modelDoubleRoot.transform;
			}
			else if (profession == 4)
			{
				orAddComponent.target = _modelRoot_Dancer.transform;
			}
			else
			{
				orAddComponent.target = _modelRoot_single.transform;
			}
		}
	}

	private void GetWeaponEffectTexCallBackL(string resName, object res)
	{
		if (res != null)
		{
			_weaponEffectTexL = res as Texture;
		}
	}

	private void GetWeaponEffectTexCallBackR(string resName, object res)
	{
		if (res != null)
		{
			_weaponEffectTexR = res as Texture;
		}
	}

	private void GetWeaponDistortTexCallBackL(string resName, object res)
	{
		if (res != null)
		{
			_weaponDistortTexL = res as Texture;
		}
	}

	private void GetWeaponDistortTexCallBackR(string resName, object res)
	{
		if (res != null)
		{
			_weaponDistortTexR = res as Texture;
		}
	}

	private bool IsWeaponEnhanceTexResReady()
	{
		if (_settingData.LeftWeapon != null)
		{
			if (!string.IsNullOrEmpty(_settingData.LeftWeapon.effectTex) && _weaponEffectTexL == null)
			{
				return false;
			}
			if (!string.IsNullOrEmpty(_settingData.LeftWeapon.distortTex) && _weaponDistortTexL == null)
			{
				return false;
			}
		}
		if (_settingData.RightWeapon != null && !string.IsNullOrEmpty(_settingData.RightWeapon.effectTex))
		{
			if (!string.IsNullOrEmpty(_settingData.RightWeapon.effectTex) && _weaponEffectTexR == null)
			{
				return false;
			}
			if (!string.IsNullOrEmpty(_settingData.RightWeapon.distortTex) && _weaponDistortTexR == null)
			{
				return false;
			}
		}
		return true;
	}

	public override void Close()
	{
		base.Close();
		if (_weaponEnhanceEffect1 != null)
		{
			_weaponEnhanceEffect1.Destroy();
		}
		if (_weaponEnhanceEffect2 != null)
		{
			_weaponEnhanceEffect2.Destroy();
		}
		if (!string.IsNullOrEmpty(_weaponEffectTexResNameL))
		{
			UEEngineRoot.ResMgr.ReleaseAssetCallback(_weaponEffectTexResNameL, GetWeaponEffectTexCallBackL);
			_weaponEffectTexResNameL = string.Empty;
		}
		if (!string.IsNullOrEmpty(_weaponEffectTexResNameR))
		{
			UEEngineRoot.ResMgr.ReleaseAssetCallback(_weaponEffectTexResNameR, GetWeaponEffectTexCallBackR);
			_weaponEffectTexResNameR = string.Empty;
		}
		if (!string.IsNullOrEmpty(_weaponDistortTexResNameL))
		{
			UEEngineRoot.ResMgr.ReleaseAssetCallback(_weaponDistortTexResNameL, GetWeaponDistortTexCallBackL);
			_weaponDistortTexResNameL = string.Empty;
		}
		if (!string.IsNullOrEmpty(_weaponDistortTexResNameR))
		{
			UEEngineRoot.ResMgr.ReleaseAssetCallback(_weaponDistortTexResNameR, GetWeaponDistortTexCallBackL);
			_weaponDistortTexResNameR = string.Empty;
		}
		if (!string.IsNullOrEmpty(_weaponResPathL))
		{
			UEEngineRoot.ResMgr.ReleaseAssetCallback(_weaponResPathL, GetWeaponObjCallBackL);
			_weaponResPathL = string.Empty;
		}
		if (!string.IsNullOrEmpty(_weaponResPathR))
		{
			UEEngineRoot.ResMgr.ReleaseAssetCallback(_weaponResPathR, GetWeaponObjCallBackR);
			_weaponResPathR = string.Empty;
		}
		DlgRoot.Instance.Reset3DViewCam();
	}
}
