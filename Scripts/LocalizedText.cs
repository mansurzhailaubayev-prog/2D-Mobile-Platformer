using UnityEngine;
using TMPro;

public class LocalizedText : MonoBehaviour
{
    [Tooltip("Ключ из словаря: PLAY, QUIT, LEVEL_1, LEVEL_2, LEVEL_3, RESET, RESUME, RESTART, MENU, REWARD_AD")]
    public string key;
    private TextMeshProUGUI tmp;

    private void Awake() => tmp = GetComponent<TextMeshProUGUI>();

    private void Start()
    {
        UpdateText();
        if (LocalizationManager.Instance != null)
            LocalizationManager.Instance.OnLanguageChanged += UpdateText;
    }

    private void OnDestroy()
    {
        if (LocalizationManager.Instance != null)
            LocalizationManager.Instance.OnLanguageChanged -= UpdateText;
    }

    public void UpdateText()
    {
        if (tmp != null && LocalizationManager.Instance != null)
            tmp.text = LocalizationManager.Instance.Get(key);
    }
}