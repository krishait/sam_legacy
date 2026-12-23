using System;
using System.Reflection;

namespace UEEngine
{
	[AttributeUsage(AttributeTargets.All, Inherited = false, AllowMultiple = true)]
	public class UEEditorFieldAttribute : Attribute
	{
		private UEEditorFieldTypes _fieldType;

		public UEEditorFieldTypes FieldTypeName
		{
			get
			{
				return _fieldType;
			}
		}

		public UEEditorFieldAttribute(UEEditorFieldTypes type)
		{
			_fieldType = type;
		}

		public static UEEditorFieldTypes GetFieldFlag(object obj, string proName)
		{
			Type type = obj.GetType();
			PropertyInfo[] properties = type.GetProperties();
			foreach (PropertyInfo propertyInfo in properties)
			{
				if (propertyInfo.Name == proName)
				{
					return GetFieldFlag(propertyInfo);
				}
			}
			return UEEditorFieldTypes.Null;
		}

		public static UEEditorFieldTypes GetFieldFlag(PropertyInfo pro)
		{
			object[] customAttributes = pro.GetCustomAttributes(typeof(UEEditorFieldAttribute), false);
			if (customAttributes.Length > 0)
			{
				UEEditorFieldAttribute uEEditorFieldAttribute = customAttributes[0] as UEEditorFieldAttribute;
				return uEEditorFieldAttribute.FieldTypeName;
			}
			return UEEditorFieldTypes.Null;
		}
	}
}
