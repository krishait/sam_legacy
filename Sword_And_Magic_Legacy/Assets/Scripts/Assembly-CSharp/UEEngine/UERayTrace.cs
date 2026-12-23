using UnityEngine;

namespace UEEngine
{
	public class UERayTrace
	{
		public Ray ray = default(Ray);

		public float traceDist;

		public UETraceRt traceRt = new UETraceRt();
	}
}
