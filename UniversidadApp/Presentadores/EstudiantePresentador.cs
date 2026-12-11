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

        public void RegistrarEstudiante(string nombre, string apellido, string correo)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(nombre) ||
                    string.IsNullOrWhiteSpace(apellido) ||
                    string.IsNullOrWhiteSpace(correo))
                {
                    _vista.MostrarError("Complete todos los campos.");
                    return;
                }

                Estudiante estudiante = new Estudiante
                {
                    Nombre = nombre,
                    Apellido = apellido,
                    Correo = correo
                };

                int resultado = _repository.Insertar(estudiante);

                if (resultado > 0)
                {
                    _vista.MostrarExito("Estudiante registrado correctamente.");
                    _vista.LimpiarFormularioRegistro();
                    CargarEstudiantes();
                }
                else
                {
                    _vista.MostrarError("No se pudo registrar el estudiante.");
                }
            }
            catch (Exception ex)
            {
                _vista.MostrarError("Ocurrió un error: " + ex.Message);
            }
        }
    }
}