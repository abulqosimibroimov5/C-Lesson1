//Zadacha1
string a = "salom";
Console.WriteLine(a + " " + a);

//Zadacha2
string name = Console.ReadLine();
string surname = Console.ReadLine();
Console.WriteLine("Donishju: "+ name + surname + " ");

//Zadacha3
string game = Console.ReadLine();
Console.WriteLine($"Man bozii {game} dust medoram");

//Zadacha4
string b = Console.ReadLine();
Console.WriteLine("********");
Console.WriteLine("*"+ b +"*");
Console.WriteLine("********");

//Zadacha5
int num = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Peshina: " + (num-1));
Console.WriteLine("Badina: " + (num+1));

//Zadacha6
int year = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Shumo" + (2026-year));

//Zadacha7
int Odam = Convert.ToInt32(Console.ReadLine());
int pizza = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Har kas" + (Odam/pizza) + "kuska");

//Zadacha8
int hour = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Daqiqa" + (hour*60));
Console.WriteLine("Soniya" + (hour*3600));

//Zadacha9
double price = double.Parse(Console.ReadLine());
int count = int.Parse(Console.ReadLine());
Console.WriteLine("Hamagi" + (price*count));

//Zadacha10
int x = Convert.ToInt32(Console.ReadLine());
int y = Convert.ToInt32(Console.ReadLine());
int change = x;
x = y;
y = change;
Console.WriteLine("a = " + x);
Console.WriteLine("b = " + y);