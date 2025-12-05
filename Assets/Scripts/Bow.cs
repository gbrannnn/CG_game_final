using UnityEngine;

public class Bow : MonoBehaviour
{
    public Transform player;
    public float distancia = 0.8f;

    private SpriteRenderer sprite;

    public Transform bowTransform;         // se null, usa this.transform
    public GameObject arrowPrefab;

    public float arrowSpeed = 20f;
    public float arrowLifetime = 5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (bowTransform == null) bowTransform = transform;

        sprite = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        FollowPlayer();
        if (Input.GetMouseButtonDown(0))
        {
            Shoot();
        }

    }

    void FollowPlayer()
    {
        if (player == null) return;

        // Pega posi��o do mouse no mundo
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0;

        // Dire��o do player at� o mouse
        Vector3 direction = (mousePos - player.position).normalized;

        direction.z = -0.5f; // garante que o arco fique na frente do player

        // Mant�m arco a uma dist�ncia fixa
        transform.position = player.position + direction * distancia;

        // Rotaciona o arco para mirar
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle - 135);
    }


    public void Shoot()
    {
        // posi��o inicial = posi��o do arco (pode adicionar offset se quiser)
        Vector3 spawnPos = bowTransform.position;

        // pega posi��o do mouse em world space (z = 0 para 2D)
        Vector3 mouseScreen = Input.mousePosition;
        Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(mouseScreen);
        mouseWorld.z = 0f;

        // dire��o do spawn: vetor normalizado
        Vector2 dir = (mouseWorld - spawnPos).normalized;

        // instancia a flecha
        GameObject arrow = Instantiate(arrowPrefab, spawnPos, Quaternion.identity);

        // seta rota��o para apontar na dire��o (assume sprite apontando para a direita)
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        arrow.transform.rotation = Quaternion.Euler(0f, 0f, angle);

        // seta velocidade via Rigidbody2D (recomendado)
        Rigidbody2D rb = arrow.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = dir * arrowSpeed;
        }
        else
        {
            // fallback: move via transform
            arrow.transform.Translate((Vector3)dir * arrowSpeed * Time.deltaTime);
        }

        // autodestr�i ap�s tempo
        Destroy(arrow, arrowLifetime);
    }
}
