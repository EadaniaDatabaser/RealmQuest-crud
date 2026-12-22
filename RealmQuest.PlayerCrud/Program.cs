using Microsoft.Data.Sqlite;

// Kør eksemplet, og se hvordan rækker fra Player-tabellen bliver til Player-objekter.
foreach (Player player in GetAllPlayers())
{
    Console.WriteLine($"{player.PlayerID}: {player.Username} ({player.Email})");
}

// Implementér de fire øvrige metoder. Åbn en forbindelse i hver metode.
// Player? GetPlayerById(long id) - returnér null ved et ukendt ID.
// long CreatePlayer(Player player) - returnér det nye PlayerID.
// bool UpdatePlayer(Player player) - gem Username og Email, og kontrollér antal ændrede rækker.
// bool DeletePlayer(long id) - slet ud fra ID, og kontrollér antal slettede rækker.

// Afprøv metoderne her i Program.cs med et ukendt ID, et dubletnavn og et navn med apostrof.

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
