using UnityEngine;


public class AddDogPickUp : MonoBehaviour
{
  
    [SerializeField] private MonoBehaviour sc;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Start()
    {
    //    sc.enabled = false;
    }
    public void AddDogPickUpAblity() 
    {
        sc.enabled = true;
        Destroy(gameObject);
    }
}
