using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Green_Economy
{
    public class API
    {
        private readonly HttpClient client = new HttpClient();
        private readonly string apiKey = "f8172f6dea3d6404dde029f2498c11a3b00647d8eaa3851a9e8a6e9601c53ffb";
        public API()
        {
            client.DefaultRequestHeaders.Add("X-API-Key", apiKey);
        }
        public async Task<List<Sensore>> GetSensoriDaLocation(Location location)
        {
            string url = $"https://api.openaq.org/v3/locations/{location.ID}";
            string json;
            List<Sensore> lista = new List<Sensore>();
            try
            {
                json = await client.GetStringAsync(url);
                JsonDocument doc = JsonDocument.Parse(json);
                var risultati = doc.RootElement.GetProperty("results")[0].GetProperty("sensors");

                foreach (var s in risultati.EnumerateArray())
                {
                    var parametro = new ParametroAmbientale();

                    if (s.TryGetProperty("parameter", out var p))
                    {
                        if (p.TryGetProperty("id", out var id))
                            parametro.ID = id.GetInt32();

                        if (p.TryGetProperty("name", out var name))
                            parametro.Nome = name.GetString();

                        if (p.TryGetProperty("units", out var units))
                            parametro.Unità = units.GetString();

                        if (p.TryGetProperty("displayName", out var disp))
                            parametro.Abbreviazione = disp.GetString();
                    }

                    
                    

                    

                    lista.Add(new Sensore
                    {
                        ID = s.GetProperty("id").GetInt32(),
                        Nome = s.GetProperty("name").GetString(),
                        Parametro = parametro,
                       
                    });
                }
            }
            catch(HttpRequestException e)
            {
                MessageBox.Show($"Errore caricamento sensori per location {location.ID}: {e.Message}");
            }
            
            
            return lista;
        }
        public async Task AggiornaValoriSensore(Sensore s)
        {
            string url = $"https://api.openaq.org/v3/sensors/{s.ID}";
            string json = await client.GetStringAsync(url);
            JsonDocument doc = JsonDocument.Parse(json);
            //var risultati = doc.RootElement.GetProperty("results")[0].GetProperty("latest");
            var risultati = doc.RootElement.GetProperty("results");

            if (risultati.GetArrayLength() == 0)
            {
                return;
            }

            var sensore = risultati[0];

            if (!sensore.TryGetProperty("latest", out var ultimo) || ultimo.ValueKind == JsonValueKind.Null)
            {
                return;
            }

            if (ultimo.TryGetProperty("value", out var valore))
            {
                s.Parametro.Valore = valore.GetDouble();
            }

            if (ultimo.TryGetProperty("datetime", out var datetime))
            {

                if (datetime.TryGetProperty("utc", out var utc))
                {
                    s.Parametro.Data = utc.GetDateTime();
                }



            }

            if (ultimo.TryGetProperty("cordinates", out var coordinate))
            {

                if (coordinate.TryGetProperty("latitude", out var latitudine))
                {
                    s.Parametro.Latitudine = latitudine.GetDouble();
                }

                if (coordinate.TryGetProperty("longitude", out var longitudine))
                {
                    s.Parametro.Longitudine = longitudine.GetDouble();
                }

            }

            double min = 0, max = 0, avg = 0;

            if (sensore.TryGetProperty("summary", out var summary))
            {
                if (summary.TryGetProperty("min", out var minProp))
                    min = minProp.GetDouble();

                if (summary.TryGetProperty("max", out var maxProp))
                    max = maxProp.GetDouble();

                if (summary.TryGetProperty("avg", out var avgProp))
                    avg = avgProp.GetDouble();

            }

            s.Parametro.Min = min;
            s.Parametro.Max = max;
            s.Parametro.Avg = avg;

        }

        public async Task<List<Location>> GetLocationsDaPaese(Paese p)
        {
            string url = $"https://api.openaq.org/v3/locations?countries_id={p.ID}&limit=200";
            string json = await client.GetStringAsync(url);
            JsonDocument doc = JsonDocument.Parse(json);
            var risultati = doc.RootElement.GetProperty("results");
            List<Location> lista = new List<Location>();
            foreach (var l in risultati.EnumerateArray())
            {
                lista.Add(new Location
                {
                    ID = l.GetProperty("id").GetInt32(),
                    Name = l.GetProperty("name").GetString(),
                    Locality = l.GetProperty("locality").GetString(),
                });
            }
            return lista;
        }

        public async Task<List<Paese>> GetPaesi()
        {
            string url = $"https://api.openaq.org/v3/countries";
            string json = await client.GetStringAsync(url);
            JsonDocument doc = JsonDocument.Parse(json);
            var risultati = doc.RootElement.GetProperty("results");
            List<Paese> paesi = new List<Paese>();
            foreach (var p in risultati.EnumerateArray())
            {
                paesi.Add(new Paese
                {
                    ID = p.GetProperty("id").GetInt32(),
                    Codice = p.GetProperty("code").ToString(),
                    Nome = p.GetProperty("name").GetString()
                });
            }
            return paesi;
        }
    }
}
