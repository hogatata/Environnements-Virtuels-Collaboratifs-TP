using System;
using System.Threading.Tasks;
using Unity.Netcode;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Multiplayer;
using UnityEngine;

public class VRConnectionManager : MonoBehaviour
{
    [Header("Paramètres de connexion VR")]
    public string profileName = "JoueurVR"; 
    public string sessionName = "MaPartie"; 
    private int _maxPlayers = 10;

    [Header("Interface")]
    public GameObject cubeDeConnexion; // NOUVEAU : La référence au cube à cacher

    private async void Awake()
    {
        await UnityServices.InitializeAsync();
    }

    public void TriggerJoinWorld()
    {
        Debug.Log("Tentative de connexion au monde partagé...");
        _ = JoinSharedWorldAsync();
    }

    private async Task JoinSharedWorldAsync()
    {
        try
        {
            if (!AuthenticationService.Instance.IsSignedIn)
            {
                AuthenticationService.Instance.SwitchProfile(profileName);
                await AuthenticationService.Instance.SignInAnonymouslyAsync();
            }

            var options = new SessionOptions() {
                Name = sessionName,
                MaxPlayers = _maxPlayers
            }.WithDistributedAuthorityNetwork();

            await MultiplayerService.Instance.CreateOrJoinSessionAsync(sessionName, options);
            Debug.Log("Casque VR connecté à la session !");

            // NOUVEAU : On fait disparaître le cube une fois connecté !
            if (cubeDeConnexion != null)
            {
                cubeDeConnexion.SetActive(false);
            }
        }
        catch (Exception e)
        {
            Debug.LogException(e);
        }
    }
}