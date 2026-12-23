#if !UNITY_WEBGL || UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UDP;
using UnityEngine.UI;

public class UDPSampleScript : MonoBehaviour
{
	public class InitListener : IInitListener
	{
		public void OnInitialized(UserInfo userInfo)
		{
			Debug.Log("[Game]On Initialized suceeded");
			Show("Initialize succeeded");
			m_Initialized = true;
		}

		public void OnInitializeFailed(string message)
		{
			Debug.Log("[Game]OnInitializeFailed: " + message);
			Show("Initialize Failed: " + message);
		}
	}

	public class PurchaseListener : IPurchaseListener
	{
		public void OnPurchase(PurchaseInfo purchaseInfo)
		{
			string message = string.Format("[Game] Purchase Succeeded, productId: {0}, cpOrderId: {1}, developerPayload: {2}, storeJson: {3}", purchaseInfo.ProductId, purchaseInfo.GameOrderId, purchaseInfo.DeveloperPayload, purchaseInfo.StorePurchaseJsonString);
			Debug.Log(message);
			Show(message);
			if (m_ConsumeOnPurchase)
			{
				Debug.Log("Consuming");
				StoreService.ConsumePurchase(purchaseInfo, this);
			}
		}

		public void OnPurchaseFailed(string message, PurchaseInfo purchaseInfo)
		{
			Debug.Log("Purchase Failed: " + message);
			Show("Purchase Failed: " + message);
		}

		public void OnPurchaseRepeated(string productCode)
		{
			throw new NotImplementedException();
		}

		public void OnPurchaseConsume(PurchaseInfo purchaseInfo)
		{
			Show("Consume success for " + purchaseInfo.ProductId, true);
			Debug.Log("Consume success: " + purchaseInfo.ProductId);
		}

		public void OnPurchaseConsumeFailed(string message, PurchaseInfo purchaseInfo)
		{
			Debug.Log("Consume Failed: " + message);
			Show("Consume Failed: " + message);
		}

		public void OnQueryInventory(Inventory inventory)
		{
			Debug.Log("OnQueryInventory");
			Debug.Log("[Game] Product List: ");
			string text = "Product List: \n";
			foreach (KeyValuePair<string, ProductInfo> item in inventory.GetProductDictionary())
			{
				Debug.Log("[Game] Returned product: " + item.Key + " " + item.Value.ProductId);
				text += string.Format("{0}:\n\tTitle: {1}\n\tDescription: {2}\n\tConsumable: {3}\n\tPrice: {4}\n\tCurrency: {5}\n\tPriceAmountMicros: {6}\n\tItemType: {7}\n", item.Key, item.Value.Title, item.Value.Description, item.Value.Consumable, item.Value.Price, item.Value.Currency, item.Value.PriceAmountMicros, item.Value.ItemType);
			}
			text += "\nPurchase List: \n";
			foreach (KeyValuePair<string, PurchaseInfo> item2 in inventory.GetPurchaseDictionary())
			{
				Debug.Log("[Game] Returned purchase: " + item2.Key);
				text += string.Format("{0}\n", item2.Value.ProductId);
			}
			Show(text);
			if (m_ConsumeOnQuery)
			{
				StoreService.ConsumePurchase(inventory.GetPurchaseList(), this);
			}
		}

		public void OnQueryInventoryFailed(string message)
		{
			Debug.Log("OnQueryInventory Failed: " + message);
			Show("QueryInventory Failed: " + message);
		}
	}

	public string Product1;

	public string Product2;

	private static bool m_ConsumeOnPurchase;

	private static bool m_ConsumeOnQuery;

	private Dropdown m_Dropdown;

	private List<Dropdown.OptionData> m_Options;

	private static Text m_TextField;

	private static bool m_Initialized;

	private PurchaseListener m_PurchaseListener;

	private InitListener m_InitListener;

	private void Start()
	{
		m_PurchaseListener = new PurchaseListener();
		m_InitListener = new InitListener();
		GameObject gameObject = GameObject.Find("Information");
		m_TextField = gameObject.GetComponent<Text>();
		m_TextField.text = "Please Click Init to Start";
		gameObject = GameObject.Find("Dropdown");
		m_Dropdown = gameObject.GetComponent<Dropdown>();
		m_Dropdown.ClearOptions();
		m_Dropdown.options.Add(new Dropdown.OptionData(Product1));
		m_Dropdown.options.Add(new Dropdown.OptionData(Product2));
		m_Dropdown.RefreshShownValue();
		InitUI();
	}

	private static void Show(string message, bool append = false)
	{
		m_TextField.text = ((!append) ? message : string.Format("{0}\n{1}", m_TextField.text, message));
	}

	private void InitUI()
	{
		GetButton("InitButton").onClick.AddListener(() =>
		{
			m_Initialized = false;
			Debug.Log("Init button is clicked.");
			Show("Initializing");
			StoreService.Initialize(m_InitListener);
		});
		GetButton("BuyButton").onClick.AddListener(() =>
		{
			if (!m_Initialized)
			{
				Show("Please Initialize first");
			}
			else
			{
				string text = m_Dropdown.options[m_Dropdown.value].text;
				Debug.Log("Buy button is clicked.");
				Show("Buying Product: " + text);
				m_ConsumeOnPurchase = false;
				Debug.Log(m_Dropdown.options[m_Dropdown.value].text + " will be bought");
				StoreService.Purchase(text, "payload", m_PurchaseListener);
			}
		});
		GetButton("BuyConsumeButton").onClick.AddListener(() =>
		{
			if (!m_Initialized)
			{
				Show("Please Initialize first");
			}
			else
			{
				string text = m_Dropdown.options[m_Dropdown.value].text;
				Show("Buying Product: " + text);
				Debug.Log("Buy&Consume button is clicked.");
				m_ConsumeOnPurchase = true;
				StoreService.Purchase(text, "payload2", m_PurchaseListener);
			}
		});
		List<string> productIds = new List<string> { Product1, Product2 };
		GetButton("QueryButton").onClick.AddListener(() =>
		{
			if (!m_Initialized)
			{
				Show("Please Initialize first");
			}
			else
			{
				m_ConsumeOnQuery = false;
				Debug.Log("Query button is clicked.");
				Show("Querying Inventory");
				StoreService.QueryInventory(productIds, m_PurchaseListener);
			}
		});
		GetButton("QueryConsumeButton").onClick.AddListener(() =>
		{
			if (!m_Initialized)
			{
				Show("Please Initialize first");
			}
			else
			{
				m_ConsumeOnQuery = true;
				Show("Querying Inventory");
				Debug.Log("QueryConsume button is clicked.");
				StoreService.QueryInventory(productIds, m_PurchaseListener);
			}
		});
	}

	private Button GetButton(string buttonName)
	{
		GameObject gameObject = GameObject.Find(buttonName);
		if (gameObject != null)
		{
			return gameObject.GetComponent<Button>();
		}
		return null;
	}
}

#endif
