using Microsoft.AspNetCore.Mvc;
using ApiDemoAlond.Data;
using System.Data;
using System.Data.SqlClient;

namespace ApiDemoAlond.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductoController : ControllerBase
    {
        private readonly ConexionSQL _conexion;

        public ProductoController(ConexionSQL conexion)
        {
            _conexion = conexion;
        }

        //  GET - Listar todos los productos
        [HttpGet]
        public IActionResult Listar()
        {
            var productos = new List<object>();

            using (var conn = _conexion.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("sp_ListarProductos", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        productos.Add(new
                        {
                            Id = dr["Id"],
                            Nombre = dr["Nombre"],
                            Precio = dr["Precio"]
                        });
                    }
                }
            }

            return Ok(productos);
        }

        //  POST - Insertar nuevo producto
        [HttpPost]
        public IActionResult Insertar(string nombre, decimal precio)
        {
            using (var conn = _conexion.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("sp_InsertarProducto", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Nombre", nombre);
                cmd.Parameters.AddWithValue("@Precio", precio);

                cmd.ExecuteNonQuery();
            }

            return Ok("✅ Producto insertado correctamente");
        }

        // PUT - Actualizar producto existente
        [HttpPut]
        public IActionResult Actualizar(int id, string nombre, decimal precio)
        {
            using (var conn = _conexion.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("sp_ActualizarProducto", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.Parameters.AddWithValue("@Nombre", nombre);
                cmd.Parameters.AddWithValue("@Precio", precio);

                int filasAfectadas = cmd.ExecuteNonQuery();

                if (filasAfectadas > 0)
                    return Ok("✅ Producto actualizado correctamente");
                else
                    return NotFound("❌ Producto no encontrado");
            }
        }

        // DELETE - Eliminar producto por ID
        [HttpDelete("{id}")]
        public IActionResult Eliminar(int id)
        {
            using (var conn = _conexion.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("sp_EliminarProducto", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", id);

                int filasAfectadas = cmd.ExecuteNonQuery();

                if (filasAfectadas > 0)
                    return Ok("✅ Producto eliminado correctamente");
                else
                    return NotFound("❌ Producto no encontrado");
            }
        }
    }
}
