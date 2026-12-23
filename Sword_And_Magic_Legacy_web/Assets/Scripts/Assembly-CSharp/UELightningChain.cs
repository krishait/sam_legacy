using UEEngine;
using UnityEngine;

[AddComponentMenu("Effects/UELightningChain")]
public class UELightningChain : MonoBehaviour
{
	public const int MAX_POINT = 256;

	public const float oneframetime = 0.0625f;

	public Color c1 = Color.white;

	public Color c2 = Color.white;

	public Material lineMaterial;

	public float amplitude = 0.1f;

	public float frequency = 15f;

	public float flow = 35f;

	private float _CurTime;

	private float _PerTime;

	private bool _Enable;

	private float time = 0.0625f;

	private Vector3[] points = new Vector3[256];

	private int nPointNum;

	private float space;

	public LineRenderer mLineRender;

	public UEChainParam Param;

	public void Init()
	{
		mLineRender = base.gameObject.GetComponent<LineRenderer>();
		if (null == mLineRender)
		{
			mLineRender = base.gameObject.AddComponent<LineRenderer>();
		}
		mLineRender.useWorldSpace = true;
		mLineRender.receiveShadows = false;
		mLineRender.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
		mLineRender.startColor = c1; mLineRender.endColor = c2;
		mLineRender.startWidth = Param.StartWidth; mLineRender.endWidth = Param.EndWidth;
		mLineRender.enabled = (mLineRender.sharedMaterial != null && mLineRender.sharedMaterial.shader != null && mLineRender.sharedMaterial.shader.name != "Hidden/InternalErrorShader");
		time = 0.0625f;
		SetLine(Param.StartPos, Param.EndPos);
		_CurTime = 0f;
		_Enable = true;
	}

	public void Begin(UEChainParam param)
	{
		Param = param;
		_CurTime = 0f;
		if (0f >= Param.MoveTime)
		{
			_PerTime = 1f;
		}
		else
		{
			_PerTime = 1f / Param.MoveTime;
		}
		_Enable = false;
		SetLine(Param.StartPos, Param.StartPos);
	}

	public void UpdateInfo(UEChainParam param)
	{
		Param.SetParamInfo(param);
		SetLine(Param.StartPos, Param.EndPos);
	}

	public void SetMaterial(Material mat)
	{
		if (!(mat == null))
		{
			if (null == mLineRender)
			{
				Init();
			}
			UEGameObjectUtil.FixMaterialShader(mat, mLineRender);
			mLineRender.sharedMaterial = mat;
			mLineRender.enabled = true;
			SetLine(Param.StartPos, Param.EndPos);
		}
	}

	public void SetLine(Vector3 start, Vector3 end)
	{
		float magnitude = (start - end).magnitude;
		nPointNum = (int)(magnitude / Param.SetpLength) + 1;
		if (nPointNum > 256)
		{
			nPointNum = 256;
		}
		space = magnitude / (float)nPointNum;
		Vector3 normalized = (end - start).normalized;
		if ((bool)mLineRender)
		{
			mLineRender.positionCount = nPointNum + 1;
			int num = 0;
			for (num = 0; num < nPointNum; num++)
			{
				points[num] = start + normalized * space * num;
				float num2 = Mathf.Sin(space * (float)num * frequency + flow * Time.time);
				Vector3 vector = new Vector3(0f, num2 * amplitude, num2 * amplitude);
				mLineRender.SetPosition(num, points[num] + vector);
			}
			mLineRender.SetPosition(num, end);
		}
	}

	private void Update()
	{
		if (!_Enable)
		{
			time += Time.deltaTime;
			if (!(time < 0.0625f))
			{
				time = 0f;
				SetLine(Param.StartPos, Param.EndPos);
			}
			return;
		}
		_CurTime += UEEngineRoot.RealTime.DeltaTime;
		if (_CurTime < Param.MoveTime)
		{
			float num = (Param.EndPos - Param.StartPos).magnitude * _CurTime * _PerTime;
			Vector3 end = num * (Param.EndPos - Param.StartPos).normalized + Param.StartPos;
			time += Time.deltaTime;
			if (!(time < 0.0625f))
			{
				time = 0f;
				SetLine(Param.StartPos, end);
			}
		}
		else
		{
			_Enable = false;
		}
	}
}
