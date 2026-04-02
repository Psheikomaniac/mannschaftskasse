using CsvHelper.Configuration;
using Mannschaftskasse.Services.CsvRecords;

namespace Mannschaftskasse.Services.CsvMaps;

// ACHTUNG: SpielerPlus schreibt "penatly" statt "penalty" - Spaltennamen exakt so übernehmen!
public sealed class PunishmentCsvMap : ClassMap<PunishmentCsvRecord>
{
    public PunishmentCsvMap()
    {
        Map(m => m.TeamId).Name("team_id");
        Map(m => m.TeamName).Name("team_name");
        Map(m => m.PenatlyCreated).Name("penatly_created");
        Map(m => m.PenatlyUser).Name("penatly_user");
        Map(m => m.PenatlyReason).Name("penatly_reason");
        Map(m => m.PenatlyArchived).Name("penatly_archived");
        Map(m => m.PenatlyPaid).Name("penatly_paid");
        Map(m => m.PenatlyAmount).Name("penatly_amount");
        Map(m => m.PenatlyCurrentcy).Name("penatly_currency");
        // penatly_subject und search_params werden ignoriert (immer leer)
    }
}
