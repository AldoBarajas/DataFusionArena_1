using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.IO;

namespace DataFusionArena_1
{
	internal class Program
	{
		static void Main(string[] args)
		{
			var data = new List<DataItem>();

			string jsonPath = "Data/users.json";
			string json = File.ReadAllText(jsonPath);

			var users = JsonSerializer.Deserialize<List<UserJson>>(json);

			foreach (var u in users)
			{
				data.Add(new DataItem
				{
					Id = u.id.ToString(),
					Nombre = u.name,
					Categoria = u.company.name
				});
			}

			Console.WriteLine($"JSON cargado: {data.Count} registros");

			string csvPath = "Data/iris.csv";
			var lines = File.ReadAllLines(csvPath);

			for (int i = 1; i < lines.Length; i++) // saltar encabezado
			{
				var parts = lines[i].Split(',');

				data.Add(new DataItem
				{
					Id = i.ToString(),
					Nombre = parts[0], // sepal_length
					Categoria = parts[4] // species
				});
			}

			Console.WriteLine($"Total registros combinados: {data.Count}");
		}
		public class UserJson
		{
			public int id { get; set; }
			public string name { get; set; }
			public Company company { get; set; }
		}

		public class Company
		{
			public string name { get; set; }
		}
	}
}
