using UnityEngine;

public class MemoryDoor : MonoBehaviour
{
    public string memoryYear = "2005";

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Memory entered: " + memoryYear);
        }
    }
}