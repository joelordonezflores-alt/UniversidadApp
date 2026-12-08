using UniversidadApp.Modelo;
using System.Collections.Generic;

namespace UniversidadApp.Vistas
{
    public interface IEstudianteView
    {
        void MostrarEstudiantes(List<Estudiante> estudiantes);
        void MostrarError(string mensaje);
        void MostrarExito(string mensaje);
        void EstablecerCargando(bool cargando);
        void LimpiarFormularioRegistro();
    }
}