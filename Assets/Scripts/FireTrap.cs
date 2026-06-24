using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FireTrap : MonoBehaviour
{
    [Header("Firetrap Timers")]
    [SerializeField] private float activationDelay;
    [SerializeField] private float activeTime;
    private Animator anim;
    private SpriteRenderer spriteRend;

    private bool triggered;
    private bool active;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        spriteRend = GetComponent<SpriteRenderer>();

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.name == "Player")
        {
            if (!triggered)
                StartCoroutine(ActivateFiretrap());

            if (collision.gameObject.CompareTag("Trap"))
            {
                

            }





        }
    }

   
    private IEnumerator ActivateFiretrap()
    {
        triggered = true;
        spriteRend.color = Color.red; // Turns sprite red when active
        // Wait for delay , actiavtion trap , turn on animation, return color back to normal

        yield return new WaitForSeconds(activationDelay);
        spriteRend.color = Color.white;

        anim.SetBool("activated", true);

        yield return new WaitForSeconds(activeTime);
        triggered = false;
        anim.SetBool("activated", false);


    }

   

    private void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

}


    