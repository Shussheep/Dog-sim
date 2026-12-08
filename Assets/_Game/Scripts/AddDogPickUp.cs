using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class AddDogPickUp : MonoBehaviour
{
  
    [SerializeField] private GameObject sc;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

  
    public void AddDogPickUpAblity() 
    {
      
        sc.AddComponent<XRGrabInteractable>();
        Destroy(gameObject);
    }
}
