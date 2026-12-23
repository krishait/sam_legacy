using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Reflection;
using System.Reflection.Emit;
using UEEngine;

namespace fastJSON
{
	internal sealed class Reflection
	{
		private delegate object CreateObject();

		internal delegate object GenericGetter(object obj);

		internal delegate object GenericSetter(object target, object value);

		private SafeDictionary<Type, CreateObject> _constrcache = new SafeDictionary<Type, CreateObject>();

		internal SafeDictionary<Type, Deserialize> _customDeserializer = new SafeDictionary<Type, Deserialize>();

		internal SafeDictionary<Type, Serialize> _customSerializer = new SafeDictionary<Type, Serialize>();

		private SafeDictionary<Type, Type> _genericTypeDef = new SafeDictionary<Type, Type>();

		private SafeDictionary<Type, Type[]> _genericTypes = new SafeDictionary<Type, Type[]>();

		private SafeDictionary<Type, Getters[]> _getterscache = new SafeDictionary<Type, Getters[]>();

		private SafeDictionary<string, Dictionary<string, myPropInfo>> _propertycache = new SafeDictionary<string, Dictionary<string, myPropInfo>>();

		private SafeDictionary<Type, string> _tyname = new SafeDictionary<Type, string>();

		private SafeDictionary<string, Type> _typecache = new SafeDictionary<string, Type>();

		private static readonly Reflection instance = new Reflection();

		public static Reflection Instance
		{
			get
			{
				return instance;
			}
		}

		private Reflection()
		{
		}

		internal object CreateCustom(string v, Type type)
		{
			Deserialize value;
			_customDeserializer.TryGetValue(type, out value);
			return value(v);
		}

		internal static GenericGetter CreateGetField(Type type, FieldInfo fieldInfo)
		{
			DynamicMethod dynamicMethod = new DynamicMethod("_", typeof(object), new Type[1] { typeof(object) }, type);
			ILGenerator iLGenerator = dynamicMethod.GetILGenerator();
			if (!type.IsClass)
			{
				LocalBuilder local = iLGenerator.DeclareLocal(type);
				iLGenerator.Emit(OpCodes.Ldarg_0);
				iLGenerator.Emit(OpCodes.Unbox_Any, type);
				iLGenerator.Emit(OpCodes.Stloc_0);
				iLGenerator.Emit(OpCodes.Ldloca_S, local);
				iLGenerator.Emit(OpCodes.Ldfld, fieldInfo);
				if (fieldInfo.FieldType.IsValueType)
				{
					iLGenerator.Emit(OpCodes.Box, fieldInfo.FieldType);
				}
			}
			else
			{
				iLGenerator.Emit(OpCodes.Ldarg_0);
				iLGenerator.Emit(OpCodes.Ldfld, fieldInfo);
				if (fieldInfo.FieldType.IsValueType)
				{
					iLGenerator.Emit(OpCodes.Box, fieldInfo.FieldType);
				}
			}
			iLGenerator.Emit(OpCodes.Ret);
			return (GenericGetter)dynamicMethod.CreateDelegate(typeof(GenericGetter));
		}

		internal static GenericGetter CreateGetMethod(Type type, PropertyInfo propertyInfo)
		{
			MethodInfo getMethod = propertyInfo.GetGetMethod();
			if (getMethod == null)
			{
				return null;
			}
			DynamicMethod dynamicMethod = new DynamicMethod("_", typeof(object), new Type[1] { typeof(object) }, type);
			ILGenerator iLGenerator = dynamicMethod.GetILGenerator();
			if (!type.IsClass)
			{
				LocalBuilder local = iLGenerator.DeclareLocal(type);
				iLGenerator.Emit(OpCodes.Ldarg_0);
				iLGenerator.Emit(OpCodes.Unbox_Any, type);
				iLGenerator.Emit(OpCodes.Stloc_0);
				iLGenerator.Emit(OpCodes.Ldloca_S, local);
				iLGenerator.EmitCall(OpCodes.Call, getMethod, null);
				if (propertyInfo.PropertyType.IsValueType)
				{
					iLGenerator.Emit(OpCodes.Box, propertyInfo.PropertyType);
				}
			}
			else
			{
				iLGenerator.Emit(OpCodes.Ldarg_0);
				iLGenerator.Emit(OpCodes.Castclass, propertyInfo.DeclaringType);
				iLGenerator.EmitCall(OpCodes.Callvirt, getMethod, null);
				if (propertyInfo.PropertyType.IsValueType)
				{
					iLGenerator.Emit(OpCodes.Box, propertyInfo.PropertyType);
				}
			}
			iLGenerator.Emit(OpCodes.Ret);
			return (GenericGetter)dynamicMethod.CreateDelegate(typeof(GenericGetter));
		}

		private myPropInfo CreateMyProp(Type t, string name, bool customType)
		{
			myPropInfo result = default(myPropInfo);
			myPropInfoType type = myPropInfoType.Unknown;
			myPropInfoFlags flags = myPropInfoFlags.CanWrite | myPropInfoFlags.Filled;
			if (t == typeof(int) || t == typeof(int?))
			{
				type = myPropInfoType.Int;
			}
			else if (t == typeof(long) || t == typeof(long?))
			{
				type = myPropInfoType.Long;
			}
			else if (t == typeof(string))
			{
				type = myPropInfoType.String;
			}
			else if (t == typeof(bool) || t == typeof(bool?))
			{
				type = myPropInfoType.Bool;
			}
			else if (t == typeof(DateTime) || t == typeof(DateTime?))
			{
				type = myPropInfoType.DateTime;
			}
			else if (t.IsEnum)
			{
				type = myPropInfoType.Enum;
			}
			else if (t == typeof(Guid) || t == typeof(Guid?))
			{
				type = myPropInfoType.Guid;
			}
			else if (t == typeof(StringDictionary))
			{
				type = myPropInfoType.StringDictionary;
			}
			else if (t == typeof(NameValueCollection))
			{
				type = myPropInfoType.NameValue;
			}
			else if (t.IsArray)
			{
				result.bt = t.GetElementType();
				type = ((t != typeof(byte[])) ? myPropInfoType.Array : myPropInfoType.ByteArray);
			}
			else if (t.Name.Contains("Dictionary"))
			{
				result.GenericTypes = Instance.GetGenericArguments(t);
				type = ((result.GenericTypes.Length <= 0 || result.GenericTypes[0] != typeof(string)) ? myPropInfoType.Dictionary : myPropInfoType.StringKeyDictionary);
			}
			else if (t == typeof(Hashtable))
			{
				type = myPropInfoType.Hashtable;
			}
			else if (customType)
			{
				type = myPropInfoType.Custom;
			}
			result.IsClass = t.IsClass;
			result.IsValueType = t.IsValueType;
			if (t.IsGenericType)
			{
				result.IsGenericType = true;
				result.bt = t.GetGenericArguments()[0];
			}
			result.pt = t;
			result.Name = name;
			result.changeType = GetChangeType(t);
			result.Type = type;
			result.Flags = flags;
			return result;
		}

		internal static GenericSetter CreateSetField(Type type, FieldInfo fieldInfo)
		{
			Type[] array = new Type[2];
			array[0] = (array[1] = typeof(object));
			DynamicMethod dynamicMethod = new DynamicMethod("_", typeof(object), array, type);
			ILGenerator iLGenerator = dynamicMethod.GetILGenerator();
			if (!type.IsClass)
			{
				LocalBuilder local = iLGenerator.DeclareLocal(type);
				iLGenerator.Emit(OpCodes.Ldarg_0);
				iLGenerator.Emit(OpCodes.Unbox_Any, type);
				iLGenerator.Emit(OpCodes.Stloc_0);
				iLGenerator.Emit(OpCodes.Ldloca_S, local);
				iLGenerator.Emit(OpCodes.Ldarg_1);
				if (fieldInfo.FieldType.IsClass)
				{
					iLGenerator.Emit(OpCodes.Castclass, fieldInfo.FieldType);
				}
				else
				{
					iLGenerator.Emit(OpCodes.Unbox_Any, fieldInfo.FieldType);
				}
				iLGenerator.Emit(OpCodes.Stfld, fieldInfo);
				iLGenerator.Emit(OpCodes.Ldloc_0);
				iLGenerator.Emit(OpCodes.Box, type);
				iLGenerator.Emit(OpCodes.Ret);
			}
			else
			{
				iLGenerator.Emit(OpCodes.Ldarg_0);
				iLGenerator.Emit(OpCodes.Ldarg_1);
				if (fieldInfo.FieldType.IsValueType)
				{
					iLGenerator.Emit(OpCodes.Unbox_Any, fieldInfo.FieldType);
				}
				iLGenerator.Emit(OpCodes.Stfld, fieldInfo);
				iLGenerator.Emit(OpCodes.Ldarg_0);
				iLGenerator.Emit(OpCodes.Ret);
			}
			return (GenericSetter)dynamicMethod.CreateDelegate(typeof(GenericSetter));
		}

		internal static GenericSetter CreateSetMethod(Type type, PropertyInfo propertyInfo)
		{
			MethodInfo setMethod = propertyInfo.GetSetMethod();
			if (setMethod == null)
			{
				return null;
			}
			Type[] array = new Type[2];
			array[0] = (array[1] = typeof(object));
			DynamicMethod dynamicMethod = new DynamicMethod("_", typeof(object), array);
			ILGenerator iLGenerator = dynamicMethod.GetILGenerator();
			if (!type.IsClass)
			{
				LocalBuilder local = iLGenerator.DeclareLocal(type);
				iLGenerator.Emit(OpCodes.Ldarg_0);
				iLGenerator.Emit(OpCodes.Unbox_Any, type);
				iLGenerator.Emit(OpCodes.Stloc_0);
				iLGenerator.Emit(OpCodes.Ldloca_S, local);
				iLGenerator.Emit(OpCodes.Ldarg_1);
				if (propertyInfo.PropertyType.IsClass)
				{
					iLGenerator.Emit(OpCodes.Castclass, propertyInfo.PropertyType);
				}
				else
				{
					iLGenerator.Emit(OpCodes.Unbox_Any, propertyInfo.PropertyType);
				}
				iLGenerator.EmitCall(OpCodes.Call, setMethod, null);
				iLGenerator.Emit(OpCodes.Ldloc_0);
				iLGenerator.Emit(OpCodes.Box, type);
			}
			else
			{
				iLGenerator.Emit(OpCodes.Ldarg_0);
				iLGenerator.Emit(OpCodes.Castclass, propertyInfo.DeclaringType);
				iLGenerator.Emit(OpCodes.Ldarg_1);
				if (propertyInfo.PropertyType.IsClass)
				{
					iLGenerator.Emit(OpCodes.Castclass, propertyInfo.PropertyType);
				}
				else
				{
					iLGenerator.Emit(OpCodes.Unbox_Any, propertyInfo.PropertyType);
				}
				iLGenerator.EmitCall(OpCodes.Callvirt, setMethod, null);
				iLGenerator.Emit(OpCodes.Ldarg_0);
			}
			iLGenerator.Emit(OpCodes.Ret);
			return (GenericSetter)dynamicMethod.CreateDelegate(typeof(GenericSetter));
		}

		internal object FastCreateInstance(Type objtype)
		{
			try
			{
				CreateObject value = null;
				if (_constrcache.TryGetValue(objtype, out value))
				{
					return value();
				}
				if (objtype.IsClass)
				{
					DynamicMethod dynamicMethod = new DynamicMethod("_", objtype, null);
					ILGenerator iLGenerator = dynamicMethod.GetILGenerator();
					iLGenerator.Emit(OpCodes.Newobj, objtype.GetConstructor(Type.EmptyTypes));
					iLGenerator.Emit(OpCodes.Ret);
					value = (CreateObject)dynamicMethod.CreateDelegate(typeof(CreateObject));
					_constrcache.Add(objtype, value);
				}
				else
				{
					DynamicMethod dynamicMethod2 = new DynamicMethod("_", typeof(object), null);
					ILGenerator iLGenerator2 = dynamicMethod2.GetILGenerator();
					LocalBuilder local = iLGenerator2.DeclareLocal(objtype);
					iLGenerator2.Emit(OpCodes.Ldloca_S, local);
					iLGenerator2.Emit(OpCodes.Initobj, objtype);
					iLGenerator2.Emit(OpCodes.Ldloc_0);
					iLGenerator2.Emit(OpCodes.Box, objtype);
					iLGenerator2.Emit(OpCodes.Ret);
					value = (CreateObject)dynamicMethod2.CreateDelegate(typeof(CreateObject));
					_constrcache.Add(objtype, value);
				}
				return value();
			}
			catch (Exception innerException)
			{
				throw new Exception(string.Format("Failed to fast create instance for type '{0}' from assembly '{1}'", objtype.FullName, objtype.AssemblyQualifiedName), innerException);
			}
		}

		private Type GetChangeType(Type conversionType)
		{
			if (conversionType.IsGenericType && conversionType.GetGenericTypeDefinition().Equals(typeof(Nullable<>)))
			{
				return Instance.GetGenericArguments(conversionType)[0];
			}
			return conversionType;
		}

		public Type[] GetGenericArguments(Type t)
		{
			Type[] value = null;
			if (!_genericTypes.TryGetValue(t, out value))
			{
				value = t.GetGenericArguments();
				_genericTypes.Add(t, value);
			}
			return value;
		}

		public Type GetGenericTypeDefinition(Type t)
		{
			Type value = null;
			if (!_genericTypeDef.TryGetValue(t, out value))
			{
				value = t.GetGenericTypeDefinition();
				_genericTypeDef.Add(t, value);
			}
			return value;
		}

		internal Getters[] GetGetters(Type type, JSONParameters param)
		{
			Getters[] value = null;
			if (!_getterscache.TryGetValue(type, out value))
			{
				PropertyInfo[] properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public);
				List<Getters> list = new List<Getters>();
				PropertyInfo[] array = properties;
				foreach (PropertyInfo propertyInfo in array)
				{
					if (!propertyInfo.CanWrite && !param.ShowReadOnlyProperties)
					{
						continue;
					}
					UEEditorFieldTypes fieldFlag = UEEditorFieldAttribute.GetFieldFlag(propertyInfo);
					if (param.IgnoreAttributes != null && fieldFlag != UEEditorFieldTypes.Null)
					{
						bool flag = false;
						foreach (UEEditorFieldTypes ignoreAttribute in param.IgnoreAttributes)
						{
							if (fieldFlag == ignoreAttribute)
							{
								flag = true;
								break;
							}
						}
						if (flag)
						{
							continue;
						}
					}
					GenericGetter genericGetter = CreateGetMethod(type, propertyInfo);
					if (genericGetter != null)
					{
						Getters item = new Getters
						{
							Getter = genericGetter,
							Name = propertyInfo.Name
						};
						list.Add(item);
					}
				}
				value = list.ToArray();
				_getterscache.Add(type, value);
			}
			return value;
		}

		public Dictionary<string, myPropInfo> Getproperties(Type type, string typename, bool IgnoreCaseOnDeserialize, bool customType)
		{
			Dictionary<string, myPropInfo> value = null;
			if (!_propertycache.TryGetValue(typename, out value))
			{
				value = new Dictionary<string, myPropInfo>();
				PropertyInfo[] properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public);
				foreach (PropertyInfo propertyInfo in properties)
				{
					myPropInfo value2 = CreateMyProp(propertyInfo.PropertyType, propertyInfo.Name, customType);
					value2.Flags |= myPropInfoFlags.CanWrite;
					value2.setter = CreateSetMethod(type, propertyInfo);
					value2.getter = CreateGetMethod(type, propertyInfo);
					if (IgnoreCaseOnDeserialize)
					{
						value.Add(propertyInfo.Name.ToLower(), value2);
					}
					else
					{
						value.Add(propertyInfo.Name, value2);
					}
				}
				FieldInfo[] fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public);
				foreach (FieldInfo fieldInfo in fields)
				{
					myPropInfo value3 = CreateMyProp(fieldInfo.FieldType, fieldInfo.Name, customType);
					value3.setter = CreateSetField(type, fieldInfo);
					value3.getter = CreateGetField(type, fieldInfo);
					if (IgnoreCaseOnDeserialize)
					{
						value.Add(fieldInfo.Name.ToLower(), value3);
					}
					else
					{
						value.Add(fieldInfo.Name, value3);
					}
				}
				_propertycache.Add(typename, value);
			}
			return value;
		}

		internal string GetTypeAssemblyName(Type t)
		{
			string value = string.Empty;
			if (_tyname.TryGetValue(t, out value))
			{
				return value;
			}
			string fullName = t.FullName;
			_tyname.Add(t, fullName);
			return fullName;
		}

		internal Type GetTypeFromCache(string typename)
		{
			Type value = null;
			if (_typecache.TryGetValue(typename, out value))
			{
				return value;
			}
			Type type = Type.GetType(typename);
			_typecache.Add(typename, type);
			return type;
		}

		internal bool IsTypeRegistered(Type t)
		{
			if (_customSerializer.Count == 0)
			{
				return false;
			}
			Serialize value;
			return _customSerializer.TryGetValue(t, out value);
		}

		internal void RegisterCustomType(Type type, Serialize serializer, Deserialize deserializer)
		{
			if (type != null && serializer != null && deserializer != null)
			{
				_customSerializer.Add(type, serializer);
				_customDeserializer.Add(type, deserializer);
				Instance.ResetPropertyCache();
			}
		}

		internal void ResetPropertyCache()
		{
			_propertycache = new SafeDictionary<string, Dictionary<string, myPropInfo>>();
		}
	}
}
