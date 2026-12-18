using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMove : MonoBehaviour
{
    Rigidbody2D rb2d;
    Vector2 inp;
    public float speed = 10;
    public float drunkmags = 0.5f;
    public float drunkmov = 0.5f;
    public bool isDrunk = true;

    public AudioClip walkClip;
    public float walkVol = 0.5f;

    public AudioSource aS;
    Animator animator;
    float res;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    { 
        rb2d = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        inp = new();
        aS.clip = walkClip;
        aS.volume = walkVol;
        aS.transform.position = Camera.main.transform.position;
        StartCoroutine(Drunk());
    }

    // Update is called once per frame
    void Update()
    {
    }

    void OnMove(InputValue value)
    {
        rb2d.linearVelocity = value.Get<Vector2>()*(isDrunk? (speed - Random.Range(0, drunkmov)) : speed);
        if(rb2d.linearVelocityY < 0)
            animator.SetBool("Walk", true);
        else  if(rb2d.linearVelocityY > 0)
            animator.SetBool("Back", true);

        Coroutine w = StartCoroutine(walksfx());

        if(rb2d.linearVelocityY == 0)
        {
             animator.SetBool("Walk", false);
             animator.SetBool("Back", false);
        }
        StopCoroutine(w);
    }

    IEnumerator Drunk()
    {
         while(isDrunk)
        {
            res = Random.Range(-drunkmags, drunkmags);
            inp.x = rb2d.linearVelocityX + res;
            inp.y = rb2d.linearVelocityY;
            rb2d.linearVelocity = inp;
            animator.SetTrigger("Drunk");
            yield return new WaitForSecondsRealtime(0.2f);
        }
    }

    IEnumerator walksfx()
    {
        while(true){
            aS.Play();
            yield return new WaitForSecondsRealtime(0.1f);
            aS.Stop();
        }
    }
}
