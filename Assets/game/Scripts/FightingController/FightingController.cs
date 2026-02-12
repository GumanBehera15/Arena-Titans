using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class FightingController : MonoBehaviour
{
    [Header("Player Movement")]
    public float movementSpeed = 1.0f;
    public float rotationSpeed = 10.0f;
    private CharacterController characterController;
    private Animator animator;

    [Header("Player Fight")]
    public float attackCooldown = 0.5f;
    public int attackDamages = 5;
    public string[] attackAnimations = { "Attack1Animation", "Attack2Animation", "Attack3Animation", "Attack4Animation" };
    public float dodgeDistance = 2f;
    public float attackRadius = 5f;
    public Transform[] opponents;
    private float lastAttackTime;

    [Header("Effects and Sound")]
    public ParticleSystem attack1Effect;
    public ParticleSystem attack2Effect;
    public ParticleSystem attack3Effect;
    public ParticleSystem attack4Effect;

    public AudioClip[] hitSounds;

    [Header("Health")]
    public int maxHealth = 100;
    public int currentHealth;
    public HealthBar healthBar;

    void Awake()
    {
        currentHealth = maxHealth;
        healthBar.GiveFullHealth(currentHealth);
        characterController = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        PerformMovement();
        PerformDodgeFront();

        if(Input.GetKeyDown(KeyCode.Alpha1))
        {
            PerformAttack(0);
        }

        else if(Input.GetKeyDown(KeyCode.Alpha2))
        {
            PerformAttack(1);
        }
        
        else if(Input.GetKeyDown(KeyCode.Alpha3))
        {
            PerformAttack(2);
        }

        else if(Input.GetKeyDown(KeyCode.Alpha4))
        {
            PerformAttack(3);
        }
    }

    void PerformMovement()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 movement = new Vector3(-vertical, 0f, horizontal); 

        if (movement != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(movement);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

            if (horizontal > 0)
            {
                animator.SetBool("Walking", true);
            }
            else if (horizontal < 0)
            {
                animator.SetBool("Walking", true);
            }
            else if (vertical != 0) 
            {
                animator.SetBool("Walking", true);
            }
        }
        else
        {
            animator.SetBool("Walking", false);
        }

        characterController.Move(movement * movementSpeed * Time.deltaTime);
    }

    void PerformAttack(int attackIndex)
    {
        if(Time.time - lastAttackTime > attackCooldown)
        {
            animator.Play(attackAnimations[attackIndex]);

            int damage = attackDamages;
            Debug.Log("Performed attack "+ (attackIndex + 1)+ " dealing " + damage + "damage");

            lastAttackTime = Time.time;

            // Loop through each opponent
            foreach(Transform opponent in opponents)
            {
                if(Vector3.Distance(transform.position, opponent.position) <= attackRadius)
                {
                    opponent.GetComponent<OpponentAI>().StartCoroutine(opponent.GetComponent<OpponentAI>().PlayHitDamageAnimation(attackDamages));
                }
            }
     
        }
        else
        {
            // If the player tries to perform an attack too quickly, inform them
            Debug.Log("Cannot perform attack yet. Cooldown time remaining");
        }
    }

    void PerformDodgeFront()
    {
        if(Input.GetKeyDown(KeyCode.E))
        {
            animator.Play("DodgeFrontAnimation"); 

            Vector3 dodgeDirection = transform.forward * dodgeDistance;

            characterController.Move(dodgeDirection);
        }
    }

    public IEnumerator PlayHitDamageAnimation(int takeDamage)
    {
        yield return new WaitForSeconds(0.5f);

        //play a random hit sound
        if (hitSounds != null && hitSounds.Length > 0) 
                {
                    int randomIndex = Random.Range(0, hitSounds.Length);
                    AudioSource.PlayClipAtPoint(hitSounds[randomIndex], transform.position);
                }



        //decrease health
        currentHealth -= takeDamage;
        healthBar.SetHealth(currentHealth);

        if(currentHealth <= 0)
        {
            Die();
        }

        animator.Play("HitDamageAnimation");

    }

    void Die()
    {
        Debug.Log("Player died");
    }

    public void Attack1Effect()
    {
        attack1Effect.Play();
    }

    public void Attack2Effect()
    {
        attack2Effect.Play();
    }

    public void Attack3Effect()
    {
        attack3Effect.Play();
    }

    public void Attack4Effect()
    {
        attack4Effect.Play();
    }
}
