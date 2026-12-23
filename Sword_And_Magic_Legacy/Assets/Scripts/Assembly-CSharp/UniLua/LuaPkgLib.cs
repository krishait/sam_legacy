using System.Text;

namespace UniLua
{
	internal class LuaPkgLib
	{
		public const string LIB_NAME = "package";

		private const string CLIBS = "_CLIBS";

		private const string LUA_PATH = "LUA_PATH";

		private const string LUA_CPATH = "LUA_CPATH";

		private const string LUA_PATHSUFFIX = "_5_2";

		private const string LUA_PATHVERSION = "LUA_PATH_5_2";

		private const string LUA_CPATHVERSION = "LUA_CPATH_5_2";

		private const string LUA_PATH_DEFAULT = "?.lua;";

		private const string LUA_CPATH_DEFAULT = "?.dll;loadall.dll;";

		private const string LUA_PATH_SEP = ";";

		private const string LUA_PATH_MARK = "?";

		private const string LUA_EXEC_DIR = "!";

		private const string LUA_IGMARK = "-";

		private static readonly string LUA_LSUBSEP = LuaConf.LUA_DIRSEP;

		private const string AUXMARK = "\u0001";

		public static int OpenLib(ILuaState lua)
		{
			NameFuncPair[] define = new NameFuncPair[3]
			{
				new NameFuncPair("loadlib", PKG_LoadLib),
				new NameFuncPair("searchpath", PKG_SearchPath),
				new NameFuncPair("seeall", PKG_SeeAll)
			};
			lua.L_NewLib(define);
			CreateSearchersTable(lua);
			lua.PushValue(-1);
			lua.SetField(-3, "loaders");
			lua.SetField(-2, "searchers");
			SetPath(lua, "path", "LUA_PATH_5_2", "LUA_PATH", "?.lua;");
			SetPath(lua, "cpath", "LUA_CPATH_5_2", "LUA_CPATH", "?.dll;loadall.dll;");
			lua.PushString(string.Format("{0}\n{1}\n{2}\n{3}\n{4}\n", LuaConf.LUA_DIRSEP, ";", "?", "!", "-"));
			lua.SetField(-2, "config");
			lua.L_GetSubTable(-1001000, "_LOADED");
			lua.SetField(-2, "loaded");
			lua.L_GetSubTable(-1001000, "_PRELOAD");
			lua.SetField(-2, "preload");
			lua.PushGlobalTable();
			lua.PushValue(-2);
			NameFuncPair[] define2 = new NameFuncPair[2]
			{
				new NameFuncPair("module", LL_Module),
				new NameFuncPair("require", LL_Require)
			};
			lua.L_SetFuncs(define2, 1);
			lua.Pop(1);
			return 1;
		}

		private static void CreateSearchersTable(ILuaState lua)
		{
			CSharpFunctionDelegate[] array = new CSharpFunctionDelegate[2] { SearcherPreload, SearcherLua };
			lua.CreateTable(array.Length, 0);
			for (int i = 0; i < array.Length; i++)
			{
				lua.PushValue(-2);
				lua.PushCSharpClosure(array[i], 1);
				lua.RawSetI(-2, i + 1);
			}
		}

		private static void SetPath(ILuaState lua, string fieldName, string envName1, string envName2, string def)
		{
			lua.PushString(def);
			SetProgDir(lua);
			lua.SetField(-2, fieldName);
		}

		private static bool noEnv(ILuaState lua)
		{
			lua.GetField(-1001000, "LUA_NOENV");
			bool result = lua.ToBoolean(-1);
			lua.Pop(1);
			return result;
		}

		private static void SetProgDir(ILuaState lua)
		{
		}

		private static int SearcherPreload(ILuaState lua)
		{
			string text = lua.L_CheckString(1);
			lua.GetField(-1001000, "_PRELOAD");
			lua.GetField(-1, text);
			if (lua.IsNil(-1))
			{
				lua.PushString(string.Format("\n\tno field package.preload['{0}']", text));
			}
			return 1;
		}

		private static bool Readable(string filename)
		{
			return LuaFile.Readable(filename);
		}

		private static bool PushNextTemplate(ILuaState lua, string path, ref int pos)
		{
			while (pos < path.Length && path[pos] == ";"[0])
			{
				pos++;
			}
			if (pos >= path.Length)
			{
				return false;
			}
			int i;
			for (i = pos + 1; i < path.Length && path[i] != ";"[0]; i++)
			{
			}
			string s = path.Substring(pos, i - pos);
			lua.PushString(s);
			pos = i;
			return true;
		}

		private static string SearchPath(ILuaState lua, string name, string path, string sep, string dirsep)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(sep))
			{
				name = name.Replace(sep, dirsep);
			}
			int pos = 0;
			while (PushNextTemplate(lua, path, ref pos))
			{
				string text = lua.ToString(-1);
				string text2 = text.Replace("?", name);
				lua.Remove(-1);
				if (Readable(text2))
				{
					return text2;
				}
				lua.PushString(string.Format("\n\tno file '{0}'", text2));
				lua.Remove(-2);
				stringBuilder.Append(lua.ToString(-1));
			}
			lua.PushString(stringBuilder.ToString());
			return null;
		}

		private static string FindFile(ILuaState lua, string name, string pname, string dirsep)
		{
			lua.GetField(lua.UpvalueIndex(1), pname);
			string text = lua.ToString(-1);
			if (text == null)
			{
				lua.L_Error("'package.{0}' must be a string", pname);
			}
			return SearchPath(lua, name, text, ".", dirsep);
		}

		private static int CheckLoad(ILuaState lua, bool stat, string filename)
		{
			if (stat)
			{
				lua.PushString(filename);
				return 2;
			}
			return lua.L_Error("error loading module '{0}' from file '{1}':\n\t{2}", lua.ToString(1), filename, lua.ToString(-1));
		}

		private static int SearcherLua(ILuaState lua)
		{
			string name = lua.L_CheckString(1);
			string text = FindFile(lua, name, "path", LUA_LSUBSEP);
			if (text == null)
			{
				return 1;
			}
			return CheckLoad(lua, lua.L_LoadFile(text) == ThreadStatus.LUA_OK, text);
		}

		private static int LL_Module(ILuaState lua)
		{
			return 0;
		}

		private static void FindLoader(ILuaState lua, string name)
		{
			lua.GetField(lua.UpvalueIndex(1), "searchers");
			if (!lua.IsTable(3))
			{
				lua.L_Error("'package.searchers' must be a table");
			}
			StringBuilder stringBuilder = new StringBuilder();
			int num = 1;
			while (true)
			{
				lua.RawGetI(3, num);
				if (lua.IsNil(-1))
				{
					lua.Pop(1);
					lua.PushString(stringBuilder.ToString());
					lua.L_Error("module '{0}' not found:{1}", name, lua.ToString(-1));
					break;
				}
				lua.PushString(name);
				lua.Call(1, 2);
				if (lua.IsFunction(-2))
				{
					break;
				}
				if (lua.IsString(-2))
				{
					lua.Pop(1);
					stringBuilder.Append(lua.ToString(-1));
				}
				else
				{
					lua.Pop(2);
				}
				num++;
			}
		}

		private static int LL_Require(ILuaState lua)
		{
			string text = lua.L_CheckString(1);
			lua.SetTop(1);
			lua.GetField(-1001000, "_LOADED");
			lua.GetField(2, text);
			if (lua.ToBoolean(-1))
			{
				return 1;
			}
			lua.Pop(1);
			FindLoader(lua, text);
			lua.PushString(text);
			lua.Insert(-2);
			lua.Call(2, 1);
			if (!lua.IsNil(-1))
			{
				lua.SetField(2, text);
			}
			lua.GetField(2, text);
			if (lua.IsNil(-1))
			{
				lua.PushBoolean(true);
				lua.PushValue(-1);
				lua.SetField(2, text);
			}
			return 1;
		}

		private static int PKG_LoadLib(ILuaState lua)
		{
			return 0;
		}

		private static int PKG_SearchPath(ILuaState lua)
		{
			return 0;
		}

		private static int PKG_SeeAll(ILuaState lua)
		{
			return 0;
		}
	}
}
