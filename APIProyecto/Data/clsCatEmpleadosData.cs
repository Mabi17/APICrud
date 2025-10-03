using System.Data;
using System.Data.SqlClient;

namespace APIProyecto.Data
{
    public class clsCatEmpleadosData
    {
        private readonly string conexion;

        public clsCatEmpleadosData()
        {

        }

        public clsCatEmpleadosData(IConfiguration configuration)
        {
            conexion = configuration.GetConnectionString("CadenaSQL")!;
        }

        public async Task<List<clsCatEmpleados>> ListaEmpleados()
        {
            List<clsCatEmpleados> lista = new List<clsCatEmpleados> ();
            using (var con = new SqlConnection(conexion))
            {
                await con.OpenAsync();
                SqlCommand cmd = new SqlCommand("sp_listaEmpleado", con);
                cmd.CommandType = CommandType.StoredProcedure;
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        lista.Add(new clsCatEmpleados
                        {
                            intIdEmpleado   = Convert.ToInt32(reader["IDEMPLEADO"]),
                            strNombreCompleto = reader["NOMBRECOMPLETO"].ToString(),
                            strCorreo = reader["CORREO"].ToString(),
                            dblSueldo = Convert.ToDecimal(reader["SUELDO"]),
                            strFechaContrato = Convert.ToDateTime(reader["FECHACONTRATO"]),
                            strEstatus = reader["ESTATUS"].ToString()
                        });
                    }
                }
            }
            return lista;
        }

        public async Task<clsCatEmpleados> ObtenerEmpleado(int pintIdEmpleado)
        {
            clsCatEmpleados objEmpleado = new clsCatEmpleados ();
            using (var con = new SqlConnection(conexion))
            {
                await con.OpenAsync();
                SqlCommand cmd = new SqlCommand("sp_obtenerEmpleado", con);
                cmd.Parameters.AddWithValue("@IdEmpleado", pintIdEmpleado);
                cmd.CommandType = CommandType.StoredProcedure;
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        objEmpleado = new clsCatEmpleados
                        {
                            intIdEmpleado = Convert.ToInt32(reader["IDEMPLEADO"]),
                            strNombreCompleto = reader["NOMBRECOMPLETO"].ToString(),
                            strCorreo = reader["CORREO"].ToString(),
                            dblSueldo = Convert.ToDecimal(reader["SUELDO"]),
                            strFechaContrato = Convert.ToDateTime(reader["FECHACONTRATO"]),
                            strEstatus = reader["ESTATUS"].ToString()
                        };
                    }
                }
            }
            return objEmpleado;
        }

        public async Task<bool> CrearEmpleado(clsCatEmpleados pobjCatEmpleados)
        {
            bool bolRespuesta = false;
            using (var con = new SqlConnection(conexion))
            {
                SqlCommand cmd = new SqlCommand("sp_crearEmpleado", con);
                cmd.Parameters.AddWithValue("@NombreCompleto", pobjCatEmpleados.strNombreCompleto);
                cmd.Parameters.AddWithValue("@Correo", pobjCatEmpleados.strCorreo);
                cmd.Parameters.AddWithValue("@Sueldo", pobjCatEmpleados.dblSueldo);
                cmd.Parameters.Add("@FechaContrato", SqlDbType.Date).Value = pobjCatEmpleados.strFechaContrato;
                cmd.Parameters.AddWithValue("@Estatus", pobjCatEmpleados.strEstatus);

                cmd.CommandType = CommandType.StoredProcedure;
                try
                {
                    await con.OpenAsync();
                    bolRespuesta = await cmd.ExecuteNonQueryAsync() > 0 ? false : true;
                } catch (Exception ex) {
                    Console.WriteLine($"Error: {ex.Message}");
                    return false;
                }
            }
            return bolRespuesta;
        }

        public async Task<bool> EditarEmpleado(clsCatEmpleados pobjCatEmpleados)
        {
            bool bolRespuesta = false;
            using (var con = new SqlConnection(conexion))
            {
                SqlCommand cmd = new SqlCommand("sp_editarEmpleado", con);
                cmd.Parameters.AddWithValue("@IdEmpleado", pobjCatEmpleados.intIdEmpleado);
                cmd.Parameters.AddWithValue("@NombreCompleto", pobjCatEmpleados.strNombreCompleto);
                cmd.Parameters.AddWithValue("@Correo", pobjCatEmpleados.strCorreo);
                cmd.Parameters.AddWithValue("@Sueldo", pobjCatEmpleados.dblSueldo);
                cmd.Parameters.Add("@FechaContrato", SqlDbType.Date).Value = pobjCatEmpleados.strFechaContrato;
                cmd.Parameters.AddWithValue("@Estatus", pobjCatEmpleados.strEstatus);

                cmd.CommandType = CommandType.StoredProcedure;
                try
                {
                    await con.OpenAsync();
                    bolRespuesta = await cmd.ExecuteNonQueryAsync() > 0 ? false : true;
                }
                catch (Exception ex)
                {
                    return false;
                }
            }
            return bolRespuesta;
        }

        public async Task<bool> EliminarEmpleado(int pintIdEmpleado)
        {
            bool bolRespuesta = false;
            using (var con = new SqlConnection(conexion))
            {
                SqlCommand cmd = new SqlCommand("sp_eliminarEmpleado", con);
                cmd.Parameters.AddWithValue("@IdEmpleado", pintIdEmpleado);
                cmd.CommandType = CommandType.StoredProcedure;
                try
                {
                    await con.OpenAsync();
                    bolRespuesta = await cmd.ExecuteNonQueryAsync() > 0 ? false : true;
                }
                catch (Exception ex)
                {
                    return false;
                }
            }
            return bolRespuesta;
        }

        public int intIdEmpleado { get; set; }
        public string strNombreCompleto { get; set; }
        public string strCorreo { get; set; }
        public decimal dblSueldo { get; set; }
        public DateTime strFechaContrato { get; set; }
        public string strEstatus { get; set; }



    }
}
