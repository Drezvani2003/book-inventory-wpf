/*
* FILE          : MainWindow.xaml.cs
* PROJECT       : PROG2511 - Assignment 6 (Book Inventory - WPF MVVM)
* PROGRAMMER    : Danial Rezvanirashidabad
* FIRST VERSION : 2026-11-20
* DESCRIPTION   :
*   This file contains the code-behind for the Book Inventory main window.
*   It only holds the command handlers and the window closing event. Each
*   handler does the work that belongs to the View such as dialogs, message boxes
*   and keyboard focus also and calls the InventoryViewModel for everything else.
*/

namespace Assignment_6
{
    // NAME    : MainWindow
    // PURPOSE : The MainWindow class is the View of the application. Its
    //           DataContext is an InventoryViewModel, so all of the data it
    //           shows comes from data binding. It handles the New, Open, Save,
    //           Save As, Exit, Delete and Help commands, and asks the user to
    //           save unsaved changes before the window closes. The books are
    //           never read or written here: the View-Model does that through
    //           the BookDAL class.
    //
    public partial class MainWindow : Window
    {
        // Data members / properties

        // The View-Model the window is bound to
        private InventoryViewModel viewModel = new InventoryViewModel();

        // Filter used by the Open and Save File Dialogs
        private const string FILE_FILTER = "XML files (.xml)|*.xml|All files (*.*)|*.*";

        // Constructors

        //
        // METHOD      : MainWindow
        // DESCRIPTION : Builds the window, binds it to the View-Model and opens
        //               books.xml from the program's folder if it is there.
        // PARAMETERS  : none
        // RETURNS     : n/a
        //
        public MainWindow()
        {
            InitializeComponent();
            DataContext = viewModel;

            if (viewModel.OpenStartFile(AppContext.BaseDirectory) == false)
            {
                MessageBox.Show(viewModel.ErrorMessage, "Book Inventory");
            }
        }

        // Methods

        //
        // METHOD      : Command_CanExecute
        // DESCRIPTION : Tells WPF that the New, Open, Save, Save As, Exit and
        //               Help commands can always be used.
        // PARAMETERS  : object sender                : the element the command is bound to
        //               CanExecuteRoutedEventArgs e  : set CanExecute to enable the command
        // RETURNS     : void
        //
        private void Command_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = true;
        }

        //
        // METHOD      : DeleteCommand_CanExecute
        // DESCRIPTION : Tells WPF that Delete Book can only be used when a book
        //               is selected, so the menu item and button are greyed out
        //               otherwise.
        // PARAMETERS  : object sender                : the element the command is bound to
        //               CanExecuteRoutedEventArgs e  : set CanExecute to enable the command
        // RETURNS     : void
        //
        private void DeleteCommand_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = viewModel.IsBookSelected;
        }

        //
        // METHOD      : NewCommand_Executed
        // DESCRIPTION : File > New Book. Adds an empty book and puts the cursor
        //               in its Title box.
        // PARAMETERS  : object sender              : the element the command is bound to
        //               ExecutedRoutedEventArgs e  : information about the command
        // RETURNS     : void
        //
        private void NewCommand_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            viewModel.NewBook();
            tbTitle.Focus();
        }

        //
        // METHOD      : OpenCommand_Executed
        // DESCRIPTION : File > Open. Gives the user the chance to save any
        //               unsaved changes, shows the Open File Dialog and opens
        //               the chosen file.
        // PARAMETERS  : object sender              : the element the command is bound to
        //               ExecutedRoutedEventArgs e  : information about the command
        // RETURNS     : void
        //
        private void OpenCommand_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            if (viewModel.IsDataChanged == false || SaveQuestion() == true)
            {
                OpenFileDialog ofd = new OpenFileDialog();
                ofd.Filter = FILE_FILTER;
                ofd.Title = "Open a Book Inventory File";

                if (ofd.ShowDialog() == true)
                {
                    if (viewModel.OpenFile(ofd.FileName) == false)
                    {
                        MessageBox.Show(viewModel.ErrorMessage, "Book Inventory");
                    }
                }
            }
        }

        //
        // METHOD      : SaveCommand_Executed
        // DESCRIPTION : File > Save. Saves to the current file, or shows the
        //               Save File Dialog if there is no file yet.
        // PARAMETERS  : object sender              : the element the command is bound to
        //               ExecutedRoutedEventArgs e  : information about the command
        // RETURNS     : void
        //
        private void SaveCommand_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            Save();
        }

        //
        // METHOD      : SaveAsCommand_Executed
        // DESCRIPTION : File > Save As. Saves the books to a file chosen in the
        //               Save File Dialog.
        // PARAMETERS  : object sender              : the element the command is bound to
        //               ExecutedRoutedEventArgs e  : information about the command
        // RETURNS     : void
        //
        private void SaveAsCommand_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            SaveAs();
        }

        //
        // METHOD      : ExitCommand_Executed
        // DESCRIPTION : File > Exit. Closes the window. The unsaved changes
        //               question is asked in Window_Closing, so Exit behaves
        //               exactly the same as the "X" button.
        // PARAMETERS  : object sender              : the element the command is bound to
        //               ExecutedRoutedEventArgs e  : information about the command
        // RETURNS     : void
        //
        private void ExitCommand_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            Close();
        }

        //
        // METHOD      : DeleteCommand_Executed
        // DESCRIPTION : Edit > Delete Book. Asks the user to confirm, then
        //               deletes the selected book.
        // PARAMETERS  : object sender              : the element the command is bound to
        //               ExecutedRoutedEventArgs e  : information about the command
        // RETURNS     : void
        //
        private void DeleteCommand_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            if (viewModel.SelectedBook != null)
            {
                string message = "Are you sure you want to delete \"" + viewModel.SelectedBook.Title + "\"?";
                MessageBoxResult result = MessageBox.Show(message, "Book Inventory", MessageBoxButton.YesNo);

                if (result == MessageBoxResult.Yes)
                {
                    viewModel.DeleteBook();
                    lvBooks.Focus();
                }
            }
        }

        //
        // METHOD      : HelpCommand_Executed
        // DESCRIPTION : Help > About (or F1). Shows the About box as a modal dialog.
        // PARAMETERS  : object sender              : the element the command is bound to
        //               ExecutedRoutedEventArgs e  : information about the command
        // RETURNS     : void
        //
        private void HelpCommand_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            AboutBox aboutBox = new AboutBox();
            aboutBox.Owner = this;
            aboutBox.ShowDialog();
        }

        //
        // METHOD      : Window_Closing
        // DESCRIPTION : Runs when the window is closing (File > Exit or the "X"
        //               button). If there are unsaved changes, the user can Save
        //               and Exit, Exit without Saving, or Cancel, which keeps
        //               the window open.
        // PARAMETERS  : object? sender    : the window that is closing
        //               CancelEventArgs e : set Cancel to true to keep the window open
        // RETURNS     : void
        //
        private void Window_Closing(object? sender, CancelEventArgs e)
        {
            if (viewModel.IsDataChanged == true)
            {
                if (SaveQuestion() == true)
                {
                    e.Cancel = false;
                }
                else
                {
                    e.Cancel = true;
                }
            }
        }

        //
        // METHOD      : SaveQuestion
        // DESCRIPTION : Asks the user whether to save the unsaved changes, with
        //               a Yes / No / Cancel message box. Yes saves the books (with
        //               the Save File Dialog if needed), No throws the changes
        //               away, and Cancel stops the operation.
        // PARAMETERS  : none
        // RETURNS     : bool : true if the caller can go ahead (the books were
        //                      saved or the user chose not to save), false if
        //                      the user cancelled or the save did not happen
        //
        private bool SaveQuestion()
        {
            string message = "Do you want to Save changes to " + viewModel.FileName + "?";
            bool canContinue = false;

            MessageBoxResult result = MessageBox.Show(message, "Book Inventory", MessageBoxButton.YesNoCancel);

            if (result == MessageBoxResult.Cancel)
            {
                canContinue = false;
            }
            else if (result == MessageBoxResult.Yes)
            {
                canContinue = Save();
            }
            else
            {
                canContinue = true;
            }

            return canContinue;
        }

        //
        // METHOD      : Save
        // DESCRIPTION : Saves the books to the current file. If there is no file
        //               yet, the Save File Dialog is shown instead (the same as
        //               Save As). If the books cannot be saved, a message box
        //               tells the user why.
        // PARAMETERS  : none
        // RETURNS     : bool : true if the books were saved, false if they were not
        //
        private bool Save()
        {
            bool wasSaved = false;

            if (viewModel.HasFile() == false)
            {
                wasSaved = SaveAs();
            }
            else
            {
                wasSaved = viewModel.SaveFile(viewModel.FileName);

                if (wasSaved == false)
                {
                    MessageBox.Show(viewModel.ErrorMessage, "Book Inventory");
                }
            }

            return wasSaved;
        }

        //
        // METHOD      : SaveAs
        // DESCRIPTION : Shows the Save File Dialog and saves the books to the
        //               file the user picks. If the books cannot be saved, a
        //               message box tells the user why.
        // PARAMETERS  : none
        // RETURNS     : bool : true if the books were saved, false if the user
        //                      cancelled the dialog or the save did not work
        //
        private bool SaveAs()
        {
            bool wasSaved = false;

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = FILE_FILTER;
            sfd.Title = "Save the Book Inventory";
            sfd.FileName = InventoryViewModel.START_FILE_NAME;

            if (sfd.ShowDialog() == true)
            {
                wasSaved = viewModel.SaveFile(sfd.FileName);

                if (wasSaved == false)
                {
                    MessageBox.Show(viewModel.ErrorMessage, "Book Inventory");
                }
            }

            return wasSaved;
        }
    }
}
