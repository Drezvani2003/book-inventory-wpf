/*
* FILE          : InventoryViewModel.cs
* PROJECT       : PROG2511 - Assignment 6 (Book Inventory - WPF MVVM)
* PROGRAMMER    : Danial Rezvanirashidabad
* FIRST VERSION : 2026-11-20
* DESCRIPTION   :
*   This file contains the InventoryViewModel class, the View-Model of the
*   application. It holds the list of books shown in the main window and
*   does the work for the New, Delete, Open and Save commands.
*/

namespace Assignment_6
{
    //
    // NAME    : InventoryViewModel
    // PURPOSE : The InventoryViewModel class sits between the main window
    //           (View) and the books (Model). The window binds to its
    //           properties: the list of books, the selected book, the window
    //           title and the book count. The window's command handlers call
    //           its methods to add, delete, open and save books. It uses a
    //           BookDAL object to read and write the data file. It does not
    //           use any controls or message boxes, so it does not depend on
    //           the View.
    //
    public class InventoryViewModel : INotifyPropertyChanged
    {
        // Data members / properties

        // Name of the data file that is opened when the program starts
        internal const string START_FILE_NAME = "books.xml";

        // Raised every time one of the properties changes
        public event PropertyChangedEventHandler? PropertyChanged;

        // Reads and writes the data file
        private BookDAL bookDAL = new BookDAL();

        // All of the books in the inventory, shown in the book list
        private ObservableCollection<Book> books = new ObservableCollection<Book>();
        public ObservableCollection<Book> Books { get { return books; } }

        // The book selected in the list, shown in the details form (will be null if none)
        private Book? selectedBook = null;
        public Book? SelectedBook
        {
            get { return selectedBook; }
            set
            {
                selectedBook = value;
                OnPropertyChanged("SelectedBook");
                OnPropertyChanged("IsBookSelected");
            }
        }

        // True when a book is selected, so the details form can be used
        public bool IsBookSelected { get { return selectedBook != null; } }

        // Full path of the data file, or "Untitled" if there is no file yet
        private string fileName = "Untitled";
        public string FileName
        {
            get { return fileName; }
            set
            {
                fileName = value;
                OnPropertyChanged("FileName");
                OnPropertyChanged("WindowTitle");
            }
        }

        // True when the books have changed since they were last opened or saved
        private bool isDataChanged = false;
        public bool IsDataChanged
        {
            get { return isDataChanged; }
            set
            {
                isDataChanged = value;
                OnPropertyChanged("IsDataChanged");
                OnPropertyChanged("WindowTitle");
            }
        }

        // The window title, e.g. "Book Inventory - books.xml *" (* = unsaved changes)
        public string WindowTitle
        {
            get
            {
                string title = "Book Inventory - " + Path.GetFileName(fileName);

                if (isDataChanged == true)
                {
                    title = title + " *";
                }

                return title;
            }
        }

        // Text for the status bar
        public string BookCount { get { return "Book Count: " + books.Count.ToString(); } }

        // Message that explains why the last Open or Save did not work
        private string errorMessage = "";
        public string ErrorMessage { get { return errorMessage; } }

        // Methods

        //
        // METHOD      : OpenStartFile
        // DESCRIPTION : Opens books.xml from the given folder when the program
        //               starts. If there is no such file, the inventory starts
        //               empty and "Untitled".
        // PARAMETERS  : string folder : the folder the program runs from
        // RETURNS     : bool : false if the file exists but could not be read,
        //                      otherwise true
        //
        internal bool OpenStartFile(string folder)
        {
            bool isOpened = true;
            string startFile = Path.Combine(folder, START_FILE_NAME);

            if (File.Exists(startFile) == true)
            {
                isOpened = OpenFile(startFile);
            }

            return isOpened;
        }

        //
        // METHOD      : OpenFile
        // DESCRIPTION : Replaces the books in the list with the books read from
        //               the given file, and selects the first one. If the file
        //               cannot be read, the current books are kept and
        //               ErrorMessage says why.
        // PARAMETERS  : string newFileName : full path of the file to open
        // RETURNS     : bool : true if the file was opened, otherwise false
        //
        internal bool OpenFile(string newFileName)
        {
            bool isOpened = false;

            try
            {
                List<Book> fileBooks = bookDAL.ReadBooks(newFileName);

                // Stop listening to the old books before they are removed
                foreach (Book book in books)
                {
                    book.PropertyChanged -= Book_PropertyChanged;
                }

                books.Clear();

                foreach (Book book in fileBooks)
                {
                    book.PropertyChanged += Book_PropertyChanged;
                    books.Add(book);
                }

                if (books.Count > 0)
                {
                    SelectedBook = books[0];
                }
                else
                {
                    SelectedBook = null;
                }

                FileName = newFileName;
                IsDataChanged = false;
                OnPropertyChanged("BookCount");
                isOpened = true;
            }
            catch (UnauthorizedAccessException ex)
            {
                errorMessage = "Unable to open the file. " + ex.Message;
            }
            catch (IOException ex)
            {
                errorMessage = "Unable to open the file. " + ex.Message;
            }
            catch (XmlException ex)
            {
                errorMessage = "Unable to open the file. It is not a valid XML file. " + ex.Message;
            }
            catch (DataException ex)
            {
                errorMessage = "Unable to open the file. It is not a book inventory file. " + ex.Message;
            }

            return isOpened;
        }

        //
        // METHOD      : SaveFile
        // DESCRIPTION : Saves all of the books to the given file, which becomes
        //               the current file. Before saving, every book is checked.
        //               If a book has missing or wrong data, nothing is saved,
        //               that book is selected so the user can fix it, and
        //               ErrorMessage says what is wrong.
        // PARAMETERS  : string newFileName : full path of the file to save to
        // RETURNS     : bool : true if the books were saved, otherwise false
        //
        internal bool SaveFile(string newFileName)
        {
            bool isSaved = false;
            Book? badBook = null;
            string problem = "";

            // Find the first book with a problem, if there is one
            foreach (Book book in books)
            {
                if (badBook == null && book.CheckData() != "")
                {
                    badBook = book;
                    problem = book.CheckData();
                }
            }

            if (badBook != null)
            {
                SelectedBook = badBook;
                errorMessage = "The books were not saved. Please fix the selected book first: " + problem;
            }
            else
            {
                try
                {
                    bookDAL.WriteBooks(newFileName, books);
                    FileName = newFileName;
                    IsDataChanged = false;
                    isSaved = true;
                }
                catch (UnauthorizedAccessException ex)
                {
                    errorMessage = "Unable to save the file. " + ex.Message;
                }
                catch (IOException ex)
                {
                    errorMessage = "Unable to save the file. " + ex.Message;
                }
            }

            return isSaved;
        }

        //
        // METHOD      : HasFile
        // DESCRIPTION : Tells whether the books already have a data file, so
        //               the View knows if Save needs to show the Save File Dialog.
        // PARAMETERS  : none
        // RETURNS     : bool : true if there is a current file, false if "Untitled"
        //
        internal bool HasFile()
        {
            bool hasFile = true;

            if (string.IsNullOrEmpty(FileName) || FileName == "Untitled")
            {
                hasFile = false;
            }

            return hasFile;
        }

        //
        // METHOD      : NewBook
        // DESCRIPTION : Adds a new, empty book to the end of the list and
        //               selects it so the user can fill in its details.
        // PARAMETERS  : none
        // RETURNS     : void
        //
        internal void NewBook()
        {
            Book book = new Book();

            book.PropertyChanged += Book_PropertyChanged;
            books.Add(book);
            SelectedBook = book;
            IsDataChanged = true;
            OnPropertyChanged("BookCount");
        }

        //
        // METHOD      : DeleteBook
        // DESCRIPTION : Removes the selected book from the list and selects the
        //               book that takes its place (or the last book).
        // PARAMETERS  : none
        // RETURNS     : void
        //
        internal void DeleteBook()
        {
            if (selectedBook != null)
            {
                int index = books.IndexOf(selectedBook);

                selectedBook.PropertyChanged -= Book_PropertyChanged;
                books.Remove(selectedBook);

                if (books.Count == 0)
                {
                    SelectedBook = null;
                }
                else if (index < books.Count)
                {
                    SelectedBook = books[index];
                }
                else
                {
                    SelectedBook = books[books.Count - 1];
                }

                IsDataChanged = true;
                OnPropertyChanged("BookCount");
            }
        }

        //
        // METHOD      : Book_PropertyChanged
        // DESCRIPTION : Runs every time the user changes a field of any book,
        //               and marks the inventory as changed.
        // PARAMETERS  : object? sender            : the book that changed
        //               PropertyChangedEventArgs e : the name of the property that changed
        // RETURNS     : void
        //
        private void Book_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            IsDataChanged = true;
        }

        //
        // METHOD      : OnPropertyChanged
        // DESCRIPTION : Tells the View that a property has a new value, so the
        //               bound controls are updated.
        // PARAMETERS  : string propertyName : the name of the property that changed
        // RETURNS     : void
        //
        private void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
}
