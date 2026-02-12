using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class OpponentAI : MonoBehaviour
{
    [Header("Opponent Movement")]
    public float movementSpeed = 1f;
    public float rotationSpeed = 10f;
    public CharacterController characterController;
    public Animator animator;
    
    private Vector3 velocity;  // Gravity Fix
    public float gravity = -9.81f;  // Gravity Force

    [Header("Opponent Fight")]
    public float attackCooldown = 0.5f;
    public int attackDamages = 5;
    public string[] attackAnimations = { "Attack1Animation", "Attack2Animation", "Attack3Animation", "Attack4Animation" };
    public float dodgeDistance = 2f;
    public int attackCount = 0;
    public int randomNumber;  
    public float attackRadius = 2f;
    public float chaseRadius = 50f;  // Opponent can now follow the player across a larger area
    public FightingController[] fightingController;  
    public Transform[] players;
    public bool isTakingDamage; 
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
        createRandomNumber();
    }

    void Update()
    {
        Transform targetPlayer = players[0]; // Default to first player
        for (int i = 0; i < players.Length; i++)
        {   
            if (players[i].gameObject.activeSelf)
            {
                Debug.Log("Active player found: " + i);
                targetPlayer = players[i];
                break; // Exit loop once we find an active player
            }
        }

        float distance = Vector3.Distance(transform.position, targetPlayer.position);

        if (distance <= attackRadius) // If close enough to attack
        {
            animator.SetBool("Walking", false);
            if (Time.time - lastAttackTime > attackCooldown && !isTakingDamage)
            {
                int randomAttackIndex = Random.Range(0, attackAnimations.Length);
                PerformAttack(randomAttackIndex);
                for (int i = 0; i < players.Length; i++)
                {
                    if (players[i].gameObject.activeSelf)
                    {
                        Debug.Log("Active player found: " + i);
                        // Call the PlayHitDamageAnimation method on the active player
                        fightingController[i].StartCoroutine(fightingController[i].PlayHitDamageAnimation(attackDamages));
                        break; // Exit loop once we find an active player
                    }
                }
                // fightingController[0].StartCoroutine(fightingController[0].PlayHitDamageAnimation(attackDamages));
            }
        }
        else if (distance <= chaseRadius) // If within chase range, move toward player
        {
            Vector3 direction = (targetPlayer.position - transform.position).normalized;

            // Ensure movement happens even if opponent is mid-animation
            if (!animator.GetCurrentAnimatorStateInfo(0).IsName("Attack"))
            {
                animator.SetBool("Walking", true);

                velocity.y += gravity * Time.deltaTime; // Apply gravity
                characterController.Move(direction * movementSpeed * Time.deltaTime + velocity * Time.deltaTime);

                Quaternion targetRotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            }
        }
        else
        {
            animator.SetBool("Walking", false); // Stop moving if too far
        }
    }

    void PerformAttack(int attackIndex)
    {
        animator.Play(attackAnimations[attackIndex]);
        int damage = attackDamages;
        Debug.Log("Performed attack " + (attackIndex + 1) + " dealing " + damage + " damage");

        lastAttackTime = Time.time;
    }

    void PerformDodgeFront()
    {
        animator.Play("DodgeFrontAnimation");
        Vector3 dodgeDirection = -transform.forward * dodgeDistance;
        characterController.Move(dodgeDirection);
    }
    
    void createRandomNumber()
    {
        randomNumber = Random.Range(1, 5);
    }

    public IEnumerator PlayHitDamageAnimation(int takeDamage)
    {
        yield return new WaitForSeconds(0.5f);

        // Play a random hit sound
        if (hitSounds != null && hitSounds.Length > 0) 
        {
            int randomIndex = Random.Range(0, hitSounds.Length);
            AudioSource.PlayClipAtPoint(hitSounds[randomIndex], transform.position);
        }

        // Decrease health
        currentHealth -= takeDamage;
        healthBar.SetHealth(currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }

        animator.Play("HitDamageAnimation");
    }

    void Die()
    {
        Debug.Log("Opponent died");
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