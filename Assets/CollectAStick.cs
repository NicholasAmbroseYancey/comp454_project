using UnityEngine;

public class CollectAStick : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("You found the lost stick!");

            gameObject.SetActive(false);
        }
    }
}