using UnityEngine;

public class WorkerSpawner : MonoBehaviour
{
    [Header("設定項目")]
    public GameObject workerPrefab;
    public Transform spawnPoint;

    public void TrySpawnRandomWorker()
    {
        if (workerPrefab == null || spawnPoint == null)
        {
            Debug.LogWarning("インスペクターの枠が空っぽです！設定してください。");
            return;
        }

        Instantiate(workerPrefab, spawnPoint.position, Quaternion.identity);
        Debug.Log("職人が現場に到着しました！");
    }
}