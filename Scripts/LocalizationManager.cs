using System;
using System.Collections.Generic;
using UnityEngine;

public class LocalizationManager : MonoBehaviour
{
    public static LocalizationManager Instance { get; private set; }
    public string currentLang = "EN";
    public event Action OnLanguageChanged;

    private readonly Dictionary<string, Dictionary<string, string>> dict = new()
    {
        ["PLAY"] = new() { ["EN"] = "PLAY", ["RU"] = "ИГРАТЬ", ["KZ"] = "ОЙНАУ" },
        ["QUIT"] = new() { ["EN"] = "QUIT", ["RU"] = "ВЫХОД", ["KZ"] = "ШЫҒУ" },
        ["LEVEL_1"] = new() { ["EN"] = "LEVEL 1", ["RU"] = "УРОВЕНЬ 1", ["KZ"] = "1-ДЕҢГЕЙ" },
        ["LEVEL_2"] = new() { ["EN"] = "LEVEL 2", ["RU"] = "УРОВЕНЬ 2", ["KZ"] = "2-ДЕҢГЕЙ" },
        ["LEVEL_3"] = new() { ["EN"] = "LEVEL 3", ["RU"] = "УРОВЕНЬ 3", ["KZ"] = "3-ДЕҢГЕЙ" },
        ["RESET"] = new() { ["EN"] = "RESET PROGRESS", ["RU"] = "СБРОС ПРОГРЕССА", ["KZ"] = "ПРОГРЕСТІ ӨШІРУ" },
        ["SURE"] = new() { ["EN"] = "Are you sure you want to reset progress?", ["RU"] = "Вы уверены, что хотите сбросить свой прогресс?", ["KZ"] = "Прогресіңізді қалпына келтіргіңіз келетініне сенімдісіз бе?" },
        ["RESUME"] = new() { ["EN"] = "YES", ["RU"] = "ДА", ["KZ"] = "ИӘ" },
        ["MUSIC"] = new() { ["EN"] = "MUSIC", ["RU"] = "МУЗЫКА", ["KZ"] = "МУЗЫКА" },
        ["SFX"] = new() { ["EN"] = "SFX", ["RU"] = "SFX", ["KZ"] = "SFX" },
        ["BEST_SCORE"] = new() { ["EN"] = "BEST SCORE: 0", ["RU"] = "НАИВЫСШИЙ БАЛЛ: 0", ["KZ"] = "ЕҢ ЖОҒАРЫ ҰПАЙ: 0" },
        ["RESTART"] = new() { ["EN"] = "NO", ["RU"] = "НЕТ", ["KZ"] = "ЖОҚ" },
        ["MENU"] = new() { ["EN"] = "MAIN MENU", ["RU"] = "ГЛАВНОЕ МЕНЮ", ["KZ"] = "БАСТЫ МӘЗІР" },
        ["REWARD_AD"] = new() { ["EN"] = "+1 HP (WATCH AD)", ["RU"] = "+1 HP (РЕКЛАМА)", ["KZ"] = "+1 ЖҮРЕК (ЖАРНАМА)" }
    };

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        currentLang = PlayerPrefs.GetString("Lang", "EN");
    }

    public void SetLanguage(string langCode)
    {
        currentLang = langCode;
        PlayerPrefs.SetString("Lang", langCode);
        OnLanguageChanged?.Invoke();
    }

    public string Get(string key)
    {
        if (dict.TryGetValue(key, out var entry) && entry.TryGetValue(currentLang, out var val))
            return val;
        return key;
    }
}