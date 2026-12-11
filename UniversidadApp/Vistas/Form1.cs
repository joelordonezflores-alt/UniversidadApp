using UniversidadApp.Modelo;
using UniversidadApp.Repositories;
using UniversidadApp.Vistas;
using UniversidadApp.Presentadores;

namespace UniversidadApp
{
    public partial class Form1 : Form, IEstudianteView
    {
        private EstudiantePresentador? _presenter;

        public Form1()
        {
            InitializeComponent();
        }

        public Form1(IEstudianteRepository repositorio) : this()
        {
            _presenter = new EstudiantePresentador(this, repositorio);
        }

        public void MostrarEstudiantes(List<Estudiante> estudiantes)
        {
            dgvEstudiante.DataSource = estudiantes;
        }

        public void MostrarError(string mensaje)
        {
            MessageBox.Show(mensaje);
        }

        public void MostrarExito(string mensaje)
        {
            MessageBox.Show(mensaje);
        }

        public void EstablecerCargando(bool cargando)
        {
            btnCargar.Enabled = !cargando;
            btnRegistrar.Enabled = !cargando;
        }

        public void LimpiarFormularioRegistro()
        {
            txtNombre.Clear();
            txtApellido.Clear();
            txtCorreo.Clear();
        }

        private void dgvEstudiante_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnCargar_Click(object sender, EventArgs e)
        {
            _presenter?.CargarEstudiantes();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            _presenter?.RegistrarEstudiante(
                txtNombre.Text,
                txtApellido.Text,
                txtCorreo.Text);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}