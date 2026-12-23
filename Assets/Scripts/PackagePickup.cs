using UnityEngine;

public class PackagePickup : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        GameManager.Instance.CollectPackage();
        gameObject.SetActive(false);
    }
}