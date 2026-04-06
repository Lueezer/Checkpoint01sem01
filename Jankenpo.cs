using UnityEngine;

public class Jankenpo : MonoBehaviour
{
    [Header("Escolha entre Pedra, Papel ou Tesoura")]
    [SerializeField] private string escolhaJ;
    private int escolhaCPU;
    private int pontuacaoJ;
    private int pontuacaoCPU;

    void Start()
    {
        print ("Bem-vindo ao Jonkenpô! Aperte qualquer tecla para começar.");
    }

    void Update()
    {
        if (Input.anyKeyDown)
        {
            if ((escolhaJ != "Pedra" && escolhaJ != "Papel" && escolhaJ != "Tesoura") &&
                (escolhaJ != "pedra" && escolhaJ != "papel" && escolhaJ != "tesoura"))
            {
                print("Escolha inválida! Por favor, escolha entre Pedra, Papel ou Tesoura.");
                return;
            }

            escolhaCPU = Random.Range(1, 4); // 1 para Pedra, 2 para Papel, 3 para Tesoura

            print ("Escolha do Jogador: " + escolhaJ);

            //Escolha da CPU
            if (escolhaCPU == 1)
            {
                print("CPU escolheu: Pedra");
            }
            else if (escolhaCPU == 2)
            {
                print("CPU escolheu: Papel");
            }
            else if (escolhaCPU == 3)
            {
                print("CPU escolheu: Tesoura");
            }

            //valiação do resultado do jogo
            if (((escolhaJ == "Pedra" && escolhaCPU == 3) ||
                (escolhaJ == "Papel" && escolhaCPU == 1)) ||
                (escolhaJ == "Tesoura" && escolhaCPU == 2) ||
                    ((escolhaJ == "pedra" && escolhaCPU == 3) ||
                    (escolhaJ == "papel" && escolhaCPU == 1) ||
                    (escolhaJ == "tesoura" && escolhaCPU == 2)))
            {
                pontuacaoJ++;
                print("Você ganhou essa rodada! Sua pontuação é: " + pontuacaoJ + ". A pontuação da CPU é: " + pontuacaoCPU);
            }
            else if (((escolhaJ == "Pedra" && escolhaCPU == 2) ||
                     (escolhaJ == "Papel" && escolhaCPU == 3) ||
                     (escolhaJ == "Tesoura" && escolhaCPU == 1)) ||
                        ((escolhaJ == "pedra" && escolhaCPU == 2) ||
                        (escolhaJ == "papel" && escolhaCPU == 3) ||
                        (escolhaJ == "tesoura" && escolhaCPU == 1)))
            {
                pontuacaoCPU++;
                print("Você perdeu essa rodada! Pontuação da CPU: " + pontuacaoCPU + ". Sua pontuação é: " + pontuacaoJ);
            }
            else
            {
                print("Empate! Ninguém ganhou nessa rodada. Nenhum ponto para ninguém.");
            }

            if (pontuacaoJ >= 3)
            {
                print("Parabéns! Você venceu o jogo!");
                pontuacaoJ = 0;
                pontuacaoCPU = 0;
                return;
            }
            else if (pontuacaoCPU >= 3)
            {
                print("A CPU venceu o jogo! Tente novamente.");
                pontuacaoJ = 0;
                pontuacaoCPU = 0;
                return;
            }
        }
    }
}
