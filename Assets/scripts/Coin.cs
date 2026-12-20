using UnityEngine;

public class Coin : MonoBehaviour
{
    private AudioSource coinSound;

    void Start()
    {
        GameObject soundObj = GameObject.Find("CoinSound");
        if (soundObj != null)
        {
            coinSound = soundObj.GetComponent<AudioSource>();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            GameManager.score += 1;

            if (coinSound != null)
            {
                coinSound.Play();
            }

            Destroy(gameObject);
        }
    }
}