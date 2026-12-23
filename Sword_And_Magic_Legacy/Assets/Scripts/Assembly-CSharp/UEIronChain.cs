using UEEngine;
using UnityEngine;
using UnityEngine.Rendering;

public class UEIronChain : MonoBehaviour
{
	private Color c1 = Color.white;

	private Color c2 = Color.white;

	private float _CurTime;

	private float _PerTime;

	private int nPointNum;

	public bool _Enable;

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
		mLineRender.shadowCastingMode = ShadowCastingMode.Off;
		mLineRender.startColor = Color.white;
		mLineRender.endColor = Color.white;
		mLineRender.startWidth = Param.StartWidth;
		mLineRender.endWidth = Param.EndWidth;
		mLineRender.enabled = (mLineRender.sharedMaterial != null && mLineRender.sharedMaterial.shader != null && mLineRender.sharedMaterial.shader.name != "Hidden/InternalErrorShader");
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
			if (mLineRender == null)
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
		if (!mLineRender)
		{
			return;
		}
		mLineRender.positionCount = 2;
		mLineRender.SetPosition(0, start);
		mLineRender.SetPosition(1, end);
		Material sharedMaterial = mLineRender.sharedMaterial;
		if (null != sharedMaterial)
		{
			Vector2 textureScale = sharedMaterial.GetTextureScale("_MainTex");
			if (textureScale.x != (float)nPointNum || textureScale.y != 1f)
			{
				sharedMaterial.SetTextureScale("_MainTex", new Vector2(nPointNum, 1f));
			}
		}
	}

	private void Update()
	{
		if (!_Enable)
		{
			SetLine(Param.StartPos, Param.EndPos);
			return;
		}
		_CurTime += UEEngineRoot.RealTime.DeltaTime;
		if (_CurTime < Param.MoveTime)
		{
			float num = (Param.EndPos - Param.StartPos).magnitude * _CurTime * _PerTime;
			Vector3 end = num * (Param.EndPos - Param.StartPos).normalized + Param.StartPos;
			SetLine(Param.StartPos, end);
		}
		else
		{
			_Enable = false;
		}
	}
}
