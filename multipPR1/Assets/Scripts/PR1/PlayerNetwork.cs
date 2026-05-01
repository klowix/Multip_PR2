using Unity.Collections;
using Unity.Netcode;
using UnityEngine;
using System.Collections;

public class PlayerNetwork : NetworkBehaviour
{
    public NetworkVariable<FixedString32Bytes> Nickname = new(default, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    public NetworkVariable<int> HP = new(100, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    public NetworkVariable<bool> IsAlive = new(true, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    [SerializeField] private GameObject _playerModel; 
    private PlayerShooting _playerShooting; 

    public override void OnNetworkSpawn()
    {
        HP.OnValueChanged += OnHpChanged;
        IsAlive.OnValueChanged += OnIsAliveChanged;
        _playerShooting = GetComponent<PlayerShooting>();

        if (IsOwner) SubmitNicknameServerRpc(ConnectionUI.PlayerNickname);
    }

    public override void OnNetworkDespawn()
    {
        HP.OnValueChanged -= OnHpChanged;
        IsAlive.OnValueChanged -= OnIsAliveChanged;
    }

    [Rpc(SendTo.Server, RequireOwnership = false)]
    private void SubmitNicknameServerRpc(string nickname)
    {
        string safeValue = string.IsNullOrWhiteSpace(nickname) ? $"Player_{OwnerClientId}" : nickname.Trim();
        Nickname.Value = safeValue;
    }

    private void OnHpChanged(int prev, int next)
    {
        if (!IsServer) return; 

        if (next <= 0 && IsAlive.Value)
        {
            IsAlive.Value = false;
            StartCoroutine(RespawnRoutine());
        }
    }

    private IEnumerator RespawnRoutine()
    {

        yield return new WaitForSeconds(3f);

        Transform[] spawnPoints = SpawnManager.Instance.Points;
        int idx = Random.Range(0, spawnPoints.Length);
        Vector3 newPos = spawnPoints[idx].position;

        TeleportClientRpc(newPos);

        HP.Value = 100;
       _playerShooting.Reload();
        IsAlive.Value = true;
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void TeleportClientRpc(Vector3 newPosition)
    {

        CharacterController cc = GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        transform.position = newPosition;

        if (cc != null) cc.enabled = true;
    }

    private void OnIsAliveChanged(bool prev, bool next)
    {
        if (_playerModel != null)
        {
            _playerModel.SetActive(next);
        }
    }
}