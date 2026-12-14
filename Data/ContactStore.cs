using System.Globalization;
using Microsoft.Data.Sqlite;

namespace InterlockBlock.Data;

public sealed class ContactStore(string databasePath)
{
    private readonly string _connectionString = new SqliteConnectionStringBuilder
    {
        DataSource = databasePath
    }.ToString();

    public async Task InitializeAsync()
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS contact_requests (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                name TEXT NOT NULL,
                email TEXT NOT NULL,
                phone TEXT,
                project_type TEXT,
                message TEXT NOT NULL,
                submitted_at TEXT NOT NULL
            );
            """;
        await command.ExecuteNonQueryAsync();
    }

    public async Task SaveAsync(ContactRequest request)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO contact_requests (name, email, phone, project_type, message, submitted_at)
            VALUES ($name, $email, $phone, $project_type, $message, $submitted_at);
            """;
        command.Parameters.AddWithValue("$name", request.Name.Trim());
        command.Parameters.AddWithValue("$email", request.Email.Trim());
        command.Parameters.AddWithValue("$phone", (object?)request.Phone?.Trim() ?? DBNull.Value);
        command.Parameters.AddWithValue("$project_type", (object?)request.ProjectType?.Trim() ?? DBNull.Value);
        command.Parameters.AddWithValue("$message", request.Message.Trim());
        command.Parameters.AddWithValue("$submitted_at", DateTimeOffset.UtcNow.ToString("O", CultureInfo.InvariantCulture));
        await command.ExecuteNonQueryAsync();
    }

    public async Task<ContactReport> GetReportAsync()
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        await using var totalsCommand = connection.CreateCommand();
        totalsCommand.CommandText = """
            SELECT COUNT(*),
                   COALESCE(SUM(CASE WHEN submitted_at >= $month_start THEN 1 ELSE 0 END), 0)
            FROM contact_requests;
            """;
        var now = DateTimeOffset.UtcNow;
        var monthStart = new DateTimeOffset(now.Year, now.Month, 1, 0, 0, 0, TimeSpan.Zero);
        totalsCommand.Parameters.AddWithValue("$month_start", monthStart.ToString("O", CultureInfo.InvariantCulture));
        await using var totalsReader = await totalsCommand.ExecuteReaderAsync();
        await totalsReader.ReadAsync();
        var total = totalsReader.GetInt32(0);
        var thisMonth = totalsReader.GetInt32(1);
        await totalsReader.DisposeAsync();

        await using var requestsCommand = connection.CreateCommand();
        requestsCommand.CommandText = """
            SELECT id, name, email, phone, project_type, message, submitted_at
            FROM contact_requests
            ORDER BY id DESC
            LIMIT 100;
            """;
        await using var reader = await requestsCommand.ExecuteReaderAsync();
        var requests = new List<ContactSubmission>();
        while (await reader.ReadAsync())
        {
            requests.Add(new ContactSubmission(
                reader.GetInt64(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.IsDBNull(3) ? null : reader.GetString(3),
                reader.IsDBNull(4) ? null : reader.GetString(4),
                reader.GetString(5),
                DateTimeOffset.Parse(reader.GetString(6), CultureInfo.InvariantCulture)));
        }

        return new ContactReport(total, thisMonth, requests);
    }
}

public sealed record ContactRequest(
    string Name,
    string Email,
    string? Phone,
    string? ProjectType,
    string Message);

public sealed record ContactSubmission(
    long Id,
    string Name,
    string Email,
    string? Phone,
    string? ProjectType,
    string Message,
    DateTimeOffset SubmittedAt);

public sealed record ContactReport(
    int TotalInquiries,
    int ThisMonth,
    IReadOnlyList<ContactSubmission> RecentInquiries);
