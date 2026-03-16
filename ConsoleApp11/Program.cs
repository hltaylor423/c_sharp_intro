using ConsoleApp11;

Cart cart1 = new Cart("1234");
cart1.AddItem("Lollypop", 1.00);
cart1.AddItem("Gum", .50);
cart1.AddItem("Soda", 2.25);

Console.WriteLine(cart1);
cart1.RemoveItem("Gum");
Console.WriteLine(cart1);