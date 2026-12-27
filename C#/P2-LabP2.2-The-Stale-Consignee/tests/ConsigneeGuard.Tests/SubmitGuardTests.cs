// Lab P2.2, step 2: your three test cases go here. Every name and time in them is invented.
// The first test is already true of the starter, and shows the shape.
public class SubmitGuardTests
{
    static readonly DateTimeOffset Now = new(2027, 10, 26, 8, 30, 0, TimeSpan.Zero);   // 10:30 in Cairo

    [Fact]
    public void A_draft_for_another_shipment_is_refused()
    {
        var live = new ErpShipment("NK-2766", "HAVEN DRIED FRUITS", Now.AddDays(-30));
        var draft = new CertificateDraft("NK-2767", "Haven Dried Fruits Ltd.", Now.AddHours(-1));

        var result = SubmitGuard.Check(draft, live, Now);

        Assert.False(result.Allowed);
    }

    // TODO: the incident of Tuesday 26 October (NK-2766)
    // TODO: "Haven Dried Fruits Ltd." in the draft against "HAVEN DRIED FRUITS" in the ERP
    // TODO: a consignee changed 20 hours ago, before the draft read the ERP
}
