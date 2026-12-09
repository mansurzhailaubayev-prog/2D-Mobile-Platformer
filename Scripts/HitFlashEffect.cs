using System.Collections;
using UnityEngine;

public class HitFlashEffect : MonoBehaviour
{
    private SpriteRenderer sr;
    private MaterialPropertyBlock block;
    private static readonly int FlashID = Shader.PropertyToID("_FlashAmount");

    private void Awake() { sr = GetComponent<SpriteRenderer>(); block = new MaterialPropertyBlock(); }

    public void Flash()
    {
        if (sr == null || (JuiceManager.Instance != null && !JuiceManager.Instance.juiceEnabled)) return;
        StopAllCoroutines();
        StartCoroutine(FlashRoutine());
    }

    private IEnumerator FlashRoutine()
    {
        sr.GetPropertyBlock(block); block.SetFloat(FlashID, 1f); sr.SetPropertyBlock(block);
        yield return new WaitForSeconds(0.12f);
        sr.GetPropertyBlock(block); block.SetFloat(FlashID, 0f); sr.SetPropertyBlock(block);
    }
}