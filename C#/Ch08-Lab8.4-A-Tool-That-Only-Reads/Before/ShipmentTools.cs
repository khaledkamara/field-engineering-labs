using Microsoft.Data.SqlClient;   // (not printed in the workbook; the draft needs it to build)

// Fady's draft
public sealed class ShipmentTools(string connectionString)
{
    // get_shipment: "Returns everything about a shipment, so the model has full context."
    public async Task<Dictionary<string, object>> GetShipmentAsync(string shipNo, string? filter = null)
    {
        var sql = "SELECT * FROM ext.Shipments s JOIN ext.Buyers b ON b.CUST_CODE = s.CUST_CODE " +
                  "WHERE s.SHIP_NO = '" + shipNo + "'" + (filter is null ? "" : " AND " + filter);
        await using var conn = new SqlConnection(connectionString);   // the board's connection string
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        await using var reader = await cmd.ExecuteReaderAsync();
        var row = new Dictionary<string, object>();
        if (await reader.ReadAsync())
            for (var i = 0; i < reader.FieldCount; i++) row[reader.GetName(i)] = reader.GetValue(i);
        return row;
    }

    // mark_document_ready: "Ticks a document on the board when the model is sure."
    public Task MarkDocumentReadyAsync(string shipNo, string docType) =>
        Task.CompletedTask;   // TODO: call the board's API
}
