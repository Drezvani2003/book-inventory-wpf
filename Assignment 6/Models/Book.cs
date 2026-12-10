/*
* FILE          : Book.cs
* PROJECT       : PROG2511 - Assignment 6 (Book Inventory - WPF MVVM)
* PROGRAMMER    : Danial Rezvanirashidabad
* FIRST VERSION : 2026-11-20
* DESCRIPTION   :
*   This file contains the Book class, the Model of the application. A Book
*   holds the data for one book in the inventory and checks that its data
*   is complete before it is saved.
*/

namespace Assignment_6
{
    //
    // NAME    : Book
    // PURPOSE : The Book class holds the data for one book: the title, the
    //           author(s), the ISBN number and a description of the story or
    //           contents. Several authors are kept in one string, separated by
    //           semicolons. The class tells the View when a value changes
    //           (INotifyPropertyChanged), so the book list and the details form
    //           always show the same values.
    //
    public class Book : INotifyPropertyChanged
    {
        // Data members / properties

        // Number of digits allowed in an ISBN (the old and the new format)
        private const int ISBN_10_LENGTH = 10;
        private const int ISBN_13_LENGTH = 13;

        // Raised every time one of the properties changes
        public event PropertyChangedEventHandler? PropertyChanged;

        // The title of the book
        private string title = "";
        public string Title
        {
            get { return title; }
            set
            {
                if (title != value)
                {
                    title = value;
                    OnPropertyChanged("Title");
                }
            }
        }

        // The author(s) of the book, separated by semicolons
        private string authors = "";
        public string Authors
        {
            get { return authors; }
            set
            {
                if (authors != value)
                {
                    authors = value;
                    OnPropertyChanged("Authors");
                }
            }
        }

        // The ISBN number of the book (hyphens are allowed)
        private string isbn = "";
        public string Isbn
        {
            get { return isbn; }
            set
            {
                if (isbn != value)
                {
                    isbn = value;
                    OnPropertyChanged("Isbn");
                }
            }
        }

        // A description of the story or contents of the book
        private string description = "";
        public string Description
        {
            get { return description; }
            set
            {
                if (description != value)
                {
                    description = value;
                    OnPropertyChanged("Description");
                }
            }
        }

        // Constructors

        //
        // METHOD      : Book
        // DESCRIPTION : Creates a new, empty book. Used by File > New Book.
        // PARAMETERS  : none
        // RETURNS     : n/a
        //
        public Book()
        {
        }

        //
        // METHOD      : Book
        // DESCRIPTION : Creates a book with the given data. Used when the books
        //               are read from the data file.
        // PARAMETERS  : string title       : the title of the book
        //               string authors     : the author(s), separated by semicolons
        //               string isbn        : the ISBN number
        //               string description : a description of the story/contents
        // RETURNS     : n/a
        //
        public Book(string title, string authors, string isbn, string description)
        {
            this.title = title;
            this.authors = authors;
            this.isbn = isbn;
            this.description = description;
        }

        // Methods

        //
        // METHOD      : CheckData
        // DESCRIPTION : Checks that the book has a title, at least one author
        //               and an ISBN with 10 or 13 digits (hyphens and spaces are
        //               ignored, and the last character of a 10-digit ISBN may
        //               be an X). The description is optional.
        // PARAMETERS  : none
        // RETURNS     : string : a message describing the first problem found,
        //                        or an empty string if the data is correct
        //
        public string CheckData()
        {
            string message = "";

            if (Title.Trim() == "")
            {
                message = "The title is missing.";
            }
            else if (Authors.Replace(";", "").Trim() == "")
            {
                message = "At least one author is needed.";
            }
            else if (IsIsbnValid() == false)
            {
                message = "The ISBN must have 10 or 13 digits (for example 978-0441013593).";
            }

            return message;
        }

        //
        // METHOD      : IsIsbnValid
        // DESCRIPTION : Checks that the ISBN has 10 or 13 digits once the
        //               hyphens and spaces are removed. The last character of a
        //               10-digit ISBN may be an X.
        // PARAMETERS  : none
        // RETURNS     : bool : true if the ISBN has the right format, otherwise false
        //
        private bool IsIsbnValid()
        {
            bool isValid = true;
            string digits = Isbn.Replace("-", "").Replace(" ", "").ToUpper();

            if (digits.Length != ISBN_10_LENGTH && digits.Length != ISBN_13_LENGTH)
            {
                isValid = false;
            }
            else
            {
                for (int i = 0; i < digits.Length; i++)
                {
                    bool isLastOfIsbn10 = (digits.Length == ISBN_10_LENGTH && i == digits.Length - 1);

                    if (char.IsDigit(digits[i]) == false && (isLastOfIsbn10 == false || digits[i] != 'X'))
                    {
                        isValid = false;
                    }
                }
            }

            return isValid;
        }

        //
        // METHOD      : OnPropertyChanged
        // DESCRIPTION : Tells the View (and the View-Model) that a property has
        //               a new value.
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
