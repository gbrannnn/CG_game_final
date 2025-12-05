using UnityEngine;

public class MobSpawn : MonoBehaviour
{
    [Header("Prefabs dos Mobs")]
    public GameObject[] mobPrefabs; // Lista de tipos de mobs

    [Header("Limites do Mapa")]
    public Vector2 cantoEsquerdoCima = new Vector2(-35f, 20f);
    public Vector2 cantoDireitoBaixo = new Vector2(32f, -22f);

    [Header("Configurações de Spawn")]
    public float spawnInterval = 10f; // Tempo entre spawns
    public int maxMobs = 10; // limite opcional

    private float timer = 0f;

    [Header("Referências")]
    public Transform playerTransform; // arraste o player aqui (opcional)
    public string mobTag = "Mob"; // certifique-se que o prefab tem essa tag também

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // tenta pegar player pela tag caso não tenha sido atribuída no inspetor
        if (playerTransform == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) playerTransform = p.transform;
        }
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnMob();
            timer = 0f;
        }
    }

    void SpawnMob()
    {
        if (mobPrefabs == null || mobPrefabs.Length == 0) return;

        // Evita spawnar infinito se quiser limite
        if (GameObject.FindGameObjectsWithTag("Mob").Length >= maxMobs)
            return;

        // Pega posição aleatória dentro dos limites
        float randomX = Random.Range(cantoEsquerdoCima.x, cantoDireitoBaixo.x);
        float randomY = Random.Range(cantoDireitoBaixo.y, cantoEsquerdoCima.y);

        Vector3 spawnPos = new Vector3(randomX, randomY, -0.5f);


        // Escolhe prefab aleatório
        GameObject mobPrefab = mobPrefabs[Random.Range(0, mobPrefabs.Length)];

        GameObject mobInstance = Instantiate(mobPrefab, spawnPos, Quaternion.identity);

        mobInstance.tag = mobTag;

        // tenta setar a referência ao player no script do mob (se existir)
        Mob mobFollow = mobInstance.GetComponent<Mob>();
        if (mobFollow != null && playerTransform != null)
        {
            mobFollow.SetPlayer(playerTransform);
        }

        transform.position = spawnPos;
    }
}
