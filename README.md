# Book Inventory (WPF · MVVM)

A Windows desktop app for managing a small book inventory, built in C# with WPF on .NET 10 using the **Model–View–ViewModel (MVVM)** pattern. Made for PROG2511 (Object-Oriented Programming), Assignment 6.

![Book Inventory UI design](docs/UI_Design.png)

## Features

- Book list (Title, Author(s), ISBN) with a details form for the selected book
- **File** menu: New Book, Open, Save, Save As (`Ctrl+Shift+S`), Exit
- **Edit** menu: Undo, Redo, Cut, Copy, Paste, Delete Book (with confirmation)
- **Help › About** (`F1`) opens a custom modal About box
- Books are stored in an XML file and read/written through an ADO.NET `DataSet`
- Validation before saving: a title, at least one author, and a 10- or 13-digit ISBN (hyphens allowed, `X` check digit supported)
- Window title shows the current file and a `*` when there are unsaved changes
- Prompts to save unsaved changes before opening another file or closing the app
- Status bar shows the number of books
- Opens the sample `books.xml` automatically on start-up

## Architecture

| Layer | Class | Role |
|---|---|---|
| Model | `Models/Book.cs` | One book's data; implements `INotifyPropertyChanged` and validates its own data |
| ViewModel | `ViewModels/InventoryViewModel.cs` | Holds the `ObservableCollection<Book>`, the selected book, window title and book count; runs New / Delete / Open / Save. No UI code |
| View | `Views/MainWindow.xaml`, `Views/AboutBox.xaml` | XAML layout bound to the ViewModel; menu items use built-in `ApplicationCommands` |
| Data access | `DataAccess/BookDAL.cs` | The only class that touches the XML file (`DataSet.ReadXml` / `WriteXml`) |

## Concepts demonstrated

- Encapsulation with properties and private backing fields
- Data binding and change notification (`INotifyPropertyChanged`, `ObservableCollection<T>`)
- Commanding with `CommandBinding` and `KeyBinding`
- Separation of concerns across Model, View, ViewModel and data access layers
- Exception handling for file I/O and malformed XML

## Running it

Requirements: Windows and the [.NET 10 SDK](https://dotnet.microsoft.com/download) (or Visual Studio with the .NET desktop workload).

```bash
git clone https://github.com/Drezvani2003/book-inventory-wpf.git
cd "book-inventory-wpf/Assignment 6"
dotnet run
```

Or open `Assignment 6.slnx` in Visual Studio and press **F5**.

## Data file format

```xml
<BookInventory>
  <Book>
    <Title>The Lord of the Rings</Title>
    <Authors>J.R.R. Tolkien</Authors>
    <ISBN>978-0544003415</ISBN>
    <Description>...</Description>
  </Book>
</BookInventory>
```

Several authors go in one field, separated by semicolons.

## Author

Danial Rezvanirashidabad
