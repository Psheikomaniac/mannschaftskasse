using CsvHelper.Configuration;
using Mannschaftskasse.Services.CsvRecords;

namespace Mannschaftskasse.Services.CsvMaps;

public sealed class TransactionCsvMap : ClassMap<TransactionCsvRecord>
{
    public TransactionCsvMap()
    {
        Map(m => m.TeamId).Name("team_id");
        Map(m => m.TeamName).Name("team_name");
        Map(m => m.TransactionDate).Name("transaction_date");
        Map(m => m.TransactionAmount).Name("transaction_amount");
        Map(m => m.TransactionCurrency).Name("transaction_currency");
        Map(m => m.TransactionSubject).Name("transaction_subject");
        Map(m => m.BalanceTotal).Name("balance_total");
        // balance_filtered und search_params werden ignoriert
    }
}
