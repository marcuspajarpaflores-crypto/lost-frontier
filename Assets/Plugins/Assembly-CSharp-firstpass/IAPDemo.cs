using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Purchasing;
using UnityEngine.UI;

[AddComponentMenu("Unity IAP/Demo")]
public class IAPDemo : MonoBehaviour, IStoreListener
{
	private IStoreController m_Controller;

	private IAppleExtensions m_AppleExtensions;

	private int m_SelectedItemIndex = -1;

	private bool m_PurchaseInProgress;

	private Selectable m_InteractableSelectable;

	public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
	{
		m_Controller = controller;
		m_AppleExtensions = extensions.GetExtension<IAppleExtensions>();
		InitUI(controller.products.all);
		m_AppleExtensions.RegisterPurchaseDeferredListener(OnDeferred);
		Debug.Log("Available items:");
		Product[] all = controller.products.all;
		foreach (Product product in all)
		{
			if (product.availableToPurchase)
			{
				Debug.Log(string.Join(" - ", new string[5]
				{
					product.metadata.localizedTitle,
					product.metadata.localizedDescription,
					product.metadata.isoCurrencyCode,
					product.metadata.localizedPrice.ToString(),
					product.metadata.localizedPriceString
				}));
			}
		}
		if (m_Controller.products.all.Length > 0)
		{
			m_SelectedItemIndex = 0;
		}
		for (int j = 0; j < m_Controller.products.all.Length; j++)
		{
			Product product2 = m_Controller.products.all[j];
			string text = string.Format("{0} - {1}", product2.metadata.localizedTitle, product2.metadata.localizedPriceString);
			GetDropdown().options[j] = new Dropdown.OptionData(text);
		}
		GetDropdown().RefreshShownValue();
		UpdateHistoryUI();
	}

	public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs e)
	{
		Debug.Log("Purchase OK: " + e.purchasedProduct.definition.id);
		Debug.Log("Receipt: " + e.purchasedProduct.receipt);
		m_PurchaseInProgress = false;
		UpdateHistoryUI();
		return PurchaseProcessingResult.Complete;
	}

	public void OnPurchaseFailed(Product item, PurchaseFailureReason r)
	{
		Debug.Log("Purchase failed: " + item.definition.id);
		Debug.Log(r);
		m_PurchaseInProgress = false;
	}

	public void OnInitializeFailed(InitializationFailureReason error)
	{
		Debug.Log("Billing failed to initialize!");
		switch (error)
		{
		case InitializationFailureReason.AppNotKnown:
			Debug.LogError("Is your App correctly uploaded on the relevant publisher console?");
			break;
		case InitializationFailureReason.PurchasingUnavailable:
			Debug.Log("Billing disabled!");
			break;
		case InitializationFailureReason.NoProductsAvailable:
			Debug.Log("No products available for purchase!");
			break;
		}
	}

	public void Awake()
	{
		StandardPurchasingModule standardPurchasingModule = StandardPurchasingModule.Instance();
		standardPurchasingModule.useFakeStoreUIMode = FakeStoreUIMode.StandardUser;
		ConfigurationBuilder configurationBuilder = ConfigurationBuilder.Instance(standardPurchasingModule);
		configurationBuilder.Configure<IMicrosoftConfiguration>().useMockBillingSystem = true;
		configurationBuilder.Configure<IGooglePlayConfiguration>().SetPublicKey("MIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEA2O/9/H7jYjOsLFT/uSy3ZEk5KaNg1xx60RN7yWJaoQZ7qMeLy4hsVB3IpgMXgiYFiKELkBaUEkObiPDlCxcHnWVlhnzJBvTfeCPrYNVOOSJFZrXdotp5L0iS2NVHjnllM+HA1M0W2eSNjdYzdLmZl1bxTpXa4th+dVli9lZu7B7C2ly79i/hGTmvaClzPBNyX+Rtj7Bmo336zh2lYbRdpD5glozUq+10u91PMDPH+jqhx10eyZpiapr8dFqXl5diMiobknw9CgcjxqMTVBQHK6hS0qYKPmUDONquJn280fBs1PTeA6NMG03gb9FLESKFclcuEZtvM8ZwMMRxSLA9GwIDAQAB");
		configurationBuilder.AddProduct("100.gold.coins", ProductType.Consumable, new IDs { { "100.gold.coins.mac", "MacAppStore" } });
		configurationBuilder.AddProduct("500.gold.coins", ProductType.Consumable, new IDs { { "500.gold.coins.mac", "MacAppStore" } });
		configurationBuilder.AddProduct("sword", ProductType.NonConsumable, new IDs { { "sword.mac", "MacAppStore" } });
		configurationBuilder.AddProduct("subscription", ProductType.Subscription, new IDs { { "subscription.mac", "MacAppStore" } });
		UnityPurchasing.Initialize(this, configurationBuilder);
	}

	private void OnTransactionsRestored(bool success)
	{
		Debug.Log("Transactions restored.");
	}

	private void OnDeferred(Product item)
	{
		Debug.Log("Purchase deferred: " + item.definition.id);
	}

	private void InitUI(IEnumerable<Product> items)
	{
		m_InteractableSelectable = GetDropdown();
		if (Application.platform != RuntimePlatform.IPhonePlayer && Application.platform != RuntimePlatform.OSXPlayer)
		{
			GetRestoreButton().gameObject.SetActive(false);
		}
		foreach (Product item in items)
		{
			string text = string.Format("{0} - {1}", item.definition.id, item.definition.type);
			GetDropdown().options.Add(new Dropdown.OptionData(text));
		}
		GetDropdown().RefreshShownValue();
		GetDropdown().onValueChanged.AddListener((int selectedItem) =>
		{
			Debug.Log("OnClickDropdown item " + selectedItem);
			m_SelectedItemIndex = selectedItem;
		});
		GetBuyButton().onClick.AddListener(() =>
		{
			if (!m_PurchaseInProgress)
			{
				m_Controller.InitiatePurchase(m_Controller.products.all[m_SelectedItemIndex]);
				m_PurchaseInProgress = true;
			}
		});
		if (GetRestoreButton() != null)
		{
			GetRestoreButton().onClick.AddListener(() =>
			{
				m_AppleExtensions.RestoreTransactions(OnTransactionsRestored);
			});
		}
	}

	public void UpdateHistoryUI()
	{
		if (m_Controller != null)
		{
			string text = "Item\n\n";
			string text2 = "Purchased\n\n";
			for (int i = 0; i < m_Controller.products.all.Length; i++)
			{
				Product product = m_Controller.products.all[i];
				text = text + "\n\n" + product.definition.id;
				text2 = text2 + "\n\n" + product.hasReceipt;
			}
			GetText(false).text = text;
			GetText(true).text = text2;
		}
	}

	protected void UpdateInteractable()
	{
		if (m_InteractableSelectable == null)
		{
			return;
		}
		bool flag = m_Controller != null;
		if (flag != m_InteractableSelectable.interactable)
		{
			if (GetRestoreButton() != null)
			{
				GetRestoreButton().interactable = flag;
			}
			GetBuyButton().interactable = flag;
			GetDropdown().interactable = flag;
		}
	}

	public void Update()
	{
		UpdateInteractable();
	}

	private Dropdown GetDropdown()
	{
		return GameObject.Find("Dropdown").GetComponent<Dropdown>();
	}

	private Button GetBuyButton()
	{
		return GameObject.Find("Buy").GetComponent<Button>();
	}

	private Button GetRestoreButton()
	{
		GameObject gameObject = GameObject.Find("Restore");
		if (gameObject != null)
		{
			return gameObject.GetComponent<Button>();
		}
		return null;
	}

	private Text GetText(bool right)
	{
		string text = ((!right) ? "TextL" : "TextR");
		return GameObject.Find(text).GetComponent<Text>();
	}
}
