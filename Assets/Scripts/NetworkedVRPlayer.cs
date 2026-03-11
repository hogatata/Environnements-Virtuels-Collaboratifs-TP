using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem; 

public class NetworkedVRPlayer : NetworkBehaviour
{
    [Header("Caméra VR")]
    public Camera vrCamera; // Glissez votre VRCAM ici
    public AudioListener localAudioListener; // Glissez votre VRCAM ici aussi (pour le son)

    [Header("Spawning")]
    public GameObject ObjectToCreate; 
    public Transform spawnPoint; 
    
    [Header("VR Input")]
    public InputActionProperty spawnButton; 

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();

        // 1. Si c'est MON casque VR sur ma tête
        if (IsSpawned && HasAuthority) 
        {
            // Je cherche la "Main Camera" de la scène et je l'éteins
            GameObject mainCam = GameObject.Find("Main Camera");
            if (mainCam != null) mainCam.SetActive(false);

            // J'allume MA propre caméra (VRCAM)
            if (vrCamera != null) vrCamera.gameObject.SetActive(true);
            if (localAudioListener != null) localAudioListener.enabled = true;
        }
        // 2. Si c'est le casque d'un autre joueur (ou vu depuis le PC)
        else 
        {
            // J'éteins sa VRCAM pour qu'elle ne vole pas l'écran
            if (vrCamera != null) vrCamera.gameObject.SetActive(false);
            if (localAudioListener != null) localAudioListener.enabled = false;
        }
    }

    private void Update()
    {
        if (!IsSpawned || !HasAuthority) return;

        // 1. Si on appuie sur le bouton de la manette VR
        if (spawnButton.action != null && spawnButton.action.WasPressedThisFrame())
        {
            SpawnSharedCube();
        }
        
        // 2. Touche P (pour tester au clavier)
        if (Keyboard.current != null && Keyboard.current.pKey.wasPressedThisFrame)
        {
            SpawnSharedCube();
        }
    }

    private void SpawnSharedCube()
    {
        if (ObjectToCreate != null)
        {
            Vector3 position = spawnPoint != null ? spawnPoint.position : vrCamera.transform.position + vrCamera.transform.forward * 1.0f;
            
            var myNewCube = Instantiate(ObjectToCreate, position, Quaternion.identity);
            var myNetworkedNewCube = myNewCube.GetComponent<NetworkObject>();
            
            myNetworkedNewCube.Spawn(); 
        }
    }
}