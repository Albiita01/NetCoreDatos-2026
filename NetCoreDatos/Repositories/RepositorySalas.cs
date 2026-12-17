using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace NetCoreDatos.Repositories
{
    internal class RepositorySalas
    {
        string connectionString;
        SqlConnection cn;
        SqlCommand com;
        SqlDataReader reader;

        public RepositorySalas()
        {
            this.connectionString = @"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=HOSPITAL;Persist Security Info=True;User ID=sa;Password=Admin123;Trust Server Certificate=True";
            this.cn = new SqlConnection(this.connectionString);
            this.com = new SqlCommand();
        }

        public async Task<List<string>> GetNombresSalaAsync()
        {
            // En la BBDD se repite el nombre de la sala 2 veces, con el DISTINCT hace que solo salga 1 vez
            string sql = "select DISTINCT NOMBRE from SALA";
            this.com.Connection = this.cn;
            this.com.CommandType = System.Data.CommandType.Text;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            this.reader = await this.com.ExecuteReaderAsync();
            List<string> salas = new List<string>();
            while (await this.reader.ReadAsync())
            {
                string sala = this.reader["nombre"].ToString();
                salas.Add(sala);
            }
            await this.reader.CloseAsync();
            await this.cn.CloseAsync();
            return salas;
        }

        public async Task<int> UpdateNombreSalaAsync(string antiguo, string nuevo)
        {
            // Se modifica 2 veces el nombre porque en la BBDD se repite cada nombre 2 veces
            string sql = "update SALA set NOMBRE=@nuevo where NOMBRE=@antiguo";
            this.com.Parameters.AddWithValue("@nuevo", nuevo);
            this.com.Parameters.AddWithValue("@antiguo", antiguo);

            this.com.Connection = this.cn;
            this.com.CommandType = System.Data.CommandType.Text;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();

            int filasAfectadas = await this.com.ExecuteNonQueryAsync();
            this.com.Parameters.Clear();
            await this.cn.CloseAsync();
            return filasAfectadas;

        }
    }
}
