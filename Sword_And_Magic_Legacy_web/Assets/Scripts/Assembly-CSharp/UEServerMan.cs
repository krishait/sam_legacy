using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UEEngine;
using UEPlatform;
using UnityEngine;
using Update;
public class UEServerMan
{
	public class ServerRecordInfo
	{
		public int ClusterID;
		public int OrigClusterID;
		public string ServerName;
	}
	private const int SERVER_RECORD_MAX = 5;
	private const string RECORD_FORMAT_CLUSTER_ID = "ServerID_{0}";
	private const string RECORD_FORMAT_ORIG_CLUSTER_ID = "ServerOrigID_{0}";
	private const string RECORD_FORMAT_SERVER_NAME = "ServerName_{0}";
	private static string SERVERLIST_LOCAL_DIRECTORY = UEEngineRoot.PersistentDataPath + "/";
	private static string RESOURCES_SERVERLIST_PATHNAME = "ServerList/jymf";
	private static int RECOMMAND_ZONE_ID = 1;
	private static string BILLING_NAME = "billing";
	public bool IsReturnServer;
	public int Createrolebegin;
	public int Createroleend;
	private List<UEServerZoneInfo> mLstServerInfo = new List<UEServerZoneInfo>();
	private List<UEServerZoneInfo> mLstInShow = new List<UEServerZoneInfo>();
	private List<ServerRecordInfo> mLstSaveInfo = new List<ServerRecordInfo>();
	private UEServerZoneInfo mRecommondZone;
	private UEHttpDownLoadMan mDownloader;
	private string mServerPath;
	private string mServerURL;
	private bool mReLoading;
	private UEServerInfo mBillingServer;
	// PlayerPrefs key: access code hashes the player has entered, separated by ';'.
	private const string ACCESS_PREF_KEY = "serverAccessCodes";
	// Last parsed server list (to rebuild it after an access code is entered).
	private byte[] mLastListBytes;
	// Access code hash -> number of servers in the current list that use it.
	private Dictionary<string, int> mAccessHashCounts = new Dictionary<string, int>();
	public int ServerVersion { get; set; }
	public string ServerAnnounce { get; set; }
	public int SelectServerZone { get; set; }
	public int SelectServerIdx { get; set; }
	public UEServerInfo SelectInfo { get; set; }
	public int CurLineID { get; set; }
	public bool ChangeLine { get; set; }
	public int ChangeLineID { get; set; }
	public long ChangeCharID { get; set; }
	public bool Logout { get; set; }
	public bool RefreshDlg { get; set; }
	public SERVER_LINK_LOAD_TYPE LoadingType { get; set; }
	public bool NeedOpenDlgServer { get; set; }
	public UEServerMan()
	{
		LoadingType = SERVER_LINK_LOAD_TYPE.INIT;
	}
	public void Release()
	{
		LoadingType = SERVER_LINK_LOAD_TYPE.FINISHED;
		mReLoading = false;
		if (mDownloader != null)
		{
			mDownloader.Release();
			mDownloader = null;
		}
		mRecommondZone = null;
	}
	public string GetIPV6Ip()
	{
		if (mRecommondZone == null)
		{
			return string.Empty;
		}
		return mRecommondZone.IPV6Ip;
	}
	public int GetIPV6Port()
	{
		if (mRecommondZone == null)
		{
			return 0;
		}
		return mRecommondZone.IPV6Port;
	}
	public bool CanRefresh()
	{
		return LoadingType == SERVER_LINK_LOAD_TYPE.FINISHED || LoadingType == SERVER_LINK_LOAD_TYPE.ERROR;
	}
	public void ResetChangeLineInfo()
	{
		ChangeLine = false;
		ChangeLineID = -1;
		ChangeCharID = 0L;
		Logout = false;
	}
	public List<UEServerZoneInfo> GetShowZoneLst()
	{
		return mLstInShow;
	}
	public UEServerZoneInfo GetZoneInfoByIndexInShow(int index)
	{
		if (mLstInShow.Count == 0)
		{
			return null;
		}
		if (index < 0 || index >= mLstInShow.Count)
		{
			return null;
		}
		return mLstInShow[index];
	}
	public UEServerZoneInfo GetZoneInfoByZoneID(int id)
	{
		for (int i = 0; i < mLstServerInfo.Count; i++)
		{
			if (mLstServerInfo[i].ZoneID == id)
			{
				return mLstServerInfo[i];
			}
		}
		return null;
	}
	public bool IsCrossServer(int origClusterID)
	{
		if (mLstServerInfo.Count == 0)
		{
			return false;
		}
		for (int i = 0; i < mLstServerInfo.Count; i++)
		{
			if (mLstServerInfo[i].IsCrossServerInfo(origClusterID))
			{
				return true;
			}
		}
		return false;
	}
	public UEServerInfo GetSelectServer()
	{
		if (mLstInShow.Count == 0)
		{
			return null;
		}
		return SelectInfo;
	}
	public string GetBillingUrl()
	{
		if (mBillingServer == null || mBillingServer.Parent == null)
		{
			return string.Empty;
		}
		return UEPlatform.ServerChannelManager.NormalizeUrlForCurrentScheme("http://" + mBillingServer.ServerAddress + ":" + mBillingServer.RadomPort() + "/" + mBillingServer.Parent.ZoneName);
	}
	public UEServerInfo GetServerInfoByClusterID(int clusterid, bool includehide)
	{
		for (int i = 0; i < mLstServerInfo.Count; i++)
		{
			UEServerInfo serverInfoByClusterID = mLstServerInfo[i].GetServerInfoByClusterID(clusterid, includehide);
			if (serverInfoByClusterID != null)
			{
				return serverInfoByClusterID;
			}
		}
		return null;
	}
	public UEServerInfo GetServerInfoByOriginalClusterID(int origclusterid, bool includehide)
	{
		for (int i = 0; i < mLstServerInfo.Count; i++)
		{
			UEServerInfo serverInfoByOriginalClusterID = mLstServerInfo[i].GetServerInfoByOriginalClusterID(origclusterid, includehide);
			if (serverInfoByOriginalClusterID != null)
			{
				return serverInfoByOriginalClusterID;
			}
		}
		return null;
	}
	public UEServerInfo GetServerInfoByPosition(int zoneidx, int serveridx)
	{
		if (zoneidx < 0 || zoneidx >= mLstInShow.Count)
		{
			return null;
		}
		return mLstInShow[zoneidx].GetServerInfo(serveridx);
	}
	public bool GetServerInfoIndex(UEServerInfo info, ref int zoneidx, ref int serveridx)
	{
		for (int i = 0; i < mLstServerInfo.Count; i++)
		{
			if (mLstServerInfo[i].GetServerInfoIndexInShow(info, ref serveridx))
			{
				zoneidx = i;
				return true;
			}
		}
		return false;
	}
	public void SetSelectID(int zoneidx, int serveridx)
	{
		UEServerInfo serverInfoByPosition = GetServerInfoByPosition(zoneidx, serveridx);
		if (serverInfoByPosition == null)
		{
			UELogMan.LogError("select server error! zoneindex: " + zoneidx + " serverindex: " + serveridx);
		}
		else
		{
			SelectServerZone = zoneidx;
			SelectServerIdx = serveridx;
			SelectInfo = serverInfoByPosition;
		}
	}
	public bool LoadServerSelectRecord()
	{
		if (mLstInShow.Count == 0)
		{
			return false;
		}
		mLstSaveInfo.Clear();
		for (int i = 0; i < 5; i++)
		{
			if (PlayerPrefs.HasKey(string.Format("ServerID_{0}", i)) && PlayerPrefs.HasKey(string.Format("ServerOrigID_{0}", i)) && PlayerPrefs.HasKey(string.Format("ServerName_{0}", i)))
			{
				ServerRecordInfo serverRecordInfo = new ServerRecordInfo();
				serverRecordInfo.ClusterID = PlayerPrefs.GetInt(string.Format("ServerID_{0}", i));
				serverRecordInfo.OrigClusterID = PlayerPrefs.GetInt(string.Format("ServerOrigID_{0}", i));
				serverRecordInfo.ServerName = PlayerPrefs.GetString(string.Format("ServerName_{0}", i));
				mLstSaveInfo.Add(serverRecordInfo);
			}
		}
		if (mLstSaveInfo.Count == 0)
		{
			for (int j = 0; j < 5; j++)
			{
				if (PlayerPrefs.HasKey("curServer" + j))
				{
					int num = PlayerPrefs.GetInt("curServer" + j);
					UEServerInfo serverInfoByOriginalClusterID = GetServerInfoByOriginalClusterID(num, false);
					if (serverInfoByOriginalClusterID != null)
					{
						ServerRecordInfo serverRecordInfo2 = new ServerRecordInfo();
						serverRecordInfo2.ClusterID = serverInfoByOriginalClusterID.ServerClusterId;
						serverRecordInfo2.OrigClusterID = num;
						serverRecordInfo2.ServerName = serverInfoByOriginalClusterID.ServerName;
						mLstSaveInfo.Add(serverRecordInfo2);
					}
				}
			}
		}
		for (int k = 0; k < mLstInShow.Count; k++)
		{
			mLstInShow[k].RemoveRecent();
		}
		bool flag = false;
		UEServerZoneInfo uEServerZoneInfo = mLstInShow[0];
		uEServerZoneInfo.LstServerInfo.Clear();
		for (int num2 = mLstSaveInfo.Count - 1; num2 >= 0; num2--)
		{
			UEServerInfo serverInfoByOriginalClusterID2 = GetServerInfoByOriginalClusterID(mLstSaveInfo[num2].OrigClusterID, false);
			if (serverInfoByOriginalClusterID2 != null)
			{
				serverInfoByOriginalClusterID2.IsResentServer = true;
				uEServerZoneInfo.AddServerInfo(serverInfoByOriginalClusterID2);
				flag = true;
			}
		}
		for (int l = 1; l < mLstInShow.Count; l++)
		{
			mLstInShow[l].AddServerInfoToRecommend(uEServerZoneInfo);
		}
		if (flag)
		{
			if (SelectInfo != null)
			{
				int zoneidx = 0;
				int serveridx = 0;
				if (GetServerInfoIndex(SelectInfo, ref zoneidx, ref serveridx))
				{
					SelectServerZone = zoneidx;
					SelectServerIdx = serveridx;
				}
				SetSelectID(SelectServerZone, SelectServerIdx);
			}
			else
			{
				SetSelectID(0, 0);
			}
			return true;
		}
		return false;
	}
	public void SaveServerSelectRecord()
	{
		if (SelectInfo == null)
		{
			UELogMan.LogError("SaveInfoInLogin error SelectInfo null!");
			return;
		}
		int num = 0;
		while (num < mLstSaveInfo.Count)
		{
			ServerRecordInfo serverRecordInfo = mLstSaveInfo[num];
			if (serverRecordInfo != null)
			{
				if (serverRecordInfo.OrigClusterID == SelectInfo.OrigClusterId)
				{
					mLstSaveInfo.RemoveAt(num);
				}
				else
				{
					num++;
				}
			}
		}
		while (mLstSaveInfo.Count >= 5)
		{
			mLstSaveInfo.RemoveAt(0);
		}
		ServerRecordInfo serverRecordInfo2 = new ServerRecordInfo();
		serverRecordInfo2.ClusterID = SelectInfo.ServerClusterId;
		serverRecordInfo2.OrigClusterID = SelectInfo.OrigClusterId;
		serverRecordInfo2.ServerName = SelectInfo.ServerName;
		mLstSaveInfo.Add(serverRecordInfo2);
		for (int i = 0; i < mLstSaveInfo.Count; i++)
		{
			PlayerPrefs.SetInt("ServerID_" + i, mLstSaveInfo[i].ClusterID);
			PlayerPrefs.SetInt("ServerOrigID_" + i, mLstSaveInfo[i].OrigClusterID);
			PlayerPrefs.SetString("ServerName_" + i, mLstSaveInfo[i].ServerName);
			PlayerPrefs.Save();
		}
	}
	private void ClearListInfo()
	{
		mLstServerInfo.Clear();
		mLstInShow.Clear();
		mBillingServer = null;
		mAccessHashCounts.Clear();
	}
	// Access code hash as written to jymf.txt column 14: lowercase hex SHA-256 of the UTF-8 code (spaces around it ignored).
	public static string HashAccessCode(string code)
	{
		if (code == null)
		{
			return string.Empty;
		}
		code = code.Trim();
		if (code.Length == 0)
		{
			return string.Empty;
		}
		using (SHA256 sha = SHA256.Create())
		{
			byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(code));
			StringBuilder sb = new StringBuilder(hash.Length * 2);
			for (int i = 0; i < hash.Length; i++)
			{
				sb.Append(hash[i].ToString("x2"));
			}
			return sb.ToString();
		}
	}
	private static List<string> LoadUnlockedAccessHashes()
	{
		List<string> list = new List<string>();
		string saved = PlayerPrefs.GetString(ACCESS_PREF_KEY, string.Empty);
		if (!string.IsNullOrEmpty(saved))
		{
			string[] parts = saved.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
			for (int i = 0; i < parts.Length; i++)
			{
				list.Add(parts[i].Trim().ToLowerInvariant());
			}
		}
		return list;
	}
	private static bool IsAccessHashUnlocked(string hash)
	{
		return !string.IsNullOrEmpty(hash) && LoadUnlockedAccessHashes().Contains(hash);
	}
	// Checks an access code typed by the player. Returns the number of servers it unlocks (0 = wrong code).
	// A correct code is remembered on this device and the server list is rebuilt so the hidden servers appear.
	public int TryUnlockAccessCode(string code)
	{
		string hash = HashAccessCode(code);
		int count;
		if (string.IsNullOrEmpty(hash) || !mAccessHashCounts.TryGetValue(hash, out count) || count <= 0)
		{
			return 0;
		}
		List<string> unlocked = LoadUnlockedAccessHashes();
		if (!unlocked.Contains(hash))
		{
			unlocked.Add(hash);
			PlayerPrefs.SetString(ACCESS_PREF_KEY, string.Join(";", unlocked.ToArray()));
			PlayerPrefs.Save();
		}
		if (mLastListBytes != null)
		{
			int oldOrigId = (SelectInfo != null) ? SelectInfo.OrigClusterId : -1;
			LoadFromBytes(mLastListBytes);
			if (!LoadServerSelectRecord())
			{
				UEServerInfo info = (oldOrigId >= 0) ? GetServerInfoByOriginalClusterID(oldOrigId, false) : null;
				int zoneidx = 0;
				int serveridx = 0;
				if (info != null && GetServerInfoIndex(info, ref zoneidx, ref serveridx))
				{
					SetSelectID(zoneidx, serveridx);
				}
				else
				{
					SelectInfo = null;
				}
			}
		}
		return count;
	}
	public int GetSelectIndex(int zoneidx)
	{
		UEServerZoneInfo zoneInfoByIndexInShow = GetZoneInfoByIndexInShow(zoneidx);
		if (zoneInfoByIndexInShow == null)
		{
			return -1;
		}
		int origClusterId = 0;
		if (SelectInfo != null)
		{
			origClusterId = SelectInfo.OrigClusterId;
		}
		return zoneInfoByIndexInShow.GetSelectIndex(origClusterId);
	}
	public void StartDownLoadServerLst()
	{
		RefreshDlg = true;
		StartLoadServerList();
	}
	public void StartLoadServerList()
	{
		Release();
		LoadingType = SERVER_LINK_LOAD_TYPE.LOADING;
		if (Platform.GameID == GAME_ID.SPECIAL)
		{
			LoadServerListFromLocal(false, true);
			return;
		}
		if (UESkipGrabCtrl.Get().SkipGrabFileFromServer)
		{
			LoadServerListFromLocal(false, true);
			return;
		}
		string serverListName = GetServerListName();
		mServerPath = SERVERLIST_LOCAL_DIRECTORY + serverListName;
		mServerURL = UEUpdate.GetNoticeAndServerListPath();
		if (Platform.SkipAccessServerList)
		{
			LoadServerListFromLocal(true);
			return;
		}
		if (mDownloader == null)
		{
			mDownloader = new UEHttpDownLoadMan(SERVERLIST_LOCAL_DIRECTORY);
		}
		string uRL = mServerURL + serverListName;
		int maxTry = 1;
		if (RefreshDlg)
		{
			maxTry = 1;
		}
		UEDownLoadParam uEDownLoadParam = new UEDownLoadParam();
		uEDownLoadParam.URL = uRL;
		ServerChannelManager.ConfigureDownloadParam(uEDownLoadParam, ServerChannelKind.Api, UEUpdate.GetServerListPortOrDefault(), UEUpdate.GetVersionSubPath() + serverListName, false);
		uEDownLoadParam.FilePathName = mServerPath;
		uEDownLoadParam.MaxTry = maxTry;
#if UNITY_WEBGL && !UNITY_EDITOR
		SamWebGLCoroutines.GetBytes(uEDownLoadParam.CandidateUrls, uEDownLoadParam.CandidateDomains, uEDownLoadParam.FailoverChannel, uEDownLoadParam.FailoverOnHttp4xx, (byte[] bytes, int code) =>
		{
			byte[] cleanBytes = StripSignatureBytes(bytes);
			if (cleanBytes != null && cleanBytes.Length > 0 && LoadFromBytes(cleanBytes))
			{
				LoadingType = SERVER_LINK_LOAD_TYPE.FINISHED;
				if (RefreshDlg)
				{
					LoadServerSelectRecord();
					DlgServerSelect dialog = UEGlobal.GetUIMan().GetDialog<DlgServerSelect>();
					if (null != dialog && dialog.IsShow())
					{
						dialog.SetInfo();
					}
					RefreshDlg = false;
				}
				else
				{
					UELogin.Get().SetLoginState(3);
				}
			}
			else
			{
				SDKMan.GetInstance().DataBreakPoint("Game_Get_Server_List_Error", null);
				LoadServerListFromLocal(false, true);
			}
		});
		return;
#else
		if (!mDownloader.DownLoadSynchronous(uEDownLoadParam))
		{
			SDKMan.GetInstance().DataBreakPoint("Game_Get_Server_List_Error", null);
		}
		LoadServerListFromLocal();
#endif
	}
	public void Tick()
	{
		if (mReLoading)
		{
			StartLoadServerList();
		}
	}
	private void LoadServerListFromLocal(bool skipverify = false, bool fromres = false)
	{
		UELogMan.LogMsg("LoadServerListFromLocal - fromres: " + fromres);
		bool flag = false;
		flag = ((!fromres) ? ReadServerList(skipverify) : ReadServerListInRes());
		if (!flag && !fromres)
		{
			UELogMan.LogMsg("ReadServerList failed, falling back to ReadServerListInRes()");
			flag = ReadServerListInRes();
		}
		if (flag)
		{
			UELogMan.LogMsg("LoadServerListFromLocal - loaded: " + flag + ", RefreshDlg: " + RefreshDlg);
			LoadingType = SERVER_LINK_LOAD_TYPE.FINISHED;
			if (RefreshDlg)
			{
				LoadServerSelectRecord();
				DlgServerSelect dialog = UEGlobal.GetUIMan().GetDialog<DlgServerSelect>();
				if (null != dialog && dialog.IsShow())
				{
					dialog.SetInfo();
				}
				RefreshDlg = false;
			}
			else
			{
				UELogin.Get().SetLoginState(3);
			}
			return;
		}
		LoadingType = SERVER_LINK_LOAD_TYPE.ERROR;
		if (RefreshDlg)
		{
			LoadServerSelectRecord();
			DlgServerSelect dialog2 = UEGlobal.GetUIMan().GetDialog<DlgServerSelect>();
			if (null != dialog2 && dialog2.IsShow())
			{
				dialog2.SetInfo();
			}
			RefreshDlg = false;
		}
		object info = null;
		string text = UEGlobal.GetString("ERROR_EMOTION");
		if (text != null)
		{
			info = text.Split(new string[1] { ";" }, StringSplitOptions.RemoveEmptyEntries);
		}
		UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK, UEGlobal.GetString("ERROR_SERVER_LIST_TEXT"), UEGlobal.GetString("ERROR_SERVER_LIST_TITLE"), OnClickErrMessage, info);
	}
	private void LoadServerListFromResources()
	{
		if (ReadServerListInRes())
		{
			LoadingType = SERVER_LINK_LOAD_TYPE.FINISHED;
			if (RefreshDlg)
			{
				LoadServerSelectRecord();
				DlgServerSelect dialog = UEGlobal.GetUIMan().GetDialog<DlgServerSelect>();
				if (null != dialog && dialog.IsShow())
				{
					dialog.SetInfo();
				}
				RefreshDlg = false;
			}
			else
			{
				UELogin.Get().SetLoginState(3);
			}
		}
		else
		{
			LoadingType = SERVER_LINK_LOAD_TYPE.ERROR;
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK, UEGlobal.GetString("ERROR_SERVER_LIST_SEPECIAL_TEXT"), UEGlobal.GetString("ERROR_SERVER_LIST_SEPECIAL_TITLE"), OnLoadErrorFromRes);
		}
	}
	private bool ReadServerListInRes()
	{
		ClearListInfo();
		TextAsset textAsset = Resources.Load(RESOURCES_SERVERLIST_PATHNAME) as TextAsset;
		if (null == textAsset)
		{
			textAsset = Resources.Load("serverlist/jymf") as TextAsset;
		}
		if (null == textAsset)
		{
			return false;
		}
		string text = Encoding.UTF8.GetString(textAsset.bytes);
		if (!string.IsNullOrEmpty(text))
		{
			int num = text.IndexOf("-----BEGIN ELEMENT SIGNATURE-----\n");
			if (num != -1)
			{
				text = text.Substring(0, num);
			}
		}
		return LoadFromBytes(Encoding.UTF8.GetBytes(text));
	}
	private bool ReadServerList(bool skipverify = false)
	{
		string localPath = mServerPath;
		if (!File.Exists(localPath))
		{
			string jymfPath = SERVERLIST_LOCAL_DIRECTORY + "jymf.txt";
			if (File.Exists(jymfPath))
			{
				localPath = jymfPath;
			}
			else
			{
				UELogMan.LogError("ReadServerList error no serverlist file in local! " + mServerPath + " or " + jymfPath);
				return false;
			}
		}
		// Real signature check (key from Tools > Server List Editor). A list that fails it is ignored
		// and the list built into the client (Resources/ServerList/jymf.txt) is used instead.
		if (!skipverify && !UESignature.VerifyServerListFile(localPath))
		{
			UELogMan.LogError("VerifyFile server list error! " + localPath);
			return false;
		}
		string text = File.ReadAllText(localPath, Encoding.UTF8);
		int num = text.IndexOf("-----BEGIN ELEMENT SIGNATURE-----\n");
		if (num != -1)
		{
			text = text.Substring(0, num);
		}
		return LoadFromBytes(Encoding.UTF8.GetBytes(text));
	}
	private static byte[] StripSignatureBytes(byte[] bytes)
	{
		if (bytes == null || bytes.Length == 0)
		{
			return bytes;
		}
		string text = Encoding.UTF8.GetString(bytes);
		int num = text.IndexOf("-----BEGIN ELEMENT SIGNATURE-----", StringComparison.Ordinal);
		if (num != -1)
		{
			text = text.Substring(0, num);
		}
		return Encoding.UTF8.GetBytes(text);
	}
	private bool LoadFromBytes(byte[] bytes)
	{
		ClearListInfo();
		if (bytes == null)
		{
			return false;
		}
		mLastListBytes = bytes;
		bool flag = true;
		UETextFile uETextFile = new UETextFile(Encoding.UTF8);
		if (!uETextFile.OpenMem(bytes, OPEN_MODE.OPEN_READ))
		{
			uETextFile.Close();
			return false;
		}
		try
		{
			uETextFile.ReadLine();
			uETextFile.ReadLine();
			for (string text = uETextFile.ReadLine(); text != null; text = uETextFile.ReadLine())
			{
				if (string.IsNullOrEmpty(text) || text.Trim().Length == 0)
				{
					continue;
				}
				if (text.StartsWith("-----BEGIN ELEMENT SIGNATURE-----", StringComparison.Ordinal))
				{
					break;
				}
				flag &= CreateServerList(text);
			}
			ProcessInShow();
			mLstServerInfo.Sort(UEServerZoneInfo.SortByID);
			mLstInShow.Sort(UEServerZoneInfo.SortByID);
			return flag && mLstServerInfo.Count > 0;
		}
		catch (Exception ex)
		{
			UELogMan.LogError("Load server list error:" + ex.ToString());
			return false;
		}
		finally
		{
			uETextFile.Close();
		}
	}
	private void ProcessInShow()
	{
		for (int i = 0; i < mLstServerInfo.Count; i++)
		{
			if (!mLstServerInfo[i].CanHide())
			{
				mLstInShow.Add(mLstServerInfo[i]);
			}
		}
	}
	private bool CreateServerList(string data)
	{
		string[] array = data.Split(new string[1] { "\t" }, StringSplitOptions.None);
		if (array == null || array.Length < 11)
		{
			UELogMan.LogError("add serverlist error CreateServerList error null == serstr || serstr.Length < 10 :" + data);
			return false;
		}
		try
		{
			int num = 1;
			string text = array[num++];
			int result = 0;
			if (!int.TryParse(array[num++], out result))
			{
				UELogMan.LogError("load serverlist error serverid is not int in " + data);
				return false;
			}
			int result2 = 0;
			if (!int.TryParse(array[num++], out result2))
			{
				UELogMan.LogError("load serverlist error orig_serverid is not int in " + data);
				return false;
			}
			int result3 = 0;
			if (!int.TryParse(array[num++], out result3))
			{
				UELogMan.LogError("load serverlist error zoneid is not int in " + data);
				return false;
			}
			string zoneName = array[num++];
			bool result4 = false;
			if (array.Length > 11 && !bool.TryParse(array[num++], out result4))
			{
				UELogMan.LogError("load serverlist error isinterservice is not bool in " + data);
				return false;
			}
			bool result5 = false;
			if (!bool.TryParse(array[num++], out result5))
			{
				UELogMan.LogError("load serverlist error sevhide is not bool in " + data);
				return false;
			}
			int sevState = int.Parse(array[num++]);
			bool result6 = false;
			if (!bool.TryParse(array[num++], out result6))
			{
				UELogMan.LogError("load serverlist error servernew is not bool in " + data);
				return false;
			}
			bool result7 = false;
			if (!bool.TryParse(array[num++], out result7))
			{
				UELogMan.LogError("load serverlist error recommand is not bool in " + data);
				return false;
			}
			string text2 = array[num++];
			string text3 = array[num++];
			// Optional column 14: access code hash. Locked: server stays hidden if marked hidden / cross-server.
			// Unlocked (code entered on this device): shown as a normal server and not blocked by maintenance.
			string accessHash = (num < array.Length) ? array[num].Trim().ToLowerInvariant() : string.Empty;
			bool accessUnlocked = false;
			if (result > 0 && !string.IsNullOrEmpty(accessHash))
			{
				int hashCount;
				mAccessHashCounts.TryGetValue(accessHash, out hashCount);
				mAccessHashCounts[accessHash] = hashCount + 1;
				accessUnlocked = IsAccessHashUnlocked(accessHash);
				if (accessUnlocked)
				{
					result4 = false;
					result5 = false;
				}
			}
			UEServerZoneInfo uEServerZoneInfo = GetZoneInfoByZoneID(result3);
			if (uEServerZoneInfo == null)
			{
				uEServerZoneInfo = new UEServerZoneInfo();
				uEServerZoneInfo.ZoneID = result3;
				uEServerZoneInfo.ZoneName = zoneName;
				uEServerZoneInfo.IsRecommand = result3 == RECOMMAND_ZONE_ID;
				mLstServerInfo.Add(uEServerZoneInfo);
				if (uEServerZoneInfo.IsRecommand)
				{
					mRecommondZone = uEServerZoneInfo;
					uEServerZoneInfo.IPV6Ip = ((!(text2 == "192.168.1.1")) ? text2 : string.Empty);
					if (!string.IsNullOrEmpty(text3))
					{
						try
						{
							int result8 = 0;
							int.TryParse(text3, out result8);
							uEServerZoneInfo.IPV6Port = result8;
						}
						catch (Exception ex)
						{
							UELogMan.LogException(ex);
						}
					}
				}
			}
			if (result > 0)
			{
				UEServerInfo uEServerInfo = new UEServerInfo(uEServerZoneInfo);
				uEServerInfo.ServerName = text;
				uEServerInfo.IsNew = result6;
				uEServerInfo.SevState = (SERVER_STATE)sevState;
				uEServerInfo.Recommand = result7;
				uEServerInfo.ServerAddress = text2;
				uEServerInfo.IsHide = result5;
				uEServerInfo.IsInterService = result4;
				uEServerInfo.AccessHash = accessHash;
				uEServerInfo.AccessUnlocked = accessUnlocked;
				if (!uEServerInfo.SetPorts(text3))
				{
					return false;
				}
				uEServerInfo.ServerClusterId = result;
				uEServerInfo.OrigClusterId = result2;
				if (result4 || result5)
				{
					uEServerZoneInfo.AddHideInfo(uEServerInfo);
				}
				else
				{
					uEServerZoneInfo.AddServerInfo(uEServerInfo);
				}
				if (uEServerInfo.ServerName.Equals(BILLING_NAME))
				{
					mBillingServer = uEServerInfo;
				}
			}
			else if (result > 0)
			{
				UELogMan.LogError("add serverlist error double serverinfo of clusterid :" + result + " servername: " + text);
			}
		}
		catch (Exception ex2)
		{
			UELogMan.LogException(ex2);
			return false;
		}
		return true;
	}
	private void OnClickErrMessage(DlgMsgBox.MB_BUTTON whickBtn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (whickBtn == DlgMsgBox.MB_BUTTON.OK)
		{
			mReLoading = true;
		}
	}
	private void OnLoadErrorFromRes(DlgMsgBox.MB_BUTTON whickBtn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (whickBtn == DlgMsgBox.MB_BUTTON.OK)
		{
			mReLoading = true;
		}
	}
	private string GetServerListName()
	{
		string gameName = UEUpdate.GameName;
		return gameName + ".txt";
	}
}
