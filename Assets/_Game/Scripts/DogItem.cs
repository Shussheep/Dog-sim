using UnityEngine;

public class DogItem : MonoBehaviour
{
    public Pet pet;
    private float tolarance = 0.97f;
    [SerializeField] private bool isActive = false;
   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pet = FindAnyObjectByType<Pet>();
    }

    // Update is called once per frame
    void Update()
    {
        if (isActive)
        {
            Vector3 lookAtDir = gameObject.transform.position - pet.gameObject.transform.position;
            if (Mathf.Abs(Quaternion.Dot(pet.gameObject.transform.rotation, Quaternion.LookRotation(lookAtDir))) > tolarance)
            {
                Debug.Log("found " + tolarance);
                pet.HanddleVission(gameObject);
            }
        }

        
    

    }
    public void setActive(bool t) 
    {
        isActive = t;
    }
}
