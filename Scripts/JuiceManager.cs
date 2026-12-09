using System.Collections;
using UnityEngine;

public class JuiceManager : MonoBehaviour
{
    public static JuiceManager Instance { get; private set; }
    public bool juiceEnabled = true;
    public GameObject postProcessVolumeObject;
    public ParticleSystem baseBurstPrefab; // Один универсальный префаб частиц

    private Coroutine hitStopCo, shakeCo;
    private float deltaTime;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Update()
    {
        deltaTime += (Time.unscaledDeltaTime - deltaTime) * 0.1f;
        if (Input.GetKeyDown(KeyCode.J)) ToggleJuice();
    }

    public void ToggleJuice()
    {
        juiceEnabled = !juiceEnabled;
        if (postProcessVolumeObject != null) postProcessVolumeObject.SetActive(juiceEnabled);
    }

    public void SpawnBurst(Vector3 pos, Color color)
    {
        if (!juiceEnabled || baseBurstPrefab == null) return;
        ParticleSystem ps = Instantiate(baseBurstPrefab, pos, Quaternion.identity);
        var main = ps.main;
        main.startColor = color;
        ps.Play();
        Destroy(ps.gameObject, 1.5f);
    }

    public void PlayHitFX(Vector3 pos)
    {
        SpawnBurst(pos, new Color(1f, 0.35f, 0.1f)); // Оранжевый
        TriggerShake(0.15f, 0.2f);
        TriggerHitStop(0.05f);
    }

    public void PlayPickupFX(Vector3 pos) => SpawnBurst(pos, Color.yellow); // Жёлтый
    public void PlayDeathFX(Vector3 pos) { SpawnBurst(pos, Color.red); TriggerShake(0.25f, 0.3f); } // Красный
    public void PlayLandingDustFX(Vector3 pos) => SpawnBurst(pos, Color.white); // Белый
    public void PlayWinFX(Vector3 pos) => SpawnBurst(pos, Color.green); // Зелёный

    public void TriggerShake(float dur, float mag)
    {
        if (!juiceEnabled || Camera.main == null) return;
        if (shakeCo != null) StopCoroutine(shakeCo);
        shakeCo = StartCoroutine(ShakeRoutine(dur, mag));
    }

    private IEnumerator ShakeRoutine(float dur, float mag)
    {
        Transform cam = Camera.main.transform;
        Vector3 orig = cam.localPosition;
        float t = 0f;
        while (t < dur)
        {
            if (Time.timeScale > 0f)
                cam.localPosition = orig + new Vector3(Random.Range(-1f, 1f) * mag, Random.Range(-1f, 1f) * mag, 0f);
            t += Time.unscaledDeltaTime;
            yield return null;
        }
        if (cam != null) cam.localPosition = orig;
    }

    public void TriggerHitStop(float dur)
    {
        if (!juiceEnabled) return;
        if (hitStopCo != null) StopCoroutine(hitStopCo);
        hitStopCo = StartCoroutine(HitStopRoutine(dur));
    }

    private IEnumerator HitStopRoutine(float dur)
    {
        Time.timeScale = 0.05f;
        yield return new WaitForSecondsRealtime(dur);
        Time.timeScale = 1f;
    }

    private void OnDisable()
    {
        if (Time.timeScale < 1f && Time.timeScale > 0f) Time.timeScale = 1f;
    }

    private void OnGUI()
    {
        GUIStyle style = new GUIStyle { fontSize = 26 };
        style.normal.textColor = Color.green;
        GUI.Label(new Rect(20, Screen.height - 50, 450, 40),
            $"FPS: {Mathf.CeilToInt(1f / deltaTime)} | JUICE: {(juiceEnabled ? "ON" : "OFF")}", style);
    }
}