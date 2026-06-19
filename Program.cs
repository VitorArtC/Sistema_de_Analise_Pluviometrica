using System.Net.Http.Headers;
using System.Runtime.InteropServices;

public class Program
{
    static double[] indices = new double[30];
    
    public static void Main()
    {
        int option;

        do

        {
            option = MenuOpcao();

            try{
                switch (option)
                    {
                        case 1:
                            inserirDiasManualmente();
                            break;
                        case 2:
                            inserirDiasSequencialmente();
                            break;
                        case 3:
                            exibirRelatorio();
                            break;
                        case 4:
                            Console.WriteLine("Encerrando.");
                            break;
                    } 
            } catch (Exception)
            {
                Console.Clear();
                Console.WriteLine("Erro de inserção. Digite novamente:");
            }

        } while (option !=4);
    }

    static int MenuOpcao()
    {
        int opcao;
        bool statusValido = false;

        while (!statusValido)
        {

            try{
                Console.WriteLine("=-=-=-= Console do Sistema =-=-=-= ");
                Console.WriteLine("\n1 - Inserir chuva de um dia específico");
                Console.WriteLine("2 - Inserir chuva sequencialmente");
                Console.WriteLine("3 - Exibir relatório");
                Console.WriteLine("4 - Sair");
                
                Console.Write("\nEscolha o número correspondente à sua opção: ");
                opcao = Convert.ToInt32(Console.ReadLine());
                if (opcao >= 1 && opcao <= 4)
                {
                    statusValido = true;
                    return opcao;
                } else
                {
                    Console.Clear();
                    Console.WriteLine("Número não corresponde às opções. Tente novamente");
                }
            } catch (Exception)
            {
                Console.Clear();
                Console.WriteLine("ERRO. Inserção inválida");
            }
        } 
        return 0;
    }

    static void inserirDiasManualmente()
    {
        Console.Clear();
        Console.WriteLine("Digite o dia que você deseja adicionar índice de chuva");
        int dia = Convert.ToInt32(Console.ReadLine());

        Console.Write("Digite o volume de chuva: ");
        indices[dia-1] = Convert.ToDouble(Console.ReadLine());

        Console.Clear();
    }

    static void inserirDiasSequencialmente()
    {
        for(int i = 0; i < 30; i ++){
            Console.Clear();
            Console.Write("Digite o volume para o dia "+i+": ");
            indices[i] = Convert.ToDouble(Console.ReadLine());
        }

        Console.Clear();
    }

    static double calcularMedia()
    {
        double media = 0;

        for (int i = 0; i < 30; i++)
        {
            media += indices[i];
        }

        
        return media/30;
    }

    static void exibirRelatorio()
    {
        Console.Clear();

        double media = calcularMedia();
        bool statusValido = false;

        double maior = double.MinValue;
        double menor = double.MaxValue;

        int MaiorChuva = 0;
        int MenorChuva = 0;

        for (int i = 0; i < 30; i++)
        {
            if (indices[i] > maior)
            {
                maior = indices[i];
                MaiorChuva = i + 1;
            }

            if (indices[i] > 0 && indices[i] < menor)
            {
                menor = indices[i];
                MenorChuva = i + 1;
            }
        }

        Console.WriteLine("-----Relatório-----");

        if (media == 0)
        {
            Console.WriteLine("\nNão houve precipitação no mês");
        }
        else
        {
            Console.WriteLine("\nA média mensal de chuva é de: " + media + "mm");
            Console.WriteLine("O dia que teve maior chuva foi o dia: " + MaiorChuva + " com " + maior + "mm.");

            if (MenorChuva != 0)
            {
                Console.WriteLine("O dia que teve menor chuva foi o dia: " + MenorChuva + " com " + menor + "mm.");
            }

            while (!statusValido)
            {
                try
                {
                    Console.WriteLine("\nGostaria de ver os dias em que a precipitação ficou acima da média mensal?");
                    Console.WriteLine("1- Sim");
                    Console.WriteLine("2- Não");

                    int verDias = Convert.ToInt32(Console.ReadLine());

                    if (verDias == 1 || verDias == 2)
                    {
                        statusValido = true;
                    }
                    else
                    {
                        Console.WriteLine("Insira uma das opções!");
                    }

                    if (verDias == 1)
                    {
                        Console.Clear();

                        Console.WriteLine("\nDias acima da média mensal:");

                        for (int i = 0; i < 30; i++)
                        {
                            if (indices[i] > media)
                            {
                                Console.WriteLine($"Dia {i + 1}: {indices[i]} mm");
                            }
                        }
                    }
                }
                catch
                {
                    Console.Clear();
                    Console.WriteLine("Erro. Inserção inválida.");
                }
            }
        }
    }
}