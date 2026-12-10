# Example files

Mock samples of every file the app receives. All names, amounts, identifiers and
documents here are made up. Keep it that way: never put real data in this folder.

Real files to import go in `imports/` at the repository root. That folder is
listed in `.gitignore`, so its contents are never committed.

| File | Source | Imported as | Notes |
| --- | --- | --- | --- |
| `nubank-credit-card.csv` | Nubank credit card bill export | Transaction upload, category `CreditCard` | Headers `date,title,amount`; dates `yyyy-MM-dd`; amounts use `75,61` or `75.61`. Positive amounts become expenses. |
| `nubank-account-extrato.csv` | Nubank checking account statement export | Transaction upload, category `Extrato` | Headers `Data,Valor,Identificador,Descrição`; dates `dd/MM/yyyy`; signed amounts with `.` decimals. |
| `nubank-extrato-de-custodia.pdf` | Nubank "Extrato de Custódia" (investments) | Wallet statement import | Same content as the parser test fixture (`NubankCustodyFixture`). Parsed by `NubankCustodyStatementParser`. |
| `mercado-bitcoin-investimentos.csv` | Mercado Bitcoin "Extrato - Investimentos" export | Not supported yet | Headers `Data,Descrição,Highlight,Moeda,Quantidade (ativo),Saldo (ativo),Valor R$,Saldo em conta R$`; dates `dd/MM/yyyy HH:mm:ss`. |
