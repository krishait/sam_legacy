using UnityEngine;

namespace UEEngine
{
	public class AnimatorParam
	{
		private string paraName;

		private object value;

		private AnimatorParamType paraType;

		internal AnimatorParam(string name, object va, AnimatorParamType type)
		{
			paraName = name;
			value = va;
			paraType = type;
		}

		internal void ExecuteParam(Animator _animator)
		{
			if (!(_animator == null))
			{
				switch (paraType)
				{
				case AnimatorParamType.TypeBool:
					_animator.SetBool(paraName, (bool)value);
					break;
				case AnimatorParamType.TypeFloat:
					_animator.SetFloat(paraName, (float)value);
					break;
				case AnimatorParamType.TypeInt:
					_animator.SetInteger(paraName, (int)value);
					break;
				}
			}
		}
	}
}
