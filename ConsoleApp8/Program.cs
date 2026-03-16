// // Lists (dynamic) 
// List<int> myInts = new List<int>();

// myInts.Add(1);
// myInts.Add(2);
// myInts.Add(3);
// myInts.Add(4);
// myInts.Add(4);

// Console.WriteLine(myInts.Capacity);
// Console.WriteLine(myInts.BinarySearch(4));

// Dictionary<int, string> students = new Dictionary<int, string>();
// students.Add(2345, "Bob");
// students.Add(2346, "Alice");
// students.Add(2347, "Cathy");

// Console.WriteLine(students[2345]);

// bool attendance = students.ContainsValue("Alice");
// if (attendance)
// {
//     Console.WriteLine($"Alice was present in class today.");
// }

// Create CLI app to mangage a contact list
// The app will allow users to create, retrieve, update, and delete users
// Use a dictionary where the key is contact's name and value is phone number 
// Display a menu with the following options: 
//1. Add Contact
//2. View Contact
//3. Update Contact 
//4. Delete Contact 
//5. List All Contacts 
//6. Exit

Dictionary<int, string> menu_options = new Dictionary<int, string>
{
    {1, "Add Contact"},
    {2, "View Contact"},
    {3, "Update Contact"},
    {4, "Delete Contact"},
    {5, "List All Contacts"},
    {6, "Exit"}
};

bool close_app = false;
int action = 0;
List<int> valid_opts = menu_options.Keys.ToList();
Dictionary<string, string> contacts = new Dictionary<string, string>();

do
{
    Console.WriteLine("Please select and option from the menu. Type the number to proceed with action.");
    foreach(var option in menu_options)
    {
        Console.WriteLine($"{option.Key}. {option.Value}");
    }
    string input = Console.ReadLine();

    if (int.TryParse(input, out action) & menu_options.ContainsKey(action))
    {
        Console.WriteLine($"You have chosen {menu_options[action]}");
        if (action == 1)
        {
            Console.WriteLine("Please enter contact's name");
            string name = Console.ReadLine();

            Console.WriteLine("Please enter contact's phone number");
            string phone_num = Console.ReadLine();
            
            contacts.Add(name.ToLower().Trim(), phone_num.Trim());
        }
        else if (action == 2)
        {
            Console.WriteLine("Please enter the name of the contact you would like to view: ");
            string contact_name = Console.ReadLine().ToLower().Trim();
            if (contacts.ContainsKey(contact_name))
            {
                Console.WriteLine($"Contact Phone: {contact_name}, Contact Name: {contacts[contact_name]}");

            }
            else
            {
                Console.WriteLine("No contact found with that name.");
            }
        } else if (action == 3)
        {
            Console.WriteLine("Please enter the name of the contact you would like to update: ");
            string contact_name = Console.ReadLine().ToLower().Trim();
            if (contacts.ContainsKey(contact_name))
            {
                string old_phone = contacts[contact_name];
                Console.WriteLine($"Please enter the new phone number for {contact_name}");
                string new_phone = Console.ReadLine();
                Console.WriteLine($"Updating {contact_name}'s phone from {old_phone} to {new_phone}");
                contacts[contact_name] = new_phone;
            }
            else
            {
                Console.WriteLine("No contact found with that name. Please try again.");
            }
        } else if (action == 4)
        {
            Console.WriteLine("Please enter the name of the contact you would like to delete: ");
            string contact_name = Console.ReadLine().ToLower().Trim();
            if (contacts.ContainsKey(contact_name))
            {
                Console.WriteLine($"Please type yes to confirm:");
                string confirmation = Console.ReadLine();
                if (confirmation.ToLower().Equals("yes"))
                {
                    Console.WriteLine($"Deleting {contact_name} from contact list.");
                    contacts.Remove(contact_name);
                }
                else
                {
                    Console.WriteLine($"Did not delete {contact_name} from contact list.");
                }
            }
            else
            {
                Console.WriteLine("No contact found with that name. Please try again.");
            }
        } else if (action == 5)
        {
            foreach(KeyValuePair<string, string> contact in contacts)
            {
                Console.WriteLine($"{contact.Key}: {contact.Value}");
            }
        } else if (action == 6)
        {
            Console.WriteLine("GoodBye.");
            close_app = true;
        }
    }
    else
    {
        Console.WriteLine($"Invalid selection: {input}. Please try again.");
    } 
}while(close_app == false);