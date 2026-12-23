using System;
using System.Collections;
using LitJson;
using UEEngine;
using UnityEngine;
using UnityEngine.Networking;

// Site (sam_v3) things shown in the game:
//  - "Site bonuses" button on the main screen (DlgWelfareBtn, next to Astrology / Lucky wheel).
//    Opens the game part of the site (/game/bonuses with tabs Bonuses / Shop / Inventory / Top up / Cabinet)
//    in the in-game webview, signed in with the game token (/game/sso). Red dot = Count > 0.
//  - Site coins indicator in the currency bar (DlgHostTreasure): Coins = coins of this server + donate coins,
//    the same coins samapi/Buybin.php spends when a pack is bought in DlgCharge. "+" opens /topup.
// Both numbers come from one request (/api/game/bonus-count?...&ClusterId=N), repeated every few minutes,
// right after a purchase and after the webview is closed.
public static class SiteBonus
{
	// Edited in Tools > Server & Platform Config Editor (UEPlatform.SecurityConfig.Site*).
	public static string BONUS_PATH { get { return Cfg(UEPlatform.SecurityConfig.SiteBonusesPath, "/game/bonuses"); } }

	public static string TOPUP_PATH { get { return Cfg(UEPlatform.SecurityConfig.SiteTopUpPath, "/topup"); } }

	public static string COUNT_PATH { get { return Cfg(UEPlatform.SecurityConfig.SiteBonusCountPath, "/api/game/bonus-count"); } }

	private static string Cfg(string value, string fallback)
	{
		return string.IsNullOrEmpty(value) ? fallback : value.Trim();
	}

	public const float POLL_SECONDS = 300f;

	// After the top-up page was opened: ask more often for a while (PC: the Edge window gives no "closed" event).
	public const float FAST_POLL_SECONDS = 30f;

	public const float FAST_POLL_FOR = 600f;

	// Picture in the button frame (en_Atlas_Main; the frame itself is copied from the Lucky wheel button).
	public const string ICON_SPRITE = "main_whatsnew_ico";

	// Picture of the site coins in the currency bar (en_Atlas_Main). The second one is used when the first
	// is already one of the game currencies in that bar.
	public const string COIN_SPRITE = "Vision3V3_money";

	public const string COIN_SPRITE_ALT = "NorthAmerica_Card2_Ico";

	public static int Count { get; private set; }

	// Site coins for the current server, -1 while unknown.
	public static int Coins { get; private set; }

	private static SDKMan sSdk;

	static SiteBonus()
	{
		Coins = -1;
	}

	public static bool HasCredentials()
	{
		string accountId;
		string token;
		return GetCredentials(out accountId, out token);
	}

	private static bool GetCredentials(out string accountId, out string token)
	{
		accountId = null;
		token = null;
		UESession session = UEGlobal.GetSession();
		if (sSdk == null)
		{
			sSdk = UnityEngine.Object.FindAnyObjectByType<SDKMan>();
		}
		if (session == null || sSdk == null || string.IsNullOrEmpty(sSdk.token))
		{
			return false;
		}
		accountId = session.AccountID ?? string.Empty;
		token = sSdk.token;
		return true;
	}

	private static string ClusterId()
	{
		UESession session = UEGlobal.GetSession();
		if (session == null || session.curSever == null)
		{
			return string.Empty;
		}
		return session.curSever.ServerClusterId.ToString();
	}

	// Site URL that signs in with the game token and then opens `next` (a path on the site).
	public static string SsoUrl(string next)
	{
		string accountId;
		string token;
		if (!GetCredentials(out accountId, out token))
		{
			return null;
		}
		return string.Format("{0}?AccountID={1}&token={2}&next={3}", GameGoogleLogin.SiteLink(GameGoogleLogin.SSO_PATH), Uri.EscapeDataString(accountId), Uri.EscapeDataString(token), Uri.EscapeDataString(next));
	}

	public static void Open()
	{
		OpenPath(BONUS_PATH, 60f);
	}

	// "+" next to the site coins and "not enough coins" after a purchase.
	public static void OpenTopUp()
	{
		OpenPath(TOPUP_PATH, FAST_POLL_SECONDS);
		Poller.Ensure().FastPoll();
	}

	private static void OpenPath(string path, float refreshIn)
	{
		string url = SsoUrl(path);
		if (url == null)
		{
			UELogMan.LogError("SiteBonus: no session/token, can't open the site");
			Application.OpenURL(GameGoogleLogin.SiteLink(path));
			return;
		}
		SamWebView.OnClosed -= OnWebViewClosed;
		SamWebView.OnClosed += OnWebViewClosed;
		SamWebView.Open(url);
		// PC: the Edge window gives no "closed" event, so look again a bit later.
		Poller.Ensure().RefreshIn(refreshIn);
	}

	private static void OnWebViewClosed()
	{
		SamWebView.OnClosed -= OnWebViewClosed;
		Refresh();
	}

	public static void Refresh()
	{
		Poller.Ensure().RefreshIn(0f);
	}

	// Called from the main screen / currency bar: starts polling once the player is in the game.
	public static void EnsurePolling()
	{
		Poller.Ensure();
	}

	// 1234 -> "1234", 123456 -> "123k" (like the other currencies in the bar).
	public static string CoinsText()
	{
		int coins = Coins;
		if (coins < 0)
		{
			return "-";
		}
		if (coins >= 1000000)
		{
			return (coins / 1000) + "k";
		}
		return coins.ToString();
	}

	private class Poller : MonoBehaviour
	{
		private static Poller sInstance;

		private float mNextAt;

		private float mFastUntil;

		private bool mBusy;

		private string mCluster;

		public static Poller Ensure()
		{
			if (sInstance == null)
			{
				GameObject go = new GameObject("SiteBonusPoller");
				UnityEngine.Object.DontDestroyOnLoad(go);
				sInstance = go.AddComponent<Poller>();
				sInstance.mNextAt = Time.realtimeSinceStartup + 3f;
			}
			return sInstance;
		}

		public void RefreshIn(float seconds)
		{
			mNextAt = Mathf.Min(mNextAt, Time.realtimeSinceStartup + seconds);
		}

		public void FastPoll()
		{
			mFastUntil = Time.realtimeSinceStartup + FAST_POLL_FOR;
		}

		private void Update()
		{
			string cluster = ClusterId();
			if (cluster != mCluster)
			{
				// Other server (or logged out): the old coins belong to another coin column.
				mCluster = cluster;
				Coins = -1;
				RefreshIn(1f);
			}
			if (mBusy || Time.realtimeSinceStartup < mNextAt)
			{
				return;
			}
			mNextAt = Time.realtimeSinceStartup + ((Time.realtimeSinceStartup < mFastUntil) ? FAST_POLL_SECONDS : POLL_SECONDS);
			string accountId;
			string token;
			if (!GetCredentials(out accountId, out token))
			{
				Count = 0;
				Coins = -1;
				return;
			}
			StartCoroutine(Fetch(accountId, token, cluster));
		}

		private IEnumerator Fetch(string accountId, string token, string cluster)
		{
			mBusy = true;
			string[] candidates = UEPlatform.ServerChannelManager.IsAbsoluteHttpUrl(COUNT_PATH)
				? new[] { string.Empty }
				: UEPlatform.ServerChannelManager.GetCandidates(UEPlatform.ServerChannelKind.Site);
			if (candidates == null || candidates.Length == 0)
			{
				candidates = new[] { GameGoogleLogin.SITE_URL };
			}

			string query = string.Format("?AccountID={0}&token={1}&ClusterId={2}", Uri.EscapeDataString(accountId), Uri.EscapeDataString(token), Uri.EscapeDataString(cluster));
			for (int i = 0; i < candidates.Length; i++)
			{
				string baseUrl = candidates[i];
				string url = (string.IsNullOrEmpty(baseUrl) ? COUNT_PATH : GameGoogleLogin.SiteLink(baseUrl, COUNT_PATH)) + query;
				using (UnityWebRequest request = UnityWebRequest.Get(url))
				{
					request.SetRequestHeader("Accept", "application/json");
					request.timeout = 10;
					yield return request.SendWebRequest();
					string text = (request.downloadHandler != null) ? request.downloadHandler.text : null;
					if (request.result != UnityWebRequest.Result.Success || string.IsNullOrEmpty(text))
					{
						continue;
					}
					try
					{
						JsonData data = JsonMapper.ToObject(text);
						if (data != null && data.IsObject)
						{
							if (!string.IsNullOrEmpty(baseUrl))
							{
								UEPlatform.ServerChannelManager.MarkSuccess(UEPlatform.ServerChannelKind.Site, baseUrl);
							}
							int count = 0;
							if (data.Keys.Contains("count") && data["count"] != null)
							{
								int.TryParse(data["count"].ToString(), out count);
							}
							Count = Mathf.Max(0, count);
							int coins = -1;
							if (data.Keys.Contains("coins") && data["coins"] != null && data["coins"].IsObject && data["coins"].Keys.Contains("total") && data["coins"]["total"] != null)
							{
								int.TryParse(data["coins"]["total"].ToString(), out coins);
							}
							if (cluster == mCluster)
							{
								Coins = coins;
							}
							mBusy = false;
							yield break;
						}
					}
					catch (Exception e)
					{
						UELogMan.LogError("SiteBonus: bad answer: " + e.Message);
					}
				}
			}
			mBusy = false;
		}
	}
}