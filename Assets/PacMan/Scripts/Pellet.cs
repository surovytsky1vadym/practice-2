using UnityEngine;

public class Pellet : MonoBehaviour
{
    public bool isPowerPellet = false;

    void Start()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.RegisterPellet();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.name == "Player")
        {
            if (GameManager.Instance != null)
                GameManager.Instance.PelletCollected(isPowerPellet);
            Destroy(gameObject);
        }
    }
}
