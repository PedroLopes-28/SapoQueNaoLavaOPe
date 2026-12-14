
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Core
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Gman { get; private set; }
        public static RunData Run { get; private set; }

        [SerializeField] public CardDatabase deckBase;

        public List<CardData> deckJogador;

        private void Awake()
        {
            if (Gman != null && Gman != this)
            {
                Destroy(gameObject);
                return;
            }

            Gman = this;

            DontDestroyOnLoad(gameObject);

            Run = new RunData();

            deckJogador = new List<CardData>(
                deckBase.buscaTodas()
            );
        }

        public void NovaRun()
        {
            Run = new RunData();

            deckJogador = new List<CardData>(
                deckBase.buscaTodas()
            );

            SceneManager.LoadScene("Map", LoadSceneMode.Single);
        }
        
        public void NovaRun2()
        {
            Run = new RunData();

            deckJogador = new List<CardData>(
                deckBase.buscaTodas()
            );

            SceneManager.LoadScene("Menu", LoadSceneMode.Single);
        }
        
        
        
        

        public void EntraCombate(string idNo)
        {
            Run.noAtual = idNo;

            // O nó boss sempre abre a cena exclusiva do chefe final.
            string cena = idNo == "boss" ? "BossFight" : "Battle";
            SceneManager.LoadScene(cena, LoadSceneMode.Single);
        }

        public void EntraEvento(string idEvento)
        {
            Run.noAtual = idEvento;

            SceneManager.LoadScene("Event", LoadSceneMode.Single);
        }

        public void EntraLoja(string idLoja)
        {
            Run.noAtual = idLoja;

            SceneManager.LoadScene("Loja", LoadSceneMode.Single);
        }

        public void FinalizaNo(string idNo, int HpRestante, int goldNovo)
        {
            if (!Run.nosConcluidos.Contains(idNo))
            {
                Run.nosConcluidos.Add(idNo);
            }

            Run.HP = HpRestante;
            Run.gold = goldNovo;

            // A run termina quando o nó Boss é concluído.
            // Os demais nós retornam ao mapa para o jogador escolher uma ramificação.
            if (idNo == "boss")
            {
                SceneManager.LoadScene("Victory", LoadSceneMode.Single);
            }
            else
            {
                SceneManager.LoadScene("Map", LoadSceneMode.Single);
            }
        }

        // Finaliza diretamente a luta contra o chefe, sem mostrar as telas
        // intermediárias de vitória/derrota de uma batalha comum.
        public void FinalizaBoss(bool venceu, int HpRestante)
        {
            Run.HP = Mathf.Max(0, HpRestante);

            if (!Run.nosConcluidos.Contains("boss"))
                Run.nosConcluidos.Add("boss");

            SceneManager.LoadScene(venceu ? "Victory" : "Defeat", LoadSceneMode.Single);
        }

        public void ReceberDano(int dano)
        {
            Run.HP = Mathf.Max(0, Run.HP - dano);
            
        }

        public int GastarOuro(int qtd)
        {
            if (Run.gold - qtd < 0)
            {
                return 1;
            }

            Run.gold = Mathf.Max(0, Run.gold - qtd);

            return 0;
        }
    }
}
