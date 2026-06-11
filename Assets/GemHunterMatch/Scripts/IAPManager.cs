using Match3;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.Purchasing;
using UnityEngine.UI;

public class IAPManager : MonoBehaviour, IDetailedStoreListener
{
    private static IStoreController m_StoreController;
    private static IExtensionProvider m_StoreExtensionProvider;

    [Header("--- SATIN ALMA ID LISTESI ---")]
    // remove ads Id
    public const string product_no_ads = "remove_ads";

    //Coin Id
    public const string coin_2500 = "coin_2500";
    public const string coin_500 = "coin_500";
    public const string coin_1000 = "coin_1000";

    // Live Id
    public const string live_5 = "live_5";
    public const string live_10 = "live_10";

    public static IAPManager Instance;
    private void Awake()
    {
        if (Instance == null) { Instance = this; DontDestroyOnLoad(gameObject); }
        else { Destroy(gameObject); }
    }
    [Header("Product Money Text Referances")]
    [Header("Coin Text Referances")]
    public Text coin500PriceText;
    public Text coin1000PriceText;
    public Text coin2500PriceText;

    [Space(10)]
    [Header("Coin Text Referances")]
    public Text live5PriceText;
    public Text live10PriceText;

    [Space(10)]
    [Header("Ads Text Referances")]
    public Text noAdsPriceText;
    public GameObject NoAdsButton;

   

    public void UpdatePriceTexts()
    {
        // IAPManager'daki GetProductPrice fonksiyonuna ID'leri gönderip gelen fiyatı ekrana yazdırıyoruz

        //Coin price textlerini güncelle
        coin500PriceText.text = GetProductPrice(coin_500);
        coin1000PriceText.text =GetProductPrice(coin_1000);
        coin2500PriceText.text = GetProductPrice(coin_2500);

        //Live price textlerini güncelle
        live5PriceText.text = GetProductPrice(live_5);
        live10PriceText.text = GetProductPrice(live_10);
        //Remove ads price textini güncelle
        noAdsPriceText.text = GetProductPrice(product_no_ads);
        
    }
    public string GetProductPrice(string productId)
    {
        if (IsInitialized())
        {
            Product product = m_StoreController.products.WithID(productId);
            if (product != null && product.metadata != null)
            {
                // Bu alan oyuncunun yerel para birimi simgesini ve fiyatını döner (Örn: "₺34,99" veya "$1.99")
                return product.metadata.localizedPriceString;
            }
        }

        // Eğer IAP henüz yüklenmediyse veya ürün bulunamadıysa placeholder (varsayılan) bir yazı döner
        return "...";
    }
    private void Start()
    {
        if (m_StoreController == null)
        {
            InitializePurchasing();
        }
        Invoke("UpdatePriceTexts", 0.5f);
    }

    public void InitializePurchasing()
    {
        if (IsInitialized()) return;

        var builder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance());

        // 1. REKLAM KALDIRMA (Tüketilemez - Ömür boyu 1 kez)
        builder.AddProduct(product_no_ads, ProductType.NonConsumable);

        // 2. ALTIN PAKETLERI (Tüketilebilir - Tekrar tekrar alınabilir)
        builder.AddProduct(coin_2500, ProductType.Consumable);
        builder.AddProduct(coin_500, ProductType.Consumable);
        builder.AddProduct(coin_1000, ProductType.Consumable);

        // 3. CAN PAKETLERI (Tüketilebilir - Tekrar tekrar alınabilir)
        builder.AddProduct(live_5, ProductType.Consumable);
        builder.AddProduct(live_10, ProductType.Consumable);

        // NOT: İleride yeni bir paket eklerseniz buraya builder.AddProduct... olarak eklemeniz yeterlidir.

        UnityPurchasing.Initialize(this, builder);

        if(PlayerPrefs.GetInt("RemoveAds", 0) == 1)
        {
            NoAdsButton.SetActive(false);
        }
    }

    private bool IsInitialized()
    {
        return m_StoreController != null && m_StoreExtensionProvider != null;
    }

    // --- GENEL SATIN ALMA TETIKLEYICI FONKSIYON ---
    // Unity'deki butonlardan doğrudan bu fonksiyonu çağırıp, içine ID göndereceğiz.
    public void BuyProduct(string productId)
    {
        if (IsInitialized())
        {
            Product product = m_StoreController.products.WithID(productId);

            if (product != null && product.availableToPurchase)
            {
                Debug.Log($"Satın alma başlatılıyor: '{product.definition.id}'");
                m_StoreController.InitiatePurchase(product);
            }
            else
            {
                Debug.LogError("Satın alma başarısız: Ürün bulunamadı veya satışa hazır değil.");
            }
        }
        else
        {
            Debug.LogError("Satın alma başarısız: IAP Sistemi henüz başlatılmadı.");
        }
    }

    // --- IAP SISTEM GERI BILDIRIMLERI ---

    public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
    {
        Debug.Log("IAP Sistemi Başarıyla Başlatıldı.");
        m_StoreController = controller;
        m_StoreExtensionProvider = extensions;

        // Oyun açıldığında reklamın zaten kaldırılıp kaldırılmadığını kontrol et
        Product noAdsProduct = m_StoreController.products.WithID(product_no_ads);
        if (noAdsProduct != null && noAdsProduct.hasReceipt)
        {
            ReklamlariKapat();
        }
    }

    public void OnInitializeFailed(InitializationFailureReason error) => Debug.LogError($"IAP Başlatılamadı: {error}");
    public void OnInitializeFailed(InitializationFailureReason error, string message) => Debug.LogError($"IAP Başlatılamadı: {error}. Mesaj: {message}");

    // --- SATIN ALMA BAŞARILI OLDUĞUNDA ÖDÜLÜ VEREN ALAN ---
    public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs args)
    {
        string purchasedProductId = args.purchasedProduct.definition.id;

        // Gelen ID'ye göre ödül miktarını ve türünü burada belirliyoruz
        switch (purchasedProductId)
        {
            // Altın Ödülleri
            case coin_2500:
                AltinEkle(2500);
                break;
            case coin_500:
                AltinEkle(500);
                break;
            case coin_1000:
                AltinEkle(1000);
                break;

            // Can Ödülleri
            case live_5:
                CanEkle(5);
                break;
            case live_10:
                CanEkle(10);
                break;

            // Reklam Kaldırma
            case product_no_ads:
                ReklamlariKapat();
                break;

            default:
                Debug.LogWarning($"Tanımsız ürün ID'si başarıyla satın alındı: '{purchasedProductId}'");
                break;
        }

        return PurchaseProcessingResult.Complete;
    }

    public void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason) => Debug.LogError($"'{product.definition.storeSpecificId}' satın alınamadı. Hata: {failureReason}");
    public void OnPurchaseFailed(Product product, PurchaseFailureDescription failureDescription) => Debug.LogError($"'{product.definition.storeSpecificId}' satın alınamadı. Açıklama: {failureDescription.message}");

    // --- OYUN ICI ODULLENDIRME SISTEMI ---
    private void AltinEkle(int miktar)
    {
        

        GameManager.Instance.ChangeCoins(miktar); // Oyun içi altın sayısını da güncelle
    }

    private void CanEkle(int miktar)
    {
       GameManager.Instance.AddLive(miktar); // Oyun içi can sayısını da güncelle
    }

    private void ReklamlariKapat()
    {
        PlayerPrefs.SetInt("RemoveAds", 1); // 1 = Reklamlar kapandı
        PlayerPrefs.Save();
        Debug.Log("Reklamlar kalıcı olarak devre dışı bırakıldı.");
        NoAdsButton.SetActive(false);
    }
}