using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace NetCoreDatos
{
    public class Data02Parametros
    {
        string connectionString;
        SqlConnection cn;
        SqlCommand com;
        SqlDataReader reader;

        public Data02Parametros()
        {
            this.connectionString = @"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=HOSPITAL;Persist Security Info=True;User ID=sa;Password=Admin123;Trust Server Certificate=True";
            this.cn = new SqlConnection(this.connectionString);
            this.com = new SqlCommand();
        }

        // Esta forma está bien
        public async Task BuscarEmpleadosDepartamentoAsync(int dato)
        {
            String sql = "select * from EMP where DEPT_NO=@dato";
            // Si es un parámetro simple (int, string), con esto basta
            this.com.Parameters.AddWithValue("@dato", dato);

            // Si fuera un tipo de dato más complejo, habría que poner esto, pero esto nos lo ha dicho como información
            //SqlParameter pam = new SqlParameter("@dato", 0);
            //pam.Direction = System.Data.ParameterDirection.Input;
            //pam.SqlDbType = System.Data.SqlDbType.Int;
            //pam.Value = dato;
            //this.com.Parameters.Add(pam);

            this.com.Connection = this.cn;
            this.com.CommandType = System.Data.CommandType.Text;
            this.com.CommandText = sql;

            await this.cn.OpenAsync();
            this.reader = await this.com.ExecuteReaderAsync();
            while (await this.reader.ReadAsync())
            {
                string apellido = this.reader["APELLIDO"].ToString();
                string oficio = this.reader["OFICIO"].ToString();
                Console.WriteLine($"Apellido: {apellido} - Oficio: {oficio}");
            }
            // Una vez hechas las cosas, hay que liberar tanto los parámetros como el reader
            this.com.Parameters.Clear();
            await this.reader.CloseAsync();
            await this.cn.CloseAsync();
        }

        // Esta forma está casi bien
        public void BuscarEmpleadosDepartamentoParametro(string dato)
        {
            String sql = "select * from EMP where DEPT_NO=@dato";
            // Si es un parámetro simple (int, string), con esto basta
            this.com.Parameters.AddWithValue("@dato", dato);

            // Si fuera un tipo de dato más complejo, habría que poner esto, pero esto nos lo ha dicho como información
            //SqlParameter pam = new SqlParameter("@dato", 0);
            //pam.Direction = System.Data.ParameterDirection.Input;
            //pam.SqlDbType = System.Data.SqlDbType.Int;
            //pam.Value = dato;
            //this.com.Parameters.Add(pam);

            this.com.Connection = this.cn;
            this.com.CommandType = System.Data.CommandType.Text;
            this.com.CommandText = sql;

            this.cn.Open();
            this.reader = this.com.ExecuteReader();
            while (this.reader.Read())
            {
                string apellido = this.reader["APELLIDO"].ToString();
                string oficio = this.reader["OFICIO"].ToString();
                Console.WriteLine($"Apellido: {apellido} - Oficio: {oficio}");
            }
            // Una vez hechas las cosas, hay que liberar tanto los parámetros como el reader
            this.com.Parameters.Clear();
            this.reader.Close();
            this.cn.Close();
        }

        // Esta forma está mal
        public void BuscarEmpleadosDepartamento(string dato)
        {
            String sql = "select * from EMP where DEPT_NO=" + dato;
            this.com.Connection = this.cn;
            this.com.CommandType = System.Data.CommandType.Text;
            this.com.CommandText = sql;

            this.cn.Open();
            this.reader = this.com.ExecuteReader();
            while (this.reader.Read())
            {
                string apellido = this.reader["APELLIDO"].ToString();
                string oficio = this.reader["OFICIO"].ToString();
                Console.WriteLine($"Apellido: {apellido} - Oficio: {oficio}");
            }
                this.reader.Close();
                this.cn.Close();            
        }

        


    }
}
