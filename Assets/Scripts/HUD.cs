using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using TMPro;

public class HUD : MonoBehaviour
{
    public Transform player; // Referência ao transform do jogador

    public GameObject Life;
    public RectTransform spawnerLifes;
    private List<GameObject> Lifes = new List<GameObject>();
    public TextMeshProUGUI Counter;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GenerateLifes();
    }

    // Update is called once per frame
    void Update()
    {
        if (player == null) return;

        int qtdLifes = player.GetComponent<HeroScript>().Life;
        int qtdCoins = player.GetComponent<HeroScript>().Coins;

        Counter.text = qtdCoins.ToString();

        if(qtdLifes < Lifes.Count)
        {
            GameObject life = Lifes[Lifes.Count - 1];
            Lifes.Remove(life);
            Destroy(life);
        }

        if (qtdLifes <= 0)
        {
            Debug.Log("Exibindo tela de Game Over no HUD");
            SceneManager.LoadScene("GameOver");
            player.GetComponent<HeroScript>().Die();
            return;
            // Aqui você pode adicionar lógica para exibir a tela de Game Over
        }

    }

    void GenerateLifes()
    {
        int qtdLifesPlayer = player.GetComponent<HeroScript>().Life;

        int gap = 0;
        for (int i = 0; i < qtdLifesPlayer; i++)
        {
            // Instancia como filho (sem posição)
            RectTransform newLife = Instantiate(Life, this.transform).GetComponent<RectTransform>();

            // Define posição relativa na UI
            Vector2 pos = spawnerLifes.anchoredPosition;
            pos.x += gap;  // deslocamento

            newLife.anchoredPosition = pos;
            newLife.sizeDelta = new Vector2(50, 50);

            gap += 60;

            Lifes.Add(newLife.gameObject);
        }
    }
}
