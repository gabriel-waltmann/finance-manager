namespace FinanceManager.Tests.Statements;

// Made-up custody statement lines. No real personal data.
public static class NubankCustodyFixture
{
  public const string Title = "Extrato de Custódia Custódia em: 08/12/2026";
  public const string HolderHeader = "Pessoa física titular CPF";
  public const string Holder = "Maria Exemplo 000.000.000-00";
  public const string Footer = "DOCUMENTO VALIDADO E AUTENTICADO POR:";

  public static List<string> Chrome() => [Title, HolderHeader, Holder];

  public static List<List<string>> Pages() =>
  [
    [
      Title,
      HolderHeader,
      Holder,
      "Endereço Rua Exemplo 100, Centro, Cidade - UF - CEP: E-mail maria@example.com",
      "Agência 0001 Cliente desde 01/01/2020",
      "Conta 1234567-8",
      "Resumo da posição consolidada",
      "Tipo de investimento Saldo bruto (R$) IR (R$) IOF (R$) Saldo líquido (R$)",
      "Caixinhas 1.300,00 12,00 0,10 1.287,90",
      "Tesouro Direto 100,00 2,50 0,00 97,30",
      "Bolsa de Valores 250,40 0,00 0,00 250,40",
      "Total geral 1.650,40 14,50 0,10 1.635,60",
      "Os valores de IR, IOF e saldo líquido são estimativas.",
      Footer,
      "Gerado em 08/12/2026 às 16h32",
      "Página 1 de 4"
    ],
    [
      .. Chrome(),
      "Custódia em Caixinhas",
      "Caixinha \"Reserva\"",
      "Tipo de Ativo Emissor Saldo Bruto (R$) IR (R$) IOF (R$) Saldo Líquido (R$) Disponível em",
      "RDB Resgate Imediato Nubank 1.000,00 10,00 0,00 990,00 No mesmo dia",
      "Total 1.000,00 10,00 0,00 990,00",
      "Caixinha \"Viagem\"",
      "Tipo de Ativo Emissor Saldo Bruto (R$) IR (R$) IOF (R$) Saldo Líquido (R$) Disponível em",
      "RDB Resgate Imediato Nubank 300,00 2,00 0,10 297,90 No mesmo dia",
      "Total 300,00 2,00 0,10 297,90",
      Footer,
      "Página 2 de 4"
    ],
    [
      .. Chrome(),
      "Custódia em Tesouro Direto",
      "Taxa B3 Estimada",
      "Tipo de Ativo Vencimento Quantidade Valor aplicado (R$) Saldo bruto (R$) IR (R$) IOF (R$) Saldo Líquido (R$) Disponível em",
      "(R$)",
      "Tesouro IPCA+",
      "15/05/2029 0,02 90,00 100,00 2,50 0,00 0,20 97,30 Até 1 dia útil",
      "2029",
      "Total 90,00 100,00 2,50 0,00 0,20 97,30",
      "* Deságio: valor de venda antecipada pode ser inferior ao valor aplicado.",
      Footer,
      "Página 3 de 4"
    ],
    [
      .. Chrome(),
      "Custódia em Bolsa de Valores",
      "Tipo de Ativo Emissor Quantidade Saldo bruto (R$) Disponível em",
      "Fundo Imobiliário (FII) Fundo Exemplo Renda (ABCD11) 10,00 95,40 Até 2 dias úteis",
      "Ação brasileira Empresa Exemplo (EXMP3) 5,00 155,00 Até 2 dias úteis",
      "Total 250,40",
      Footer,
      "Página 4 de 4"
    ]
  ];
}
