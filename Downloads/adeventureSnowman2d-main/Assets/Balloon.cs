using UnityEngine;

public class Balloon : MonoBehaviour
{
    public RandomBalloonSpawner spawner;
    public bool isBlack = false;

    [SerializeField] private AudioClip yellowCollectClip;
    [SerializeField] private AudioClip blackCollectClip;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("purly") && !collision.CompareTag("Purly"))
            return;

        if (ScoreManager.Instance != null)
        {
            if (isBlack)
                ScoreManager.Instance.AddScore(-3);
            else
                ScoreManager.Instance.AddScore(1);
        }

        AudioClip clip = isBlack ? blackCollectClip : yellowCollectClip;
        if (clip != null)
            AudioSource.PlayClipAtPoint(clip, transform.position);

        if (spawner != null)
        {
            if (isBlack)
                spawner.BlackBalloonPopped();
            else
                spawner.YellowBalloonPopped();
        }

        Destroy(gameObject);
    }
}
