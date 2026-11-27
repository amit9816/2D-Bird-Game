using UnityEngine.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
public class Player : MonoBehaviour
{
    public float flapforce =6f;
    public Rigidbody2D rb ;
    private bool isDead = false;
    public Animator animator;
    public AudioSource audioSource;
    public AudioClip flapSound;
    public AudioClip hitSound;
    void Start()
    {
        rb= GetComponent<Rigidbody2D>();
    }
    void Update()
    {
        if(isDead)
        {
            return;
        }
        if(Keyboard.current.spaceKey.wasPressedThisFrame || Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            Flap();
        }
    }
    void Flap()
    {
        rb.linearVelocity= new Vector2(rb.linearVelocity.x,flapforce);
        audioSource.PlayOneShot(flapSound);
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Bembo") || collision.gameObject.CompareTag("Ground"))
        {
            Die();
        }
    }
    void Die()
    {
        if(isDead)
        return;
        isDead = true;
        animator.SetTrigger("Fall");
        StartCoroutine(DestroyAfterFall());
        audioSource.PlayOneShot(hitSound);
        // Debug.Log("player Dead");
        

    }
    IEnumerator DestroyAfterFall()
    {
        yield return new WaitForSecondsRealtime(0.6f);
        Destroy(gameObject);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

    }

}
