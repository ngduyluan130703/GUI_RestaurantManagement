using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI_RestaurantManagement
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {                                                                                         
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            LogInGUI loginGUI = new LogInGUI();
            Application.Run(loginGUI);
            //if (loginGUI.UserSuccessfullyAuthenticated)
            //    if(loginGUI.role == "Admin")
            //    {
            //        Application.Run(new MainMenu_ForAdminGUI(loginGUI.id, loginGUI.name));
            //    }
            //    else
            //    {
            //        Application.Run(new MainMenuGUI(loginGUI.id, loginGUI.name, loginGUI.role));
            //    }
        }
    }
}
