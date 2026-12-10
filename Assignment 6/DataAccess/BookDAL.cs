/*
* FILE          : BookDAL.cs
* PROJECT       : PROG2511 - Assignment 6 (Book Inventory - WPF MVVM)
* PROGRAMMER    : Danial Rezvanirashidabad
* FIRST VERSION : 2026-11-20
* DESCRIPTION   :
*   This file contains the BookDAL class, the Data Access Layer of the
*   application. It is the only class that reads and writes the XML file
*   where the books are stored. It uses a DataSet, the same way as the
*   DataSet demo from class.
*/

namespace Assignment_6
{
    //
    // NAME    : BookDAL
    // PURPOSE : The BookDAL class reads the list of books from an XML file and
    //           writes the list of books back to an XML file. Inside the file,
    //           each book is one row of the "Book" table of a DataSet called
    //           "BookInventory":
    //
    //             <BookInventory>
    //               <Book>
    //                 <Title>...</Title>
    //                 <Authors>...</Authors>
    //                 <ISBN>...</ISBN>
    //                 <Description>...</Description>
    //               </Book>
    //             </BookInventory>
    //
    //           The DataSet and DataTable objects are disposed of explicitly
    //           in a finally block once the file has been read or written.
    //
    internal class BookDAL
    {
        // Data members / properties

        // Names of the DataSet, the table and the columns (the XML element names)
        private const string DATASET_NAME = "BookInventory";
        private const string TABLE_NAME = "Book";
        private const string TITLE_COLUMN = "Title";
        private const string AUTHORS_COLUMN = "Authors";
        private const string ISBN_COLUMN = "ISBN";
        private const string DESCRIPTION_COLUMN = "Description";

        // Methods

        //
        // METHOD      : ReadBooks
        // DESCRIPTION : Reads every book stored in the XML file. A file with no
        //               books gives an empty list.
        // PARAMETERS  : string fileName : full path of the XML file to read
        // RETURNS     : List<Book> : the books found in the file
        // NOTE        : Errors (file not found, no permission, bad XML) are not
        //               caught here; they are passed on to the View-Model.
        //
        internal List<Book> ReadBooks(string fileName)
        {
            List<Book> books = new List<Book>();
            DataSet ds = new DataSet(DATASET_NAME);

            try
            {
                ds.ReadXml(fileName);

                DataTable? tb = ds.Tables[TABLE_NAME];

                if (tb != null)
                {
                    foreach (DataRow dr in tb.Rows)
                    {
                        Book book = new Book(GetColumnText(dr, TITLE_COLUMN),
                                             GetColumnText(dr, AUTHORS_COLUMN),
                                             GetColumnText(dr, ISBN_COLUMN),
                                             GetColumnText(dr, DESCRIPTION_COLUMN));
                        books.Add(book);
                    }
                }
            }
            finally
            {
                ds.Dispose();
            }

            return books;
        }

        //
        // METHOD      : WriteBooks
        // DESCRIPTION : Writes all of the books to the XML file. If the file
        //               already exists, it is replaced.
        // PARAMETERS  : string fileName                    : full path of the XML file to write
        //               ObservableCollection<Book> books   : the books to store
        // RETURNS     : void
        // NOTE        : Errors (no permission, disk problem) are not caught
        //               here; they are passed on to the View-Model.
        //
        internal void WriteBooks(string fileName, ObservableCollection<Book> books)
        {
            DataSet ds = new DataSet(DATASET_NAME);
            DataTable tb = new DataTable(TABLE_NAME);

            try
            {
                ds.Tables.Add(tb);

                tb.Columns.Add(new DataColumn(TITLE_COLUMN));
                tb.Columns.Add(new DataColumn(AUTHORS_COLUMN));
                tb.Columns.Add(new DataColumn(ISBN_COLUMN));
                tb.Columns.Add(new DataColumn(DESCRIPTION_COLUMN));

                foreach (Book book in books)
                {
                    DataRow dr = tb.NewRow();
                    dr[TITLE_COLUMN] = book.Title.Trim();
                    dr[AUTHORS_COLUMN] = book.Authors.Trim();
                    dr[ISBN_COLUMN] = book.Isbn.Trim();
                    dr[DESCRIPTION_COLUMN] = book.Description.Trim();
                    tb.Rows.Add(dr);
                }

                ds.WriteXml(fileName);
            }
            finally
            {
                tb.Dispose();
                ds.Dispose();
            }
        }

        //
        // METHOD      : GetColumnText
        // DESCRIPTION : Gets the text in one column of a row. If the column is
        //               not in the file, or the value is empty, an empty string
        //               is returned instead.
        // PARAMETERS  : DataRow dr        : the row to read from
        //               string columnName : the name of the column
        // RETURNS     : string : the text in the column, or an empty string
        //
        private string GetColumnText(DataRow dr, string columnName)
        {
            string text = "";

            if (dr.Table.Columns.Contains(columnName) == true && dr[columnName] != DBNull.Value)
            {
                text = dr[columnName].ToString() ?? "";
            }

            return text;
        }
    }
}
