using Unity.Netcode;
using UnityEngine;
using TMPro;
using System.Collections;

public class PlayerLocalUI : NetworkBehaviour
{
    [SerializeField] private GameObject _localCanvas; 
    [SerializeField] private TMP_Text _ammoText;      
    [SerializeField] private TMP_Text _respawnText;   

    private PlayerShooting _shooting;
    private PlayerNetwork _network;

    public override void OnNetworkSpawn()
    {
      
        if (!IsOwner)
        {
            _localCanvas.SetActive(false);
            enabled = false;
            return;
        }

        _shooting = GetComponent<PlayerShooting>();
        _network = GetComponent<PlayerNetwork>();

        _shooting.CurrentAmmo.OnValueChanged += OnAmmoChanged;
        _network.IsAlive.OnValueChanged += OnAliveChanged;

        OnAmmoChanged(0, _shooting.CurrentAmmo.Value);
    }

    public override void OnNetworkDespawn()
    {
        if (!IsOwner) return;
        _shooting.CurrentAmmo.OnValueChanged -= OnAmmoChanged;
        _network.IsAlive.OnValueChanged -= OnAliveChanged;
    }

    private void OnAmmoChanged(int prev, int next)
    {
        if (_ammoText != null)
        {
            _ammoText.text = $"Патроны: {next}";
        }
    }


    private void OnAliveChanged(bool prev, bool next)
    {
        if (!next) 
        {
            _respawnText.gameObject.SetActive(true);
            StartCoroutine(RespawnTimerRoutine()); 
        }
        else 
        {
            _respawnText.gameObject.SetActive(false);
            StopAllCoroutines();
        }
    }

    private IEnumerator RespawnTimerRoutine()
    {
        int timer = 3; 
        while (timer > 0)
        {
            _respawnText.text = $"Возрождение через: {timer}...";
            yield return new WaitForSeconds(1f);
            timer--;
        }
    }
}