using UnityEngine;

public class Liana : MonoBehaviour
{
    private Animator animator;
    
    [Header("Damage Settings")]
    public int damageAmount = 1; // Dégâts à infliger au joueur
    public float damageCooldown = 1f; // Cooldown entre chaque dégât (en secondes)
    
    [Header("Sound Settings")]
    public AudioClip attackSound; // Son quand la liana attaque
    
    private float lastDamageTime = 0f; // Dernière fois qu'on a infligé des dégâts

    void Start()
    {
        animator = GetComponent<Animator>();
        
        // Récupère l'AudioSource, sinon la crée
        if (GetComponent<AudioSource>() == null)
        {
            gameObject.AddComponent<AudioSource>();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            animator.SetBool("IsPlayerInRange", true);
        }
    }

    void OnTriggerStay2D(Collider2D other)
    {
        // Inflige les dégâts pendant que la liane touche le joueur
        if (other.CompareTag("Player"))
        {
            // Vérifie le cooldown pour éviter trop de dégâts
            if (Time.time - lastDamageTime >= damageCooldown)
            {
                DamagePlayer(other.gameObject);
                lastDamageTime = Time.time;
            }
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            animator.SetBool("IsPlayerInRange", false);
        }
    }

    private void DamagePlayer(GameObject playerObject)
    {
        Debug.Log("Damage to player: " + damageAmount);
        
        // Joue le son d'attaque
        if (attackSound != null)
        {
            GetComponent<AudioSource>().PlayOneShot(attackSound);
        }
        
        playerObject.GetComponent<PlayerController>().TakeDamage(damageAmount);
    }
}