using System;
using System.Collections.Generic;

namespace UEEngine
{
	public class UEActionDataTypeNameAttribute : Attribute
	{
		private UEActionDataType _actype;

		public UEActionDataType ActTypeName
		{
			get
			{
				return _actype;
			}
		}

		public UEActionDataTypeNameAttribute(UEActionDataType type)
		{
			_actype = type;
		}

		public static UEActionDataType GetTypeFlag(object obj)
		{
			Type type = obj.GetType();
			return GetActionDataFlagByType(type);
		}

		public static UEActionDataType GetActionDataFlagByType(Type pro)
		{
			object[] customAttributes = pro.GetCustomAttributes(typeof(UEActionDataTypeNameAttribute), false);
			if (customAttributes.Length > 0)
			{
				UEActionDataTypeNameAttribute uEActionDataTypeNameAttribute = customAttributes[0] as UEActionDataTypeNameAttribute;
				return uEActionDataTypeNameAttribute.ActTypeName;
			}
			return UEActionDataType.None;
		}

		public static Dictionary<string, string> GetActionTypeName()
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("None", "None");
			dictionary.Add(UEActionDataType.SceneEffect.ToString(), "场景特效");
			dictionary.Add(UEActionDataType.ActorEffect.ToString(), "角色特效");
			dictionary.Add(UEActionDataType.ActionSound.ToString(), "声音");
			dictionary.Add(UEActionDataType.AnimationQueue.ToString(), "角色动作");
			dictionary.Add(UEActionDataType.StartOpration.ToString(), "起始换武器");
			dictionary.Add(UEActionDataType.CameraShake.ToString(), "震屏");
			dictionary.Add(UEActionDataType.AttackAction.ToString(), "Att文件");
			dictionary.Add(UEActionDataType.AttachVisible.ToString(), "隐藏挂件");
			dictionary.Add(UEActionDataType.AttachSurround.ToString(), "挂件环绕");
			dictionary.Add(UEActionDataType.AttachHoming.ToString(), "挂件归位手部");
			dictionary.Add(UEActionDataType.CameraCurve.ToString(), "Debug相机动画");
			return dictionary;
		}
	}
}
