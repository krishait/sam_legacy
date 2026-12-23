using UnityEngine;

namespace UEEngine
{
	public interface IUEEntityAction
	{
		Vector3 TargetPos { get; set; }

		void Stop();
	}
}
