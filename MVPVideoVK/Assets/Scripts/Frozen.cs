using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Frozen : MonoBehaviour
{
    public Material frozenMaterial;
    public GameObject iceEffectPrefab;

    private GameObject currentIceEffect;
    private Renderer renderer;
    private Material originalMaterial;
    private Rigidbody rb;
    private bool isFrozen = false;

    void Start()
    {
        renderer = GetComponent<Renderer>();
        if (renderer != null)
            originalMaterial = renderer.material;
        rb = GetComponent<Rigidbody>();
    }

    public void Freeze(float duration = 0f)
    {
        if (isFrozen) return;
        isFrozen = true;

        if (currentIceEffect != null)
            Destroy(currentIceEffect);

        if (iceEffectPrefab != null)
        {
            currentIceEffect = Instantiate(iceEffectPrefab, transform.position + Vector3.up * 0.5f, Quaternion.identity);
        }

        if (renderer != null)
        {
            renderer.material = frozenMaterial != null ? frozenMaterial : CreateCyanMaterial();
        }

        if (rb != null)
        {
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        var patrol = GetComponent<MonsterPatrol>();
        if (patrol != null)
            patrol.enabled = false;

        if (duration > 0)
            Invoke(nameof(Unfreeze), duration);
    }

    public void Unfreeze()
    {
        if (!isFrozen) return;
        isFrozen = false;

        if (currentIceEffect != null)
        {
            Destroy(currentIceEffect);
            currentIceEffect = null;
        }

        if (renderer != null)
        {
            if (originalMaterial != null)
                renderer.material = originalMaterial;
            else
                renderer.material = CreateDefaultMaterial();
        }

        if (rb != null)
            rb.isKinematic = false;

        var patrol = GetComponent<MonsterPatrol>();
        if (patrol != null)
            patrol.enabled = true;
    }

    public bool IsFrozen => isFrozen;

    private Material CreateCyanMaterial()
    {
        var mat = new Material(Shader.Find("Standard"));
        mat.color = Color.cyan;
        return mat;
    }

    private Material CreateDefaultMaterial()
    {
        return new Material(Shader.Find("Standard"));
    }
}