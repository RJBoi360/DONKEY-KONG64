using NUnit.Framework.Interfaces;
using Unity.VisualScripting;
using UnityEngine;

public class Player: MonoBehaviour
{

    private SpriteRenderer sr;
    public Sprite[] runSprites;
    public Sprite climbSprite;
    public Sprite dead;
    public Sprite win;
    private int spriteIndex;


    private Rigidbody2D rb;
    private Vector2 direction;
    private new Collider2D collider;
    private Collider2D[] results;
    public float movespeed = 1f;
    public float jump = 1f;
    private bool climbing;

    private bool grounded; 
    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        collider = GetComponent<Collider2D>();
        results = new Collider2D[4];
    }

    private void OnEnable()
    {
        InvokeRepeating(nameof(AnimateSprite), 1f / 8f, 1f / 8f);
    }

    private void OnDisable()
    {
        CancelInvoke();
    }


    private void CheckCollision()
    {

        grounded = false;
        climbing = false;

        Vector2 size = collider.bounds.size;
        size.y += 0.1f;
        size.x /= 2f;
        int amount = Physics2D.OverlapBoxNonAlloc(transform.position, size, 0f, results);
        for(int i = 0; i < amount; i++)
        {
            GameObject hit = results[i].gameObject;

            if(hit.layer == LayerMask.NameToLayer("Ground"))
            {
                grounded = hit.transform.position.y < transform.position.y;    
                Physics2D.IgnoreCollision(collider, results[i], !grounded);
            } else if(hit.layer == LayerMask.NameToLayer("Ladder"))
            {
                climbing = true;
            } 
            

            
        }

          
    }


    private void Update()
    {

        CheckCollision();

        if (climbing)
        {
            direction.y = Input.GetAxis("Vertical") * movespeed;
        }
        else if (grounded && Input.GetButtonDown("Jump"))
        {
            direction = Vector2.up * jump;

        }else
        {
            direction += Physics2D.gravity * Time.deltaTime;
        }



        direction.x = Input.GetAxis("Horizontal") * movespeed;

        if (grounded)
        {
            direction.y = Mathf.Max(direction.y, -1f);
            Debug.Log("grounded");
        }
        else
        {
            Debug.Log("not grounded");
        }

        if(direction.x > 0f)
        {
            transform.eulerAngles = Vector3.zero;

        }else if (direction.x < 0f)
        {
            transform.eulerAngles = new Vector3(0f, 180f, 0f);
        }

    }

    private void FixedUpdate()
    {
        rb.MovePosition(rb.position + direction * Time.fixedDeltaTime);
    }

    private void AnimateSprite()
    {
        if (climbing)
        {
            sr.sprite = climbSprite;
        }else if (direction.x != 0f)
        {
            spriteIndex++;      

            if(spriteIndex >= runSprites.Length)
            {
                spriteIndex = 0;
            }
            sr.sprite = runSprites[spriteIndex];
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("goal"))
        {
            enabled = false;
            sr.sprite = win;
            GameObject.Find("DonkeyKong_0").GetComponent<Collider2D>().enabled = false;
            FindObjectOfType<GameManager>().LevelComplete();
            GetComponent<Spawner>().stopSpawner();

        }
        else if(collision.gameObject.CompareTag("obstical"))
        {
            enabled = false; 
            FindObjectOfType<GameManager>().LevelFailed();
            sr.sprite = dead;
            GetComponent<Collider2D>().enabled = false;
        }
    }
}
