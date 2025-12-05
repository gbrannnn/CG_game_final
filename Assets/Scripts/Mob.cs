using UnityEngine;

public class Mob : MonoBehaviour
{
    public Transform player;   // arraste o Player aqui no Inspector
    public float speed = 3f;   // velocidade do mob

    public GameObject Coin;
    
    private SpriteRenderer sprite;
    private float followRange = 15f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sprite = GetComponent<SpriteRenderer>(); // pega o sprite do mob

        // Tenta recuperar a referência automaticamente caso não tenha sido atribuída
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }
    }

    // Update is called once per frame
    void Update()
    {
        FollowPlayer();
        FlipSprite();
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        Debug.Log("Mob colidiu com: " + other.collider.name);
        if (other.collider.CompareTag("Arrow"))
        {
            Instantiate(Coin, transform.position, Quaternion.identity);
            Destroy(gameObject); // destroi o mob ao ser atingido por uma flecha

        }

    }

    void FollowPlayer()
    {
        if (player == null) return;

        float distance = Vector3.Distance(transform.position, player.position);

        // Se estiver fora do range, não segue
        if (distance > followRange) return;

        // Direção normalizada em direção ao player
        Vector3 direction = (player.position - transform.position).normalized;

        // Movimento
        transform.position += direction * speed * Time.deltaTime;

        // (Opcional) Rotacionar o mob para olhar para o player
        // transform.up = direction;
    }

    void FlipSprite()
    {
        if (player == null) return;

        if (player.position.x > transform.position.x)
        {
            sprite.flipX = false;
        }
        else
        {
            sprite.flipX = true;
        }
    }

    // Método público para o spawner setar a referência explicita
    public void SetPlayer(Transform playerTransform)
    {
        player = playerTransform;
    }

}
