using System.Collections;
using UnityEngine;

public class Health : MonoBehaviour
{
    public float currentHealth = 100f;
    public float maxHealth = 100f;

    private bool isDead = false;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private Coroutine flashCoroutine;

    public virtual void Start()
    {
        currentHealth = maxHealth;
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public virtual void TakeDamage(float damage)
    {
        if (isDead) return;

        currentHealth -= damage;

        if (flashCoroutine != null)
            StopCoroutine(flashCoroutine);
        flashCoroutine = StartCoroutine(FlashRed());

        if (currentHealth <= 0f && !isDead)
        {
            isDead = true;
            Die();
            return;
        }

        animator.ResetTrigger("OnDamage");
        animator.SetTrigger("OnDamage");
    }

    public virtual void Die()
    {
        StartCoroutine(DieRoutine());
    }

    private IEnumerator DieRoutine()
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }

        animator.ResetTrigger("OnDie");
        animator.SetTrigger("OnDie");

        yield return new WaitUntil(() =>
            animator.GetCurrentAnimatorStateInfo(0).IsName("Die"));

        float dyingTime = animator.GetCurrentAnimatorStateInfo(0).length;
        yield return new WaitForSeconds(dyingTime);
        Destroy(gameObject);
    }

    private IEnumerator FlashRed()
    {
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.color = Color.white;
        flashCoroutine = null;
    }
}
