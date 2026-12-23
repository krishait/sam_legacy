using System.Collections.Generic;

namespace UEEngine.Implement
{
	public class GAnimatorConfig
	{
		private static Dictionary<AnimationType, AnimatorParam> _animatorConfigs = new Dictionary<AnimationType, AnimatorParam>();

		private static bool inited = false;

		internal static void init()
		{
			inited = true;
			_animatorConfigs.Add(AnimationType.Stand, new AnimatorParam("MoveTime", -1f, AnimatorParamType.TypeFloat));
			_animatorConfigs.Add(AnimationType.Run, new AnimatorParam("MoveTime", 1f, AnimatorParamType.TypeFloat));
		}

		internal static AnimatorParam GetAnimatorParam(AnimationType type)
		{
			if (!inited)
			{
				init();
			}
			AnimatorParam value;
			if (_animatorConfigs.TryGetValue(type, out value))
			{
				return value;
			}
			return null;
		}
	}
}
