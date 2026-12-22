namespace Zametki
{
	internal class Program
	{
		static void Main(string[] args)
		{
			Console.WriteLine("Приложение 'Заметки'");
			Dictionary<string,string> zametki = new Dictionary<string,string>();
			AddZametki(ref zametki);
			foreach (var kvp in zametki)
			{
				Console.WriteLine($"{kvp.Key}, {kvp.Value}");
			}

			view(zametki);
		}
		static Dictionary<string, string> AddZametki(ref Dictionary<string, string> zametki)
		{
			Console.WriteLine("Напишите заголовок");
			string zagol = Console.ReadLine();
			Console.WriteLine("Напишите текст");
			string text = Console.ReadLine();
			zametki.Add(zagol, text);
			return zametki;
		}

		static void view(Dictionary<string,string> zametki)
		{
			

		}
		

	}
}
