using Microsoft.Data.SqlClient;
using MQTTnet;
using MQTTnet.Client;
using System.Text;
using System.Text.Json;

string Broker = "broker.hivemq.com";
int Porta = 1883;
string Topic = "IAL/2IOT";

const string connString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\bassos\\Downloads\\Progetto-NasoV0.1-20260427T110820Z-3-001\\Progetto-NasoV0.1\\Database\\DataBaseNas.mdf;Integrated Security=True;Connect Timeout=30";

var factory = new MqttFactory();
var mqttClient = factory.CreateMqttClient();

var options = new MqttClientOptionsBuilder()
    .WithTcpServer(Broker, Porta)
    .WithCleanSession()
    .Build();

mqttClient.ApplicationMessageReceivedAsync += async e =>
{
    string json = Encoding.UTF8.GetString(e.ApplicationMessage.PayloadSegment);
    Console.WriteLine($"\nDati ricevuti: {json}");

    try
    {
        var jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var dati = JsonSerializer.Deserialize<NasoneDati>(json, jsonOptions);
        if (dati == null) return;

        using var conn = new SqlConnection(connString);
        conn.Open();
        Console.WriteLine("Connessione al DB riuscita!");

        var sensori = GetSensori(conn, dati.idDispositivo);

        if (sensori.TryGetValue("Temperatura", out string idTemp))
            SalvaLettura(conn, idTemp, dati.temperatura);

        if (sensori.TryGetValue("Umidita", out string idUmid))
            SalvaLettura(conn, idUmid, dati.umidita);

        if (sensori.TryGetValue("CO2", out string idCO2))
            SalvaLettura(conn, idCO2, dati.co2);

        if (sensori.TryGetValue("Luce", out string idLuce))
            SalvaLettura(conn, idLuce, dati.luce);

        if (sensori.TryGetValue("Suono", out string idSuono))
            SalvaLettura(conn, idSuono, dati.suono);

        if (sensori.TryGetValue("QualitaAria", out string idAria))
            SalvaLettura(conn, idAria, dati.qualitaAria);

        if (sensori.TryGetValue("Latitudine", out string idLat))
            SalvaLettura(conn, idLat, dati.latitudine);

        if (sensori.TryGetValue("Longitudine", out string idLon))
            SalvaLettura(conn, idLon, dati.longitudine);

        Console.WriteLine($"Salvato nel DB alle {DateTime.Now:HH:mm:ss}\n");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Errore: {ex.Message}");
    }

    await Task.CompletedTask;
};

await mqttClient.ConnectAsync(options);
Console.WriteLine("Connesso al Broker!");

var emptyMessage = new MqttApplicationMessageBuilder()
    .WithTopic(Topic)
    .WithPayload("")
    .WithRetainFlag(true)
    .Build();

await mqttClient.PublishAsync(emptyMessage)
;
await mqttClient.SubscribeAsync(Topic);
Console.WriteLine($"In ascolto su: {Topic}\n");

Console.ReadLine();
await mqttClient.DisconnectAsync();
Console.WriteLine("Disconnesso.");

static Dictionary<string, string> GetSensori(SqlConnection conn, string idDispositivo)
{
    var result = new Dictionary<string, string>();

    string sql = @"SELECT s.Id, t.Nome 
                   FROM Sensori s
                   JOIN TipiSensore t ON s.IdTipoSensore = t.Id
                   WHERE s.IdDispositivo = @idDispositivo";

    using var cmd = new SqlCommand(sql, conn);
    cmd.Parameters.AddWithValue("@idDispositivo", idDispositivo);

    using var reader = cmd.ExecuteReader();
    while (reader.Read())
        result[reader.GetString(1)] = reader.GetString(0);

    return result;
}

static void SalvaLettura(SqlConnection conn, string idSensore, float valore)
{
    string sql = "INSERT INTO Letture (IdSensore, Valore) VALUES (@idSensore, @valore)";
    using var cmd = new SqlCommand(sql, conn);
    cmd.Parameters.AddWithValue("@idSensore", idSensore);
    cmd.Parameters.AddWithValue("@valore", valore);
    cmd.ExecuteNonQuery();
}

class NasoneDati
{
    public string idDispositivo { get; set; }
    public float temperatura { get; set; }
    public float umidita { get; set; }
    public float luce { get; set; }
    public float co2 { get; set; }
    public float suono { get; set; }
    public float qualitaAria { get; set; }
    public float latitudine { get; set; }
    public float longitudine { get; set; }
}
