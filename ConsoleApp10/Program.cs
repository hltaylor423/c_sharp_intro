using ConsoleApp10;

// Create instance of person 
Person first_person = new Person(); //Using default constuctor uses all default instance fields
first_person.SetFirstName("John");
first_person.SetLastName("Smith");
first_person.SetAge(54);
Console.WriteLine($"The person's name is {first_person.GetFirstName()} {first_person.GetLastName()}");
Console.WriteLine(first_person.ToString());

Person second_person = new Person("Jane", "Doe", 50);
Console.WriteLine($"The person's name is {second_person.GetFirstName()} {second_person.GetLastName()}");
second_person.SetLastName("Smith");
Console.WriteLine(second_person.ToString());
Console.WriteLine($"The person's name is now {second_person.GetFirstName()} {second_person.GetLastName()}");

Student first_student = new Student("Amy", "Smith", 30, 3.8);
Console.WriteLine(first_student);


Book book1 = new Book();
book1.NumPages = 100;
Console.WriteLine(book1.NumPages);