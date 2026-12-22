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
	}
}
