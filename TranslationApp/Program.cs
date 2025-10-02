using System;
using System.Threading.Tasks;
using Translation.LocalAI;
using Translation.Adapters;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;


namespace TranslationApp
{
    class Program
    {
        static async Task Main(string[] args)
        {
            ITranslator translator = new LocalLlmAdapter("qwen2.5:3b-instruct");

            Console.WriteLine("Enkele vertaling (druk Enter) of typ 2 voor demo batch:");
            string keuze = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(keuze)) keuze = "1";

            if (keuze == "2")
            {
                // Demo batch
                var items = new[]
                {
                    ("boek","NL","EN","ERP"),
                    ("tafel","NL","EN","CRM"),
                    ("order","EN","NL","CRM")
                };

                foreach (var (term, from, to, ctx) in items)
                {
                    string v = await translator.TranslateAsync(term, from, to, ctx);
                    Console.WriteLine($"{term} [{from}->{to}] ({ctx}): {v}");
                }
            }
            else
            {
                // Doorlopende invoerlus
                while (true)
                {
                    Console.WriteLine("Type input: term#van#naar#context (of 'exit' om te stoppen)");
                    string input = Console.ReadLine() ?? "";

                    if (string.IsNullOrWhiteSpace(input) ||
                        input.Trim().Equals("exit", StringComparison.OrdinalIgnoreCase))
                        break;

                    var parts = input.Split('#');

                    if (parts.Length < 3)
                    {
                        Console.WriteLine("Ongeldige invoer. Voorbeeld: boek#NL#EN#ERP");
                        continue;
                    }

                    string term = parts[0];
                    string from = parts[1];
                    string to = parts[2];
                    string ctx = parts.Length > 3 ? parts[3] : "";

                    string v = await translator.TranslateAsync(term, from, to, ctx);
                    Console.WriteLine($"Vertaling: {v}");
                }
            }

            Console.WriteLine("Klaar. Druk een toets om te sluiten.");
            Console.ReadKey();
        }
    }
}
