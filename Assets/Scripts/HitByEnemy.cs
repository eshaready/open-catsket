using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HitByEnemy : MonoBehaviour
{
    bool alive = true;
    SpriteRenderer sr;
    // Start is called before the first frame update
    void Start()
    {
        sr = transform.GetChild(0).GetComponent<SpriteRenderer>();
        EventBus.Subscribe<AliveEvent>(FlipAlive);
        EventBus.Subscribe<DeadEvent>(FlipDead);
        EventBus.Subscribe<FadedToBlackEvent>(DoneAndReset);
        if (sr == null)
        {
            Debug.Log("Opacity cannot change without a sprite renderer");
        }
    }

    void FlipAlive(AliveEvent e)
    {
        alive = true;
    }

    void FlipDead(DeadEvent e)
    {
        alive = false;
    }

    void DoneAndReset(FadedToBlackEvent e)
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.CompareTag("Enemy"))
        {
            TakeDamage();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.CompareTag("Enemy"))
        {
            TakeDamage();
        }
    }

    void TakeDamage()
    {
        EventBus.Publish<TrueDeadEvent>(new TrueDeadEvent());
        StartCoroutine(DamageAnimation());
    }

    public void DieForReal()
    {
        StartCoroutine(DieQuickly());
    }

    IEnumerator DamageAnimation()
    {
        
        sr.color = Color.red;
        BasicMovement bm = transform.gameObject.GetComponent<BasicMovement>();
        bm.enabled = false;
        
        Rigidbody rb = transform.gameObject.GetComponent<Rigidbody>();
        rb.velocity = Vector3.zero;
        //Debug.LogError(bm); <-- guys don't use logerror
        yield return new WaitForSeconds(0.7f);
        if (alive)
        {
            EventBus.Publish<DieAndResetEvent>(new DieAndResetEvent());
            //SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    IEnumerator DieQuickly()
    {
        sr.color = Color.red;
        yield return new WaitForSeconds(0.3f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
