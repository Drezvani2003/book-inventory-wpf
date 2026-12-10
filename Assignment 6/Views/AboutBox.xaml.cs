/*
* FILE          : AboutBox.xaml.cs
* PROJECT       : PROG2511 - Assignment 6 (Book Inventory - WPF MVVM)
* PROGRAMMER    : Danial Rezvanirashidabad
* FIRST VERSION : 2026-11-20
* DESCRIPTION   :
*   This file contains the code-behind for the Book Inventory About box,
*   a modal window that shows information about the application.
*/

namespace Assignment_6
{
    //
    // NAME    : AboutBox
    // PURPOSE : The AboutBox class is the custom About dialog for Book
    //           Inventory. It is shown as a modal window from Help > About and
    //           closes when the user clicks the Close button same as pressing Esc.
    //
    public partial class AboutBox : Window
    {
        // Constructors

        //
        // METHOD      : AboutBox
        // DESCRIPTION : Builds the About box from its XAML.
        // PARAMETERS  : none
        // RETURNS     : n/a
        //
        public AboutBox()
        {
            InitializeComponent();
        }

        // Methods

        //
        // METHOD      : CloseCommand_Executed
        // DESCRIPTION : Closes the About box and returns to the main window.
        // PARAMETERS  : object sender              : the element the command is bound to
        //               ExecutedRoutedEventArgs e  : information about the command
        // RETURNS     : void
        //
        private void CloseCommand_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            Close();
        }
    }
}
