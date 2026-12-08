using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class ShopObject1 : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private Rigidbody rb;
    public bool isBoght = false;
    [SerializeField]private ParentShop shop;
    [SerializeField] private int cost = 1;
    private XRGrabInteractable g;



    void Start()
    {
        rb = GetComponent<Rigidbody>();
        shop = FindAnyObjectByType<ParentShop>();
        g = GetComponent<XRGrabInteractable>();

        LockBody(true);
    }

    // Update is called once per frame
    void Update()
    {
        if (!isBoght)
        {
            if (shop.money > cost)
            {
                g.enabled = true;
            }
            else
            {
                g.enabled = false;
            }
        }
       
    }
    void LockBody(bool should) 
    {
        if (should)
            rb.constraints = RigidbodyConstraints.FreezeAll;
        else
            rb.constraints = RigidbodyConstraints.None;
    }

     void Purches() 
    {
        LockBody(false);
        GameObject next = Instantiate(this.gameObject, transform.position, transform.rotation, null);
        Rigidbody nextRb = next.GetComponent<Rigidbody>();

        nextRb.isKinematic = true;
        nextRb.useGravity = true;

        isBoght = true;
    }

    public void Purches(bool forceBuy)
    {
        if(!isBoght)
        if (forceBuy || shop.canBuy(cost))
        {
            Purches();
        }
        else 
        {
        
        }
    }
}
