using UnityEngine;

public class Ladder : MonoBehaviour
{
    public float speedSubida = 4f;

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Player player = collision.GetComponent<Player>();
            if (player != null)
            {
                player.SetLadderState(true, speedSubida);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Player player = collision.GetComponent<Player>();
            if (player != null)
            {
                player.SetLadderState(false, 0f);
            }
        }
    }
}