using UnityEngine;

public class FinishPoint : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            LevelTimer levelTimer = FindObjectOfType<LevelTimer>();

            if (levelTimer != null)
            {
                levelTimer.LevelComplete();
            }
        }
    }
}


