using Unity.Netcode;
using UnityEngine;

public class PlayerShooting : NetworkBehaviour
{
    [SerializeField] private GameObject _projectilePrefab;
    [SerializeField] private Transform _firePoint;
    [SerializeField] private float _cooldown = 0.5f;
    [SerializeField] private int _maxAmmo = 10;

    private float _lastShotTime;

    public NetworkVariable<int> CurrentAmmo = new NetworkVariable<int>();

    private PlayerNetwork _playerNetwork;

    public override void OnNetworkSpawn()
    {
        _playerNetwork = GetComponent<PlayerNetwork>();
        if (IsServer)
        {
            CurrentAmmo.Value = _maxAmmo;
        }
    }

    private void Update()
    {
        if (!IsOwner) return;

        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            ShootServerRpc();
        }
    }

    [Rpc(SendTo.Server)]
    private void ShootServerRpc(RpcParams rpcParams = default)
    {
        if (!_playerNetwork.IsAlive.Value) return;

        if (CurrentAmmo.Value <= 0) return;

        if (Time.time < _lastShotTime + _cooldown) return;

        _lastShotTime = Time.time;
        CurrentAmmo.Value--;

        GameObject projectileGo = Instantiate(_projectilePrefab, _firePoint.position, _firePoint.rotation);
        NetworkObject no = projectileGo.GetComponent<NetworkObject>();
        no.SpawnWithOwnership(rpcParams.Receive.SenderClientId); 
    }

    public void Reload()
    {
        if (IsServer)
        {
            CurrentAmmo.Value = _maxAmmo;
        }
    }
}