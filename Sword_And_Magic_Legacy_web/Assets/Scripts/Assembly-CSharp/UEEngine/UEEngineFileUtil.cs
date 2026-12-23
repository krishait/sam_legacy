using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace UEEngine
{
	public class UEEngineFileUtil
	{
		public static string BUNDLE_DIRECTORY = UEEngineRoot.PersistentDataPath + "/Update/";

		public static string BUNDLE_STREAMING_DIRECTORY = Application.streamingAssetsPath + "/";

		public const string ASSETS_PATH = "Assets";

		public const string msResourcesPath = "Assets&Resources&";

		public const string msBundleResourcesPath = "Assets&BundleResources&";

		public const string msAudioPath = "Audio&";

		public const string msDataPath = "Data&";

		public const string msEditorWorkPath = "Assets&Tools&EditorWork&";

		public const string msEffectPath = "Effect&";

		public const string msModelPath = "Model&";

		public const string msScenePath = "Scene&";

		public const string msMapResPath = "MapRes&";

		public const string msAttResPath = "Effect&AttackAction&";

		public const string DynConvexPath = "Convex&";

		public const string PANEL_PATH_ROOT_PAD = "Interface&Dialog&Pad&";

		public const string PANEL_PATH_ROOT_PHONE = "Interface&Dialog&Phone&";

		public const string WIDGET_PATH_ROOT = "Interface&Dialog&DynWidget&";

		public const string DECAL_PATH_ROOT = "Interface&Dialog&Decal&";

		public const string TEXT3D_PATH_ROOT = "Interface&Dialog&3DText&";

		public const string ShaderArmorreflectTexPath = "Texture&TexForShader&armorreflect";

		public const string ShaderQTETexPath = "Texture&TexForShader&qteTexture";

		public const string ShaderBadTexPath = "Texture&TexForShader&badHurt";

		public const string UI_SOUND_PATH_ROOT = "Audio&UI&";

		public const string UI_EFFECT_PATH_ROOT = "Effect&UI&Prefabs&";

		public const string SHADER_PATH_ROOT = "Assets&Resources&shader";

		public const string WATER_MARK_PATH = "Interface&Dialog&WaterMark&";

		public const string msTerrain = "Terrain";

		public const string msStaticBuilding = "StaticBuilding";

		public const string msDynamicBuilding = "DynamicBuilding";

		public const string msDynamicConvex = "DynamicConvex";

		public const string msSky = "Sky";

		public const string msCollider = "Collider";

		public const string msGrass = "Grass";

		public const string msTree = "Tree";

		public const string msEffect = "Effect";

		public const string msHeightMap = "heightmap";

		public const string msConvexHullMapDir = "convexdata&";

		public const string msConvexHullMap = "convexdata";

		public const string DynConvexName = "dynconvexdata";

		public const string msNavMesh = "navmesh";

		public const string msTerrainData = "data";

		public const string BezierDataName = "bezier";

		public const string RegionDataName = "region";

		public const string DynDataName = "dynobjgen";

		public const string msLogName = "UELog";

		public const string EffectPoolName = "EffectPool";

		public const string NullName = "null";

		public const string StreamingAssets = "StreamingAssets";

		public const string AttackActionName = "AttackAction";

		public const string SceneDataPath = "data&";

		public const string TexForReflect = "TexForReflect";

		public const string ANIMATOR_RES = "AnimatorRes";

		public const string AndroidEndName = "_Android";

		public const string SKIN_END = "_MengPi";

		public const string AndroidPreShaderName = "Hidden/";

		public const string AlphaTextureName = "_AlphaTex";

		public const string MainTextureName = "_MainTex";

		public const string EFFECT_INFO_FILE = "EffectInfo";

		public const string NAME_CLONE = "(Clone)";

		public const string WEAPONFILENAME = "Weapon";

		public const string ANIM = "Anim";

		public const string Colon = ":";

		public const string WideColon = " : ";

		public const string msNameSpliter = "&";

		public const string m_Dot = ".";

		public const string Comma = ",";

		public const string Semicolon = ";";

		public const string TabStr = "\t";

		public const string WindowsEnter = "\r\n";

		public const string Mask = ".mask";

		public const string CSExt = ".cs";

		public const string ConvExt = ".cov";

		public const string FbxExt = ".fbx";

		public const string MatExt = ".mat";

		public const string MaxExt = ".max";

		public const string PrefabExt = ".prefab";

		public const string AnimExt = ".anim";

		public const string AnimatorControlExt = ".controller";

		public const string AnimSrcFileContain = "@";

		public const string TxtExt = ".txt";

		public const string ModExt = ".mod";

		public const string Md5Ext = ".md5";

		public const string PackExt = ".pack";

		public const string SkinExt = ".skin.bytes";

		public const string PngExt = ".png";

		public const string TgaExt = ".tga";

		public const string AttExt = ".att";

		public const string UnityExt = ".unity";

		public const string Unity3dExt = ".unity3d";

		public const string BundleExt = ".bundle";

		public const string BytesExt = ".bytes";

		public const string DepReportExt = ".report.txt";

		public const string XmlExt = ".xml";

		public const string m_assetExt = ".asset";

		public const string IndexExt = ".txt_idx";

		public const string m_idxExtPost = "_idx";

		public const string UnderLineExt = "_";

		public const string msResourcesName = "Resources";

		public static char[] msPathTrim = new char[2] { '\\', '/' };

		public const string msBackSlash = "/";

		public const string msDefaultBind = "default";

		public const string BundleMd5Ext = ".bundlemd5.txt";

		public const string ShaderExt = ".shader";

		public static char[] CharTrim = new char[5] { '\0', ' ', '\t', '\r', '\n' };

		public const string ShadowFactor = "_shadowFactor";

		public static string GetSVNPathByPath(string path)
		{
			if (string.IsNullOrEmpty(path))
			{
				return string.Empty;
			}
			return path.Replace(msPathTrim[0], msPathTrim[1]);
		}

		public static string GetPathNameByPath(string path)
		{
			if (string.IsNullOrEmpty(path))
			{
				return string.Empty;
			}
			int num = path.IndexOf("Assets");
			if (num == -1)
			{
				UELogMan.LogError("Path is not contains Assets folder! please check: " + path);
				return string.Empty;
			}
			path = path.Substring(num);
			string[] array = path.Split(msPathTrim);
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < array.Length; i++)
			{
				if (i != 0)
				{
					stringBuilder.Append("&");
				}
				stringBuilder.Append(array[i]);
			}
			return stringBuilder.ToString();
		}

		public static string GetResourcePathNameByPath(string path)
		{
			if (string.IsNullOrEmpty(path))
			{
				return string.Empty;
			}
			int num = path.IndexOf("Assets&Resources&");
			if (num == -1)
			{
				UELogMan.LogError("Path is not contains Assets&Resources folder! please check: " + path);
				return string.Empty;
			}
			num += "Assets&Resources&".Length;
			if (num >= path.Length)
			{
				UELogMan.LogError("Path is Assets&Resources! please check: " + path);
				return string.Empty;
			}
			path = path.Substring(num);
			num = path.LastIndexOf(".");
			if (num != -1)
			{
				path = path.Substring(0, num);
			}
			return path;
		}

		public static string GetPathNameInAssets(string path)
		{
			if (string.IsNullOrEmpty(path))
			{
				return string.Empty;
			}
			int num = path.IndexOf("Assets");
			if (num == -1)
			{
				UELogMan.LogError("Path is not contains Assets folder! please check : " + path);
				return string.Empty;
			}
			num += "Resources".Length + 1;
			if (num >= path.Length)
			{
				UELogMan.LogError("asset is not in Assets folder! please check : " + path);
				return string.Empty;
			}
			path = path.Substring(num);
			string[] array = path.Split(msPathTrim);
			string text = string.Empty;
			for (int i = 0; i < array.Length; i++)
			{
				if (i != 0)
				{
					text += "&";
				}
				text += array[i];
			}
			return Path.GetFileNameWithoutExtension(text);
		}

		public static string GetResourcesLoadPathByName(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				return string.Empty;
			}
			string text = name.Replace("&", "/");
			int num = text.IndexOf("Resources");
			if (num == -1)
			{
				return text;
			}
			num += "Resources".Length + 1;
			if (num >= text.Length)
			{
				UELogMan.LogError("asset is not an Resources path ! please check : " + text);
				return string.Empty;
			}
			text = text.Substring(num);
			int num2 = text.LastIndexOf(".");
			if (num2 == -1)
			{
				return text;
			}
			return text.Remove(num2);
		}

		public static string GetPathByName(string name, bool isfullpath = false)
		{
			StringBuilder stringBuilder = new StringBuilder(name);
			if (isfullpath)
			{
				return Path.GetFullPath(stringBuilder.Replace("&", "/").ToString());
			}
			return stringBuilder.Replace("&", "/").ToString();
		}

		public static string GetFileDirByPathName(string pathname)
		{
			if (string.IsNullOrEmpty(pathname))
			{
				return string.Empty;
			}
			string path = pathname.Replace("&", "/");
			string dir = Path.GetDirectoryName(path);
			return string.IsNullOrEmpty(dir) ? string.Empty : dir.Replace("\\", "/");
		}

		public static string GetFileNameByPathName(string pathname)
		{
			if (string.IsNullOrEmpty(pathname))
			{
				return string.Empty;
			}
			string text = pathname.Replace("&", "/");
			int num = text.LastIndexOf("/");
			if (num == -1)
			{
				return text;
			}
			if (num + 1 > text.Length)
			{
				return text;
			}
			return text.Substring(num + 1);
		}

		public static string GetFileNameWithoutExtentByPathName(string pathname)
		{
			if (string.IsNullOrEmpty(pathname))
			{
				return string.Empty;
			}
			string text = pathname.Replace("&", "/");
			int num = text.LastIndexOf("/");
			if (num == -1)
			{
				return text;
			}
			if (num + 1 > text.Length)
			{
				return text;
			}
			string path = text.Substring(num + 1);
			return Path.GetFileNameWithoutExtension(path);
		}

		public static string GetClipNameByCompleteName(string name)
		{
			string result = name;
			if (!IsEndWithFbxOrMax(name))
			{
				int num = name.LastIndexOf("&");
				if (num != -1)
				{
					result = name.Substring(num + 1);
				}
			}
			else
			{
				int num2 = name.LastIndexOf("@");
				int num3 = name.LastIndexOf(".");
				if (num2 != -1 && num3 != -1)
				{
					result = name.Substring(num2 + 1, num3 - num2 - 1);
				}
			}
			return result;
		}

		public static string GetRelativeNameByPath(string name, string path)
		{
			if (name.IndexOf(path) != -1)
			{
				return name.Replace(path, string.Empty);
			}
			return name;
		}

		public static string GetUnityPathFromFullPath(string path)
		{
			if (string.IsNullOrEmpty(path))
			{
				return string.Empty;
			}
			path = path.Replace("\\", "/");
			int num = path.IndexOf("Assets");
			if (num == -1)
			{
				return path;
			}
			return path.Substring(num);
		}

		public static void SplitPathName(string pathname, ref string folder, ref string file, ref string spliter)
		{
			folder = string.Empty;
			file = string.Empty;
			spliter = string.Empty;
			if (!string.IsNullOrEmpty(pathname))
			{
				char[] anyOf = new char[2]
				{
					"/".ToCharArray()[0],
					"&".ToCharArray()[0]
				};
				int num = pathname.LastIndexOfAny(anyOf);
				if (num == -1)
				{
					file = pathname;
					return;
				}
				spliter = pathname.Substring(num, 1);
				folder = pathname.Substring(0, num);
				file = pathname.Substring(num + 1);
			}
		}

		public static string GetScenePathByPathName(string pathname)
		{
			if (string.Empty == pathname)
			{
				return string.Empty;
			}
			string text = pathname.Replace("&", "/");
			if (text.Contains(".unity"))
			{
				text = text.Replace(".unity", string.Empty);
			}
			return text;
		}

		public static bool IsEndWithFbxOrMax(string str)
		{
			if (str.ToLower().EndsWith(".fbx") || str.ToLower().EndsWith(".max"))
			{
				return true;
			}
			return false;
		}

		public static byte[] ConvertStringToBytes(string data, Encoding encoding)
		{
			byte[] bytes = encoding.GetBytes(data);
			if (bytes == null)
			{
				return BitConverter.GetBytes(0);
			}
			byte[] bytes2 = BitConverter.GetBytes(bytes.Length);
			byte[] array = new byte[bytes2.Length + bytes.Length];
			Array.Copy(bytes2, array, bytes2.Length);
			Array.Copy(bytes, 0, array, bytes2.Length, bytes.Length);
			return array;
		}

		public static byte[] ConvertBoolToBytes(bool data)
		{
			return BitConverter.GetBytes(data ? 1 : 0);
		}

		public static bool ConvertBytesToBool(byte[] data)
		{
			return BitConverter.ToBoolean(data, 0);
		}

		public static string[] GetFilesFunc(string path, string searchPattern, bool includeSubDir)
		{
			return Directory.GetFiles(path, searchPattern, includeSubDir ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly);
		}

		public static long GetFileLength(string path)
		{
			FileInfo fileInfo = new FileInfo(path);
			return fileInfo.Length;
		}

		public static List<string> GetAllFileInPath(string path)
		{
			if (string.IsNullOrEmpty(path))
			{
				return null;
			}
			string fullPath = Path.GetFullPath(path);
			DirectoryInfo directoryInfo = new DirectoryInfo(fullPath);
			if (!directoryInfo.Exists)
			{
				return null;
			}
			List<string> list = new List<string>();
			FileInfo[] files = directoryInfo.GetFiles();
			if (files != null)
			{
				for (int i = 0; i < files.Length; i++)
				{
					list.Add(files[i].Name);
				}
			}
			DirectoryInfo[] directories = directoryInfo.GetDirectories();
			if (directories == null || directories.Length == 0)
			{
				return list;
			}
			for (int j = 0; j < directories.Length; j++)
			{
				List<string> allFileInPath = GetAllFileInPath(directories[j].Name);
				if (allFileInPath != null && allFileInPath.Count != 0)
				{
					list.AddRange(allFileInPath);
				}
			}
			return list;
		}

		public static bool DelFile(string cfile)
		{
			try
			{
				if (!string.IsNullOrEmpty(cfile))
				{
					FileInfo fileInfo = new FileInfo(cfile);
					if (fileInfo.Attributes.ToString().IndexOf("ReadOnly") != -1)
					{
						fileInfo.Attributes = FileAttributes.Normal;
					}
					File.Delete(cfile);
					return true;
				}
				return true;
			}
			catch (Exception ex)
			{
				UELogMan.LogException(ex);
				return false;
			}
		}

		public static string ParseSize(long size)
		{
			string empty = string.Empty;
			if (size > 1048576)
			{
				return (float)size / 1024f / 1024f + "m";
			}
			return (float)size / 1024f + "k";
		}

		public static bool StringEqualsIgnoreCase(string left, string right)
		{
			return string.Equals(left, right, StringComparison.CurrentCultureIgnoreCase);
		}

		public static void SaveText(string str, string textFilePath)
		{
			FileStream fileStream = new FileStream(textFilePath, FileMode.Create);
			StreamWriter streamWriter = new StreamWriter(fileStream);
			streamWriter.Write(str);
			streamWriter.Flush();
			streamWriter.Close();
			fileStream.Close();
		}

		public static string ReadText(string textFilePath)
		{
			if (!File.Exists(textFilePath))
			{
				return string.Empty;
			}
			FileStream fileStream = new FileStream(textFilePath, FileMode.Open);
			StreamReader streamReader = new StreamReader(fileStream);
			string result = streamReader.ReadToEnd();
			streamReader.Close();
			fileStream.Close();
			return result;
		}

		public static void SetFileReadOnly(string FileName, bool isReadOnly)
		{
			FileInfo fileInfo = new FileInfo(FileName);
			fileInfo.IsReadOnly = isReadOnly;
		}

		public static bool IsFileReadOnly(string FileName)
		{
			FileInfo fileInfo = new FileInfo(FileName);
			return fileInfo.IsReadOnly;
		}
	}
}
