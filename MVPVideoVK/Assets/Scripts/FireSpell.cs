using UnityEngine;

public class FireSpell : MonoBehaviour
{
    public float burnDuration = 3f;
    public LayerMask spellableLayer;
    public float spellRange = 10f;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.X))
        {
            TryIgnite();
        }
        Debug.DrawRay(transform.position, transform.forward * spellRange, Color.red);
    }

    void TryIgnite()
    {
        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, spellRange, spellableLayer))
        {
            var go = hit.collider.gameObject;

            if (go.TryGetComponent(out Frozen frozen) && frozen.IsFrozen)
            {
                frozen.Unfreeze();
            }

            if (go.TryGetComponent(out Flammable flammable))
            {
                flammable.Ignite(burnDuration);
            }
        }
    }
}