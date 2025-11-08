using Unity.Netcode;
using UnityEngine;

public class MobSpawner : NetworkBehaviour
{
    public GameObject mobPrefab;
    public float spawnInterval = 3f;
    public int maxMobs = 10;

    private float timer;

    void Update()
    {
        if (!IsServer) return;

        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;
            TrySpawnMob();
        }
    }

    void TrySpawnMob()
    {
        int currentMobs = GameObject.FindGameObjectsWithTag("Mob").Length;
        if (currentMobs >= maxMobs) return;

        Vector3 pos = transform.position + new Vector3(
            Random.Range(-5, 5),
            4,
            Random.Range(-5, 5)
        );

        SpawnMobServerRpc(pos);
    }

    [ServerRpc(RequireOwnership = false)]
    void SpawnMobServerRpc(Vector3 pos)
    {
        GameObject mob = Instantiate(mobPrefab, pos, Quaternion.identity);
        mob.GetComponent<NetworkObject>().Spawn();
    }
}