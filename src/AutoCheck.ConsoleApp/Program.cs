using System.Globalization;
using System.Text;
using AutoCheck.ConsoleApp.Models;
using AutoCheck.ConsoleApp.Services;

namespace AutoCheck.ConsoleApp;

internal class Program
{
    private static readonly List<Veiculo> Vistorias = new List<Veiculo>();
    private static readonly MotorVistoria Motor = new MotorVistoria();

    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        CultureInfo cultura = new CultureInfo("pt-BR");
        CultureInfo.DefaultThreadCurrentCulture = cultura;
        CultureInfo.DefaultThreadCurrentUICulture = cultura;

        bool executando = true;

        while (executando)
        {
            ExibirMenu();
            string? opcao = Console.ReadLine();

            if (opcao == "1")
            {
                RealizarNovaVistoria();
                Pausar();
            }
            else if (opcao == "2")
            {
                ExibirTodasAsVistorias();
                Pausar();
            }
            else if (opcao == "0" || opcao is null)
            {
                executando = false;
            }
            else
            {
                Console.WriteLine("\nOpção inválida. Escolha 1, 2 ou 0.");
                Pausar();
            }
        }

        Console.WriteLine();
        Console.WriteLine(new string('=', 70));
        Console.WriteLine("                 FIM DO AUTOCHECK .NET");
        Console.WriteLine(new string('=', 70));
    }

    private static void ExibirMenu()
    {
        LimparConsole();
        Console.WriteLine(new string('=', 70));
        Console.WriteLine("             AUTOCHECK .NET - MOTOR DE VISTORIA");
        Console.WriteLine(new string('=', 70));
        Console.WriteLine("1 - Realizar nova vistoria");
        Console.WriteLine("2 - Exibir relatório das vistorias");
        Console.WriteLine("0 - Sair");
        Console.WriteLine(new string('-', 70));
        Console.Write("Escolha uma opção: ");
    }

    private static void RealizarNovaVistoria()
    {
        LimparConsole();
        Console.WriteLine("NOVA VISTORIA");
        Console.WriteLine(new string('-', 70));
        Console.WriteLine("1 - Carro");
        Console.WriteLine("2 - Moto");
        Console.WriteLine("3 - Caminhão");

        int tipoVeiculo = LerInteiro("Tipo do veículo: ", 1, 3);
        string marca = LerTextoObrigatorio("Marca: ");
        string modelo = LerTextoObrigatorio("Modelo: ");
        int ano = LerInteiro("Ano: ", 1886, DateTime.Now.Year + 1);
        double quilometragem = LerDouble("Quilometragem: ", 0);

        Veiculo veiculo;

        if (tipoVeiculo == 1)
        {
            int quantidadePortas = LerInteiro("Quantidade de portas: ", 1, 10);
            veiculo = new Carro(marca, modelo, ano, quilometragem, quantidadePortas);
        }
        else if (tipoVeiculo == 2)
        {
            int cilindradas = LerInteiro("Cilindradas: ", 1, 10000);
            veiculo = new Moto(marca, modelo, ano, quilometragem, cilindradas);
        }
        else
        {
            int quantidadeEixos = LerInteiro("Quantidade de eixos: ", 2, 20);
            double capacidade = LerDouble("Capacidade de carga em toneladas: ", 0.1);
            veiculo = new Caminhao(
                marca,
                modelo,
                ano,
                quilometragem,
                quantidadeEixos,
                capacidade);
        }

        Console.WriteLine();
        Console.WriteLine("AVALIAÇÃO DO CHECKLIST");
        Console.WriteLine("Informe 1 para Bom, 2 para Regular ou 3 para Ruim.");
        Console.WriteLine(new string('-', 70));

        List<string> checklist = veiculo.ObterChecklistObrigatorio();

        foreach (string nomeItem in checklist)
        {
            string status = LerStatus(nomeItem);
            veiculo.AdicionarItemVistoriado(nomeItem, status);
        }

        Vistorias.Add(veiculo);

        Console.WriteLine();
        Console.WriteLine("Vistoria registrada com sucesso.");
        Console.WriteLine();
        Motor.ExibirRelatorio(veiculo, Vistorias.Count, Vistorias.Count);
    }

    private static void ExibirTodasAsVistorias()
    {
        LimparConsole();
        Console.WriteLine(new string('=', 70));
        Console.WriteLine("                   RELATÓRIO DE VISTORIAS");
        Console.WriteLine(new string('=', 70));
        Console.WriteLine();

        if (Vistorias.Count == 0)
        {
            Console.WriteLine("Nenhuma vistoria realizada até o momento.");
            return;
        }

        for (int i = 0; i < Vistorias.Count; i++)
        {
            Motor.ExibirRelatorio(Vistorias[i], i + 1, Vistorias.Count);
            Console.WriteLine();
        }
    }

    private static string LerTextoObrigatorio(string mensagem)
    {
        while (true)
        {
            Console.Write(mensagem);
            string? valor = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(valor))
            {
                return valor.Trim();
            }

            Console.WriteLine("Valor obrigatório. Tente novamente.");
        }
    }

    private static int LerInteiro(string mensagem, int minimo, int maximo)
    {
        while (true)
        {
            Console.Write(mensagem);
            string? entrada = Console.ReadLine();
            bool numeroValido = int.TryParse(entrada, out int valor);

            if (numeroValido && valor >= minimo && valor <= maximo)
            {
                return valor;
            }

            Console.WriteLine($"Informe um número inteiro entre {minimo} e {maximo}.");
        }
    }

    private static double LerDouble(string mensagem, double minimo)
    {
        while (true)
        {
            Console.Write(mensagem);
            string? entrada = Console.ReadLine();
            bool numeroValido = double.TryParse(entrada, out double valor);

            if (numeroValido && valor >= minimo)
            {
                return valor;
            }

            Console.WriteLine($"Informe um número maior ou igual a {minimo:N1}.");
        }
    }

    private static string LerStatus(string nomeItem)
    {
        while (true)
        {
            Console.Write($"{nomeItem} [1-Bom | 2-Regular | 3-Ruim]: ");
            string? entrada = Console.ReadLine()?.Trim();

            if (entrada == "1" || string.Equals(entrada, "Bom", StringComparison.OrdinalIgnoreCase))
            {
                return "Bom";
            }

            if (entrada == "2" || string.Equals(entrada, "Regular", StringComparison.OrdinalIgnoreCase))
            {
                return "Regular";
            }

            if (entrada == "3" || string.Equals(entrada, "Ruim", StringComparison.OrdinalIgnoreCase))
            {
                return "Ruim";
            }

            Console.WriteLine("Status inválido. Informe 1, 2, 3, Bom, Regular ou Ruim.");
        }
    }

    private static void Pausar()
    {
        Console.WriteLine();
        Console.Write("Pressione Enter para voltar ao menu...");
        Console.ReadLine();
    }

    private static void LimparConsole()
    {
        if (!Console.IsOutputRedirected)
        {
            Console.Clear();
        }
    }
}
