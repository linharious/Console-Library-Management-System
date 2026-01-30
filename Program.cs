using System.Drawing;

namespace final_project_LMS
{
    internal class Program
    {
        // Represents a book in the library.
        struct AllBook
        {
            public long ISBN;
            public int PubYear;
            public int QuantAvailable;
            public string BookTitle;
            public string Author;
            public string Genre;
            public string Publisher;
            public bool isAvailable;
        }

        // Represents a library member.
        struct Users
        {
            public string UserID;
            public string Username;
            public string Password;
            public string FirstName;
            public string LastName;
            public string ContactNumber;
        }

        // Represents a book loan record.
        struct BookLoan
        {
            public string UserID;
            public int LoanID;
            public string Item1;
            public string Item2;
            public string Item3;
            public string DueDate;
        }

        static int capacity = 30; // Max capacity, resizeable.

        static AllBook[] books = new AllBook[capacity];
        static int bookCount = 0;

        static Users[] members = new Users[capacity];
        static int memberCount = 0;

        static BookLoan[] loans = new BookLoan[capacity];
        static int loanCount = 0;

        static int countResult = 0;

        static void Main(string[] args)
        {
            BookDB();
            MemberDB();
            LoanDB();

            Console.WriteLine("WELCOME TO LIBRARY MANAGEMENT SYSTEM.");
            
            string prompt = "\nPlease select\n" +
                            "├── 1. Login\n" +
                            "├── 2. Continue as Guest";

            int AccessSystem = ValidatedInInt(prompt, 1, 2, true);

            switch (AccessSystem)
            {
                case 1:
                    prompt = "├── 1. Connect to My Account\n" +
                             "├── 2. Create Account\n";
                    int LoginAccess = ValidatedInInt(prompt, 1, 2, true); 
                    switch (LoginAccess)
                    {
                        case 1:
                            userLogin(""); 
                            Console.WriteLine(); 
                            nextAction();
                            break;
                        case 2:
                            CreateAccount();
                            userLogin(""); 
                            nextAction();
                            break;
                        default:
                            Console.WriteLine("Invalid selection. Exiting...");
                            return;
                    }
                    break;
                case 2:
                    Console.WriteLine("Guest user will have limit access to the System. Do you still wish to continue as guest?");
                    prompt = "\n1. Continue as guest\n2. Login\n";
                    int GuestAccess = ValidatedInInt(prompt, 1, 2, true);
                    switch (GuestAccess)
                    {
                        case 1:
                            
                            Console.WriteLine("GUESS MENU\n");
                            prompt = "1. Search for a book\n2. Exit\n"; 
                            int choice = ValidatedInInt(prompt, 1, 2, false);

                            switch (choice)
                            {
                                case 1:
                                    SearchBook();
                                    break;
                                case 2:
                                    break;
                            }
                            break;

                        case 2:
                            userLogin(""); 
                            Console.WriteLine();
                            break;
                        default:
                            return;
                    }
                    break;
                default:
                    Console.WriteLine("Invalid selection. Exiting...");
                    break;
            }
        }

        // Manages the user login process.
        static void userLogin(string userID)
        {
            Console.WriteLine("\nPlease enter the information to access your account. ");

            string prompt = "Enter username:";
            string username = ValidateInString(prompt, true);

            prompt = "\nEnter password:";
            string password = ValidateInString(prompt, true);

            string LoginUserID = "";
            bool loginSuccess = false;

            for (int i = 0; i <= memberCount; i++)
            {
                if (username == members[i].Username && password == members[i].Password)
                {
                    Console.WriteLine("You have successfully login!\n");

                    LoginUserID = members[i].UserID;
                    
                    WarningDueDate(LoginUserID);

                    loginSuccess = true;
                    break;
                }
            }

            if (!loginSuccess)
            {
                Console.WriteLine("Invalid username or password");
                return;
            }
        }

        // Registers a new user.
        static void CreateAccount()
        {
            Console.WriteLine("\nPlease enter the following details to create a user!");

            string prompt = "Enter your First Name: ";
            string firstname = ValidateInString(prompt, true);

            prompt = "Enter your Last Name: ";
            string lastname = ValidateInString(prompt, true);

            string contactnumber = "";
            int attempt = 0;
            bool isValidPhone = false;

            while (attempt < 3 && !isValidPhone)
            {
                prompt = "Enter your phone number (10 digits): ";
                contactnumber = ValidateInString(prompt, false);

                if (contactnumber.Length == 10)
                {
                    isValidPhone = true;
                }
                else
                { 
                    attempt++;
                    Console.WriteLine($"Invalid phone number. Please try again! Attempt {attempt}/3.\n");
                }
            }
            string userID = contactnumber.Substring(0, 6);

            if (!isValidPhone)
            {
                Console.WriteLine("You have exceeded the maximum number of attempts. Account creation failed.");
                return;
            }

            members[memberCount++] = new Users 
            {
                UserID = userID,
                Username = firstname,
                Password = contactnumber.Substring(6, 4),
                FirstName = firstname,
                LastName = lastname,
                ContactNumber = contactnumber
            };

            Console.WriteLine("New user has been successfully created!\n");
            Console.WriteLine("Please login to gain access to the Library System!\nUsername: [first name]\nPassword: [the last 4-digit of Contact Number]");
        }

        // Helper to validate user integer input within a range.
        static int ValidatedInInt(string prompt, int minValue, int maxValue, bool UserInput)
        {
            int result;
            bool isValid;
            int countInvalid = 0;

            do
            {
                Console.WriteLine(prompt);

                if (UserInput)
                {
                    Console.WriteLine("\nUser Input");
                }

                Console.WriteLine("┌────────────────────────────────────────────────────────────────┐");
                Console.Write("│ ");
                string input = Console.ReadLine();
                Console.WriteLine("└────────────────────────────────────────────────────────────────┘");

                isValid = int.TryParse(input, out result) && result >= minValue && result <= maxValue;
                countInvalid++;

                if (!isValid && countInvalid < 4)
                {
                    Console.WriteLine($"Invalid input! Please enter an integer between {minValue} and {maxValue}.");
                }

                if (result < minValue || result > maxValue)
                {
                    if (countInvalid > 1 && countInvalid < 5)
                    {
                        Console.WriteLine($"Failed attempt {countInvalid - 1}/3.\n");
                    }
                }

                if (!isValid && countInvalid == 4)
                {
                    Console.WriteLine("You have reached the maximum number of attempts.\nProcess terminates!");
                }
            }
            while (!isValid && countInvalid <= 3);
            return result;
        }

        // Helper to validate user long input (e.g. ISBN).
        static long ValidateInLong(string prompt, bool invokeValidate)
        {
            long input;
            int countInvalid = 0;
            bool isValid = true;

            do
            {
                Console.WriteLine($"{prompt}");

                Console.WriteLine("┌────────────────────────────────────────────────────────────────┐");
                Console.Write("│ ");
                string userInput = Console.ReadLine();
                Console.WriteLine("└────────────────────────────────────────────────────────────────┘");

                isValid = long.TryParse(userInput, out input);

                if (isValid && invokeValidate)
                {
                    if (input.ToString().Length < 10 || input.ToString().Length > 13)
                    {
                        isValid = false;
                        countInvalid++;

                        Console.WriteLine("Invalid input! Please enter an ISBN number with length between 10 and 13 digits.");

                        if (countInvalid < 4)
                        {
                            Console.WriteLine($"Failed attempt {countInvalid}/3.\n");
                        }

                        if (countInvalid == 3)
                        {
                            Console.WriteLine("You have reached the maximum number of attempts.\nProcess terminates!");
                            break;
                        }
                    }
                }
                else if (!isValid)
                {
                    countInvalid++;

                    Console.WriteLine("Invalid input! Please enter a numeric value.");

                    if (countInvalid < 4)
                    {
                        Console.WriteLine($"Failed attempt {countInvalid}/3.\n");
                    }

                    if (countInvalid == 3)
                    {
                        Console.WriteLine("You have reached the maximum number of attempts.\nProcess terminates!");
                        break;
                    }
                }
            }
            while (!isValid && countInvalid <= 3);

            return input;
        }

        // Helper to capture and optionally process user string input.
        static string ValidateInString(string prompt, bool tolower)
        {
            string input;

            Console.WriteLine($"{prompt}");

            Console.WriteLine("┌────────────────────────────────────────────────────────────────┐");
            Console.Write("│ ");

            if (tolower)
            {
                input = Console.ReadLine().ToLower();
            }
            else
            {
                input = Console.ReadLine();
            }

            Console.WriteLine("└────────────────────────────────────────────────────────────────┘");

            return input;
        }

        // Main user menu.
        static void ConnectToMyAccount()
        {
            string prompt = "┌────────────────────────────────────────────────────────────────┐\n" +
                            "│                         MAIN MENU                              │\n" +
                            "│────────────────────────────────────────────────────────────────│\n" +
                            "│Book.cs                                                         │\n" +
                            "├── 1. Search for a book                                         │\n" +
                            "├── 2. Available Books in the System                             │\n" +
                            "├── 3. Books currently not available in the System               │\n" +
                            "│BookService.cs                                                  │\n" +
                            "├── 4. Add a new book                                            │\n" +
                            "├── 5. Borrow books from library                                 │\n" +
                            "├── 6. Return borrowed books                                     │\n" +
                            "├── 7. Exit                                                      │\n" +
                            "└────────────────────────────────────────────────────────────────┘";

            int choice = ValidatedInInt(prompt, 1, 7, true);

            switch (choice)
            {
                case 1:
                    SearchBook();
                    break;
                case 2:
                    AvailableBooks(true);
                    break;
                case 3:
                    ListBorrowed();
                    break;
                case 4:
                    AddNewBook();
                    break;
                case 5:
                    BorrowBook("");
                    break;
                case 6:
                    ReturnBook();
                    break;
                case 7:
                    Console.WriteLine("Thank you for using the system. Exiting... ");
                    return;
                default:
                    break;
            }
        }

        // Prompts the user to continue or exit.
        static void nextAction()
        {
            string prompt = "Would you like to proceed another action?\n1. YES\n2. NO";
            int ProceedOrExit = ValidatedInInt(prompt, 1, 2, true);

            Console.WriteLine();
            switch (ProceedOrExit)
            {
                case 1:
                    ConnectToMyAccount();
                    break;
                default:
                    Console.WriteLine("Thank you for using the system. Exiting... ");
                    return;
            }
        }

        // Adds a new book to the library or updates its quantity.
        static void AddNewBook()
        {
            int continueAction;
            int quantavailable = 0;
            bool isavailable = false;

            do
            {
                // Automatically double the capacity if the maximum book storage is reached
                if (bookCount >= capacity)
                {
                    capacity *= 2; // Double the capacity
                }

                // Prompt the user to enter the ISBN of the book
                string prompt = "Enter ISBN: ";
                long isbn = ValidateInLong(prompt, true);

                // Check if a book with the given ISBN already exists in the system
                bool bookExists = false;
                for (int i = 0; i < bookCount; i++)
                {
                    if (books[i].ISBN == isbn)
                    {
                        // If the book exists, increment its quantity and mark it as available
                        books[i].QuantAvailable++; // Increment quantity
                        books[i].isAvailable = true; // Mark as available
                        Console.WriteLine("Book already exists. Quantity has been updated.");
                        bookExists = true; // Indicate that the book was found
                        break; // Exit the loop as the book was found
                    }
                }

                // If the book does not exist, collect details and add it as a new entry
                if (!bookExists)
                {
                    // Prompt user for publication year and validate the input
                    prompt = "Enter Publication Year: ";
                    int pubyear = ValidatedInInt(prompt, 1900, 2024, false); // Calls a method to ensure valid integer input

                    // Prompt user for book title
                    prompt = "Enter book title: ";
                    string booktitle = ValidateInString(prompt, false); // Calls a method to ensure valid string input

                    // Prompt user for author name
                    prompt = "Enter author: ";
                    string author = ValidateInString(prompt, false); // Calls a method to ensure valid string input

                    // Prompt user for genre
                    prompt = "Enter Genre: ";
                    string genre = ValidateInString(prompt, false); // Calls a method to ensure valid string input

                    // Prompt user for publisher name
                    prompt = "Enter Publisher: ";
                    string publisher = ValidateInString(prompt, false); // Calls a method to ensure valid string input

                    // Create a new book entry and store it in the array
                    books[bookCount++] = new AllBook
                    {
                        ISBN = isbn,
                        PubYear = pubyear,
                        QuantAvailable = 1, // Set initial quantity to 1
                        BookTitle = booktitle,
                        Author = author,
                        Genre = genre,
                        Publisher = publisher,
                        isAvailable = true // Mark as available
                    };

                    // Notify the user that the book has been successfully added
                    Console.WriteLine("Book has been successfully added");
                }

                // Prompt the user to decide if they want to add another book
                prompt = "Do you want to add another book?\n1. YES\n2. NO";
                continueAction = ValidatedInInt(prompt, 1, 2, true); // Calls a method to ensure valid int input
            }
            while (continueAction == 1); // Continue if the user selects "YES"

            // Proceed to the next action in the system
            nextAction();
        }


        
        // Search functionality.
        static void SearchBook()
        {
            int continueAction;

            do
            {
                string prompt = "SEARCH BY ...\n1. Book Title\n2. Author\n3. ISBN\n";

                int searchChoice = ValidatedInInt(prompt, 1, 3, true);

                switch (searchChoice)
                {
                    case 1:
                        string titlePrompt = "Enter book's Title:";
                        string searchTitle = ValidateInString(titlePrompt, true);
                        SearchByTitle(searchTitle);
                        break;

                    case 2:
                        string authorPrompt = "Enter book's Author: ";
                        string searchAuthor = ValidateInString(authorPrompt, true);
                        SearchByAuthor(searchAuthor);
                        break;

                    case 3:
                        string isbnPrompt = "Enter book's ISBN: ";
                        long searchISBN = ValidateInLong(isbnPrompt, false);
                        SearchByISBN(searchISBN);
                        break;
                }

                prompt = "Do you want to search for another book?\n1. YES\n2. NO\n";
                continueAction = ValidatedInInt(prompt, 1, 2, true);
            }
            while (continueAction == 1);

            nextAction();
        }

        // Searches books by title.
        static void SearchByTitle(string searchTitle)
        {
            int countResult = 0;

            for (int i = 0; i < bookCount; i++)
            {
                if (books[i].BookTitle != null)
                {
                    string titleLower = books[i].BookTitle.ToLower();

                    for (int j = 0; j <= titleLower.Length - searchTitle.Length; j++)
                    {
                        bool match = true;

                        for (int k = 0; k < searchTitle.Length; k++)
                        {
                            if (titleLower[k + j] != searchTitle[k])
                            {
                                match = false;
                                break;
                            }
                        }

                        if (match)
                        {
                            countResult += 1;
                            DisplayBook(books[i]);
                            break;
                        }
                    }
                }
            }

            countDisplay(countResult);
        }

        // Searches books by author.
        static void SearchByAuthor(string searchAuthor)
        {
            for (int i = 0; i < bookCount; i++)
            {
                if (books[i].Author != null)
                {
                    string authorLower = books[i].Author.ToLower();

                    for (int j = 0; j <= authorLower.Length - searchAuthor.Length; j++)
                    {
                        bool match = true;

                        for (int k = 0; k < searchAuthor.Length; k++)
                        {
                            if (authorLower[j + k] != searchAuthor[k])
                            {
                                match = false;
                                break;
                            }
                        }

                        if (match)
                        {
                            countResult++;
                            Console.WriteLine();
                            DisplayBook(books[i]);
                            break;
                        }
                    }
                }
            }
            countDisplay(countResult);
        }

        // Searches books by ISBN.
        static void SearchByISBN(long searchISBN)
        {
            bool found = false;

            for (int i = 0; i < bookCount; i++)
            {
                if (searchISBN == books[i].ISBN)
                {
                    DisplayBook(books[i]);
                    Console.WriteLine("1 book found!\n");
                    found = true;
                    break;
                }
            }

            if (!found)
            {
                Console.WriteLine("\n No book found!");
            }
        }


        // Lists available books.
        static int AvailableBooks(bool invokeNextAction)
        {
            int countResult = 0;

            for (int i = 0; i < bookCount; i++)
            {
                if (books[i].isAvailable == true)
                {
                    countResult++;
                    DisplayBook(books[i]);
                }
            }

            Console.WriteLine($"{countResult} books are available");

            if (invokeNextAction)
            {
                nextAction();
            }

            return countResult;
        }


        // Handles book borrowing.
        static void BorrowBook(string contactNumber)
        {
            Console.WriteLine("The following is the list of available books.");
            bool invokeNextAction = false;
            AvailableBooks(invokeNextAction);

            int countBorrow = 0;
            const int maxBorrow = 3;
            string[] BorrowedBook = new string[maxBorrow];

            Console.WriteLine("A member can only borrow maximum 3 books.");

            while (countBorrow < maxBorrow)
            {
                bool bookFound = false;
                string prompt = $"Enter the ISBN of the book you want to borrow: ";
                long isbn = ValidateInLong(prompt, true);

                for (int i = 0; i < books.Length; i++)
                {
                    if (isbn == books[i].ISBN && books[i].QuantAvailable > 0)
                    {
                        books[i].QuantAvailable--;
                        books[i].isAvailable = books[i].QuantAvailable > 0;
                        bookFound = true;
                        BorrowedBook[countBorrow] = books[i].BookTitle;
                        countBorrow++;
                        Console.WriteLine("Book added to your loan.");
                        break;
                    }
                }

                if (!bookFound)
                {
                    Console.WriteLine("The book is either not available or does not exist.");
                }

                if (countBorrow < maxBorrow)
                {
                    prompt = "Do you want to borrow another book?\n1. YES\n2. NO";
                    int continueAction = ValidatedInInt(prompt, 1, 2, true);
                    if (continueAction != 1)
                    {
                        break;
                    }
                }
            }

            string userID = contactNumber.Substring(0, 6);
            Random rand = new Random();
            int rdLoanID = rand.Next(1000, 5000);

            loans[loanCount++] = new BookLoan
            {
                UserID = userID,
                LoanID = rdLoanID,
                Item1 = countBorrow > 0 ? BorrowedBook[0] : "n/a",
                Item2 = countBorrow > 1 ? BorrowedBook[1] : "n/a",
                Item3 = countBorrow > 2 ? BorrowedBook[2] : "n/a",
                DueDate = DateTime.Now.AddMonths(3).Date.ToString("MM/dd/yyyy")
            };

            Console.WriteLine("Loan successfully created!");
            DisplayLoan(loans[loanCount - 1], false);

            nextAction();
        }

        // Handles returning a book.
        static void ReturnBook()
        {
            string prompt = "Please enter Book's ISBN number to return: ";
            long isbn = ValidateInLong(prompt, true);

            prompt = "\nSelect to confirm your choice: \n1. CONFIRM RETURN\n2. CANCEL";
            int confirm = ValidatedInInt(prompt, 1, 2, true);

            switch (confirm)
            {
                case 1:
                    for (int i = 0; i < bookCount; i++)
                    {
                        if (books[i].ISBN == isbn)
                        {
                            books[i].QuantAvailable++;
                            books[i].isAvailable = books[i].QuantAvailable > 0;
                            Console.WriteLine();
                            DisplayBook(books[i]);
                            Console.WriteLine("\nBook has been successfully returned");
                        }
                    }
                    break;

                case 2:
                    break;
            }

            nextAction();
        }


        // Lists all borrowed books.
        static void ListBorrowed()
        {
            int countResult = 0;

            for (int i = 0; i < bookCount; i++)
            {
                if (books[i].isAvailable == false)
                {
                    countResult++;
                    DisplayBook(books[i]);
                }
            }

            countDisplay(countResult);
            nextAction();
        }

        static void DisplayBook(AllBook books) // Method to display the details of a book
        {
            Console.WriteLine("┌────────────────────────────────────────────────────────────────┐\n" +
                                $"│Title:                  {books.BookTitle}\n" + // Print the book title
                                $"│ISBN:                   {books.ISBN}\n" + // Print the ISBN of the book
                                $"│Publication Year:       {books.PubYear}\n" + // Print the publication year of the book
                                $"│Quantity Available:     {books.QuantAvailable}\n" + // Print the quantity of available books
                                $"│Author:                 {books.Author}\n" + // Print the author of the book
                                $"│Genre:                  {books.Genre}\n" + // Print the genre of the book
                                $"│Publisher:              {books.Publisher}\n" + // Print the publisher of the book
                                "└────────────────────────────────────────────────────────────────┘");
        }

        static void DisplayLoan(BookLoan loans, bool warning) // Method to display loan information
        {
            if (warning) // If the warning flag is set to true, display the loan items for Method Warning to Return book

            {
                Console.Write($"Item 1:     {loans.Item1}\n" +
                                $"Item 2:     {loans.Item2}\n" +
                                $"Item 3:     {loans.Item3}\n");
            }
            else // Display the items borrowed by the user (up to 3 items), used for Method Borrowing Book

            {
                Console.Write("┌────────────────────────────────────────────────────────────────┐\n" +
                                $"│Loan ID:    {loans.LoanID}\n" +  // Display the Loan ID
                                $"│Item 1:     {loans.Item1}\n" +   // Display the first borrowed item
                                $"│Item 2:     {loans.Item2}\n" +// Display the second borrowed item
                                $"│Item 3:     {loans.Item3}\n" + // Display the third borrowed item (if it exists)
                                $"│Due Date:   {loans.DueDate}\n" + // Display the due date for returning the books
                                "└────────────────────────────────────────────────────────────────┘");
            }

        }

        static void countDisplay(int countResult) // Method to display the result count based on how many books were found
        {
            switch (countResult) // Switch statement to handle different counts of books found

            {
                case 0: // If no books were found, output a message indicating this

                    Console.WriteLine("No book found!\n");
                    break;
                case 1: // If exactly one book was found, output a message indicating this
                    Console.WriteLine("1 book found!\n");
                    break;
                default: // If more than one book is found, output the number of books found
                    Console.WriteLine($"{countResult} books found!\n");
                    break;
            }
        }

        static void WarningDueDate(string userID) // Method to check if a user's loan is due in the next 14 days and display a warning if so
        {
            foreach (var loan in loans) // Loop through all the loans to find the loan records associated with the user

            {
                if (userID == loan.UserID) // Check if the loan is associated with the given userID
                { 
                    DateTime dueDate = DateTime.Parse(loan.DueDate); // Parse the DueDate from the loan record into a DateTime object
                    
                    TimeSpan RemainingDate = dueDate - DateTime.Now; // Calculate the remaining days until the due date from the current date
                    
                    if (RemainingDate.Days <= 14) // Check if the remaining days are 14 or fewer
                    {
                        // If the loan is due in 14 days or fewer, display a warning message
                        Console.WriteLine($"Warning: Your loan is due in {RemainingDate.Days} days. Please return the book(s) no later than {loan.DueDate}\n" +
                            "Please return the following items:");

                        // Call the DisplayLoan method to show the loan details (true indicates a warning)
                        DisplayLoan(loans[loanCount - 1], true);
                    }
                }
            }
        }
        // Seeds initial book data.
        static void BookDB()
        {
            books[bookCount++] = new()
            {
                ISBN = 9780593734223,
                PubYear = 2024,
                QuantAvailable = 25,
                BookTitle = "Nexus",
                Author = "Yuval Noah Harari",
                Genre = "Non-fiction",
                Publisher = "Penguin Random House",
                isAvailable = true
            };

            books[bookCount++] = new()
            {
                ISBN = 9781524763169,
                PubYear = 2021,
                QuantAvailable = 1,
                BookTitle = "Sapiens: A Brief History of Humankind",
                Author = "Yuval Noah Harari",
                Genre = "History",
                Publisher = "Harper",
                isAvailable = true
            };

            books[bookCount++] = new()
            {
                ISBN = 9781982134488,
                PubYear = 2018,
                QuantAvailable = 0,
                BookTitle = "21 Lessons for the 21st Century",
                Author = "Yuval Noah Harari",
                Genre = "Non-fiction",
                Publisher = "Spiegel & Grau",
                isAvailable = false
            };

            books[bookCount++] = new()
            {
                ISBN = 978035563734223,
                PubYear = 2024,
                QuantAvailable = 25,
                BookTitle = "Homo Deus",
                Author = "Yuval Noah Harari",
                Genre = "Drama",
                Publisher = "Penguin Random House",
                isAvailable = true
            };

            books[bookCount++] = new()
            {
                ISBN = 9781443434973,
                PubYear = 2011,
                QuantAvailable = 10,
                BookTitle = "The Book of Awesome",
                Author = "Neil Pasricha",
                Genre = "Self-help",
                Publisher = "Penguin",
                isAvailable = true
            };

            books[bookCount++] = new()
            {
                ISBN = 9780143127741,
                PubYear = 2014,
                QuantAvailable = 8,
                BookTitle = "Big Magic: Creative Living Beyond Fear",
                Author = "Elizabeth Gilbert",
                Genre = "Self-help",
                Publisher = "Riverhead Books",
                isAvailable = true
            };

            books[bookCount++] = new()
            {
                ISBN = 9780593230251,
                PubYear = 2020,
                QuantAvailable = 20,
                BookTitle = "Untamed",
                Author = "Glennon Doyle",
                Genre = "Memoir",
                Publisher = "Dial Press",
                isAvailable = true
            };

            books[bookCount++] = new()
            {
                ISBN = 9780062856623,
                PubYear = 2021,
                QuantAvailable = 0,
                BookTitle = "Think Again: The Power of Knowing What You Don’t Know",
                Author = "Adam Grant",
                Genre = "Psychology",
                Publisher = "Viking",
                isAvailable = false
            };

            books[bookCount++] = new()
            {
                ISBN = 9780062316110,
                PubYear = 2014,
                QuantAvailable = 18,
                BookTitle = "The Alchemist",
                Author = "Paulo Coelho",
                Genre = "Fiction",
                Publisher = "HarperOne",
                isAvailable = true
            };
        }

        // Seeds initial member data.
        static void MemberDB()
        {
            members[memberCount++] = new()
            {
                UserID = "514839",
                Username = "benoit",
                Password = "1234",
                FirstName = "Benoit",
                LastName = "S",
                ContactNumber = "5148391234"

            };

            members[memberCount++] = new() 
            {
                UserID = "431839",
                Username = "david",
                Password = "1111",
                FirstName = "David",
                LastName = "Potter",
                ContactNumber = "4318391111"
            };
        }

        // Seeds initial loan data.
        static void LoanDB()
        {
            loans[loanCount++] = new()
            {
                UserID = "514839",
                LoanID = 1001,
                Item1 = "Big Magic: Creative Living Beyond Fear", 
                Item2 = "Think Again: The Power of Knowing What You Don’t Know", 
                Item3 = "n/a", 
                DueDate = DateTime.Now.AddMonths(2).Date.ToString("MM/dd/yyyy")
            };
            
            loans[loanCount++] = new()
            {
                UserID = "431839",
                LoanID = 1004,
                Item1 = "21 Lessons for the 21st Century",
                Item2 = "The Alchemist",
                Item3 = "n/a",
                DueDate = "12/10/2024"
            };
        }
    }
}
