using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Purchasing;
using GameAnalyticsSDK;
using UnityEngine.Purchasing.Security;
using UnityEngine.SceneManagement;

public class Purchaser : MonoBehaviour, IStoreListener
{
    enum ConsumableProduct
    {
        Thirty, Fifty, Hunderd, None
    }

    //#region Ids
    //[Header("Subscription ID")]
    //public string subscriptionWeek;
    //public string subscriptionMonth;
    //public string subscription3month;
    //public string subscriptionYear;

    //[Header("Consumable Product IDs")]
    //public string thirtyItem;
    //public string fiftyItem;
    //public string hundredItem;
    //#endregion



    private IStoreController controller;
    private IExtensionProvider extensions;
    public static Purchaser instance;
    public static bool hideLock = true;




    //Subscription Ids
    public static string kProductIDWeek = "WeekSubscription";
    public static string kProductIDMonth = "monthSubscription";
    public static string kProductID3month = "3monthSubscription";
    public static string kProductyear = "yearSubscription";
    // Amazon Store SKU
    private static string kProductNameAmazonWeek = "com.nexttechgamesstudio.animal.paint.by.number.premium";
    // Consumable Ids
    public static string kProductID30 = "ThirtyItems";
    public static string kProductID50 = "FiftyItems";
    public static string kProductID100 = "HunderdItems";
    private static string kProductNameGoogleWeek = "com.nexttechgamesstudio.pixly.color.by.number.weekly.premium";
    private static string kProductNameGoogleMonth = "com.nexttechgamesstudio.pixly.color.by.number.monthly.premium";
    private static string kProductNameGoogleThreeMonth = "com.nexttechgamesstudio.pixly.color.by.number.threemonths.premium";
    private static string kProductNameGoogleYear = "com.nexttechgamesstudio.pixly.color.by.number.yearly.premium";
    // Amazon Store SKUs for Consumable
    public static string kProductName30 = "com.nexttechgamesstudio.football.shirts.pixel.art.hundred.buckets";
    public static string kProductName50 = "com.nexttechgamesstudio.football.shirts.pixel.art.twohundred.buckets";
    public static string kProductName100 = "com.nexttechgamesstudio.football.shirts.pixel.art.fivehundred.buckets";



    void Start()
    {
        if (instance == null)
            DontDestroyOnLoad(gameObject);

        instance = this;

        if (controller == null)
        {
            InitializePurchasing();
        }
    }


    public void InitializePurchasing()
    {
        if (IsInitialized())
            return;

        var builder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance());
        builder.AddProduct(kProductIDWeek, ProductType.Subscription, new IDs() { { kProductNameGoogleWeek, GooglePlay.Name }, });
        builder.AddProduct(kProductIDMonth, ProductType.Subscription, new IDs() { { kProductNameGoogleMonth, GooglePlay.Name }, });
        builder.AddProduct(kProductID3month, ProductType.Subscription, new IDs() { { kProductNameGoogleThreeMonth, GooglePlay.Name }, });
        builder.AddProduct(kProductyear, ProductType.Subscription, new IDs() { { kProductNameGoogleYear, GooglePlay.Name }, });



        Debug.Log("add products done");
        UnityPurchasing.Initialize(this, builder);
    }
    private bool IsInitialized()
    {
        return controller != null && extensions != null;
    }
    public void BuyWeek()
    {
        BuyProductID(kProductIDWeek);
        GameAnalytics.NewDesignEvent(Application.version + " Buy Weekly Premium ");
    }
    public void BuyMonth()
    {
        BuyProductID(kProductIDMonth);
        GameAnalytics.NewDesignEvent(Application.version + " Buy Monthly Premium ");
    }
    public void BuyThreeMonth()
    {
        BuyProductID(kProductID3month);
        GameAnalytics.NewDesignEvent(Application.version + " Buy Three Months Premium ");
    }
    public void BuyYear()
    {
        BuyProductID(kProductyear);
        GameAnalytics.NewDesignEvent(Application.version + " Buy Yearly Premium ");
    }

    public void BuyConsumable(int value)
    {
        switch (value)
        {
            case 1:
                BuyProductID(kProductID30);
                break;
            case 2:
                BuyProductID(kProductID50);
                break;
            case 3:
                BuyProductID(kProductID100);
                break;
            default:
                print("No Product Available with This Id");
                break;
        }
    }

    void BuyProductID(string productId)
    {
        if (IsInitialized())
        {
            Product product = controller.products.WithID(productId);

            if (product != null && product.availableToPurchase)
            {
                Debug.Log(string.Format("Purchasing product asychronously: '{0}'", product.definition.id));
                controller.InitiatePurchase(product);
            }
            else
                Debug.Log("BuyProductID: FAIL. Not purchasing product, either is not found or is not available for purchase");
        }
        else
            Debug.Log("BuyProductID FAIL. Not initialized.");
    }



    public void RestorePurchases()
    {
        if (!IsInitialized())
        {
            Debug.Log("RestorePurchases FAIL. Not initialized.");
            return;
        }
    }


    public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
    {

        // Purchasing has succeeded initializing. Collect our Purchasing references.
        Debug.Log("OnInitialized: PASS");

        // Overall Purchasing system, configured with products for this application.

        this.controller = controller;
        this.extensions = extensions;

        int length = controller.products.all.Length;


        for (int i = 0; i < length; i++)
        {
            Product p = controller.products.all[i];
            if (IsSubscribed(p))
            {
                if (p.hasReceipt)
                {
                    Debug.Log(i + "Subscription is Active");
                    PlayerPrefs.SetInt("IsSubscriptionValid", 1);
                    hideLocks();
                    break;
                }
                else
                {
                    Debug.Log(i + "Subscription is NOT Active");
                    PlayerPrefs.SetInt("IsSubscriptionValid", 0);
                }
            }
            else
            {
                Debug.Log("Subscription is NOT Active");
            }
        }
    }

    private bool IsSubscribed(Product product)
    {

        //if()
        if (product.definition.id == kProductIDWeek)
        {
            return String.Equals(product.definition.id, kProductIDWeek, StringComparison.Ordinal) ? true : false;
        }
        else if (product.definition.id == kProductIDMonth)
        {
            return String.Equals(product.definition.id, kProductIDMonth, StringComparison.Ordinal) ? true : false;
        }
        else if (product.definition.id == kProductID3month)
        {
            return String.Equals(product.definition.id, kProductID3month, StringComparison.Ordinal) ? true : false;
        }
        else
        {
            return String.Equals(product.definition.id, kProductyear, StringComparison.Ordinal) ? true : false;
        }
    }

    public void OnInitializeFailed(InitializationFailureReason error)
    {
        Debug.Log("OnInitializeFailed InitializationFailureReason: " + error);
    }


    public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs args)
    {
        if (IsSubscribed(args.purchasedProduct))
        {
            Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));
            PlayerPrefs.SetString("Receipt", args.purchasedProduct.receipt);
            PlayerPrefs.Save();
            PlayerPrefs.SetInt("IsSubscriptionValid", 1);
            hideLocks();

        }
        else
        {
            Debug.Log("Subscription is NOT Active");
            PlayerPrefs.SetInt("IsSubscriptionValid", 0);

        }
        return PurchaseProcessingResult.Complete;
    }

    public void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason)
    {
        Debug.Log(string.Format("OnPurchaseFailed: FAIL. Product: '{0}', PurchaseFailureReason: {1}", product.definition.storeSpecificId, failureReason));
    }
    void hideLocks()
    {
        try
        {
            ListManager listManager = ListManager.instance;
            if (listManager != null)
            {
                listManager.closeSubscriptionPanel();
                listManager.hideLocks();
            }
        }
        catch (Exception ex)
        {

        }
    }

    public void OnInitializeFailed(InitializationFailureReason error, string message)
    {
        throw new NotImplementedException();
    }
}
