using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using GoogleMobileAds.Api;

public class AdsManager : MonoBehaviour
{
    public static AdsManager Instance { get; private set; }

    // Строго официальные тестовые ID Google AdMob
    private const string BannerTestId = "ca-app-pub-3940256099942544/6300978111";
    private const string InterstitialTestId = "ca-app-pub-3940256099942544/1033173712";
    private const string RewardedTestId = "ca-app-pub-3940256099942544/5224354917";

    private BannerView bannerView;
    private InterstitialAd interstitialAd;
    private RewardedAd rewardedAd;

    private float lastInterstitialTime = -999f;
    private const float InterstitialCooldown = 180f; // Минимум 3 минуты между показами

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        MobileAds.Initialize(_ =>
        {
            LoadBanner();
            LoadInterstitial();
            LoadRewarded();
        });
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy() => SceneManager.sceneLoaded -= OnSceneLoaded;

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Баннер показывается ТОЛЬКО в главном меню
        if (scene.name == "MainMenu") bannerView?.Show();
        else bannerView?.Hide();
    }

    public void LoadBanner()
    {
        bannerView?.Destroy();
        bannerView = new BannerView(BannerTestId, AdSize.Banner, AdPosition.Bottom);
        bannerView.LoadAd(new AdRequest());
    }

    public void LoadInterstitial()
    {
        InterstitialAd.Load(InterstitialTestId, new AdRequest(), (ad, err) =>
        {
            if (err == null) interstitialAd = ad;
        });
    }

    public void TryShowInterstitialBetweenLevels(Action onComplete)
    {
        if (interstitialAd != null && interstitialAd.CanShowAd() &&
            Time.unscaledTime - lastInterstitialTime >= InterstitialCooldown)
        {
            lastInterstitialTime = Time.unscaledTime;
            interstitialAd.OnAdFullScreenContentClosed += () => { LoadInterstitial(); onComplete?.Invoke(); };
            interstitialAd.Show();
        }
        else
        {
            onComplete?.Invoke();
        }
    }

    public void LoadRewarded()
    {
        RewardedAd.Load(RewardedTestId, new AdRequest(), (ad, err) =>
        {
            if (err == null) rewardedAd = ad;
        });
    }

    public void ShowRewardedForExtraHP()
    {
        if (rewardedAd != null && rewardedAd.CanShowAd())
        {
            rewardedAd.Show(reward =>
            {
                // Реальный бонус выдаётся ТОЛЬКО после просмотра до конца
                Health playerHp = FindFirstObjectByType<Health>();
                if (playerHp != null) playerHp.Heal(1);
                ScoreManager.instance?.AddCoin();
                LoadRewarded();
            });
        }
    }
}