using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	public class UEDebugRender
	{
		public List<Vector3> PosList = new List<Vector3>();

		public LineRenderer LineRender;

		public List<int> IndexList = new List<int>();

		public Color Color = Color.green;

		public float Width = 0.02f;

		public UETerrainDebugParam Param;

		public void ChangeColor(Color color)
		{
			if (null != LineRender)
			{
				LineRender.startColor = color;
				LineRender.endColor = color;
			}
		}

		public string GetShaderName()
		{
			if (Param == null || string.IsNullOrEmpty(Param.ShaderName))
			{
				return "UE/Effect/Effect_additive";
			}
			return Param.ShaderName;
		}

		public LineRenderer CreateLineRender()
		{
			if (null == LineRender)
			{
				GameObject gameObject = UEGameObjectUtil.NewGameObject("tlinerender");
				LineRender = gameObject.GetComponent<LineRenderer>();
				if (null == LineRender)
				{
					LineRender = gameObject.AddComponent<LineRenderer>();
				}
				Shader shader = Shader.Find(GetShaderName());
				LineRender.sharedMaterial = new Material(shader);
				Color startColor = ((Param == null) ? Color.green : Param.Color);
				Color endColor = ((Param == null) ? Color.green : Param.Color);
				LineRender.startColor = startColor;
				LineRender.endColor = endColor;
				float startWidth = ((Param == null) ? 0.02f : Param.Width);
				float endWidth = ((Param == null) ? 0.02f : Param.Width);
				LineRender.startWidth = startWidth;
				LineRender.endWidth = endWidth;
			}
			return LineRender;
		}

		public virtual void Destroy()
		{
			if (null != LineRender)
			{
				UEGameObjectUtil.Destroy(LineRender.gameObject);
				LineRender = null;
			}
		}

		public void SetPoint(int index, Vector3 pos)
		{
			if (index >= PosList.Count)
			{
				PosList.Add(pos);
			}
			else if (index >= 0)
			{
				PosList[index] = pos;
			}
		}

		public virtual void Update()
		{
			if (null != LineRender)
			{
				LineRender.positionCount = PosList.Count;
				LineRender.SetPositions(PosList.ToArray());
			}
		}

		public static bool IsDebug(int tflag, DEBUG_FLAG flag)
		{
			return (int)((uint)tflag & (uint)flag) > 0;
		}
	}
}
