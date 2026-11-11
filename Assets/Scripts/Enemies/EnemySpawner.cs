using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private EnemySO[] enemySOArray;
    [SerializeField] private Transform[] spawnPointArray;
    [SerializeField] private float spawnTimerMAX = 1.5f;
    [SerializeField] private float spawnTimerFastestMAX = 0.4f;
    [SerializeField] private float minSpawnDistanceFromPlayer = 4f;

    private float spawnTimer;

    private void Update()
    {
        if (!LuckyDiceGameManager.Instance.IsGamePlaying()) return;

        spawnTimer -= Time.deltaTime;
        if (spawnTimer > 0f) return;

        Transform spawnPoint = spawnPointArray[Random.Range(0, spawnPointArray.Length)];

        //never spawn on top of the player. The timer is not reset, so another point is tried next frame
        if (Vector2.Distance(spawnPoint.position, Player.Instance.transform.position) < minSpawnDistanceFromPlayer) return;

        //Lerp blends between two values and stops at the second one, so the wait between spawns shrinks but never goes below the fastest value
        float difficulty = LuckyDiceGameManager.Instance.GetDifficulty();
        spawnTimer = Mathf.Lerp(spawnTimerMAX, spawnTimerFastestMAX, difficulty);

        EnemySO enemySO = enemySOArray[Random.Range(0, enemySOArray.Length)];
        Instantiate(enemySO.prefab, spawnPoint.position, Quaternion.identity);
    }
}
