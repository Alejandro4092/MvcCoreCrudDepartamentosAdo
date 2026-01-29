using Microsoft.Data.SqlClient;
using MvcCoreCrudDepartamentosAdo.Models;
using System.Data;
using System.Numerics;

namespace MvcCoreCrudDepartamentosAdo.Repositories
{
    public class RepositoryDepartamentos
    {
        private SqlConnection cn;
        private SqlCommand com;
        private SqlDataReader reader;
        public RepositoryDepartamentos()
        {
            string connectionString = @"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=Hospital;Persist Security Info=True;User ID=SA;Encrypt=True;Trust Server Certificate=True";
            this.cn = new SqlConnection(connectionString);
            this.com = new SqlCommand();
            this.com.Connection = this.cn;
        }
        public async Task<List<Departamento>> GetDepartamentosAsync()
        {
            string sql = "select * from DEPT";
            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            this.reader = await this.com.ExecuteReaderAsync();
            List<Departamento> hosptiales = new List<Departamento>();
            while (await this.reader.ReadAsync())
            {
                Departamento d = new Departamento();
                d.IdDepartamento = int.Parse(this.reader["DEPT_NO"].ToString());
                d.Nombre = this.reader["DNOMBRE"].ToString();
                d.Localidad = this.reader["LOC"].ToString();

                hosptiales.Add(d);
            }
            await this.reader.CloseAsync();
            await this.cn.CloseAsync();
            return hosptiales;

        }
        public async Task<Departamento> FindDepartamentoAsync(int idDepartamento)
        {
            string sql = "select * from DEPT where DEPT_NO=@deptno";
            this.com.Parameters.AddWithValue("@deptno", idDepartamento);
            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            this.reader = await this.com.ExecuteReaderAsync();
            Departamento dept = new Departamento();
            await this.reader.ReadAsync();
            dept.IdDepartamento = int.Parse(this.reader["DEPT_NO"].ToString());
            dept.Nombre = this.reader["DNOMBRE"].ToString();
            dept.Localidad = this.reader["LOC"].ToString();
            await this.reader.CloseAsync();
            await this.cn.CloseAsync();
            this.com.Parameters.Clear();
            return dept;
        }
        public async Task InsertDepartamentoAsync
            (int idDepartamento, string nombre, string localidad)
        {
            string sql = "insert into DEPT values (@deptno, @nombre, @localidad)";
            this.com.Parameters.AddWithValue("@deptno", idDepartamento);
            this.com.Parameters.AddWithValue("@nombre", nombre);
            this.com.Parameters.AddWithValue("@localidad", localidad);
            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            await this.com.ExecuteNonQueryAsync();
            await this.cn.CloseAsync();
            this.com.Parameters.Clear();
        }
        public async Task UpdateDepartamentoAsync(int idDepartamento, string nombre
            , string localidad)
        {
            string sql = "update DEPT set DNOMBRE=@nombre,LOC=@localidad where DEPT_NO=@deptno";
            this.com.Parameters.AddWithValue("@nombre", nombre);
            this.com.Parameters.AddWithValue("@localidad", localidad);
            this.com.Parameters.AddWithValue("@deptno", idDepartamento);
            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            await this.com.ExecuteNonQueryAsync();
            await this.cn.CloseAsync();
            this.com.Parameters.Clear();
        }
        public async Task DeleteDepartamentoAsync(int idDepartamento)
        {
            string sql = "delete from DEPT where DEPT_NO=@deptno";
            this.com.Parameters.AddWithValue("@deptno", idDepartamento);
            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            await this.com.ExecuteNonQueryAsync();
            await this.cn.CloseAsync();
            this.com.Parameters.Clear();
        }
    }
}
