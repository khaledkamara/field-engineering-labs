using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

int failed = 0;
foreach (var path in Directory.GetFiles("houses", "*.json").Order())
{
    var errors = HouseConfigValidator.Validate(File.ReadAllText(path));
    Console.WriteLine($"{Path.GetFileName(path)}: {(errors.Count == 0 ? "OK" : $"{errors.Count} error(s)")}");
    foreach (var e in errors) Console.WriteLine($"  - {e}");
    if (errors.Count > 0) failed++;
}
return failed == 0 ? 0 : 1;

public sealed record QuarantineOffice(string BookingChannel, int LeadHours, string Confirmation, string Results);
public sealed record Owners(string? Quarantine, string? Link, string? House);
public sealed record HouseConfig(string HouseCode, QuarantineOffice? Quarantine, string LinkProfile,
    string LaptopId, string ShiftStart, string? ChampionStaffNo, Owners? Owners);

public static class HouseConfigValidator
{
    static readonly string[] LinkProfiles = ["strong", "intermittent", "slow_intermittent"];
    static readonly string[] Sources = ["email", "email_pdf_list", "paper_scan", "phone_entry", "weekly_sheet_email"];
    static readonly Regex NakhlaStaff = new(@"^N\d{4}$");
    static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow // an unknown key is a fork in disguise
    };

    public static List<string> Validate(string json)
    {
        HouseConfig? c;
        try { c = JsonSerializer.Deserialize<HouseConfig>(json, Options); }
        catch (JsonException e) { return [$"Not a house configuration: {e.Message}"]; }
        if (c is null) return ["Empty file."];
        var errors = new List<string>();
        // TODO 1: the lead time is at least 72 hours (ADR-0027): a house may raise it, never lower it
        // TODO 2: the link profile, the confirmation source and the results source come from the allowed lists
        // TODO 3: a champion, and an owner for each group of fields, by Nakhla staff number
        return errors;
    }
}
