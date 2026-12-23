using System;
using System.Collections.Generic;

namespace UEEngine
{
	public class UEActionTypeNameAttribute : Attribute
	{
		private UEActionType _actype;

		public UEActionType ActTypeName
		{
			get
			{
				return _actype;
			}
		}

		public UEActionTypeNameAttribute(UEActionType type)
		{
			_actype = type;
		}

		public static UEActionType GetTypeFlag(object obj)
		{
			Type type = obj.GetType();
			return getTypeFlagByType(type);
		}

		public static UEActionType getTypeFlagByType(Type pro)
		{
			object[] customAttributes = pro.GetCustomAttributes(typeof(UEActionTypeNameAttribute), false);
			if (customAttributes.Length > 0)
			{
				UEActionTypeNameAttribute uEActionTypeNameAttribute = customAttributes[0] as UEActionTypeNameAttribute;
				return uEActionTypeNameAttribute.ActTypeName;
			}
			return UEActionType.None;
		}

		public static Dictionary<string, string> GetActionTypeName()
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("None", "None");
			dictionary.Add(UEActionType.SceneEffect.ToString(), "场景特效");
			dictionary.Add(UEActionType.ActorEffect.ToString(), "角色特效");
			dictionary.Add(UEActionType.ActionSound.ToString(), "声音");
			dictionary.Add(UEActionType.AnimationQueue.ToString(), "角色动作");
			dictionary.Add(UEActionType.StartOpration.ToString(), "起始换武器");
			dictionary.Add(UEActionType.CameraShake.ToString(), "震屏");
			dictionary.Add(UEActionType.AttackAction.ToString(), "Att文件");
			dictionary.Add(UEActionType.AttachVisible.ToString(), "隐藏挂件");
			dictionary.Add(UEActionType.AttachSurround.ToString(), "挂件环绕");
			dictionary.Add(UEActionType.AttachHoming.ToString(), "挂件归位手部");
			dictionary.Add(UEActionType.CameraCurve.ToString(), "Debug相机动画");
			return dictionary;
		}
	}
}
