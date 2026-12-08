using UnityEngine;

public class DogItem : MonoBehaviour
{
    public Pet pet;
    private float tolarance = 0.97f;
    [SerializeField] public bool isActive = false;
    private float time = 0;
    private ShopObject so;
   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pet = FindAnyObjectByType<Pet>();
        so = gameObject.GetComponent<ShopObject>();
    }

    // Update is called once per frame
    void Update()
    {
        if (isActive)
        {
            time += Time.deltaTime;
            Vector3 lookAtDir = gameObject.transform.position - pet.gameObject.transform.position;
            if (Mathf.Abs(Quaternion.Dot(pet.gameObject.transform.rotation, Quaternion.LookRotation(lookAtDir))) > tolarance)
            {
                Debug.Log("found " + tolarance);
                pet.HanddleVission(gameObject);
            }
            if (time > 20) 
            {
                time = 0;
                pet.alert();
            }
        }

        
    

    }
    public void setActive(bool t) 
    {
        if (so.isBoght) 
        {
            isActive = t;
            pet.alert();
        }
       
    }
}
