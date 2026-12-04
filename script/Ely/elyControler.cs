using UnityEngine;

public class elyControler : MonoBehaviour
{
    [Header("TransFormDelay")]
    [SerializeField] float transFormDelay = 1f;
    bool isTransforming = false;
   
    [Header("Transformations form")]
    [SerializeField] GameObject ely;
    [SerializeField] GameObject bat;
    
    [Header("speed Setting")]
    [SerializeField] float jumpForce = 5f;
    [SerializeField] float flySpeed = 3f;
    [SerializeField] float flyUp = 3f;
    [SerializeField] float speed = 3f;
    [SerializeField]float rotateSpeed = 12f;
   
    [Header("effects")]
    [SerializeField] ParticleSystem particle;
    [Header("Sounds")]

    [SerializeField] AudioSource batsTrasFormSound;
    [SerializeField] AudioSource elyTrasFormSound;
    
    [Header("Tutorial")]
    [SerializeField] GameObject tuto;

    bool isGround = false;

    bool isEly = true;

    bool isBat = false;

    Rigidbody rb;
    Animator anim;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        anim = GetComponentInChildren<Animator>();
        
        tuto.SetActive(false);
        bat.SetActive(false);
    }
    void Update()
    {
        if(!isTransforming && Input.GetKeyDown(KeyCode.T))
        {
            StartCoroutine(TransformRoutine(toBat: false));
        }
        if(!isTransforming && Input.GetKeyDown(KeyCode.R))
        {
            StartCoroutine(TransformRoutine(toBat: true));
        }
   
    }
    void FixedUpdate()
    {
        ElyMove();
        BatMove();
        
    }
    System.Collections.IEnumerator TransformRoutine(bool toBat)
    {
        isTransforming = true;

        if (toBat)
        {
            if(batsTrasFormSound != null) batsTrasFormSound.Play();
        }
        else
        {
            if(elyTrasFormSound != null) elyTrasFormSound.Play();
        }
        if(particle != null) particle.Play();

        yield return new WaitForSeconds(transFormDelay);

        if (toBat)
        {
            if(ely != null) ely.SetActive(false);
            if(bat != null) bat.SetActive(true);
            isBat = true;
            isEly = false;
            tuto.SetActive(true);
        }
        else
        {
            if(ely != null) ely.SetActive(true);
            if(bat != null) bat.SetActive(false);
            isBat = false;
            isEly = true;
            tuto.SetActive(false);
        }
        isTransforming = false;
 
 
    }


    void ElyMove()
    {
        if (isEly)
        {
            if(ely != null)
            {
               bat.SetActive(false);
            }
         
              float vertical = Input.GetAxisRaw("Vertical") ;
              float horizontal = Input.GetAxisRaw("Horizontal");

              Vector3 moveDir = new Vector3(horizontal,0f,vertical).normalized;

              float vx = horizontal * speed;
              float vy = rb.linearVelocity.y;
              float vz = vertical * speed;


              rb.linearVelocity = new Vector3(vx,vy,vz);

              if(Input.GetKeyDown(KeyCode.Space) && isGround)
              {
                  rb.AddForce(rb.linearVelocity.x,jumpForce,rb.linearVelocity.z);
              }
             
              bool isRunning = moveDir.sqrMagnitude > 0.001f;

             if(isRunning)
             {
                Quaternion targetRot = Quaternion.LookRotation(moveDir);
                transform.rotation = Quaternion.RotateTowards(transform.rotation,targetRot,rotateSpeed * Time.deltaTime);
             }
         
        
            if(anim != null)
            {
               anim.SetBool("isWalk",isRunning);
            }
  
        }
        
    }
      
    void BatMove()
    {
        if (isBat)
        {
            if(bat != null)
            {
               ely.SetActive(false);
            }

           float vertical = Input.GetAxisRaw("Vertical") ;
           float horizontal = Input.GetAxisRaw("Horizontal");

           Vector3 moveDir = new Vector3(horizontal,0f,vertical).normalized;
 
           float vx = horizontal * flySpeed;
           float vy = rb.linearVelocity.y;
           float vz = vertical * flySpeed;

            if (Input.GetKey(KeyCode.E))
            {
               vy = flyUp;
            }
             if (Input.GetKey(KeyCode.Q))
            {
                vy = -flyUp;
            }

            rb.linearVelocity = new Vector3(vx,vy,vz);

            bool isfly = moveDir.sqrMagnitude > 0.001f;
 
           if(isfly)
           {
               Quaternion targetRot = Quaternion.LookRotation(moveDir);
               Quaternion smoothRot = Quaternion.Slerp(rb.rotation,targetRot,rotateSpeed * Time.fixedDeltaTime);
               rb.MoveRotation(smoothRot);
           }
            if(anim != null)
            {
               anim.SetBool("isFly",isfly);
            }
            else
            {
                Debug.Log("Error");
            }
        }
        

    }
    void OnCollisionStay(Collision collision)
    {
        if (collision.collider.CompareTag("Ground"))
        {
            isGround = true;
        }
    }
    void OnCollisionExit(Collision collision)
    {
        if (collision.collider.CompareTag("Ground"))
        {
            isGround = false;
        }
    }


}
