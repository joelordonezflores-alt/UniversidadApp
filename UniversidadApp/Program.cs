using UniversidadApp.Repositories;

namespace UniversidadApp
{
    internal static class Program
    {
        private const string DefaultConnectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=Universidad;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30";

        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            IEstudianteRepository repositorio =
                new EstudianteRepository(DefaultConnectionString);

            Application.Run(new Form1(repositorio));
        }
    }
}