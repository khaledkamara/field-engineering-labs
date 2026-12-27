// dotnet add package SSH.NET
using Renci.SshNet;

// (The workbook prints Drop as a bare method. Here it sits in a class so the project builds.)
public static class DattelhausDrop
{
    public static void Drop(SftpClient sftp, string po, string docType, string localPath)
    {
        var name = $"NKH_{po}_{docType}_{DateTime.UtcNow:yyyyMMddHHmmss}.pdf";
        using var file = File.OpenRead(localPath);
        sftp.UploadFile(file, $"/test/inbound/{name}");
    }
    // called in a loop: on any exception, call Drop again, up to three times
}
