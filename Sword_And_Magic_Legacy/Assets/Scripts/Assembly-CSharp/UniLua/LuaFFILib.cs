using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using UniLua.Tools;

namespace UniLua
{
	internal class LuaFFILib
	{
		private static class LuaStackUtil
		{
			public static int PushRawValue(ILuaState lua, object o, Type t)
			{
				switch (t.FullName)
				{
				case "System.Boolean":
					lua.PushBoolean((bool)o);
					return 1;
				case "System.Char":
					lua.PushString(((char)o/*cast due to constrained. prefix*/).ToString());
					return 1;
				case "System.Byte":
					lua.PushNumber((int)(byte)o);
					return 1;
				case "System.SByte":
					lua.PushNumber((sbyte)o);
					return 1;
				case "System.Int16":
					lua.PushNumber((short)o);
					return 1;
				case "System.UInt16":
					lua.PushNumber((int)(ushort)o);
					return 1;
				case "System.Int32":
					lua.PushNumber((int)o);
					return 1;
				case "System.UInt32":
					lua.PushNumber((uint)o);
					return 1;
				case "System.Int64":
					throw new NotImplementedException();
				case "System.UInt64":
					lua.PushUInt64((ulong)o);
					return 1;
				case "System.Single":
					lua.PushNumber((float)o);
					return 1;
				case "System.Double":
					lua.PushNumber((double)o);
					return 1;
				case "System.Decimal":
					lua.PushLightUserData((decimal)o);
					return 1;
				case "System.String":
					lua.PushString(o as string);
					return 1;
				case "System.Object":
					lua.PushLightUserData(o);
					return 1;
				default:
					lua.PushLightUserData(o);
					return 1;
				}
			}

			public static object ToRawValue(ILuaState lua, int index, Type t)
			{
				switch (t.FullName)
				{
				case "System.Boolean":
					return lua.ToBoolean(index);
				case "System.Char":
				{
					string text = lua.ToString(index);
					if (string.IsNullOrEmpty(text))
					{
						return null;
					}
					return text[0];
				}
				case "System.Byte":
					return (byte)lua.ToNumber(index);
				case "System.SByte":
					return (sbyte)lua.ToNumber(index);
				case "System.Int16":
					return (short)lua.ToNumber(index);
				case "System.UInt16":
					return (ushort)lua.ToNumber(index);
				case "System.Int32":
					return (int)lua.ToNumber(index);
				case "System.UInt32":
					return (uint)lua.ToNumber(index);
				case "System.Int64":
					return (long)lua.ToUserData(index);
				case "System.UInt64":
					return (ulong)lua.ToUserData(index);
				case "System.Single":
					return (float)lua.ToNumber(index);
				case "System.Double":
					return lua.ToNumber(index);
				case "System.Decimal":
					return (decimal)lua.ToUserData(index);
				case "System.String":
					return lua.ToString(index);
				case "System.Object":
					return lua.ToUserData(index);
				default:
				{
					object obj = lua.ToUserData(index);
					if (obj == null)
					{
						return null;
					}
					return obj;
				}
				}
			}
		}

		private abstract class FFIMethodBase
		{
			private MethodBase Method;

			private Type[] ParameterTypes;

			public FFIMethodBase(MethodBase minfo)
			{
				Method = minfo;
				ParameterInfo[] parameters = minfo.GetParameters();
				ParameterTypes = new Type[parameters.Length];
				for (int i = 0; i < parameters.Length; i++)
				{
					ParameterTypes[i] = parameters[i].ParameterType;
				}
			}

			public int Call(ILuaState lua)
			{
				int top = lua.GetTop();
				object obj = lua.ToUserData(2);
				int num = top - 3 + 1;
				object[] array = new object[num];
				for (int i = 0; i < num; i++)
				{
					int index = 3 + i;
					Type t = ParameterTypes[i];
					array[i] = LuaStackUtil.ToRawValue(lua, index, t);
				}
				object o = Method.Invoke(obj, array);
				return PushReturnValue(lua, o);
			}

			protected virtual int PushReturnValue(ILuaState lua, object o)
			{
				return 0;
			}
		}

		private class FFIMethodInfo : FFIMethodBase
		{
			private Type ReturnType;

			public FFIMethodInfo(MethodInfo minfo)
				: base(minfo)
			{
				ReturnType = minfo.ReturnParameter.ParameterType;
			}

			protected override int PushReturnValue(ILuaState lua, object o)
			{
				return LuaStackUtil.PushRawValue(lua, o, ReturnType);
			}
		}

		private class FFIConstructorInfo : FFIMethodBase
		{
			public FFIConstructorInfo(ConstructorInfo cinfo)
				: base(cinfo)
			{
			}

			protected override int PushReturnValue(ILuaState lua, object o)
			{
				lua.PushLightUserData(o);
				return 1;
			}
		}

		private class FuncSignature
		{
			public string FuncName;

			public string ReturnType;

			public string[] ParameterTypes;
		}

		private class FuncSignatureParser
		{
			private LLex Lexer;

			private FuncSignature Result;

			public static FuncSignature Parse(ILuaState lua, string signature)
			{
				StringLoadInfo loadinfo = new StringLoadInfo(signature);
				FuncSignatureParser funcSignatureParser = new FuncSignatureParser();
				funcSignatureParser.Lexer = new LLex(lua, loadinfo, signature);
				funcSignatureParser.Result = new FuncSignature();
				return funcSignatureParser.parse(signature);
			}

			private FuncSignature parse(string signature)
			{
				Lexer.Next();
				FuncSignature();
				return Result;
			}

			private void FuncSignature()
			{
				string text = TypeName();
				string text2 = TypeName();
				if (string.IsNullOrEmpty(text2))
				{
					if (string.IsNullOrEmpty(text))
					{
						Lexer.SyntaxError("function name expected");
					}
					else
					{
						Result.ReturnType = null;
						Result.FuncName = text;
					}
				}
				else
				{
					Result.ReturnType = text;
					Result.FuncName = text2;
				}
				FuncArgs();
				if (Lexer.Token.TokenType != 289)
				{
					Lexer.SyntaxError("redundant tail characters:" + Lexer.Token);
				}
			}

			private string TypeName()
			{
				StringBuilder stringBuilder = new StringBuilder();
				while (Lexer.Token.TokenType == 288)
				{
					stringBuilder.Append(CheckName());
					if (!TestNext(46))
					{
						break;
					}
					stringBuilder.Append('.');
				}
				return stringBuilder.ToString();
			}

			private void ReturnType()
			{
				if (Lexer.Token.TokenType == 288)
				{
					NameToken nameToken = Lexer.Token as NameToken;
					if (nameToken != null)
					{
						Result.ReturnType = nameToken.SemInfo;
						Lexer.Next();
					}
				}
				Lexer.SyntaxError("return type expected");
			}

			private void FuncName()
			{
				if (Lexer.Token.TokenType == 288)
				{
					NameToken nameToken = Lexer.Token as NameToken;
					if (nameToken != null)
					{
						Result.FuncName = nameToken.SemInfo;
						Lexer.Next();
					}
				}
				Lexer.SyntaxError("function name expected");
			}

			private string CheckName()
			{
				NameToken nameToken = Lexer.Token as NameToken;
				string semInfo = nameToken.SemInfo;
				Lexer.Next();
				return semInfo;
			}

			private void TypeList()
			{
				List<string> list = new List<string>();
				while (Lexer.Token.TokenType == 288)
				{
					list.Add(CheckName());
					if (!TestNext(44))
					{
						break;
					}
				}
				Result.ParameterTypes = list.ToArray();
			}

			private void FuncArgs()
			{
				if (Lexer.Token.TokenType == 40)
				{
					int lineNumber = Lexer.LineNumber;
					Lexer.Next();
					if (TestNext(41))
					{
						Result.ParameterTypes = new string[0];
						return;
					}
					TypeList();
					CheckMatch(41, 40, lineNumber);
				}
			}

			private bool TestNext(int tokenType)
			{
				if (Lexer.Token.TokenType == tokenType)
				{
					Lexer.Next();
					return true;
				}
				return false;
			}

			private void ErrorExpected(int token)
			{
				Lexer.SyntaxError(string.Format("{0} expected", ((char)token/*cast due to constrained. prefix*/).ToString()));
			}

			private void CheckMatch(int what, int who, int where)
			{
				if (!TestNext(what))
				{
					if (where == Lexer.LineNumber)
					{
						ErrorExpected(what);
					}
					else
					{
						Lexer.SyntaxError(string.Format("{0} expected (to close {1} at line {2})", ((char)what/*cast due to constrained. prefix*/).ToString(), ((char)who/*cast due to constrained. prefix*/).ToString(), where));
					}
				}
			}
		}

		public const string LIB_NAME = "ffi.cs";

		private static List<Assembly> AssemblyList;

		private static List<string> UsingList;

		static LuaFFILib()
		{
			AssemblyList = new List<Assembly>();
			UsingList = new List<string>();
		}

		public static int OpenLib(ILuaState lua)
		{
			NameFuncPair[] define = new NameFuncPair[17]
			{
				new NameFuncPair("clear_assembly_list", FFI_ClearAssemblyList),
				new NameFuncPair("add_assembly", FFI_AddAssembly),
				new NameFuncPair("clear_using_list", FFI_ClearUsingList),
				new NameFuncPair("using", FFI_Using),
				new NameFuncPair("parse_signature", FFI_ParseSignature),
				new NameFuncPair("get_type", FFI_GetType),
				new NameFuncPair("get_constructor", FFI_GetConstructor),
				new NameFuncPair("get_static_method", FFI_GetStaticMethod),
				new NameFuncPair("get_method", FFI_GetMethod),
				new NameFuncPair("call_method", FFI_CallMethod),
				new NameFuncPair("get_field", FFI_GetField),
				new NameFuncPair("get_field_value", FFI_GetFieldValue),
				new NameFuncPair("set_field_value", FFI_SetFieldValue),
				new NameFuncPair("get_prop", FFI_GetProp),
				new NameFuncPair("get_static_prop", FFI_GetStaticProp),
				new NameFuncPair("get_prop_value", FFI_GetPropValue),
				new NameFuncPair("set_prop_value", FFI_SetPropValue)
			};
			lua.L_NewLib(define);
			return 1;
		}

		private static int FFI_ClearAssemblyList(ILuaState lua)
		{
			AssemblyList.Clear();
			return 0;
		}

		private static int FFI_AddAssembly(ILuaState lua)
		{
			string text = lua.ToString(1);
			Assembly assembly = Assembly.Load(text);
			if (assembly != null)
			{
				AssemblyList.Add(assembly);
			}
			else
			{
				ULDebug.LogError("assembly not found:" + text);
			}
			return 0;
		}

		private static int FFI_ClearUsingList(ILuaState lua)
		{
			UsingList.Clear();
			return 0;
		}

		private static int FFI_Using(ILuaState lua)
		{
			string item = lua.ToString(1);
			UsingList.Add(item);
			return 0;
		}

		private static int FFI_ParseSignature(ILuaState lua)
		{
			string signature = lua.ToString(1);
			FuncSignature funcSignature = FuncSignatureParser.Parse(lua, signature);
			if (funcSignature.ReturnType != null)
			{
				lua.PushString(funcSignature.ReturnType);
			}
			else
			{
				lua.PushNil();
			}
			lua.PushString(funcSignature.FuncName);
			if (funcSignature.ParameterTypes != null)
			{
				lua.NewTable();
				for (int i = 0; i < funcSignature.ParameterTypes.Length; i++)
				{
					lua.PushString(funcSignature.ParameterTypes[i]);
					lua.RawSetI(-2, i + 1);
				}
			}
			else
			{
				lua.PushNil();
			}
			return 3;
		}

		private static int FFI_GetType(ILuaState lua)
		{
			string typename = lua.ToString(1);
			Type type = GetType(typename);
			if (type != null)
			{
				lua.PushLightUserData(type);
			}
			else
			{
				lua.PushNil();
			}
			return 1;
		}

		private static int FFI_GetConstructor(ILuaState lua)
		{
			Type type = (Type)lua.ToUserData(1);
			int num = lua.RawLen(2);
			Type[] array = new Type[num];
			for (int i = 0; i < num; i++)
			{
				lua.RawGetI(2, i + 1);
				array[i] = (Type)lua.ToUserData(-1);
				lua.Pop(1);
			}
			ConstructorInfo constructor = type.GetConstructor(array);
			FFIConstructorInfo o = new FFIConstructorInfo(constructor);
			lua.PushLightUserData(o);
			return 1;
		}

		private static int GetMethodAux(ILuaState lua, BindingFlags flags)
		{
			Type type = (Type)lua.ToUserData(1);
			string name = lua.ToString(2);
			int num = lua.RawLen(3);
			Type[] array = new Type[num];
			for (int i = 0; i < num; i++)
			{
				lua.RawGetI(3, i + 1);
				array[i] = (Type)lua.ToUserData(-1);
				lua.Pop(1);
			}
			MethodInfo method = type.GetMethod(name, flags, null, CallingConventions.Any, array, null);
			if (method == null)
			{
				return 0;
			}
			FFIMethodInfo o = new FFIMethodInfo(method);
			lua.PushLightUserData(o);
			return 1;
		}

		private static int FFI_GetMethod(ILuaState lua)
		{
			return GetMethodAux(lua, BindingFlags.Instance | BindingFlags.Public | BindingFlags.InvokeMethod);
		}

		private static int FFI_GetStaticMethod(ILuaState lua)
		{
			return GetMethodAux(lua, BindingFlags.Static | BindingFlags.Public | BindingFlags.InvokeMethod);
		}

		private static int FFI_CallMethod(ILuaState lua)
		{
			FFIMethodBase fFIMethodBase = (FFIMethodBase)lua.ToUserData(1);
			if (fFIMethodBase != null)
			{
				try
				{
					return fFIMethodBase.Call(lua);
				}
				catch (Exception ex)
				{
					lua.PushString("call_method Exception: " + ex.Message + "\nSource:\n" + ex.Source + "\nStaceTrace:\n" + ex.StackTrace);
					lua.Error();
					return 0;
				}
			}
			lua.PushString("call_method cannot find MethodInfo");
			lua.Error();
			return 0;
		}

		private static int FFI_GetField(ILuaState lua)
		{
			Type type = (Type)lua.ToUserData(1);
			string text = lua.ToString(2);
			FieldInfo field = type.GetField(text, BindingFlags.Instance | BindingFlags.Public);
			if (field == null)
			{
				throw new Exception("GetField failed:" + text);
			}
			lua.PushLightUserData(field);
			return 1;
		}

		private static int FFI_GetFieldValue(ILuaState lua)
		{
			FieldInfo fieldInfo = (FieldInfo)lua.ToUserData(1);
			object obj = lua.ToUserData(2);
			Type t = (Type)lua.ToUserData(3);
			object value = fieldInfo.GetValue(obj);
			LuaStackUtil.PushRawValue(lua, value, t);
			return 1;
		}

		private static int FFI_SetFieldValue(ILuaState lua)
		{
			FieldInfo fieldInfo = (FieldInfo)lua.ToUserData(1);
			object obj = lua.ToUserData(2);
			Type t = (Type)lua.ToUserData(4);
			object value = LuaStackUtil.ToRawValue(lua, 3, t);
			fieldInfo.SetValue(obj, value);
			return 0;
		}

		private static int FFI_GetProp(ILuaState lua)
		{
			Type type = (Type)lua.ToUserData(1);
			string text = lua.ToString(2);
			PropertyInfo property = type.GetProperty(text, BindingFlags.Instance | BindingFlags.Public);
			if (property == null)
			{
				throw new Exception("GetProperty failed:" + text);
			}
			lua.PushLightUserData(property);
			return 1;
		}

		private static int FFI_GetStaticProp(ILuaState lua)
		{
			Type type = (Type)lua.ToUserData(1);
			string text = lua.ToString(2);
			PropertyInfo property = type.GetProperty(text, BindingFlags.Static | BindingFlags.Public);
			if (property == null)
			{
				throw new Exception("GetProperty failed:" + text);
			}
			lua.PushLightUserData(property);
			return 1;
		}

		private static int FFI_GetPropValue(ILuaState lua)
		{
			PropertyInfo propertyInfo = (PropertyInfo)lua.ToUserData(1);
			object obj = lua.ToUserData(2);
			Type t = (Type)lua.ToUserData(3);
			object value = propertyInfo.GetValue(obj, null);
			LuaStackUtil.PushRawValue(lua, value, t);
			return 1;
		}

		private static int FFI_SetPropValue(ILuaState lua)
		{
			PropertyInfo propertyInfo = (PropertyInfo)lua.ToUserData(1);
			object obj = lua.ToUserData(2);
			Type t = (Type)lua.ToUserData(4);
			object value = LuaStackUtil.ToRawValue(lua, 3, t);
			propertyInfo.SetValue(obj, value, null);
			return 0;
		}

		private static Type FindTypeInAllAssemblies(string typename)
		{
			Type type = null;
			for (int i = 0; i < AssemblyList.Count; i++)
			{
				Type type2 = AssemblyList[i].GetType(typename);
				if (type2 != null && type == null)
				{
					type = type2;
				}
			}
			return type;
		}

		private static Type GetType(string typename)
		{
			Type type = FindTypeInAllAssemblies(typename);
			if (type != null)
			{
				return type;
			}
			for (int i = 0; i < UsingList.Count; i++)
			{
				string typename2 = UsingList[i] + "." + typename;
				type = FindTypeInAllAssemblies(typename2);
				if (type != null)
				{
					return type;
				}
			}
			return null;
		}
	}
}
