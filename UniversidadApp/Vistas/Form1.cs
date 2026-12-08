using UniversidadApp.Repositories;

namespace UniversidadApp
{
    public partial class Form1 : Form
    {
        private readonly IEstudianteRepository? _repositorio;

        public Form1()
        {
            InitializeComponent();
        }

        public Form1(IEstudianteRepository repositorio) : this()
        {
            _repositorio = repositorio;
        }
    }
}