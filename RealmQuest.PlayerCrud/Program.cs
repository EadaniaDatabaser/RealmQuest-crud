using Microsoft.Data.Sqlite;

const int UniqueConstraint = 2067;

foreach (Player existingPlayer in GetAllPlayers())
{
    Console.WriteLine($"{existingPlayer.PlayerID}: {existingPlayer.Username} ({existingPlayer.Email})");
}

long unknownId = -1;
Console.WriteLine($"Ukendt ID giver null: {GetPlayerById(unknownId) is null}");
Console.WriteLine($"Opdatering af ukendt ID: {UpdatePlayer(new Player { PlayerID = unknownId })}");
Console.WriteLine($"Sletning af ukendt ID: {DeletePlayer(unknownId)}");

string suffix = Guid.NewGuid().ToString("N");
var player = new Player
{
    Username = $"O'Connor_{suffix}",
    Email = $"player_{suffix}@example.com",
    CreatedDate = DateTime.Today.ToString("yyyy-MM-dd")
};

player.PlayerID = CreatePlayer(player);
Console.WriteLine($"Oprettet PlayerID: {player.PlayerID}");
Console.WriteLine($"Hentet brugernavn: {GetPlayerById(player.PlayerID)?.Username}");

try
{
    var duplicate = new Player
    {
        Username = player.Username,
        Email = $"duplicate_{suffix}@example.com",
        CreatedDate = player.CreatedDate
    };

    CreatePlayer(duplicate);
}
catch (SqliteException ex) when (ex.SqliteExtendedErrorCode == UniqueConstraint)
{
    Console.WriteLine("Brugernavnet eller e-mailadressen er allerede i brug.");
}

player.Email = $"updated_{suffix}@example.com";
Console.WriteLine($"E-mail i objektet: {player.Email}");
Console.WriteLine($"E-mail i databasen før UPDATE: {GetPlayerById(player.PlayerID)?.Email}");

Console.WriteLine($"Player opdateret: {UpdatePlayer(player)}");
Console.WriteLine($"E-mail i databasen efter UPDATE: {GetPlayerById(player.PlayerID)?.Email}");

Console.WriteLine($"Player slettet: {DeletePlayer(player.PlayerID)}");
Console.WriteLine($"Opslag efter sletning giver null: {GetPlayerById(player.PlayerID) is null}");

static List<Player> GetAllPlayers()
{
    using var connection = new SqliteConnection(GetConnectionString());
    connection.Open();

    using var command = connection.CreateCommand();
    command.CommandText = "SELECT PlayerID, Username, Email, CreatedDate FROM Player ORDER BY PlayerID;";

    using var reader = command.ExecuteReader();
    var players = new List<Player>();
    while (reader.Read())
    {
        players.Add(ReadPlayer(reader));
    }

    return players;
}

static Player ReadPlayer(SqliteDataReader reader)
{
    return new Player
    {
        PlayerID = reader.GetInt64(0),
        Username = reader.GetString(1),
        Email = reader.GetString(2),
        CreatedDate = reader.GetString(3)
    };
}

static string GetConnectionString()
{
    string databasePath = Path.Combine(AppContext.BaseDirectory, "RealmQuest.db");

    var builder = new SqliteConnectionStringBuilder
    {
        DataSource = databasePath,
        Mode = SqliteOpenMode.ReadWrite,
        ForeignKeys = true
    };

    return builder.ToString();
}

static Player? GetPlayerById(long id)
{
    using var connection = new SqliteConnection(GetConnectionString());
    connection.Open();

    using var command = connection.CreateCommand();
    command.CommandText = """
        SELECT PlayerID, Username, Email, CreatedDate
        FROM Player
        WHERE PlayerID = @id;
        """;
    command.Parameters.AddWithValue("@id", id);

    using var reader = command.ExecuteReader();
    if (reader.Read())
    {
        return ReadPlayer(reader);
    }

    return null;
}

static long CreatePlayer(Player player)
{
    using var connection = new SqliteConnection(GetConnectionString());
    connection.Open();

    using var command = connection.CreateCommand();
    command.CommandText = """
        INSERT INTO Player (Username, Email, CreatedDate)
        VALUES (@username, @email, @createdDate);
        """;
    command.Parameters.AddWithValue("@username", player.Username);
    command.Parameters.AddWithValue("@email", player.Email);
    command.Parameters.AddWithValue("@createdDate", player.CreatedDate);

    if (command.ExecuteNonQuery() != 1)
    {
        throw new InvalidOperationException("Spilleren blev ikke oprettet.");
    }

    using var getId = connection.CreateCommand();
    getId.CommandText = "SELECT last_insert_rowid();";
    return (long)getId.ExecuteScalar()!;
}

static bool UpdatePlayer(Player player)
{
    using var connection = new SqliteConnection(GetConnectionString());
    connection.Open();

    using var command = connection.CreateCommand();
    command.CommandText = """
        UPDATE Player
        SET Username = @username, Email = @email
        WHERE PlayerID = @id;
        """;
    command.Parameters.AddWithValue("@username", player.Username);
    command.Parameters.AddWithValue("@email", player.Email);
    command.Parameters.AddWithValue("@id", player.PlayerID);

    return command.ExecuteNonQuery() == 1;
}

static bool DeletePlayer(long id)
{
    using var connection = new SqliteConnection(GetConnectionString());
    connection.Open();

    using var command = connection.CreateCommand();
    command.CommandText = "DELETE FROM Player WHERE PlayerID = @id;";
    command.Parameters.AddWithValue("@id", id);

    return command.ExecuteNonQuery() == 1;
}
