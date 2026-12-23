using System;
using System.Collections.Generic;
using UEEngine;
using UnityEngine;
#if !UNITY_WEBGL || UNITY_EDITOR
using UnityEngine.UDP;
#endif

public class UDPMan : MonoBehaviour
{
#if UNITY_WEBGL && !UNITY_EDITOR
	private static UDPMan mInstance;
	public bool Initialized { get; set; }
	public string Channel { get; set; }
	public string UserId { get; set; }
	public string LoginToken { get; set; }
	public bool SupportUDPLogin { get; set; }

	public static UDPMan Get() { return mInstance; }
	public static void CreateInstance()
	{
		if (mInstance == null)
		{
			GameObject gameObject = UEMonoTools.NewGameObject("UDPMan");
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
			mInstance = gameObject.AddComponent<UDPMan>();
		}
	}
	public void InitUDP() {}
	public void Purchase(string productId, string developerPayload) {}
	public void QueryInventory(List<string> lstProductId) {}
	public void AddOrderQueryInfo(string productid, string orderid, string querytoken) {}
	public void CheckQueryOrders() {}
}
#else
	private struct QUERY_ORDER_INFO
	{
		public string ProductId;

		public string OrderId;

		public string QueryToken;
	}

	public class InitListener : IInitListener
	{
		private UDPMan mUDPRoot;

		public InitListener(UDPMan root)
		{
			mUDPRoot = root;
		}

		public void OnInitialized(UserInfo userInfo)
		{
			UELogMan.LogMsg("On UDP Initialized succeeded");
			mUDPRoot.Initialized = true;
			if (userInfo != null)
			{
				UELogMan.LogMsg(string.Format("UDP Inited: channel={0}, userid={1}, token={2}", userInfo.Channel, userInfo.UserId, userInfo.UserLoginToken));
				mUDPRoot.Channel = userInfo.Channel;
				mUDPRoot.UserId = string.Empty;
				if (!string.IsNullOrEmpty(userInfo.UserId) && userInfo.UserId.Length > 1)
				{
					mUDPRoot.UserId = mUDPRoot.Channel + userInfo.UserId;
				}
				mUDPRoot.LoginToken = userInfo.UserLoginToken;
				mUDPRoot.SupportUDPLogin = !string.IsNullOrEmpty(mUDPRoot.UserId);
				DlgLogin dlgLogin = ((UEGlobal.GetUIMan() == null) ? null : UEGlobal.GetUIMan().GetDialog<DlgLogin>());
				if (dlgLogin != null)
				{
					dlgLogin.EnableLoginOp(true);
				}
			}
			mUDPRoot.QueryInventory(new List<string>());
		}

		public void OnInitializeFailed(string message)
		{
			UELogMan.LogMsg("On UDP Initialized Failed: " + message);
			mUDPRoot.Initialized = false;
		}
	}

	public class PurchaseListener : IPurchaseListener
	{
		private UDPMan mUDPRoot;

		public PurchaseListener(UDPMan root)
		{
			mUDPRoot = root;
		}

		public void OnPurchase(PurchaseInfo purchaseInfo)
		{
			string msg = string.Format("UDP Purchase Succeeded, productId: {0}, itemType:{1} cpOrderId: {2}, developerPayload: {3}, storeJson: {4}", purchaseInfo.ProductId, purchaseInfo.ItemType, purchaseInfo.GameOrderId, purchaseInfo.DeveloperPayload, purchaseInfo.StorePurchaseJsonString);
			UELogMan.LogMsg(msg);
			Inventory uDPInventory = mUDPRoot.UDPInventory;
			ProductInfo productInfo = ((uDPInventory == null) ? null : uDPInventory.GetProductInfo(purchaseInfo.ProductId));
			if (productInfo != null && productInfo.Consumable == true)
			{
				UELogMan.LogMsg(string.Format("Consume product: {0}", purchaseInfo.ProductId));
				StoreService.ConsumePurchase(purchaseInfo, this);
			}
		}

		public void OnPurchaseFailed(string message, PurchaseInfo purchaseInfo)
		{
			UELogMan.LogMsg("UDP Purchase Failed: " + message);
		}

		public void OnPurchaseRepeated(string productCode)
		{
			throw new NotImplementedException();
		}

		public void OnPurchaseConsume(PurchaseInfo purchaseInfo)
		{
			UELogMan.LogMsg("UDP Consume success: " + purchaseInfo.ProductId);
			mUDPRoot.AddOrderQueryInfo(purchaseInfo.ProductId, purchaseInfo.GameOrderId, purchaseInfo.OrderQueryToken);
		}

		public void OnPurchaseConsumeFailed(string message, PurchaseInfo purchaseInfo)
		{
			UELogMan.LogMsg("UDP Consume Failed: " + message);
		}

		public void OnQueryInventory(Inventory inventory)
		{
			UELogMan.LogMsg("UDP OnQueryInventory");
			mUDPRoot.UDPInventory = inventory;
			string text = "Product List: \n";
			foreach (KeyValuePair<string, ProductInfo> item in inventory.GetProductDictionary())
			{
				text += string.Format("{0}:\n\tTitle: {1}\n\tDescription: {2}\n\tConsumable: {3}\n\tPrice: {4}\n\tCurrency: {5}\n\tPriceAmountMicros: {6}\n\tItemType: {7}\n", item.Key, item.Value.Title, item.Value.Description, item.Value.Consumable, item.Value.Price, item.Value.Currency, item.Value.PriceAmountMicros, item.Value.ItemType);
			}
			text += "\nPurchase List: \n";
			foreach (KeyValuePair<string, PurchaseInfo> item2 in inventory.GetPurchaseDictionary())
			{
				text += string.Format("{0}\n\tItemType: {1}\n\tGameOrderId: {2}\n\tOrderQueryToken: {3}\n\tDeveloperPayload: {4}\n\tStorePurchaseJsonString: {5}\n", item2.Value.ProductId, item2.Value.ItemType, item2.Value.GameOrderId, item2.Value.OrderQueryToken, item2.Value.DeveloperPayload, item2.Value.StorePurchaseJsonString);
			}
			UELogMan.LogMsg(text);
			List<PurchaseInfo> purchaseList = inventory.GetPurchaseList();
			if (purchaseList != null && purchaseList.Count > 0)
			{
				UELogMan.LogMsg(string.Format("Consume purchased product!"));
				StoreService.ConsumePurchase(purchaseList, this);
			}
		}

		public void OnQueryInventoryFailed(string message)
		{
			UELogMan.LogMsg("UDP OnQueryInventory Failed: " + message);
		}
	}

	public const string CLIENT_ID = "W-CqsrWQkTtUAm5zuPXB2w";

	public const string CLIENT_SECRET = "REMOVED";

	private static UDPMan mInstance;

	private bool mInitialized;

	private Inventory mUDPInventory;

	private string mChannel = string.Empty;

	private string mUserId = string.Empty;

	private string mLoginToken = string.Empty;

	private bool mSupportUDPLogin;

	private Queue<QUERY_ORDER_INFO> mQueueQueryInfo = new Queue<QUERY_ORDER_INFO>();

	private InitListener mInitListener;

	private PurchaseListener mPurchaseListener;

	public bool Initialized
	{
		get
		{
			return mInitialized;
		}
		set
		{
			mInitialized = value;
		}
	}

	public Inventory UDPInventory
	{
		get
		{
			return mUDPInventory;
		}
		set
		{
			mUDPInventory = value;
		}
	}

	public string Channel
	{
		get
		{
			return mChannel;
		}
		set
		{
			mChannel = value;
		}
	}

	public string UserId
	{
		get
		{
			return mUserId;
		}
		set
		{
			mUserId = value;
		}
	}

	public string LoginToken
	{
		get
		{
			return mLoginToken;
		}
		set
		{
			mLoginToken = value;
		}
	}

	public bool SupportUDPLogin
	{
		get
		{
			return mSupportUDPLogin;
		}
		set
		{
			mSupportUDPLogin = value;
		}
	}

	public static UDPMan Get()
	{
		return mInstance;
	}

	public static void CreateInstance()
	{
		if (mInstance == null)
		{
			GameObject gameObject = UEMonoTools.NewGameObject("UDPMan");
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
			mInstance = gameObject.AddComponent<UDPMan>();
		}
	}

	private void Awake()
	{
		mInitListener = new InitListener(this);
		mPurchaseListener = new PurchaseListener(this);
	}

	public void InitUDP()
	{
		if (!mInitialized)
		{
			StoreService.Initialize(mInitListener);
		}
	}

	public void Purchase(string productId, string developerPayload)
	{
		if (mInitialized)
		{
			StoreService.Purchase(productId, developerPayload, mPurchaseListener);
		}
	}

	public void QueryInventory(List<string> lstProductId)
	{
		if (!mInitialized)
		{
			return;
		}
#if UNITY_EDITOR
		// Claude: UDP has no store in the Editor; StoreService.QueryInventory throws NullReferenceException inside the plugin.
		UELogMan.LogMsg("UDP QueryInventory skipped in Editor");
#else
		try
		{
			StoreService.QueryInventory(lstProductId, mPurchaseListener);
		}
		catch (Exception ex)
		{
			UELogMan.LogWarning("UDP QueryInventory failed: " + ex.Message);
		}
#endif
	}

	public void AddOrderQueryInfo(string productid, string orderid, string querytoken)
	{
		QUERY_ORDER_INFO item = new QUERY_ORDER_INFO
		{
			ProductId = productid,
			OrderId = orderid,
			QueryToken = querytoken
		};
		mQueueQueryInfo.Enqueue(item);
	}

	public void CheckQueryOrders()
	{
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			while (mQueueQueryInfo.Count > 0)
			{
				QUERY_ORDER_INFO qUERY_ORDER_INFO = mQueueQueryInfo.Dequeue();
				UEC2SDlv.UDPQueryPurchaseOrder(qUERY_ORDER_INFO.ProductId, qUERY_ORDER_INFO.OrderId, qUERY_ORDER_INFO.QueryToken, "W-CqsrWQkTtUAm5zuPXB2w", "REMOVED");
				UELogMan.LogMsg(string.Format("UDP Query Order: item {0}, order {1}", qUERY_ORDER_INFO.ProductId, qUERY_ORDER_INFO.OrderId));
			}
		}
	}
}
#endif
