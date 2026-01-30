# Library Management System (LMS) - Final Project

## Project Overview
This is a Console-based **Library Management System** built using **C# and .NET 8.0**. It demonstrates core programming concepts, algorithm implementation, and user interface design within a command-line environment. The system manages books, users, and loan transactions.


## Key Features
- **User Authentication**:
  - Secure Login and Account Creation system.
  - Role-based access: **Member** (full access) vs. **Guest** (search only).
- **Book Management**:
  - Add new books with automatic duplicate detection (updates quantity).
  - Dynamic inventory management (tracking available vs. borrowed copies).
- **Advanced Search**:
  - Custom search algorithms allowing lookup by **Title**, **Author**, or **ISBN**.
  - Case-insensitive substring matching for flexible search results.
- **Borrowing System**:
  - Loan processing with validation (max 3 books per user).
  - Real-time stock updates upon borrowing.
  - Automatic due date calculation.
- **Robust Input Validation**:
  - Custom helper methods to ensure data integrity for Integers, Strings, and Longs (ISBN).
  - User-friendly error messages and retry mechanisms.

## Technical Highlights
This project showcases proficiency in the following areas:
- **Language**: C# (latest features of .NET 8.0).
- **Data Structures**: Usage of `structs` (`AllBook`, `Users`, `BookLoan`) for memory-efficient data modeling and `arrays` for storage.
- **Algorithms**: 
  - **Dynamic Array Resizing**: Implemented logic to automatically expand storage capacity when full.
  - **Search Algorithms**: Manual implementation of string pattern matching functions.
- **Architecture**: Modular design with separate methods for database initialization, UI rendering, and business logic.
- **Console UI**: A clean, box-styled menu interface for an enhanced user experience.

## Getting Started

### Prerequisites
- .NET 8.0 SDK or later.
- Visual Studio 2022 or VS Code.

### How to Run
1. Unzip the `final-project_LMS.zip` file (if not already extracted).
2. Open the solution file `final-project_LMS.sln` in Visual Studio.
3. Build the solution (**Ctrl+Shift+B**).
4. Run the application (**F5**).

## Future Improvements
- **Persistence**: Integrate SQL Server or File I/O to save data between sessions.
- **Encryption**: Implement hashing for password storage.
- **GUI**: Migrate to Windows Forms or WPF for a graphical interface.
