using System.Text.RegularExpressions;

public sealed record ErpShipment(string Ref, string Consignee, DateTimeOffset ConsigneeUpdatedUtc);
public sealed record CertificateDraft(string Ref, string Consignee, DateTimeOffset ErpReadUtc);
public sealed record GuardResult(bool Allowed, bool Highlight, string Reason);

public static class SubmitGuard
{
    public static GuardResult Check(CertificateDraft draft, ErpShipment live, DateTimeOffset nowUtc)
    {
        if (draft.Ref != live.Ref)
            return new(false, true, "The draft and the ERP record are different shipments.");
        // TODO 1: refuse if the consignee changed in the ERP after the draft read it
        // TODO 2: refuse if the consignee names differ after Normalise
        // TODO 3: allow, but highlight, if the consignee changed in the last 24 hours
        return new(true, false, "Consignee matches the ERP.");
    }

    static string Normalise(string name)
    {
        var s = Regex.Replace(name.ToUpperInvariant(), @"[.,]", " ");
        s = Regex.Replace(s, @"\b(LLC|L L C|LTD|WLL|CO)\b", " ");
        return Regex.Replace(s, @"\s+", " ").Trim();
    }
}
