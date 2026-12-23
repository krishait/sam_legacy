using UnityEngine;

namespace UEEngine
{
	public class UESky
	{
		private Transform _surroundParent;

		private Transform _surroundFront;

		private Transform _surroundBack;

		private Transform _cap;

		private bool _isSurroundRotate;

		private float _surroundRatateSpeed;

		private float _blendFactor;

		private float _changeStartTime;

		private Material _surroundFrontM;

		private Material _surroundBackM;

		private Material _capM;

		private string[] _loadTexResName = new string[3];

		private Texture[] _loadTexRes = new Texture[3];

		private uint _curEnvironmentReiongID;

		private bool _isChangingSky;

		private bool _isResumingSky;

		private float _changeTime;

		private float _blendStart;

		private Color _fogDesColor;

		private float _fogDesStartDistance;

		private float _fogDesEndDistance;

		private Color _fogOriginalColor;

		private float _fogOriginalStartDistance;

		private float _fogOriginalEndDistance;

		private Color _fogBlendStart;

		private float _fogStartDistance;

		private float _fogEndDistance;

		private bool _isInitOver;

		private bool _isRaining;

		private bool _isThundering;

		private bool _isHandleThunder;

		private float _thunderCntStart;

		private float _thunderCntEnd;

		private Color _thunderStartFogColor;

		private Color _thunderFlashFogColor = Color.white;

		private float _thunderFlashTotalStart;

		private float _thunderFlashTotalEnd;

		private float _thunderFlashTimeStart;

		private float _thunderFlashTimeEnd;

		private Transform _rainParent;

		private UERain _rainScrpit;

		private const string RAIN_THUNDER_SOUND = "Audio&Sound&Rain_Thunder";

		private bool _isSnowing;

		private bool _isBigSnow;

		private uint _curSnowRegion;

		private Transform _snowParent;

		private GameObject _snowObj;

		private GameObject _bigSnowObj;

		public void Init(Transform surroundParent, Transform surroundFront, Transform surroundBack, Transform cap)
		{
			_surroundParent = surroundParent;
			_surroundFront = surroundFront;
			_surroundBack = surroundBack;
			_cap = cap;
			if (surroundParent == null || surroundFront == null || surroundBack == null || cap == null)
			{
				return;
			}
			if (_surroundFront != null && _surroundFront.GetComponent<Renderer>() != null)
			{
				if (_surroundFrontM != null)
				{
					Object.Destroy(_surroundFrontM);
				}
				_surroundFrontM = _surroundFront.GetComponent<Renderer>().material;
			}
			if (_surroundBack != null && _surroundBack.GetComponent<Renderer>() != null)
			{
				if (_surroundBackM != null)
				{
					Object.Destroy(_surroundBackM);
				}
				_surroundBackM = _surroundBack.GetComponent<Renderer>().material;
			}
			if (_cap != null && _cap.GetComponent<Renderer>() != null)
			{
				if (_capM != null)
				{
					Object.Destroy(_capM);
				}
				_capM = _cap.GetComponent<Renderer>().material;
			}
			SetSkyBlend(false);
			_fogOriginalColor = RenderSettings.fogColor;
			_fogOriginalStartDistance = RenderSettings.fogStartDistance;
			_fogOriginalEndDistance = RenderSettings.fogEndDistance;
			_isInitOver = true;
		}

		public bool IsInitOver()
		{
			return _isInitOver;
		}

		public void SetSkySurroundRotate(bool isTrue, float rotateSpeed = 0f)
		{
			_isSurroundRotate = isTrue;
			if (_isSurroundRotate)
			{
				_surroundRatateSpeed = rotateSpeed;
			}
		}

		public void SetSnowing(bool isSnowing, Transform parent, bool isBig, uint snowRegionID = 0u)
		{
			if (!isSnowing && _isSnowing && snowRegionID != _curSnowRegion)
			{
				return;
			}
			_isSnowing = isSnowing;
			_curSnowRegion = snowRegionID;
			if (_isSnowing && parent != null)
			{
				_snowParent = parent;
				_isBigSnow = isBig;
				if (_bigSnowObj != null)
				{
					_bigSnowObj.SetActive(isBig);
					_bigSnowObj.transform.parent = _snowParent;
				}
				else if (isBig)
				{
					UEEngineRoot.ResMgr.GetAsset("Effect&Program&Prefabs&DaXue", LoadBigSnowObjCallBack);
				}
				if (_snowObj != null)
				{
					_snowObj.SetActive(!isBig);
					_snowObj.transform.parent = _snowParent;
				}
				else if (!isBig)
				{
					UEEngineRoot.ResMgr.GetAsset("Effect&Program&Prefabs&XiaoXue", LoadSnowObjCallBack);
				}
			}
			else
			{
				if (_bigSnowObj != null)
				{
					_bigSnowObj.SetActive(false);
				}
				if (_snowObj != null)
				{
					_snowObj.SetActive(false);
				}
			}
		}

		public void SetRaining(bool isRaining, Transform parent, bool isThundering = false)
		{
			_isRaining = isRaining;
			_isThundering = isThundering;
			if (_isRaining && parent != null)
			{
				_rainParent = parent;
				if (_rainScrpit == null)
				{
					UEEngineRoot.ResMgr.GetAsset("Effect&Program&Prefabs&Rain&RainObj", LoadRainObjCallBack);
				}
				else
				{
					_rainScrpit.gameObject.SetActive(true);
					_rainScrpit.parent = _rainParent;
				}
				if (_isThundering)
				{
					ResetThunder();
				}
			}
			else if (_rainScrpit != null)
			{
				_rainScrpit.gameObject.SetActive(false);
			}
		}

		private void LoadSnowObjCallBack(string resName, object res)
		{
			if (res != null && _isSnowing)
			{
				_snowObj = UEGameObjectUtil.Instantiate(res as Object) as GameObject;
				if (!_isBigSnow)
				{
					_snowObj.SetActive(true);
					_snowObj.transform.parent = _snowParent;
					_snowObj.transform.localPosition = Vector3.zero;
					_snowObj.transform.localRotation = Quaternion.identity;
				}
				else
				{
					_snowObj.SetActive(false);
				}
			}
		}

		private void LoadBigSnowObjCallBack(string resName, object res)
		{
			if (res != null && _isSnowing)
			{
				_bigSnowObj = UEGameObjectUtil.Instantiate(res as Object) as GameObject;
				if (_isBigSnow)
				{
					_bigSnowObj.SetActive(true);
					_bigSnowObj.transform.parent = _snowParent;
					_bigSnowObj.transform.localPosition = Vector3.zero;
					_bigSnowObj.transform.localRotation = Quaternion.identity;
				}
				else
				{
					_bigSnowObj.SetActive(false);
				}
			}
		}

		private void LoadRainObjCallBack(string resName, object res)
		{
			if (res != null && _isRaining)
			{
				_rainScrpit = (UEGameObjectUtil.Instantiate(res as Object) as GameObject).AddComponent<UERain>();
				if (_rainScrpit != null)
				{
					_rainScrpit.parent = _rainParent;
				}
			}
		}

		private void ResetThunder()
		{
			_isHandleThunder = false;
			_thunderCntEnd = Random.Range(5f, 5f);
			_thunderCntStart = 0f;
			_thunderFlashTotalEnd = 0.2f;
			_thunderFlashTotalStart = 0f;
			_thunderFlashTimeEnd = 0.049f;
			_thunderFlashTimeStart = 0f;
		}

		public void ChangeEnvironment(string capTex, string surroundFrontTex, string surroundBackTex, Color fogDesColor, float fogStartDis, float fogEndDis, float changeTime, uint regionID)
		{
			_curEnvironmentReiongID = regionID;
			_isChangingSky = true;
			_isResumingSky = false;
			_changeStartTime = UEEngineRoot.RealTime.RealTime;
			_loadTexResName[0] = capTex;
			_loadTexResName[1] = surroundFrontTex;
			_loadTexResName[2] = surroundBackTex;
			_fogDesColor = fogDesColor;
			_fogDesStartDistance = fogStartDis;
			_fogDesEndDistance = fogEndDis;
			_fogBlendStart = RenderSettings.fogColor;
			_fogStartDistance = RenderSettings.fogStartDistance;
			_fogEndDistance = RenderSettings.fogEndDistance;
			ClearTexRes();
			UEEngineRoot.ResMgr.GetAsset(capTex, SkyTexLoadCallBack);
			UEEngineRoot.ResMgr.GetAsset(surroundFrontTex, SkyTexLoadCallBack);
			UEEngineRoot.ResMgr.GetAsset(surroundBackTex, SkyTexLoadCallBack);
			_changeTime = changeTime;
			_blendStart = _blendFactor;
		}

		public void ResumeEnvironment(float changeTime, uint regionID, bool isForce = false)
		{
			if (regionID == _curEnvironmentReiongID || isForce)
			{
				_isChangingSky = false;
				_isResumingSky = true;
				_changeStartTime = UEEngineRoot.RealTime.RealTime;
				_changeTime = changeTime;
				_blendStart = _blendFactor;
				_fogBlendStart = RenderSettings.fogColor;
				_fogStartDistance = RenderSettings.fogStartDistance;
				_fogEndDistance = RenderSettings.fogEndDistance;
				SetSkyBlend(true);
				Update();
			}
		}

		public void Update()
		{
			if (_isSurroundRotate)
			{
				_surroundParent.transform.Rotate(0f, _surroundRatateSpeed * Time.deltaTime, 0f);
			}
			if (_isChangingSky && _loadTexRes[0] != null && _loadTexRes[1] != null && _loadTexRes[2] != null)
			{
				float num = UEEngineRoot.RealTime.RealTime - _changeStartTime;
				if (num <= _changeTime)
				{
					float num2 = num / _changeTime;
					_blendFactor = Mathf.Clamp01(_blendStart + (1f - _blendStart) * num2);
					SetMaterialBlendFactor(_blendFactor);
					RenderSettings.fogColor = Color.Lerp(_fogBlendStart, _fogDesColor, _blendFactor);
					RenderSettings.fogStartDistance = _blendFactor * (_fogDesStartDistance - _fogStartDistance) + _fogStartDistance;
					RenderSettings.fogEndDistance = _blendFactor * (_fogDesEndDistance - _fogEndDistance) + _fogEndDistance;
				}
				else
				{
					_blendFactor = 1f;
					SetMaterialBlendFactor(_blendFactor);
					RenderSettings.fogColor = _fogDesColor;
					RenderSettings.fogStartDistance = _fogDesStartDistance;
					RenderSettings.fogEndDistance = _fogDesEndDistance;
					_isChangingSky = false;
				}
			}
			if (_isResumingSky && _loadTexRes[0] != null && _loadTexRes[1] != null && _loadTexRes[2] != null)
			{
				float num3 = UEEngineRoot.RealTime.RealTime - _changeStartTime;
				if (num3 <= _changeTime)
				{
					float num4 = num3 / _changeTime;
					_blendFactor = Mathf.Clamp01(_blendStart - _blendStart * num4);
					SetMaterialBlendFactor(_blendFactor);
					RenderSettings.fogColor = Color.Lerp(_fogOriginalColor, _fogBlendStart, _blendFactor);
					RenderSettings.fogStartDistance = _blendFactor * (_fogStartDistance - _fogOriginalStartDistance) + _fogOriginalStartDistance;
					RenderSettings.fogEndDistance = _blendFactor * (_fogEndDistance - _fogOriginalEndDistance) + _fogOriginalEndDistance;
				}
				else
				{
					_blendFactor = 0f;
					SetMaterialBlendFactor(_blendFactor);
					SetSkyBlend(false);
					RenderSettings.fogColor = _fogOriginalColor;
					RenderSettings.fogStartDistance = _fogOriginalStartDistance;
					RenderSettings.fogEndDistance = _fogOriginalEndDistance;
					_isResumingSky = false;
				}
			}
			if (_isChangingSky || _isResumingSky || !_isRaining || !_isThundering)
			{
				return;
			}
			uint num5 = (uint)(Time.deltaTime * 1000f);
			_thunderCntStart += Time.deltaTime;
			if (_thunderCntStart >= _thunderCntEnd)
			{
				UEEngineRoot.SoundMan.PlaySoundByType("Audio&Sound&Rain_Thunder", UE_SOUND_TYPE.SOUND_ACTION, Vector3.zero);
				ResetThunder();
				_isHandleThunder = true;
				_thunderStartFogColor = RenderSettings.fogColor;
			}
			else
			{
				if (!_isHandleThunder)
				{
					return;
				}
				_thunderFlashTotalStart += Time.deltaTime;
				if (_thunderFlashTotalStart >= _thunderFlashTotalEnd)
				{
					_isHandleThunder = false;
					_thunderFlashTotalStart = 0f;
					_thunderFlashTimeStart = 0f;
					RenderSettings.fogColor = _thunderStartFogColor;
					return;
				}
				_thunderFlashTimeStart += Time.deltaTime;
				if (_thunderFlashTimeStart >= _thunderFlashTimeEnd)
				{
					if (RenderSettings.fogColor == _thunderStartFogColor)
					{
						RenderSettings.fogColor = _thunderFlashFogColor;
					}
					else
					{
						RenderSettings.fogColor = _thunderStartFogColor;
					}
					_thunderFlashTimeStart = 0f;
				}
			}
		}

		private void SetSkyTex(Texture cap, Texture sf, Texture sb)
		{
			if (_surroundFrontM != null)
			{
				_surroundFrontM.SetTexture("_ChangeTex", sf);
			}
			if (_surroundBackM != null)
			{
				_surroundBackM.SetTexture("_ChangeTex", sb);
			}
			if (_capM != null)
			{
				_capM.SetTexture("_ChangeTex", cap);
			}
		}

		private void SetSkyBlend(bool isTrue)
		{
			if (isTrue)
			{
				if (_surroundFrontM != null)
				{
					_surroundFrontM.EnableKeyword("CHANGE_TEX_ON");
				}
				if (_surroundBackM != null)
				{
					_surroundBackM.EnableKeyword("CHANGE_TEX_ON");
				}
				if (_capM != null)
				{
					_capM.EnableKeyword("CHANGE_TEX_ON");
				}
			}
			else
			{
				if (_surroundFrontM != null)
				{
					_surroundFrontM.DisableKeyword("CHANGE_TEX_ON");
				}
				if (_surroundBackM != null)
				{
					_surroundBackM.DisableKeyword("CHANGE_TEX_ON");
				}
				if (_capM != null)
				{
					_capM.DisableKeyword("CHANGE_TEX_ON");
				}
			}
		}

		private void SetMaterialBlendFactor(float factor)
		{
			if (_surroundFrontM != null)
			{
				_surroundFrontM.SetFloat("_blendFactor", factor);
			}
			if (_surroundBackM != null)
			{
				_surroundBackM.SetFloat("_blendFactor", factor);
			}
			if (_capM != null)
			{
				_capM.SetFloat("_blendFactor", factor);
			}
		}

		private void ClearTexRes()
		{
			for (int i = 0; i < _loadTexRes.Length; i++)
			{
				_loadTexRes[i] = null;
			}
		}

		private void SkyTexLoadCallBack(string path, object res)
		{
			for (int i = 0; i < _loadTexResName.Length; i++)
			{
				if (_loadTexResName[i].Equals(path) && res is Texture)
				{
					_loadTexRes[i] = (Texture)res;
					break;
				}
			}
			if (_loadTexRes[0] != null && _loadTexRes[1] != null && _loadTexRes[2] != null && _isChangingSky)
			{
				SetSkyTex(_loadTexRes[0], _loadTexRes[1], _loadTexRes[2]);
				SetSkyBlend(true);
			}
		}

		public void UnLoadSky()
		{
			if (UEEngineRoot.ResMgr != null)
			{
				UEEngineRoot.ResMgr.ReleaseAsset(_loadTexResName[0]);
				UEEngineRoot.ResMgr.ReleaseAsset(_loadTexResName[1]);
				UEEngineRoot.ResMgr.ReleaseAsset(_loadTexResName[2]);
				UEEngineRoot.ResMgr.ReleaseAssetCallback(_loadTexResName[0], SkyTexLoadCallBack);
				UEEngineRoot.ResMgr.ReleaseAssetCallback(_loadTexResName[1], SkyTexLoadCallBack);
				UEEngineRoot.ResMgr.ReleaseAssetCallback(_loadTexResName[2], SkyTexLoadCallBack);
			}
			ResumeEnvironment(0f, 0u, true);
			if (_rainScrpit != null)
			{
				UEMonoTools.Destroy(_rainScrpit.gameObject);
				_rainScrpit = null;
				UEEngineRoot.ResMgr.ReleaseAsset("Effect&Program&Prefabs&Rain&RainObj");
				UEEngineRoot.ResMgr.ReleaseAssetCallback("Effect&Program&Prefabs&Rain&RainObj", LoadRainObjCallBack);
			}
			ResetThunder();
			if (_snowObj != null)
			{
				UEMonoTools.Destroy(_snowObj);
				_snowObj = null;
				UEEngineRoot.ResMgr.ReleaseAsset("Effect&Program&Prefabs&XiaoXue");
				UEEngineRoot.ResMgr.ReleaseAssetCallback("Effect&Program&Prefabs&XiaoXue", LoadSnowObjCallBack);
			}
			if (_bigSnowObj != null)
			{
				UEMonoTools.Destroy(_bigSnowObj);
				_bigSnowObj = null;
				UEEngineRoot.ResMgr.ReleaseAsset("Effect&Program&Prefabs&DaXue");
				UEEngineRoot.ResMgr.ReleaseAssetCallback("Effect&Program&Prefabs&DaXue", LoadBigSnowObjCallBack);
			}
			if (UEEngineRoot.SoundMan != null)
			{
				UEEngineRoot.SoundMan.StopSound("Audio&Sound&Rain_Thunder", UE_SOUND_TYPE.SOUND_ACTION);
			}
			ClearTexRes();
		}
	}
}
