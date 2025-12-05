using UnityEngine;

public class HeroScript : MonoBehaviour
{
    public float speed = 5f;
    public SpriteRenderer spriteRenderer;
    private Animator animator;
    public int Life = 1;
    public int Coins = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        Move();
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.collider.CompareTag("Coin"))
        {
            Debug.Log("Pegou moeda!");
            Coins++;
            Destroy(other.gameObject);
        }

        if (other.collider.CompareTag("Mob"))
        {
            Life--;
            Debug.Log("Vida: " + Life);
            if (Life <= 0)
            {
                Debug.Log("Game Over!");
                // Aqui você pode adicionar lógica de reinício ou fim de jogo
            }
        }
    }

    void Move()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        Vector3 movement = new Vector3(moveX, moveY, 0f).normalized;

        transform.position += movement * speed * Time.deltaTime;

        animator.SetBool("Move", movement.magnitude > 0);

        UpdateSpriteDirection(movement);
    }

    void UpdateSpriteDirection(Vector3 direction)
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();

        // evita erro se o movimento for zero
        if (direction.x == 0)
            return;

        // Vira para esquerda ou direita
        if (direction.x < 0)
            sr.flipX = true;
        else if (direction.x > 0)
            sr.flipX = false;
    }

    public void Die()
    {
        Destroy(gameObject);
    }
}
