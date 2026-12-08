using UniversidadApp.Modelo;
using System.Collections.Generic;

namespace UniversidadApp.Repositories
{
    public interface IEstudianteRepository
    {
        List<Estudiante> ObtenerTodos();
        List<Estudiante> BuscarPorNombre(string filtro);
        int Insertar(Estudiante estudiante);
    }
}