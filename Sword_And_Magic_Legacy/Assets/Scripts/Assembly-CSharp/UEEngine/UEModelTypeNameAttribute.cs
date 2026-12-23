using System;

namespace UEEngine
{
	public class UEModelTypeNameAttribute : Attribute
	{
		private UEMODEL_TYPE _actype;

		public UEMODEL_TYPE ActTypeName
		{
			get
			{
				return _actype;
			}
		}

		public UEModelTypeNameAttribute(UEMODEL_TYPE type)
		{
			_actype = type;
		}

		public static UEMODEL_TYPE GetTypeFlag(object obj)
		{
			Type type = obj.GetType();
			return GetTypeFlagByType(type);
		}

		public static UEMODEL_TYPE GetTypeFlagByType(Type pro)
		{
			object[] customAttributes = pro.GetCustomAttributes(typeof(UEModelTypeNameAttribute), false);
			if (customAttributes.Length > 0)
			{
				UEModelTypeNameAttribute uEModelTypeNameAttribute = customAttributes[0] as UEModelTypeNameAttribute;
				return uEModelTypeNameAttribute.ActTypeName;
			}
			return UEMODEL_TYPE.NONE;
		}
	}
}
