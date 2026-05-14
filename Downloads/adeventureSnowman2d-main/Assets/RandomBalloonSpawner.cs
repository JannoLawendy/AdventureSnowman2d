using UnityEngine;

public class RandomBalloonSpawner : MonoBehaviour
{
    [SerializeField] private GameObject yellowBalloonPrefab;
    [SerializeField] private GameObject blackBalloonPrefab;
    [SerializeField] private Transform[] balloonSpawnPoints;

    public int maxYellowBalloons = 5;
    public int maxBlackBalloons = 1;

    private int yellowCount = 0;
    private int blackCount = 0;

    void Start()
    {
        SpawnAllBalloons();
    }

    void SpawnAllBalloons()
    {
        while (yellowCount < maxYellowBalloons)
            SpawnBalloon(false);

        while (blackCount < maxBlackBalloons)
            SpawnBalloon(true);
    }

    void SpawnBalloon(bool isBlack)
    {
        GameObject prefab = isBlack ? blackBalloonPrefab : yellowBalloonPrefab;

        if (prefab == null) return;

        Transform spawnPoint = balloonSpawnPoints[Random.Range(0, balloonSpawnPoints.Length)];
        Vector2 offset = new Vector2(Random.Range(-0.5f, 0.5f), Random.Range(-0.3f, 0.3f));
        Vector2 spawnPos = (Vector2)spawnPoint.position + offset;

        GameObject balloon = Instantiate(prefab, spawnPos, Quaternion.identity);

        Balloon balloonScript = balloon.GetComponent<Balloon>();
        if (balloonScript != null)
        {
            balloonScript.spawner = this;
            balloonScript.isBlack = isBlack;
        }

        if (isBlack)
            blackCount++;
        else
            yellowCount++;
    }

    public void YellowBalloonPopped()
    {
        yellowCount--;
        while (yellowCount < maxYellowBalloons)
            SpawnBalloon(false);
    }

    public void BlackBalloonPopped()
    {
        blackCount--;
        while (blackCount < maxBlackBalloons)
            SpawnBalloon(true);
    }

    // Legacy support for old Balloon.cs calls
    public void BalloonPopped()
    {
        YellowBalloonPopped();
    }
}
