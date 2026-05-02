string[] productNames = new string[] { "Laptop", "Smartphone", "Monitor", "Headphones", "Game controller" };

int[] productPrice = new int[] { 1000, 500, 300, 150, 200 };
int[] unitSold = new int[] { 10, 20, 15, 25, 5 };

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