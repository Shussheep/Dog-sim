using UnityEngine;
using System.Collections;

public class Pet : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private string state = "wander";
    Rigidbody rb;
    public float rotationSpeed = 0.9f;
    public float speed = 100;
    float timecount = 0;
    Quaternion direction;
    GameObject target;
    private Animator anim;
    private AudioSource ad;
    private CharacterLookController look;
    [SerializeField] private GameObject defaultLook;
    [SerializeField] private ParentShop shop;
    [SerializeField] private Camera cam;
    private int searches = 0;
    void Start()
    {
        //   Vector3 direction = new Vector3(0, Random.Range(0, 360), 0);
        direction = Quaternion.Euler(new Vector3(0, Random.Range(0, 360), 0));
        rb = GetComponent<Rigidbody>();
        anim = GetComponent<Animator>();
        ad = GetComponent<AudioSource>();
        look = GetComponent<CharacterLookController>();
        shop = FindAnyObjectByType<ParentShop>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (state == "idle")
        {
            look.aimTarget = cam.transform;
        }
        if (state == "wander")
        {
            if (timecount > 2)
            {
                direction = Quaternion.Euler(new Vector3(0, Random.Range(0, 360), 0));
                timecount = 0;
                searches += 1;
                if (searches > 10)
                {
                    state = "idle";
                    searches = 0;
                    return;
                }
                ad.Play();
            }



            rb.MoveRotation(Quaternion.Lerp(transform.rotation, direction, timecount));
            timecount += rotationSpeed * Time.deltaTime;
        }
        if (state == "chase")
        {
            look.aimTarget = target.transform;
            anim.SetBool("Running", true);
            direction = Quaternion.LookRotation(target.transform.position - transform.position);

            rb.MoveRotation(Quaternion.Lerp(transform.rotation, direction, timecount));
            // rb.linearVelocity = transform.forward * speed;
            rb.AddForce(transform.forward * speed * GetSpeedMult(), ForceMode.Force);
            timecount += rotationSpeed * Time.deltaTime;
            Debug.Log(transform.forward);
        }  
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.GetComponent<DogItem>() != null && collision.gameObject.GetComponent<DogItem>().isActive)
        {
            anim.SetBool("Running", false);
            anim.SetTrigger("EatTreat");
            look.aimTarget = defaultLook.transform;
            Destroy(collision.gameObject, 0.83f);
            shop.addMoney(2);
            state = "wander";
        }
    }

    private float GetSpeedMult()
    {
        float ret = Vector3.Distance(transform.position,target.transform.position);
        if (ret > 10)
        {
            ret = 2;
        }
        else 
        {
            ret /= 5;
            ret += 1;
        }
        return ret ;
    }

    public void HanddleVission(GameObject other)
    {
        if (target == null) 
        {
            state = "chase";
            target = other;
            timecount = 0;
            Debug.Log("found a toy of " + other.gameObject.name);
        }
            
        
    }

    public void alert() 
    {
        if(state != "chase")
        state = "wander";
    }
}
