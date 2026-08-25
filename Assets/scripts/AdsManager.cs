using System;
using UnityEngine;
using GoogleMobileAds.Api;

/// <summary>
/// AdMob Manager — Interstitial + Interstitial Rewarded
/// Підключіть цей компонент до будь-якого GameObject на сцені.
/// </summary>
public class AdsManager : MonoBehaviour
{
    // ──────────────────────────────────────────────
    //  Unit ID — замініть на власні ID з AdMob
    // ──────────────────────────────────────────────

#if UNITY_ANDROID
    private const string INTERSTITIAL_AD_UNIT_ID          = "ca-app-pub-7534749546262788/7830816762";
    private const string REWARDED_INTERSTITIAL_AD_UNIT_ID = "ca-app-pub-7534749546262788/9091927542"; 
#elif UNITY_IOS
    private const string INTERSTITIAL_AD_UNIT_ID          = "ca-app-pub-XXXXXXXXXXXXXXXX/XXXXXXXXXX"; // TODO: iOS Interstitial ID
    private const string REWARDED_INTERSTITIAL_AD_UNIT_ID = "ca-app-pub-XXXXXXXXXXXXXXXX/XXXXXXXXXX"; // TODO: iOS Rewarded Interstitial ID
#else
    // Тестові ID для редактора / інших платформ
    private const string INTERSTITIAL_AD_UNIT_ID          = "ca-app-pub-3940256099942544/1033173712";
    private const string REWARDED_INTERSTITIAL_AD_UNIT_ID = "ca-app-pub-3940256099942544/5354046379";
#endif

    // ──────────────────────────────────────────────
    //  Приватні поля
    // ──────────────────────────────────────────────

    private InterstitialAd         _interstitialAd;
    private RewardedInterstitialAd _rewardedInterstitialAd;

    // Callbacks для зовнішнього коду
    public event Action            OnInterstitialClosed;
    public event Action<Reward>    OnRewardedInterstitialEarned;
    public event Action            OnRewardedInterstitialClosed;

    // ──────────────────────────────────────────────
    //  Singleton (опціонально)
    // ──────────────────────────────────────────────

    public static AdsManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // ──────────────────────────────────────────────
    //  Ініціалізація SDK
    // ──────────────────────────────────────────────

    private void Start()
    {
        MobileAds.Initialize(initStatus =>
        {
            Debug.Log("[AdMob] SDK ініціалізовано.");
            LoadInterstitial();
            LoadRewardedInterstitial();
        });
    }

    // ══════════════════════════════════════════════
    //  INTERSTITIAL
    // ══════════════════════════════════════════════

    public void LoadInterstitial()
    {
        // Знищити попередній якщо є
        _interstitialAd?.Destroy();
        _interstitialAd = null;

        var adRequest = new AdRequest();

        InterstitialAd.Load(INTERSTITIAL_AD_UNIT_ID, adRequest, (ad, error) =>
        {
            if (error != null)
            {
                Debug.LogError($"[AdMob] Interstitial — помилка завантаження: {error.GetMessage()}");
                return;
            }

            _interstitialAd = ad;
            Debug.Log("[AdMob] Interstitial завантажено.");
            RegisterInterstitialEvents(_interstitialAd);
        });
    }

    public void ShowInterstitial()
    {
        if (_interstitialAd != null && _interstitialAd.CanShowAd())
        {
            _interstitialAd.Show();
        }
        else
        {
            Debug.LogWarning("[AdMob] Interstitial не готовий. Завантажуємо заново...");
            LoadInterstitial();
        }
    }

    private void RegisterInterstitialEvents(InterstitialAd ad)
    {
        ad.OnAdPaid             += (adValue) => Debug.Log($"[AdMob] Interstitial — оплата: {adValue.Value} {adValue.CurrencyCode}");
        ad.OnAdImpressionRecorded += ()      => Debug.Log("[AdMob] Interstitial — показ зафіксовано.");
        ad.OnAdClicked          += ()        => Debug.Log("[AdMob] Interstitial — клік.");
        ad.OnAdFullScreenContentOpened  += () => Debug.Log("[AdMob] Interstitial — відкрито.");
        ad.OnAdFullScreenContentFailed  += (err) => Debug.LogError($"[AdMob] Interstitial — помилка показу: {err.GetMessage()}");
        ad.OnAdFullScreenContentClosed  += () =>
        {
            Debug.Log("[AdMob] Interstitial — закрито. Завантажуємо наступний...");
            OnInterstitialClosed?.Invoke();
            LoadInterstitial(); // Попереднє завантаження
        };
    }

    // ══════════════════════════════════════════════
    //  REWARDED INTERSTITIAL
    // ══════════════════════════════════════════════

    public void LoadRewardedInterstitial()
    {
        _rewardedInterstitialAd = null;

        var adRequest = new AdRequest();

        RewardedInterstitialAd.Load(REWARDED_INTERSTITIAL_AD_UNIT_ID, adRequest, (ad, error) =>
        {
            if (error != null)
            {
                Debug.LogError($"[AdMob] RewardedInterstitial — помилка завантаження: {error.GetMessage()}");
                return;
            }

            _rewardedInterstitialAd = ad;
            Debug.Log("[AdMob] RewardedInterstitial завантажено.");
            RegisterRewardedInterstitialEvents(_rewardedInterstitialAd);
        });
    }

    public void ShowRewardedInterstitial()
    {
        if (_rewardedInterstitialAd != null && _rewardedInterstitialAd.CanShowAd())
        {
            _rewardedInterstitialAd.Show(reward =>
            {
                Debug.Log($"[AdMob] Нагорода отримана: {reward.Amount} {reward.Type}");
                OnRewardedInterstitialEarned?.Invoke(reward);
            });
        }
        else
        {
            Debug.LogWarning("[AdMob] RewardedInterstitial не готовий. Завантажуємо заново...");
            LoadRewardedInterstitial();
        }
    }

    private void RegisterRewardedInterstitialEvents(RewardedInterstitialAd ad)
    {
        ad.OnAdPaid             += (adValue) => Debug.Log($"[AdMob] RewardedInterstitial — оплата: {adValue.Value} {adValue.CurrencyCode}");
        ad.OnAdImpressionRecorded += ()      => Debug.Log("[AdMob] RewardedInterstitial — показ зафіксовано.");
        ad.OnAdClicked          += ()        => Debug.Log("[AdMob] RewardedInterstitial — клік.");
        ad.OnAdFullScreenContentOpened  += () => Debug.Log("[AdMob] RewardedInterstitial — відкрито.");
        ad.OnAdFullScreenContentFailed  += (err) => Debug.LogError($"[AdMob] RewardedInterstitial — помилка показу: {err.GetMessage()}");
        ad.OnAdFullScreenContentClosed  += () =>
        {
            Debug.Log("[AdMob] RewardedInterstitial — закрито. Завантажуємо наступний...");
            OnRewardedInterstitialClosed?.Invoke();
            LoadRewardedInterstitial(); // Попереднє завантаження
        };
    }

    // ──────────────────────────────────────────────
    //  Очищення
    // ──────────────────────────────────────────────

    private void OnDestroy()
    {
        _interstitialAd?.Destroy();
        _rewardedInterstitialAd?.Destroy();
    }
}