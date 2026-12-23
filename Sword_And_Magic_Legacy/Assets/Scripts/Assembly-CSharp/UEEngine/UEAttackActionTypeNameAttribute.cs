using System;

namespace UEEngine
{
	public class UEAttackActionTypeNameAttribute : Attribute
	{
		private UEAttackActionType _actype;

		public UEAttackActionType ActTypeName
		{
			get
			{
				return _actype;
			}
		}

		public UEAttackActionTypeNameAttribute(UEAttackActionType type)
		{
			_actype = type;
		}

		public static UEAttackActionType GetTypeFlag(object obj)
		{
			Type type = obj.GetType();
			return GetTypeFlagByType(type);
		}

		public static UEAttackActionType GetTypeFlagByType(Type pro)
		{
			object[] customAttributes = pro.GetCustomAttributes(typeof(UEAttackActionTypeNameAttribute), false);
			if (customAttributes.Length > 0)
			{
				UEAttackActionTypeNameAttribute uEAttackActionTypeNameAttribute = customAttributes[0] as UEAttackActionTypeNameAttribute;
				return uEAttackActionTypeNameAttribute.ActTypeName;
			}
			return UEAttackActionType.None;
		}
	}
}
