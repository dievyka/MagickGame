using UnityEngine;

public class RotateCoin : MonoBehaviour
{
    public float rotationSpeed = 150f;
    public float lifetime = 5f;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
    }
}