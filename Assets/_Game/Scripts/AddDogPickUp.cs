using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class AddDogPickUp : MonoBehaviour
{
  
    [SerializeField] private GameObject sc;
    private ShopObject1 so;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Start()
    {
        so = gameObject.GetComponent<ShopObject1>();
    }
    public void AddDogPickUpAblity() 
    {
        if (so.isBoght)
        {
            sc.AddComponent<XRGrabInteractable>();
            Destroy(gameObject);
        }
           
    }
}
