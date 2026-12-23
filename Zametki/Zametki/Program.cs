namespace Zametki
{
	internal class Program
	{
		static void Main(string[] args)
		{

		}
		static void Output(Dictionary<string, string> Vivod)
		{
			foreach (var kvp in Vivod)
			{
				Console.WriteLine($"{kvp.Key}: {kvp.Value}");
			}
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

		static void Search(Dictionary<string, string> Vivod)
		{
			Console.WriteLine("Напишите заголовок для поиска");
			string poisk = Console.ReadLine();
			foreach (var kvp in Vivod)
			{
				if (poisk == kvp.Key) 
				{
					Console.WriteLine($"{kvp.Key}: {kvp.Value}");
                }
				else
				{
					Console.WriteLine("Нет подходящих заголовков");
				}
			}
		}
	


		static void DelZametki(ref Dictionary<string, string> zametki)
		{
			Console.WriteLine("Напишите что удалить");
			string del = Console.ReadLine();
			zametki.Remove(del);


		}

	}
}
