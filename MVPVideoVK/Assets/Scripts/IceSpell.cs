using UnityEngine;

public class IceSpell : MonoBehaviour
{
    public float freezeDuration = 5f;
    public LayerMask spellableLayer;
    public float spellRange = 10f;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.M))
        {
            TryFreeze();
        }
        Debug.DrawRay(transform.position, transform.forward * spellRange, Color.cyan);
    }

    void TryFreeze()
    {
        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, spellRange, spellableLayer))
        {
            var go = hit.collider.gameObject;

            if (go.TryGetComponent(out Flammable flammable) && flammable.IsBurning)
            {
                flammable.Extinguish();
            }

            if (go.TryGetComponent(out Frozen frozen))
            {
                frozen.Freeze(freezeDuration);
            }
        }
    }
}