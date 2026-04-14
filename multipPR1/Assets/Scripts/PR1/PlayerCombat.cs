using Unity.Netcode;
using UnityEngine;

public class PlayerCombat : NetworkBehaviour
{
    [SerializeField] private PlayerNetwork _playerNetwork; 
    [SerializeField] private int _damage = 10;             

    void Update()
    {

        if (!IsOwner) return;


        if (Input.GetKeyDown(KeyCode.Space))
        {
            FindTargetAndAttack();
        }
    }

    private void FindTargetAndAttack()
    {
 
        PlayerNetwork[] allPlayers = FindObjectsByType<PlayerNetwork>(FindObjectsSortMode.None);

        foreach (var player in allPlayers)
        {
 
            if (player != _playerNetwork && player.HP.Value > 0)
            {
                TryAttack(player);
                Debug.Log($"Цель '{player.Nickname.Value}'");
                break; 
            }
        }
    }

    public void TryAttack(PlayerNetwork target)
    {
        if (target == null) return;

        DealDamageServerRpc(target.NetworkObjectId, _damage);
    }


    [ServerRpc]
    private void DealDamageServerRpc(ulong targetObjectId, int damage)
    {
        if (!NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(targetObjectId, out NetworkObject targetObject))
            return;

        PlayerNetwork targetPlayer = targetObject.GetComponent<PlayerNetwork>();

        if (targetPlayer == null || targetPlayer == _playerNetwork)
            return;

        
        int nextHp = Mathf.Max(0, targetPlayer.HP.Value - damage);

        targetPlayer.HP.Value = nextHp;
    }
}