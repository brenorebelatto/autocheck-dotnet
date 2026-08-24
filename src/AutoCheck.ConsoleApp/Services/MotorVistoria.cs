using AutoCheck.ConsoleApp.Models;

namespace AutoCheck.ConsoleApp.Services;

public class MotorVistoria
{
    public int CalcularPontuacao(Veiculo veiculo)
    {
        int pontuacao = 0;

        foreach (ItemVistoria item in veiculo.VistoriaRealizada)
        {
            if (item.Status == "Bom")
            {
                pontuacao += 10;
            }
            else if (item.Status == "Regular")
            {
                pontuacao += 5;
            }
        }

        return pontuacao;
    }

    public double CalcularPercentual(Veiculo veiculo)
    {
        int pontuacaoMaxima = veiculo.VistoriaRealizada.Count * 10;

        if (pontuacaoMaxima == 0)
        {
            return 0;
        }

        int pontuacaoObtida = CalcularPontuacao(veiculo);
        return (double)pontuacaoObtida / pontuacaoMaxima * 100;
    }

    public string ObterClassificacao(double percentual)
    {
        if (percentual >= 90)
        {
            return "APROVADO COM EXCELÊNCIA";
        }

        if (percentual >= 60)
        {
            return "APROVADO COM APONTAMENTOS";
        }

        return "REPROVADO NA VISTORIA";
    }

    public string ObterAcaoCorporativa(double percentual)
    {
        if (percentual >= 90)
        {
            return "Liberado para compra ou revenda imediata.";
        }

        if (percentual >= 60)
        {
            return "Exige desconto na compra para realização dos reparos.";
        }

        return "Veículo recusado pela concessionária.";
    }

    public void ExibirRelatorio(Veiculo veiculo, int indice, int total)
    {
        int pontuacaoObtida = CalcularPontuacao(veiculo);
        int pontuacaoMaxima = veiculo.VistoriaRealizada.Count * 10;
        double percentual = CalcularPercentual(veiculo);

        Console.WriteLine($"[{indice}/{total}] RESULTADO DA VISTORIA");
        Console.WriteLine(new string('-', 70));
        Console.WriteLine("> DADOS DO VEÍCULO:");
        Console.WriteLine($"  - Tipo: {veiculo.GetType().Name}");
        Console.WriteLine($"  - Marca: {veiculo.Marca}");
        Console.WriteLine($"  - Modelo: {veiculo.Modelo}");
        Console.WriteLine($"  - Ano: {veiculo.Ano} | Quilometragem: {veiculo.Quilometragem:N0} km");
        ExibirDadosEspecificos(veiculo);

        Console.WriteLine();
        Console.WriteLine($"> AVALIAÇÃO DOS ITENS INSPECIONADOS ({veiculo.VistoriaRealizada.Count} ITENS):");

        foreach (ItemVistoria item in veiculo.VistoriaRealizada)
        {
            int pontos = ObterPontosDoItem(item);
            string marcador = ObterMarcador(item);
            Console.WriteLine($"  {marcador} {item.Nome.PadRight(38, '-')} Status: {item.Status} ({pontos} pts)");
        }

        Console.WriteLine();
        Console.WriteLine("> RESUMO DA PONTUAÇÃO:");
        Console.WriteLine($"  - Pontuação Atingida: {pontuacaoObtida} de {pontuacaoMaxima} pontos possíveis");
        Console.WriteLine($"  - Percentual de Aprovação: {percentual:N1}%");
        Console.WriteLine($"  - Classificação Final: [ {ObterClassificacao(percentual)} ]");
        Console.WriteLine($"  - Parecer: {ObterAcaoCorporativa(percentual)}");

        ExibirPendencias(veiculo);
        Console.WriteLine(new string('-', 70));
    }

    private static int ObterPontosDoItem(ItemVistoria item)
    {
        if (item.Status == "Bom")
        {
            return 10;
        }

        if (item.Status == "Regular")
        {
            return 5;
        }

        return 0;
    }

    private static string ObterMarcador(ItemVistoria item)
    {
        if (item.Status == "Bom")
        {
            return "[OK]";
        }

        if (item.Status == "Regular")
        {
            return "[ !]";
        }

        return "[ X]";
    }

    private static void ExibirDadosEspecificos(Veiculo veiculo)
    {
        if (veiculo is Carro carro)
        {
            Console.WriteLine($"  - Atributo Específico: {carro.QuantidadePortas} portas");
        }
        else if (veiculo is Moto moto)
        {
            Console.WriteLine($"  - Atributo Específico: {moto.Cilindradas} cilindradas");
        }
        else if (veiculo is Caminhao caminhao)
        {
            Console.WriteLine(
                $"  - Atributos Específicos: {caminhao.QuantidadeEixos} eixos | " +
                $"Capacidade de carga: {caminhao.CapacidadeCargaToneladas:N1} toneladas");
        }
    }

    private static void ExibirPendencias(Veiculo veiculo)
    {
        bool possuiItensRuins = false;
        bool possuiItensRegulares = false;

        foreach (ItemVistoria item in veiculo.VistoriaRealizada)
        {
            if (item.Status == "Ruim")
            {
                possuiItensRuins = true;
            }
            else if (item.Status == "Regular")
            {
                possuiItensRegulares = true;
            }
        }

        Console.WriteLine();
        Console.WriteLine("> RELATÓRIO DE MANUTENÇÃO E RECOMENDAÇÕES DA OFICINA:");

        if (!possuiItensRuins && !possuiItensRegulares)
        {
            Console.WriteLine("  [LIBERADO] Nenhuma pendência identificada. Veículo liberado para operação!");
            return;
        }

        if (possuiItensRuins)
        {
            Console.WriteLine("  [CRÍTICO] ITENS REPROVADOS - AÇÃO IMEDIATA:");

            foreach (ItemVistoria item in veiculo.VistoriaRealizada)
            {
                if (item.Status == "Ruim")
                {
                    Console.WriteLine($"     - {item.Nome}: {ObterRecomendacao(item.Nome, true)}");
                }
            }
        }

        if (possuiItensRegulares)
        {
            Console.WriteLine("  [ATENÇÃO] ITENS PARA REVISÃO PREVENTIVA:");

            foreach (ItemVistoria item in veiculo.VistoriaRealizada)
            {
                if (item.Status == "Regular")
                {
                    Console.WriteLine($"     - {item.Nome}: {ObterRecomendacao(item.Nome, false)}");
                }
            }
        }
    }

    private static string ObterRecomendacao(string nomeItem, bool reparoObrigatorio)
    {
        string acao;

        if (nomeItem == "Nível de Óleo do Motor")
        {
            acao = "verificar vazamentos, nível e prazo da troca do óleo";
        }
        else if (nomeItem == "Bateria e Sistema Elétrico")
        {
            acao = "testar bateria, alternador e conexões elétricas";
        }
        else if (nomeItem == "Documentação Regularizada")
        {
            acao = "regularizar documentos e débitos antes da negociação";
        }
        else if (nomeItem == "Estepe e Macaco")
        {
            acao = "calibrar o estepe e verificar o funcionamento do macaco";
        }
        else if (nomeItem == "Triângulo de Sinalização")
        {
            acao = "repor o equipamento obrigatório ausente ou danificado";
        }
        else if (nomeItem == "Ar Condicionado Funcional")
        {
            acao = "higienizar o sistema e verificar o gás refrigerante";
        }
        else if (nomeItem == "Kit Transmissão/Corrente")
        {
            acao = "ajustar e lubrificar a corrente e verificar o conjunto de transmissão";
        }
        else if (nomeItem == "Manetes de Freio/Embreagem")
        {
            acao = "regular os manetes e inspecionar cabos e acionamentos";
        }
        else if (nomeItem == "Pezinho Lateral")
        {
            acao = "verificar fixação, mola de retorno e sensor de segurança";
        }
        else if (nomeItem == "Tacógrafo")
        {
            acao = "aferir o tacógrafo e validar o certificado vigente";
        }
        else if (nomeItem == "Sistema de Freios a Ar")
        {
            acao = "inspecionar pressão, mangueiras, válvulas e possíveis vazamentos";
        }
        else
        {
            acao = "verificar travas, fixações e o estado de conservação da lona";
        }

        if (reparoObrigatorio)
        {
            return $"Executar reparo ou troca obrigatória; {acao}.";
        }

        return $"Executar revisão preventiva; {acao}.";
    }
}
