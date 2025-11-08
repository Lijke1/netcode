using Unity.Netcode;
using UnityEngine;

public class MobAI : NetworkBehaviour
{
    public float moveSpeed = 3f;
    public float stopDistance = 2f;

    private Transform targetPlayer;

    private void Update()
    {
        if (!IsServer) return; // ruch tylko na serwerze

        if (targetPlayer == null)
        {
            targetPlayer = GetClosestPlayer();
            if (targetPlayer == null) return;
        }

        Vector3 direction = targetPlayer.position - transform.position;
        direction.y = 0f;

        if (direction.magnitude > stopDistance)
        {
            transform.position += direction.normalized * moveSpeed * Time.deltaTime;
        }
    }

    // ✅ Nowe NGO API — szukanie najbliższego gracza
    private Transform GetClosestPlayer()
    {
        float minDistance = Mathf.Infinity;
        Transform closest = null;

        foreach (var client in NetworkManager.Singleton.ConnectedClientsList)
        {
            var playerObj = client.PlayerObject;
            if (playerObj == null) continue;

            float dist = Vector3.Distance(transform.position, playerObj.transform.position);

            if (dist < minDistance)
            {
                minDistance = dist;
                closest = playerObj.transform;
            }
        }

        return closest;
    }
}