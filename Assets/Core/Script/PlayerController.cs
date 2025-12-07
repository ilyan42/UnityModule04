using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 10f;

    private Rigidbody2D rb;
    private bool isGrounded = false;
    private float horizontal;
    private Animator animator;
    private panelEndGame endGamePanel;
    private bool endGamePanelActive = false;

    private int Health = 3;
    private int maxHealth = 3;
    
    [Header("EndGame Settings")]
    public float endGameDelay = 3f;
    private float endGameTimer = 0f;
    private bool isGameOver = false;
    
    public Transform spawnPosition;

    [Header("Sound Settings")]
    public AudioClip walkSound;
    public AudioClip jumpSound;
    public AudioClip damageSound;
    public AudioClip deathSound;
    public AudioClip respawnSound;
    
    [Header("Walk Sound Settings")]
    public float walkSoundInterval = 0.5f;
    private float walkSoundTimer = 0f;
    
    [Header("Invincibility Settings")]
    public float invincibilityDuration = 2f; // Durée d'invincibilité après dégâts
    public float blinkInterval = 0.1f; // Intervalle de clignotement
    private bool isInvincible = false;
    private float invincibilityTimer = 0f;
    private SpriteRenderer spriteRenderer;
    

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        if (spawnPosition == null)
        {
            GameObject spawnObj = new GameObject("SpawnPoint");
            spawnObj.transform.position = this.transform.position;
            spawnPosition = spawnObj.transform;
        }
        
        // Récupère l'AudioSource du joueur
        if (GetComponent<AudioSource>() == null)
        {
            gameObject.AddComponent<AudioSource>();
        }
    }

    void Update()
    {

        if (isGameOver)
        {
            endGameTimer += Time.deltaTime;
            if (endGameTimer >= endGameDelay)
            {
                RestartLevel();
            }
            return;
        }

        // Gère le timer d'invincibilité et le clignotement
        if (isInvincible)
        {
            invincibilityTimer += Time.deltaTime;
            if (invincibilityTimer >= invincibilityDuration)
            {
                isInvincible = false;
                spriteRenderer.enabled = true; // S'assure que le sprite est visible
            }
        }

        horizontal = 0f;
        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) horizontal -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) horizontal += 1f;
            animator.SetBool("IsWalking", horizontal != 0f);
        }

        // Tourne le joueur dans la direction du mouvement
        if (horizontal < 0f)
        {
            transform.localScale = new Vector3(-1f, 1f, 1f); // Gauche
        }
        else if (horizontal > 0f)
        {
            transform.localScale = new Vector3(1f, 1f, 1f); // Droite
        }

        rb.linearVelocity = new Vector2(horizontal * moveSpeed, rb.linearVelocity.y);
        if (horizontal != 0f && isGrounded && walkSound != null)
        {
            walkSoundTimer += Time.deltaTime;
            if (walkSoundTimer >= walkSoundInterval)
            {
                GetComponent<AudioSource>().PlayOneShot(walkSound);
                walkSoundTimer = 0f;
            }
        }
        else if (horizontal == 0f)
        {
            walkSoundTimer = 0f;
        }

        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            animator.SetBool("IsJumping", true);
            
            if (jumpSound != null)
            {
                GetComponent<AudioSource>().PlayOneShot(jumpSound);
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Ground"))
        {
            isGrounded = true;
            animator.SetBool("IsJumping", false);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }

    public void TakeDamage(int damage)
    {
        // Ignore les dégâts si le joueur est invincible ou déjà mort
        if (isGameOver || isInvincible)
            return;
        
        if (damageSound != null)
        {
            GetComponent<AudioSource>().PlayOneShot(damageSound);
        }
        
        Health -= damage;
        Debug.Log("Player Health: " + Health);
        if (Health <= 0)
        {
            Debug.Log("Player is dead!");
            animator.SetBool("IsDead", true);
            
            if (deathSound != null)
            {
                GetComponent<AudioSource>().PlayOneShot(deathSound);
            }
            
            endGamePanel = FindObjectOfType<panelEndGame>();
            if (endGamePanel != null)
            {
                endGamePanel.ShowEndGamePanel();
                endGamePanelActive = true;
            }
            
            GetComponent<Collider2D>().enabled = false;
            
            isGameOver = true;
            endGameTimer = 0f;
        }
        else
        {
            // Active l'invincibilité et démarre le clignotement
            isInvincible = true;
            invincibilityTimer = 0f;
            StartCoroutine(BlinkSprite());
        }
    }

    private System.Collections.IEnumerator BlinkSprite()
    {
        float elapsed = 0f;
        
        while (elapsed < invincibilityDuration)
        {
            spriteRenderer.enabled = !spriteRenderer.enabled; // Toggle visibilité
            yield return new WaitForSeconds(blinkInterval);
            elapsed += blinkInterval;
        }
        
        // S'assure que le sprite est visible à la fin
        spriteRenderer.enabled = true;
    }

    private void RestartLevel()
    {
        GetComponent<Collider2D>().enabled = true;
        
        if (endGamePanel != null)
        {
            endGamePanel.HideEndGamePanel();
        }

        this.transform.position = spawnPosition.position;
        
        Health = maxHealth;
        Debug.Log("Player respawned with Health: " + Health);
        
        if (respawnSound != null)
        {
            GetComponent<AudioSource>().PlayOneShot(respawnSound);
        }
        
        // Réinitialise l'invincibilité
        isInvincible = false;
        invincibilityTimer = 0f;
        spriteRenderer.enabled = true;
        
        isGameOver = false;
        endGameTimer = 0f;
        endGamePanelActive = false;
        
        animator.SetBool("IsJumping", false);
        animator.SetBool("IsWalking", false);

        rb.linearVelocity = Vector2.zero;
        isGrounded = false;
        StartCoroutine(ResetDeathAnimation());
    }

    private System.Collections.IEnumerator ResetDeathAnimation()
    {
        yield return new WaitForSeconds(0);
        animator.SetBool("IsDead", false);
    }
}
