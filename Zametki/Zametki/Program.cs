namespace Zametki
{
	internal class Program
	{
		static void Main(string[] args)
		{
			Dictionary<string,string> zametki = new Dictionary<string,string>();
			bool exit = true;
			Console.WriteLine("Заметки");
			Console.WriteLine();
			while (exit)
			{
				Console.WriteLine("1. Добавить");
				Console.WriteLine("2. Посмотреть");
				Console.WriteLine("3. Поиск");
				Console.WriteLine("4. Удалить");
				Console.WriteLine("5. Выход");
				string choice = Console.ReadLine();
				if (choice == "1")
				{
					AddZametki(ref zametki);
				}
				else if (choice == "2")
				{
					Output(zametki);
				}
				else if (choice == "3")
				{
					Search(zametki);
				}
				else if (choice == "4")
				{
					DelZametki(ref zametki);
				}
				else if (choice == "5")
				{
					Console.WriteLine("Пока");
					exit = false;
				}
				else
				{
					Console.WriteLine("Нету такого варианта");
				}

			}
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
