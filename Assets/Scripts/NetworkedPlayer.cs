using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem; 

public class NetworkedPlayer : NetworkBehaviour
{
    [Header("Caméra PC")]
    public Camera pcCamera; // NOUVEAU : La PCCAM intégrée à votre Prefab

    [Header("Spawning")]
    public GameObject ObjectToCreate;

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();

        // 1. Si c'est MON joueur PC sur mon écran
        if (IsSpawned && HasAuthority) 
        {
            // Je cherche la "Main Camera" de la scène (celle qui voit de haut) et je l'éteins
            GameObject mainCam = GameObject.Find("Main Camera");
            if (mainCam != null) mainCam.SetActive(false);

            // J'allume MA propre caméra (PCCAM)
            if (pcCamera != null) pcCamera.gameObject.SetActive(true);
        }
        // 2. Si c'est le joueur PC vu depuis la VR (ou un autre joueur)
        else
        {
            // J'éteins sa PCCAM pour qu'elle ne vole pas mon écran
            if (pcCamera != null) pcCamera.gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        if (!IsSpawned || !HasAuthority) return;
        
        // --- GESTION DU SPAWN (Touche P) ---
        if (Keyboard.current != null && Keyboard.current.pKey.wasPressedThisFrame)
        {
            if (ObjectToCreate != null)
            {
                var myNewCube = Instantiate(ObjectToCreate);
                var myNetworkedNewCube = myNewCube.GetComponent<NetworkObject>();
                
                Vector3 newPosition = new Vector3(transform.position.x, transform.position.y + 1.0f, transform.position.z + 1.5f);
                myNewCube.transform.position = newPosition;
                myNetworkedNewCube.Spawn(); 
            }
        }

        // --- GESTION DES DÉPLACEMENTS ---
        float xInput = 0f;
        float zInput = 0f;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) zInput += 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) zInput -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) xInput += 1f;
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) xInput -= 1f;
        }

        transform.Rotate(0, xInput * Time.deltaTime * 150.0f, 0);
        transform.Translate(0, 0, zInput * Time.deltaTime * 3.0f);
    }
}