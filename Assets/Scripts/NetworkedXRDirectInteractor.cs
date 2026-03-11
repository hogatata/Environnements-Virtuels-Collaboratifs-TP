using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class NetworkedXRDirectInteractor : UnityEngine.XR.Interaction.Toolkit.Interactors.XRDirectInteractor
{
    // Cette méthode est appelée automatiquement juste avant de saisir un objet
    protected override void OnSelectEntering(SelectEnterEventArgs args)
    {
        // On déplace le point d'attache du curseur sur la position exacte de l'objet saisi
        // Cela empêche l'objet de se téléporter au centre du curseur (le "snap")
        attachTransform.position = args.interactableObject.transform.position;
        attachTransform.rotation = args.interactableObject.transform.rotation;
        
        // On appelle le comportement normal du XRDirectInteractor
        base.OnSelectEntering(args);
    }
}