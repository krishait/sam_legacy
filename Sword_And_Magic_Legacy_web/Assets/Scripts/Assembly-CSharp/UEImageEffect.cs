using UEEngine;
using UnityEngine;

public class UEImageEffect : MonoBehaviour
{
	public class BlackFadeParam
	{
		public const float defaultChangeTime = 1f;

		public float changeTime = 0.5f;

		public float destBlackFactor;

		public float startTime;

		public bool isIncrease = true;

		public void Reset()
		{
			changeTime = 1f;
			destBlackFactor = 0f;
			startTime = 0f;
			isIncrease = true;
		}
	}

	public class DeadParam
	{
		public const float defaultChangeTime = 1f;

		public float changeTime = 1f;

		public float destGrayFactor;

		public float startTime;

		public bool isIncrease = true;

		public void Reset()
		{
			changeTime = 1f;
			destGrayFactor = 0f;
			startTime = 0f;
			isIncrease = true;
		}
	}

	public class QTEParam
	{
		public const int countX = 4;

		public const int countY = 2;

		public int aniIndex;

		public float changeTime = 0.025f;

		public bool isPlayBack;

		public float changeStartTime;

		public Vector2[] offsetArray = new Vector2[8];

		public QTEParam()
		{
			for (int i = 0; i < offsetArray.Length; i++)
			{
				float x = (float)i % 4f * 1f / 4f;
				float y = 1f - (float)(i / 4 + 1) / 2f;
				offsetArray[i] = new Vector2(x, y);
			}
		}

		public void Reset()
		{
			aniIndex = 0;
			changeTime = 0.025f;
			isPlayBack = false;
			changeStartTime = 0f;
		}
	}

	public class GlobalDark
	{
		public float changeTime = 0.3f;

		public float destDarkFactor;

		public float stayTime;

		public float startTime;

		public bool isIncrease = true;

		public Color lastFogColor;

		public void Reset()
		{
			changeTime = 0.3f;
			destDarkFactor = 0f;
			stayTime = 0f;
			startTime = 0f;
			isIncrease = true;
		}
	}

	private bool isShowGlow;

	private bool isGlobalDark;

	public bool isQTE;

	public bool isDeadGray;

	public bool isBadHurt;

	public bool isBlackFade;

	private bool isShowBloom;

	public bool isBlur;

	public float BlurRadius = 1f;

	private BlackFadeParam _blackFadeParam = new BlackFadeParam();

	private Material m_blackFadeMaterial;

	private Material m_badHurtMaterial;

	private DeadParam _deadParam = new DeadParam();

	private Material m_deadMaterial;

	private QTEParam _qteParam = new QTEParam();

	private Material m_qteMaterial;

	private GlobalDark _globalDarkParam = new GlobalDark();

	public float glowIntensity = 1.1f;

	public int glowBlurIterations = 4;

	public float glowBlurSpread = 0.5f;

	private Material m_CompositeMaterial;

	private Material m_BlurMaterial;

	private Material m_DownsampleMaterial;

	public float bloomIntensity = 0.5f;

	public float bloomThreshhold = 0.5f;

	public Color bloomThreshholdColor = Color.white;

	public int bloomBlurIterations = 4;

	public float bloomBlurSpread = 2.5f;

	public bool isBloomHighEffect = true;

	private Material m_BloomBlurMaterial;

	private Material m_SimpleBlurMaterial;

	private Material m_BloomFilterMaterial;

	private Material m_DownsampleBloomMaterial;

	public static bool IsValidMaterial(Material m)
	{
		return m != null && m.shader != null && m.shader.isSupported && m.shader.name != "Hidden/InternalErrorShader";
	}

	protected Material blackFadeMaterial
	{
		get
		{
			if (m_blackFadeMaterial == null || !IsValidMaterial(m_blackFadeMaterial))
			{
				Shader shader = UEMacroConf.GetShader("shader&ImageEffect&BlackFade");
				if (shader != null)
				{
					if (m_blackFadeMaterial == null)
					{
						m_blackFadeMaterial = new Material(shader);
						m_blackFadeMaterial.hideFlags = HideFlags.HideAndDontSave;
					}
					else
					{
						m_blackFadeMaterial.shader = shader;
					}
				}
			}
			return m_blackFadeMaterial;
		}
	}

	protected Material badHurtMaterial
	{
		get
		{
			if (m_badHurtMaterial == null || !IsValidMaterial(m_badHurtMaterial))
			{
				Shader shader = UEMacroConf.GetShader("shader&ImageEffect&BadHurtShader");
				if (shader != null)
				{
					if (m_badHurtMaterial == null)
					{
						m_badHurtMaterial = new Material(shader);
						m_badHurtMaterial.hideFlags = HideFlags.HideAndDontSave;
					}
					else
					{
						m_badHurtMaterial.shader = shader;
					}
				}
			}
			return m_badHurtMaterial;
		}
	}

	protected Material deadMaterial
	{
		get
		{
			if (m_deadMaterial == null || !IsValidMaterial(m_deadMaterial))
			{
				Shader shader = UEMacroConf.GetShader("shader&ImageEffect&DeadGrayEffect");
				if (shader != null)
				{
					if (m_deadMaterial == null)
					{
						m_deadMaterial = new Material(shader);
						m_deadMaterial.hideFlags = HideFlags.HideAndDontSave;
					}
					else
					{
						m_deadMaterial.shader = shader;
					}
				}
			}
			return m_deadMaterial;
		}
	}

	protected Material qteMaterial
	{
		get
		{
			if (m_qteMaterial == null || !IsValidMaterial(m_qteMaterial))
			{
				Shader shader = UEMacroConf.GetShader("shader&ImageEffect&QTEShader");
				if (shader != null)
				{
					if (m_qteMaterial == null)
					{
						m_qteMaterial = new Material(shader);
						m_qteMaterial.hideFlags = HideFlags.HideAndDontSave;
						m_qteMaterial.SetTextureScale("_ControlTex", new Vector2(0.25f, 0.5f));
					}
					else
					{
						m_qteMaterial.shader = shader;
					}
				}
			}
			return m_qteMaterial;
		}
	}

	protected Material compositeMaterial
	{
		get
		{
			if (m_CompositeMaterial == null || !IsValidMaterial(m_CompositeMaterial))
			{
				Shader shader = Shader.Find("Hidden/GlowCompose");
				if (shader != null)
				{
					if (m_CompositeMaterial == null)
					{
						m_CompositeMaterial = new Material(shader);
						m_CompositeMaterial.hideFlags = HideFlags.HideAndDontSave;
					}
					else
					{
						m_CompositeMaterial.shader = shader;
					}
				}
			}
			return m_CompositeMaterial;
		}
	}

	protected Material blurMaterial
	{
		get
		{
			if (m_BlurMaterial == null || !IsValidMaterial(m_BlurMaterial))
			{
				Shader shader = Shader.Find("Hidden/GlowConeTap");
				if (shader != null)
				{
					if (m_BlurMaterial == null)
					{
						m_BlurMaterial = new Material(shader);
						m_BlurMaterial.hideFlags = HideFlags.HideAndDontSave;
					}
					else
					{
						m_BlurMaterial.shader = shader;
					}
				}
			}
			return m_BlurMaterial;
		}
	}

	protected Material downsampleMaterial
	{
		get
		{
			if (m_DownsampleMaterial == null || !IsValidMaterial(m_DownsampleMaterial))
			{
				Shader shader = Shader.Find("Hidden/Glow Downsample");
				if (shader != null)
				{
					if (m_DownsampleMaterial == null)
					{
						m_DownsampleMaterial = new Material(shader);
						m_DownsampleMaterial.hideFlags = HideFlags.HideAndDontSave;
					}
					else
					{
						m_DownsampleMaterial.shader = shader;
					}
				}
			}
			return m_DownsampleMaterial;
		}
	}

	protected Material bloomBlurMaterial
	{
		get
		{
			if (m_BloomBlurMaterial == null || !IsValidMaterial(m_BloomBlurMaterial))
			{
				Shader shader = UEMacroConf.GetShader("shader&ImageEffect&BloomBlur");
				if (shader != null)
				{
					if (m_BloomBlurMaterial == null)
					{
						m_BloomBlurMaterial = new Material(shader);
						m_BloomBlurMaterial.hideFlags = HideFlags.HideAndDontSave;
					}
					else
					{
						m_BloomBlurMaterial.shader = shader;
					}
				}
			}
			return m_BloomBlurMaterial;
		}
	}

	protected Material SimpleBlurMaterial
	{
		get
		{
			if (m_SimpleBlurMaterial == null || !IsValidMaterial(m_SimpleBlurMaterial))
			{
				Shader shader = UEMacroConf.GetShader("shader&ImageEffect&SimpleBlur");
				if (shader != null)
				{
					if (m_SimpleBlurMaterial == null)
					{
						m_SimpleBlurMaterial = new Material(shader);
						m_SimpleBlurMaterial.hideFlags = HideFlags.HideAndDontSave;
					}
					else
					{
						m_SimpleBlurMaterial.shader = shader;
					}
				}
			}
			return m_SimpleBlurMaterial;
		}
	}

	protected Material bloomFilterMaterial
	{
		get
		{
			if (m_BloomFilterMaterial == null || !IsValidMaterial(m_BloomFilterMaterial))
			{
				Shader shader = UEMacroConf.GetShader("shader&ImageEffect&BloomFilter");
				if (shader != null)
				{
					if (m_BloomFilterMaterial == null)
					{
						m_BloomFilterMaterial = new Material(shader);
						m_BloomFilterMaterial.hideFlags = HideFlags.HideAndDontSave;
					}
					else
					{
						m_BloomFilterMaterial.shader = shader;
					}
				}
			}
			return m_BloomFilterMaterial;
		}
	}

	protected Material downsampleBloomMaterial
	{
		get
		{
			if (m_DownsampleBloomMaterial == null || !IsValidMaterial(m_DownsampleBloomMaterial))
			{
				Shader shader = UEMacroConf.GetShader("shader&ImageEffect&BloomDownsample");
				if (shader != null)
				{
					if (m_DownsampleBloomMaterial == null)
					{
						m_DownsampleBloomMaterial = new Material(shader);
						m_DownsampleBloomMaterial.hideFlags = HideFlags.HideAndDontSave;
					}
					else
					{
						m_DownsampleBloomMaterial.shader = shader;
					}
				}
			}
			return m_DownsampleBloomMaterial;
		}
	}

	public bool SetBlackFade(bool isFadeInBlack, float changeTime = -1f)
	{
		if (!IsBlackFadeSupported())
		{
			return false;
		}
		isBlackFade = true;
		base.enabled = true;
		_blackFadeParam.isIncrease = isFadeInBlack;
		_blackFadeParam.startTime = Time.time;
		if (changeTime < 0f)
		{
			_blackFadeParam.changeTime = 1f;
		}
		else
		{
			_blackFadeParam.changeTime = changeTime;
		}
		return true;
	}

	public bool IsBlackFadeSupported()
	{
		return IsValidMaterial(blackFadeMaterial);
	}

	public bool SetBadHurt(bool isTrue)
	{
		if (!IsBadHurtSupported())
		{
			return false;
		}
		isBadHurt = isTrue;
		if (isTrue)
		{
			base.enabled = true;
		}
		return true;
	}

	public bool IsBadHurtSupported()
	{
		return IsValidMaterial(badHurtMaterial);
	}

	public bool isBlurSupported()
	{
		return IsValidMaterial(SimpleBlurMaterial);
	}

	public bool SetDeadEffect(bool isDead, float changeTime = -1f)
	{
		if (!IsDeadSupported())
		{
			return false;
		}
		if (isDead)
		{
			isBadHurt = false;
		}
		if (!isDead && !isDeadGray)
		{
			isDeadGray = false;
			return false;
		}
		isDeadGray = true;
		base.enabled = true;
		_deadParam.startTime = Time.time;
		_deadParam.isIncrease = isDead;
		if (changeTime < 0f)
		{
			_deadParam.changeTime = 1f;
		}
		else
		{
			_deadParam.changeTime = changeTime;
		}
		return true;
	}

	public bool IsDeadSupported()
	{
		return IsValidMaterial(deadMaterial);
	}

	public bool SetQTEEffect(bool isStart)
	{
		if (!IsQTESupported())
		{
			return false;
		}
		if (isStart)
		{
			isQTE = true;
			_qteParam.aniIndex = 0;
			_qteParam.isPlayBack = false;
			_qteParam.changeStartTime = Time.time;
			base.enabled = true;
		}
		else
		{
			if (!isQTE)
			{
				return false;
			}
			_qteParam.isPlayBack = true;
			_qteParam.changeStartTime = Time.time;
		}
		return true;
	}

	public bool IsQTESupported()
	{
		return IsValidMaterial(qteMaterial);
	}

	public void SetGlobalDark(bool isTrue, float destDarkFactor = 0.7f, float stayTime = 1f)
	{
		isGlobalDark = isTrue;
		_globalDarkParam.destDarkFactor = destDarkFactor;
		_globalDarkParam.stayTime = stayTime;
		_globalDarkParam.isIncrease = true;
		_globalDarkParam.startTime = Time.time;
		_globalDarkParam.lastFogColor = RenderSettings.fogColor;
	}

	public bool SetGlow(bool isGlow)
	{
		return true;
	}

	public void FourTapCone(RenderTexture source, RenderTexture dest, int iteration)
	{
		float num = 0.5f + (float)iteration * glowBlurSpread;
		Graphics.BlitMultiTap(source, dest, blurMaterial, new Vector2(num, num), new Vector2(0f - num, num), new Vector2(num, 0f - num), new Vector2(0f - num, 0f - num));
	}

	private void DownSample4x(RenderTexture source, RenderTexture dest)
	{
		Graphics.Blit(source, dest, downsampleMaterial);
	}

	public void BlitGlow(RenderTexture source, RenderTexture dest, RenderTexture blurTex)
	{
		compositeMaterial.SetTexture("_BlurTex", blurTex);
		compositeMaterial.color = new Color(1f, 1f, 1f, Mathf.Clamp01(glowIntensity));
		Graphics.Blit(source, dest, compositeMaterial);
	}

	public bool IsGlowSupported()
	{
		if (!blurMaterial.shader.isSupported || !compositeMaterial.shader.isSupported || !downsampleMaterial.shader.isSupported)
		{
			return false;
		}
		return true;
	}

	public bool SetBloom(bool isBloom)
	{
		return true;
	}

	public bool IsBloomSupported()
	{
		if (!bloomBlurMaterial.shader.isSupported || !bloomFilterMaterial.shader.isSupported || !downsampleBloomMaterial.shader.isSupported)
		{
			return false;
		}
		return true;
	}

	private void BrightFilter(Color threshColor, RenderTexture from, RenderTexture to)
	{
		bloomFilterMaterial.SetVector("_Threshhold", threshColor);
		Graphics.Blit(from, to, bloomFilterMaterial);
	}

	public void SetSimpleBlur(bool showBlur)
	{
		if (showBlur)
		{
			isBlur = true;
			base.enabled = true;
		}
		else
		{
			isBlur = false;
		}
	}

	public void ResetAllEffect()
	{
		isDeadGray = false;
		_deadParam.Reset();
		isQTE = false;
		_qteParam.Reset();
		isGlobalDark = false;
		_globalDarkParam.Reset();
		isShowGlow = false;
		isBlackFade = false;
		_blackFadeParam.Reset();
		isShowBloom = false;
		isBadHurt = false;
		isBlur = false;
	}

	private void Start()
	{
		if (!SystemInfo.supportsImageEffects)
		{
			Release();
			Object.Destroy(this);
		}
		if (UEEngineRoot.ResMgr != null)
		{
			UEEngineRoot.ResMgr.GetAsset("Texture&TexForShader&qteTexture", LoadQTETextureCallBack);
			UEEngineRoot.ResMgr.GetAsset("Texture&TexForShader&badHurt", LoadBadHurtTextureCallBack);
		}
	}

	private void LoadQTETextureCallBack(string name, object obj)
	{
		if (obj != null)
		{
			qteMaterial.SetTexture("_ControlTex", obj as Texture);
		}
	}

	private void LoadBadHurtTextureCallBack(string name, object obj)
	{
		if (obj != null)
		{
			badHurtMaterial.SetTexture("_BloodTex", obj as Texture);
		}
	}

	private void Update()
	{
		if (NeedDisable())
		{
			base.enabled = false;
			return;
		}
		if (isGlobalDark)
		{
			float num = Time.time - _globalDarkParam.startTime;
			if (num <= _globalDarkParam.changeTime)
			{
				float num2 = num / _globalDarkParam.changeTime * _globalDarkParam.destDarkFactor;
				RenderSettings.fogColor = Color.Lerp(_globalDarkParam.lastFogColor, Color.black, num2);
				Shader.SetGlobalFloat("_globalDarkFactor", num2);
			}
			else if (num <= _globalDarkParam.changeTime + _globalDarkParam.stayTime)
			{
				Shader.SetGlobalFloat("_globalDarkFactor", _globalDarkParam.destDarkFactor);
			}
			else if (num <= _globalDarkParam.changeTime * 2f + _globalDarkParam.stayTime)
			{
				num -= _globalDarkParam.changeTime + _globalDarkParam.stayTime;
				float num3 = (1f - num / _globalDarkParam.changeTime) * _globalDarkParam.destDarkFactor;
				RenderSettings.fogColor = Color.Lerp(_globalDarkParam.lastFogColor, Color.black, num3);
				Shader.SetGlobalFloat("_globalDarkFactor", num3);
			}
			else if (num > _globalDarkParam.changeTime * 2f + _globalDarkParam.stayTime)
			{
				RenderSettings.fogColor = _globalDarkParam.lastFogColor;
				Shader.SetGlobalFloat("_globalDarkFactor", 0f);
				isGlobalDark = false;
			}
		}
		if (isQTE)
		{
			float num4 = Time.time - _qteParam.changeStartTime;
			if (!_qteParam.isPlayBack)
			{
				if (_qteParam.aniIndex < _qteParam.offsetArray.Length - 1 && num4 >= _qteParam.changeTime)
				{
					_qteParam.aniIndex++;
					_qteParam.changeStartTime = Time.time;
				}
			}
			else
			{
				if (_qteParam.aniIndex > 0 && num4 >= _qteParam.changeTime)
				{
					_qteParam.aniIndex--;
					_qteParam.changeStartTime = Time.time;
				}
				if (_qteParam.aniIndex == 0)
				{
					isQTE = false;
				}
			}
		}
		if (isDeadGray)
		{
			float num5 = Time.time - _deadParam.startTime;
			if (_deadParam.isIncrease)
			{
				if (num5 <= _deadParam.changeTime)
				{
					_deadParam.destGrayFactor = num5 / _deadParam.changeTime;
				}
				else
				{
					_deadParam.destGrayFactor = 1f;
				}
			}
			else if (num5 <= _deadParam.changeTime)
			{
				_deadParam.destGrayFactor = 1f - num5 / _deadParam.changeTime;
			}
			else
			{
				isDeadGray = false;
			}
		}
		if (!isBlackFade)
		{
			return;
		}
		float num6 = Time.time - _blackFadeParam.startTime;
		if (_blackFadeParam.isIncrease)
		{
			if (num6 <= _blackFadeParam.changeTime)
			{
				_blackFadeParam.destBlackFactor = num6 / _blackFadeParam.changeTime;
			}
			else
			{
				_blackFadeParam.destBlackFactor = 1f;
			}
		}
		else if (num6 <= _blackFadeParam.changeTime)
		{
			_blackFadeParam.destBlackFactor = 1f - num6 / _blackFadeParam.changeTime;
		}
		else
		{
			isBlackFade = false;
		}
	}

	private bool NeedDisable()
	{
		if (!isShowBloom && !isShowGlow && !isQTE && !isBadHurt && !isDeadGray && !isBlackFade && !isGlobalDark && !isBlur)
		{
			return true;
		}
		return false;
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnDestroy()
	{
		Release();
	}

	private void Release()
	{
		if (m_blackFadeMaterial != null)
		{
			Object.Destroy(m_blackFadeMaterial);
			m_blackFadeMaterial = null;
		}
		if (m_badHurtMaterial != null)
		{
			Object.Destroy(m_badHurtMaterial);
			m_badHurtMaterial = null;
		}
		if (m_deadMaterial != null)
		{
			Object.Destroy(m_deadMaterial);
			m_deadMaterial = null;
		}
		if (m_qteMaterial != null)
		{
			Object.Destroy(m_qteMaterial);
			m_qteMaterial = null;
		}
		if (m_CompositeMaterial != null)
		{
			Object.Destroy(m_CompositeMaterial);
			m_CompositeMaterial = null;
		}
		if (m_BlurMaterial != null)
		{
			Object.Destroy(m_BlurMaterial);
			m_BlurMaterial = null;
		}
		if (m_DownsampleMaterial != null)
		{
			Object.Destroy(m_DownsampleMaterial);
			m_DownsampleMaterial = null;
		}
		if (m_BloomBlurMaterial != null)
		{
			Object.Destroy(m_BloomBlurMaterial);
			m_BloomBlurMaterial = null;
		}
		if (m_BloomFilterMaterial != null)
		{
			Object.Destroy(m_BloomFilterMaterial);
			m_BloomFilterMaterial = null;
		}
		if (m_DownsampleBloomMaterial != null)
		{
			Object.Destroy(m_DownsampleBloomMaterial);
			m_DownsampleBloomMaterial = null;
		}
		if (m_SimpleBlurMaterial != null)
		{
			Object.Destroy(m_SimpleBlurMaterial);
			m_SimpleBlurMaterial = null;
		}
	}

	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (NeedDisable())
		{
			Graphics.Blit(source, destination);
		}
		else if (isQTE && IsQTESupported() && IsValidMaterial(qteMaterial))
		{
			qteMaterial.SetTextureOffset("_ControlTex", _qteParam.offsetArray[_qteParam.aniIndex]);
			Graphics.Blit(source, destination, qteMaterial);
		}
		else if (isDeadGray && IsDeadSupported() && IsValidMaterial(deadMaterial))
		{
			deadMaterial.SetFloat("_GrayFactor", _deadParam.destGrayFactor);
			Graphics.Blit(source, destination, deadMaterial);
		}
		else if (isBlackFade && IsBlackFadeSupported() && IsValidMaterial(blackFadeMaterial))
		{
			blackFadeMaterial.SetFloat("_blackFactor", _blackFadeParam.destBlackFactor);
			Graphics.Blit(source, destination, blackFadeMaterial);
		}
		else if (isBadHurt && IsBadHurtSupported() && IsValidMaterial(badHurtMaterial) && badHurtMaterial.GetTexture("_BloodTex") != null)
		{
			Graphics.Blit(source, destination, badHurtMaterial);
		}
		else if (isBlur && isBlurSupported() && IsValidMaterial(SimpleBlurMaterial))
		{
			SimpleBlurMaterial.SetFloat("_BlurRadius", BlurRadius);
			Graphics.Blit(source, destination, SimpleBlurMaterial);
		}
		else
		{
			Graphics.Blit(source, destination);
		}
	}

	private RenderTextureFormat GetRightFormat()
	{
		if (SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGBInt))
		{
			return RenderTextureFormat.ARGBInt;
		}
		return RenderTextureFormat.Default;
	}
}
