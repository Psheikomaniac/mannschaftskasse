using CsvHelper.Configuration;
using Mannschaftskasse.Services.CsvRecords;

namespace Mannschaftskasse.Services.CsvMaps;

public sealed class DueCsvMap : ClassMap<DueCsvRecord>
{
    public DueCsvMap()
    {
        Map(m => m.TeamId).Name("team_id");
        Map(m => m.TeamName).Name("team_name");
        Map(m => m.DueName).Name("due_name");
        Map(m => m.DueCreated).Name("due_created");
        Map(m => m.DueAmount).Name("due_amount");
        Map(m => m.DueCurrency).Name("due_currency");
        Map(m => m.DueArchived).Name("due_archived");
        Map(m => m.UserId).Name("user_id");
        Map(m => m.Username).Name("username");
        Map(m => m.UserPaid).Name("user_paid");
        Map(m => m.UserPaymentDate).Name("user_payment_date");
        // search_params wird ignoriert (kein Property im DTO)
    }
}
