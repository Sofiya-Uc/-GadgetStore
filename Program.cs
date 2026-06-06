string again;
do
{

	Console.WriteLine("Enter the number of products: ");
	int productCount = int.Parse(Console.ReadLine()!);

	string[] productNames = new string[productCount];
	int[] productPrice = new int[productCount];
	int[] unitSold = new int[productCount];

	for (int i = 0; i < productCount; i++)
	{
		Console.WriteLine($"\nEnter the name of product {i + 1}: ");
		productNames[i] = Console.ReadLine()!;

		bool validInput;
		do
		{
			Console.WriteLine($"Enter the price of {productNames[i]}: ");
			validInput = int.TryParse(Console.ReadLine(), out productPrice[i]);
			if (!validInput)
			{
				Console.WriteLine("Invalid input. Please enter a valid integer for the price.");
			}
		} while (!validInput);

		do
		{
			Console.WriteLine($"Enter the units sold for {productNames[i]}: ");
			validInput = int.TryParse(Console.ReadLine()!, out unitSold[i]);
			if (!validInput)
			{
				Console.WriteLine("Invalid input. Please enter a valid integer for the Unit sold,");
			}

		} while (!validInput);
	}

	Console.Clear();
	Console.WriteLine("\t\t===== GADGET STORE SALES =====\n");

	Console.WriteLine($"{"Product",-20}{"Price",-15}{"Units Sold",-15}{"Total Sales",-15}");

	int totalRevenue = 0;

	int highestSold = 0;
	string mostSoldProduct = "";
	for (int i = 0; i < productNames.Length; i++)
	{
		string currentProduct = productNames[i];
		int currentPrice = productPrice[i];
		int currentUnitsSold = unitSold[i];

		int totalSales = currentPrice * currentUnitsSold;
		totalRevenue += totalSales;

		if (currentUnitsSold > highestSold)
		{
			highestSold = currentUnitsSold;
			mostSoldProduct = currentProduct;
		}
		Console.WriteLine($"{currentProduct,-20}{currentPrice,-15}{currentUnitsSold,-15}{totalSales,-15}");
	}
	Console.WriteLine($"\nTotal Revenue: {totalRevenue}");
	Console.WriteLine($"Most Sold Product: {mostSoldProduct} with {highestSold} units sold");

	Console.WriteLine("\nDo you want to enter another set of products? (yes/no): ");
	again = Console.ReadLine()!;

} while (again == "yes");

Console.WriteLine("Thank you for using Gadget Store!");
Console.ReadKey();