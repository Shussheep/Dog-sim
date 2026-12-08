using UnityEngine;


public class AddDogPickUp : MonoBehaviour
{
  
    [SerializeField] private MonoBehaviour sc;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
   

    public void AddDogPickUpAblity() 
    {
        sc.enabled = true;
        Destroy(gameObject);
    }
}
