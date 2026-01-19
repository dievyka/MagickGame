// Flammable.cs
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Flammable : MonoBehaviour
{
    public Material burningMaterial;
    public GameObject fireEffectPrefab;

    private GameObject currentFireEffect;
    private Renderer renderer;
    private Material originalMaterial;
    private bool isBurning = false;
    private Coroutine burnCoroutine;

    void Start()
    {
        renderer = GetComponent<Renderer>();
        if (renderer != null)
            originalMaterial = renderer.material;
    }

    public void Ignite(float burnDuration)
    {
        if (isBurning) return;

        isBurning = true;
        CleanupFireEffect();

        if (fireEffectPrefab != null)
        {
            currentFireEffect = Instantiate(
                fireEffectPrefab,
                transform.position + Vector3.up * 0.5f,
                Quaternion.identity
            );
            currentFireEffect.transform.SetParent(transform);
        }

        if (renderer != null && burningMaterial != null)
        {
            renderer.material = burningMaterial;
        }

        burnCoroutine = StartCoroutine(BurnAndDestroy(burnDuration));
    }

    private IEnumerator BurnAndDestroy(float duration)
    {
        yield return new WaitForSeconds(duration);

        var animCtrl = GetComponent<MonsterAnimationController>();
        if (animCtrl != null)
        {
            animCtrl.OnDie();
            yield return new WaitForSeconds(2.0f);
        }

        ShowCoinOnDeath();
        Destroy(gameObject);
    }

    private void ShowCoinOnDeath()
    {
        Transform coinTransform = transform.Find("Coin");
        var audio = GetComponent<MonsterAudio>();
        if (audio != null)
            audio.PlayDeath();

        if (coinTransform != null)
        {
            coinTransform.SetParent(null);
            coinTransform.localScale = Vector3.one;
            coinTransform.position += Vector3.up * 0.3f;
            coinTransform.gameObject.SetActive(true);
        }
        else
        {
            Debug.Log("Not coin");
        }
    }

    public void Extinguish()
    {
        if (!isBurning) return;

        isBurning = false;
        if (burnCoroutine != null) StopCoroutine(burnCoroutine);

        CleanupFireEffect();

        if (renderer != null && originalMaterial != null)
            renderer.material = originalMaterial;
    }

    private void CleanupFireEffect()
    {
        if (currentFireEffect != null)
        {
            Destroy(currentFireEffect);
            currentFireEffect = null;
        }
    }

    void OnDestroy()
    {
        CleanupFireEffect();
    }

    public bool IsBurning => isBurning;
}