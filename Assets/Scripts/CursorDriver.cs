using UnityEngine;
using Unity.Netcode;
using UnityEngine.InputSystem; // Requis pour éviter l'erreur rouge !

public class CursorDriver : NetworkBehaviour {

   private bool active;
   private Camera theCamera;

   public override void OnNetworkSpawn() {
       base.OnNetworkSpawn();
       
       if (HasAuthority && IsSpawned) {
           // Si c'est notre curseur, on attrape la caméra
           theCamera = GameObject.FindFirstObjectByType<Camera>();    
           active = false;
       }
       else 
       {
           // ==========================================
           // FIX GHOSTING MULTIJOUEUR (Vu précédemment)
           // ==========================================
           // Si c'est le curseur d'un autre joueur, on désactive son clic
           var xrController = GetComponent<UnityEngine.XR.Interaction.Toolkit.XRBaseController>();
           if (xrController != null) xrController.enabled = false;
           
           // Et on le rend invisible
           var mesh = GetComponent<MeshRenderer>();
           if (mesh != null) mesh.enabled = false;
       }
   }

   void Update() {
       if (HasAuthority && IsSpawned) {
           
           // 1. Détection de la touche Alt gauche
           if (Keyboard.current != null) {
               if (Keyboard.current.leftAltKey.wasPressedThisFrame) active = true;
               if (Keyboard.current.leftAltKey.wasReleasedThisFrame) active = false;
           }

           // 2. Déplacement calqué sur l'écran (Logique mathématique du prof)
           if (Mouse.current != null && active) {
               
               Vector2 mousePos = Mouse.current.position.ReadValue();
               
               // La molette dans le nouveau système renvoie de grandes valeurs (souvent +/- 120)
               // On divise par 1200 pour avoir une vitesse équivalente au /10 du prof
               float deltaZ = Mouse.current.scroll.ReadValue().y / 1200.0f; 
               transform.Translate(0, 0, deltaZ);
               
               // La magie de votre prof : on projette la position 2D de la souris en 3D
               Vector3 point = theCamera.ScreenToWorldPoint(new Vector3(mousePos.x, mousePos.y, transform.localPosition.z));
               transform.position = point;
           }              
       }
   }
}