
////Console.Write("name:");
////string? name;
////name = Console.ReadLine();

////Console.Write("age:");
////string? age; 
////age = Console.ReadLine();

////Console.Write("job:");
////string? job;
////job = Console.ReadLine();

////Console.Write("city:");
////string? city;
////city = Console.ReadLine();


////Console.WriteLine("რეზიუმი");
////Console.WriteLine($"name:    {name}");
////Console.WriteLine($"age:     {age}");
////Console.WriteLine($"job:  {job}");
////Console.WriteLine($"city:    {city}");




//Console.Write("Enter starting balance: ");
//double balance = double.Parse(Console.ReadLine());

//while (true)
//{
//    Console.WriteLine("1. Deposit");
//    Console.WriteLine("2. Withdraw");
//    Console.WriteLine("3. Check balance");
//    Console.WriteLine("4. Exit");
//    Console.Write("Choose: ");

//    string? choice = Console.ReadLine();

//    switch (choice)
//    {
//        case "1":
//            Console.Write("Amount: ");
//            double deposit = double.Parse(Console.ReadLine());
//            balance += deposit;
//            Console.WriteLine($"Deposited: {deposit} GEL");
//            Console.WriteLine($"Balance: {balance} GEL");
//            break;

//        case "2":
//            Console.Write("Amount: ");
//            double withdraw = double.Parse(Console.ReadLine());
//            if (withdraw > balance)
//                Console.WriteLine("Insufficient funds!");
//            else
//            {
//                balance -= withdraw;
//                Console.WriteLine($"Withdrawn: {withdraw} GEL");
//                Console.WriteLine($"Balance: {balance} GEL");
//            }
//            break;

//        case "3":
//            Console.WriteLine($"Balance: {balance} GEL");
//            break;

//        case "4":
//            Console.WriteLine("Goodbye!");
//            return;

//        default:
//            Console.WriteLine("Invalid choice!");
//            break;
//    }
//}

