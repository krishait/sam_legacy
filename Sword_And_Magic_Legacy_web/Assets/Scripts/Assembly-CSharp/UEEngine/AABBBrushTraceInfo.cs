using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	public class AABBBrushTraceInfo : BrushTraceInfo
	{
		public List<QBrush> LstBrush { get; set; }

		public void Init(Vector3 start, Vector3 delta, Vector3 ext, List<QBrush> lstBrush = null, uint flags = uint.MaxValue, bool ray = false)
		{
			Init(start, delta, ext, flags, ray);
			LstBrush = lstBrush;
		}
	}
}
