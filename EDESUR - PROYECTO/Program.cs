using EDESUR___PROYECTO.UI;
using log4net;
using log4net.Config;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EDESUR___PROYECTO
{
     class Program
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(Program));

        static void Main(string[] args)
        {
            XmlConfigurator.Configure(); // lee log4net.config
            var cs = ConfigurationManager.ConnectionStrings["EdesurDb"].ConnectionString;
            ConsoleUI.SetConnectionString(cs);

            var session = ConsoleUI.SignIn();
            if (session == null) return;

            if (session.Item3 == "ADMIN")
                ConsoleUI.RunMenuAdmin(session.Item1, session.Item2);
            else
                ConsoleUI.RunMenuUsuario(session.Item1, session.Item2);
        }
    }
}