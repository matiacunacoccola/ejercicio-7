namespace TurnosPeluqueria_EJ06.Models;
using Dapper;
using Microsoft.Data.SqlClient;
using TurnosPeluqueria_EJ06.Models;


public class BD
{
    private string _connectionString =
        @"Server=localhost; Database= TurnosDB; Integrated Security= True; TrustServerCertificate=True;";

    public List<Turno> ObtenerTurnos()
    {
        List<Turno>turnos= new List<Turno>();
        using(SqlConnection connection= new SqlConnection (_connectionString))
        {
            string query= "SELECT * FROM Turnos ORDER BY FechaHora ASC";
            turnos= connection.Query<Turno>(query).ToList();

        }
        return turnos;

    }

    public int AgregarTurno(Turno t)
    {
        string query= " INSERT INTO Turnos (NombreCliente, Servicio, FechaHora, Estado) VALUES (@pNombreCliente, @pServicio ,@pFechaHora ,@pEstado)";
        using(SqlConnection connection = new SqlConnection(_connectionString))
        {
            return connection.Execute(query, new { pNombreCliente=t.NombreCliente , pServicio= t.Servicio , pFechaHora=t.FechaHora, pEstado= t.Estado});
        }
       
    }


    /*
    public int CambiarEstado(int id, string nuevoEstado)
    {
        // TODO

        throw new NotImplementedException();
    }
    */
}