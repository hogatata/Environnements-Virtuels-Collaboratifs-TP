using Unity.Netcode;
using UnityEngine;

[RequireComponent(typeof(MeshRenderer))]
public class NetworkedXRGrabInteractable : NetworkBehaviour
{
    private MeshRenderer _meshRenderer;
    private Color _defaultColor;

    private void Awake()
    {
        _meshRenderer = GetComponent<MeshRenderer>();
        _defaultColor = _meshRenderer.material.color;
    }

    // ==========================================
    // MÉTHODES LOCALES (Liées aux événements XR)
    // ==========================================

    public void LocalShowCatchable() 
    {
        ShowCatchableRpc();
    }

    public void LocalHideCatchable() 
    {
        HideCatchableRpc();
    }

    // QUAND LE JOUEUR ATTRAPE LE CUBE
    public void LocalCatch() 
    {
        // Si on n'est pas le propriétaire, on demande les droits au Serveur !
        if (!IsOwner)
        {
            RequestOwnershipServerRpc(NetworkManager.Singleton.LocalClientId);
        }
        
        ShowCaughtRpc();
    }

    public void LocalRelease() 
    {
        ShowReleasedRpc();
    }

    // ==========================================
    // APPELS RÉSEAU (RPC)
    // ==========================================

    // NOUVEAU : Le ServerRpc permet au Client de demander l'autorisation au Serveur
    // "RequireOwnership = false" signifie que n'importe qui a le droit de faire cette demande
    [ServerRpc(RequireOwnership = false)]
    public void RequestOwnershipServerRpc(ulong newOwnerClientId)
    {
        // C'est le Serveur qui exécute cette ligne et qui donne officiellement les clés au joueur VR
        NetworkObject.ChangeOwnership(newOwnerClientId);
    }

    [Rpc(SendTo.Everyone)]
    public void ShowCatchableRpc()
    {
        _meshRenderer.material.color = Color.cyan;
    }

    [Rpc(SendTo.Everyone)]
    public void HideCatchableRpc()
    {
        _meshRenderer.material.color = _defaultColor;
    }

    [Rpc(SendTo.Everyone)]
    public void ShowCaughtRpc()
    {
        _meshRenderer.material.color = Color.yellow;
    }

    [Rpc(SendTo.Everyone)]
    public void ShowReleasedRpc()
    {
        _meshRenderer.material.color = _defaultColor;
    }
}