using System;
using UnityEngine;
using UnityEngine.Purchasing;

public class Purchaser : MonoBehaviour, IStoreListener
{
	private static IStoreController m_StoreController;

	private static IExtensionProvider m_StoreExtensionProvider;

	public Transform[] boosters;

	private void Start()
	{
		if (m_StoreController == null)
		{
			InitializePurchasing();
		}
	}

	public void InitializePurchasing()
	{
		if (!IsInitialized())
		{
			// On a re-signed / sideloaded APK the billing service is not
			// available and UnityPurchasing.Initialize can throw. The store is
			// optional, so a failure here must not abort the scene.
			try
			{
				ConfigurationBuilder configurationBuilder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance());
				configurationBuilder.AddProduct("0", ProductType.NonConsumable);
				configurationBuilder.AddProduct("1", ProductType.NonConsumable);
				configurationBuilder.AddProduct("2", ProductType.NonConsumable);
				configurationBuilder.AddProduct("3", ProductType.NonConsumable);
				configurationBuilder.AddProduct("4", ProductType.NonConsumable);
				configurationBuilder.AddProduct("5", ProductType.NonConsumable);
				configurationBuilder.AddProduct("66", ProductType.NonConsumable);
				configurationBuilder.AddProduct("7", ProductType.NonConsumable);
				configurationBuilder.AddProduct("8", ProductType.NonConsumable);
				UnityPurchasing.Initialize(this, configurationBuilder);
			}
			catch (Exception e)
			{
				Debug.Log("In-app purchases unavailable: " + e.Message);
			}
		}
	}

	private bool IsInitialized()
	{
		return m_StoreController != null && m_StoreExtensionProvider != null;
	}

	public void BuyNonConsumable(string whichProduct)
	{
		Debug.Log("Trying to buy product: " + whichProduct);
		BuyProductID(whichProduct);
	}

	private void BuyProductID(string productId)
	{
		try
		{
			if (IsInitialized())
			{
				Product product = m_StoreController.products.WithID(productId);
				if (product != null && product.availableToPurchase)
				{
					Debug.Log(string.Format("Purchasing product asychronously: '{0}'", product.definition.id));
					m_StoreController.InitiatePurchase(product);
				}
				else
				{
					Debug.Log("BuyProductID: FAIL. Not purchasing product, either is not found or is not available for purchase");
				}
			}
			else
			{
				Debug.Log("BuyProductID FAIL. Not initialized.");
			}
		}
		catch (Exception ex)
		{
			Debug.Log("BuyProductID: FAIL. Exception during purchase. " + ex);
		}
	}

	public void RestorePurchases()
	{
		if (!IsInitialized())
		{
			Debug.Log("RestorePurchases FAIL. Not initialized.");
		}
		else if (Application.platform == RuntimePlatform.IPhonePlayer || Application.platform == RuntimePlatform.OSXPlayer)
		{
			Debug.Log("RestorePurchases started ...");
			IAppleExtensions extension = m_StoreExtensionProvider.GetExtension<IAppleExtensions>();
			extension.RestoreTransactions((bool result) =>
			{
				Debug.Log("RestorePurchases continuing: " + result + ". If no further messages, no purchases available to restore.");
			});
		}
		else
		{
			Debug.Log("RestorePurchases FAIL. Not supported on this platform. Current = " + Application.platform);
		}
	}

	public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
	{
		Debug.Log("OnInitialized: PASS");
		m_StoreController = controller;
		m_StoreExtensionProvider = extensions;
	}

	public string ReturnCurrency()
	{
		if (!IsInitialized())
		{
			return "--";
		}
		Product product = m_StoreController.products.WithID("0");
		return product.metadata.localizedPriceString;
	}

	public void OnInitializeFailed(InitializationFailureReason error)
	{
		OnInitializeFailed(error, null);
	}

	public void OnInitializeFailed(InitializationFailureReason error, string message)
	{
		Debug.Log("OnInitializeFailed InitializationFailureReason:" + error + (message == null ? "" : " " + message));
	}

	public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs args)
	{
		if (args.purchasedProduct.definition.id == "0")
		{
			boosters[0].position = new Vector3(1f, 0f, 0f);
		}
		else if (args.purchasedProduct.definition.id == "1")
		{
			boosters[1].position = new Vector3(1f, 0f, 0f);
		}
		else if (args.purchasedProduct.definition.id == "2")
		{
			boosters[2].position = new Vector3(1f, 0f, 0f);
		}
		else if (args.purchasedProduct.definition.id == "3")
		{
			boosters[3].position = new Vector3(1f, 0f, 0f);
		}
		else if (args.purchasedProduct.definition.id == "4")
		{
			boosters[4].position = new Vector3(1f, 0f, 0f);
		}
		else if (args.purchasedProduct.definition.id == "5")
		{
			boosters[5].position = new Vector3(1f, 0f, 0f);
		}
		else if (args.purchasedProduct.definition.id == "66")
		{
			boosters[6].position = new Vector3(1f, 0f, 0f);
		}
		else if (args.purchasedProduct.definition.id == "7")
		{
			boosters[7].position = new Vector3(1f, 0f, 0f);
		}
		else if (args.purchasedProduct.definition.id == "8")
		{
			boosters[8].position = new Vector3(1f, 0f, 0f);
		}
		return PurchaseProcessingResult.Complete;
	}

	public void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason)
	{
		if (product.definition.id == "0")
		{
			boosters[0].position = new Vector3(-1f, 0f, 0f);
		}
		else if (product.definition.id == "1")
		{
			boosters[1].position = new Vector3(-1f, 0f, 0f);
		}
		else if (product.definition.id == "2")
		{
			boosters[2].position = new Vector3(-1f, 0f, 0f);
		}
		else if (product.definition.id == "3")
		{
			boosters[3].position = new Vector3(-1f, 0f, 0f);
		}
		else if (product.definition.id == "4")
		{
			boosters[4].position = new Vector3(-1f, 0f, 0f);
		}
		else if (product.definition.id == "5")
		{
			boosters[5].position = new Vector3(-1f, 0f, 0f);
		}
		else if (product.definition.id == "66")
		{
			boosters[6].position = new Vector3(-1f, 0f, 0f);
		}
		else if (product.definition.id == "7")
		{
			boosters[7].position = new Vector3(-1f, 0f, 0f);
		}
		else if (product.definition.id == "8")
		{
			boosters[8].position = new Vector3(-1f, 0f, 0f);
		}
		Debug.Log(string.Format("OnPurchaseFailed: FAIL. Product: '{0}', PurchaseFailureReason: {1}", product.definition.storeSpecificId, failureReason));
	}
}
