using System;
using System.Collections.Generic;
using UniversidadApp.Modelo;
using UniversidadApp.Vistas;
using UniversidadApp.Repositories;

namespace UniversidadApp.Presentadores
{
    public class EstudiantePresentador
    {
        private IEstudianteView _vista;
        private IEstudianteRepository _repository;

        public EstudiantePresentador(IEstudianteView vista, IEstudianteRepository repository)
        {
            _vista = vista;
            _repository = repository;
        }

        public void CargarEstudiantes()
        {
            try
            {
                List<Estudiante> lista = _repository.ObtenerTodos();

                _vista.MostrarEstudiantes(lista);
            }
            catch (Exception ex)
            {
                _vista.MostrarError("Ocurrió un error: " + ex.Message);
            }
        }
    }
}