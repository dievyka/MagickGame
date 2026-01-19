using UnityEngine;

public class PushSpell : MonoBehaviour
{
    public LayerMask spellableLayer;
    public float spellRange = 10f;
    public float pushForce = 10f;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.N))
        {
            TryPush();
        }
        Debug.DrawRay(transform.position, transform.forward * spellRange, Color.yellow);
    }

    void TryPush()
    {
        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, spellRange, spellableLayer))
        {
            var go = hit.collider.gameObject;

            if (go.TryGetComponent(out Frozen frozen) && frozen.IsFrozen)
                return;

            if (hit.collider.attachedRigidbody is Rigidbody rb && !rb.isKinematic)
            {
                rb.AddForce(transform.forward * pushForce, ForceMode.Impulse);
            }
        }
    }
}