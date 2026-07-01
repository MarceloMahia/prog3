using System;
using System.Runtime.InteropServices;
using Microsoft.VisualBasic;
using System.ComponentModel.Design.Serialization;
using System.Diagnostics;
using System.Reflection.Metadata;
/*Import de los drivers MySql*/
using MySqlConnection = MySql.Data.MySqlClient.MySqlConnection;
using MySqlCommand = MySql.Data.MySqlClient.MySqlCommand;
using MySqlDataReader = MySql.Data.MySqlClient.MySqlDataReader;
using MySqlTransaction = MySql.Data.MySqlClient.MySqlTransaction;
using System.Security.Cryptography;
using BCrypt.Net;

namespace Progra3card.Administrativo
{
    class Program
    {

        static void Main(string[] args)
        {
            bool salir = false;
            while (!salir)
            {
                Console.Clear();
                Console.WriteLine("========================================");
                Console.WriteLine("    SISTEMA ADMINISTRATIVO PROGRA3CARD   ");
                Console.WriteLine("========================================");
                Console.WriteLine("1. Emitir Nueva Tarjeta (Alta de Cliente)");
                Console.WriteLine("2. Listar Tarjetas");
                Console.WriteLine("3. Ver Detalle de una Tarjeta / Cliente");
                Console.WriteLine("4. Eliminar Tarjeta (Baja de Sistema)");
                Console.WriteLine("5. Emitir Nueva Liquidación Mensual");
                Console.WriteLine("6. Salir");
                Console.WriteLine("========================================");
                Console.Write("Seleccione una opción: ");

                switch (Console.ReadLine())
                {
                    case "1": MenuEmitirTarjeta(); break;
                    case "2": MenuListarTarjetas(); break;
                    case "3": MenuVerDetalleTarjeta(); break;
                    case "4": MenuEliminarTarjeta(); break;
                    case "5": MenuEmitirLiquidacion(); break;
                    case "6": salir = true; break;
                    default:
                        Console.WriteLine("Opción no válida. Presione una tecla para continuar...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        // Funciones a completar:


        /*----------1----------*/
        static void MenuEmitirTarjeta()
        {
            bool tipoDocValido = false;
            string tipoDoc = "";
            do
            {
                Console.WriteLine("Tipo de documento (DNI/PASAPORTE)");
                tipoDoc = Console.ReadLine() ?? "";
                if(tipoDoc == "DNI" || tipoDoc == "PASAPORTE")
                {
                    tipoDocValido = true;
                }
                else
                {
                    Console.WriteLine("Tipo de DNI no valid. Ingrese uno de los tipos (DNI/PASAPORTE)");
                }

            }
            while(!tipoDocValido);
        
            Console.WriteLine("Numero de documento: ");
            string documento = Console.ReadLine() ?? "";
        
            Console.WriteLine("Nombre: ");
            string nombre = Console.ReadLine() ?? "";
            
            Console.WriteLine("Apellido: ");
            string apellido = Console.ReadLine() ?? "";
            
            Console.WriteLine("Fecha de nacimiento(YYYY-MM-DD): ");
            string fechaNac = Console.ReadLine() ?? "";
            
            Console.WriteLine("Email: ");
            string email = Console.ReadLine() ?? "";

            Console.WriteLine("Usuario: ");
            string usuario = Console.ReadLine() ?? "";

            Console.WriteLine("Password: ");
            string password = Console.ReadLine() ?? "";

            
            bool bancoValido = false;
            string banco = "";
            do
            {
                banco = Console.ReadLine() ?? "";
                Console.Write("Banco emisor ==>  'Banco Galicia' 'Banco Santander' 'Banco Nación\n");
                if(banco== "Banco Galicia" || banco== "Banco Santander" || banco == "Banco Nación")
                {
                    bancoValido = true;
                }
                else
                {
                    Console.WriteLine("Banco invalido. Ingrese una de los opciones mencionadas");
                }
            }while(!bancoValido);

            InsertarNuevoUsuarioYTarjeta(documento,tipoDoc,nombre,apellido,fechaNac,email,usuario,password,banco);

        }
        
        /*----------2----------*/

        static void MenuListarTarjetas()
        {
            Console.Clear();
            Console.WriteLine("--- LISTADO GENERAL DE TARJETAS ---");
            Console.WriteLine("{0,-12} {1,-18} {2,-20} {3,-15}", "Nro Cuenta", "Nro Tarjeta", "Banco Emisor", "DNI Titular");
            Console.WriteLine("----------------------------------------------------------------------");
            // === A realizar ===
            // Aquí deben implementar un SELECT sobre la tabla 'tarjetas'
            
            // para recorrer las filas e imprimirlas en la consola.            
            ObtenerYMostrarTarjetas();
            Console.WriteLine("\nPresione una tecla para volver al menú...");
            Console.ReadKey();
        }
         /*----------3----------*/

        static void MenuVerDetalleTarjeta()
        {
            Console.Clear();
            Console.WriteLine("--- DETALLE DE TARJETA Y CLIENTE ---");
            Console.Write("Ingrese el Número de Cuenta a consultar: ");
            int numCuenta = Convert.ToInt32(Console.ReadLine());

            
            // === A realizar ===
            // Aquí deben realizar un SELECT con un JOIN entre 'tarjetas' y 'usuarios' 
            /*string sql = "SELECT * FROM usuarios u JOIN tarjetas t ON usuarios.id = tarjetas.usuario_id"; 
            MySqlDataReader reader = cmd.ExecuteReader();
            
            while (reader.Read())
            {
                Console.WriteLine(
                    "{0,-12} {1,-18} {2,-20} {3,-15}",
                    reader["num_cuenta"],
                    reader["numero_tarjeta"],
                    reader["banco_emisor"],
                    reader["dni"]
                );
            }*/
            // filtrando por el numCuenta para traer todos los campos (Nombre, Apellido, Email, Saldo, etc.)
            
            MostrarDetalleCompleto(numCuenta);

            Console.WriteLine("\nPresione una tecla para volver al menú...");
            Console.ReadKey();
        }
        /*----------4----------*/
        static void MenuEliminarTarjeta()
        {
            Console.Clear();
            Console.WriteLine("--- ELIMINAR TARJETA DEL SISTEMA ---");
            Console.Write("Ingrese el Número de Cuenta de la tarjeta a dar de baja: ");
            int numCuenta = Convert.ToInt32(Console.ReadLine());

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n⚠️ ADVERTENCIA: Se eliminará la tarjeta, sus liquidaciones y los datos de acceso web vinculados.");
            Console.ResetColor();
            Console.Write("¿Está seguro de continuar? (S/N): ");
            
            if ((Console.ReadLine() ?? "").ToUpper() == "S")
            {
                /**/


                bool exito = DarDeBajaTarjeta(numCuenta);

                if (exito)
                    Console.WriteLine("\nTarjeta eliminada correctamente del sistema.");
                else
                    Console.WriteLine("\nError al intentar eliminar la tarjeta. Verifique el número de cuenta.");
            }
            else
            {
                Console.WriteLine("\nOperación cancelada.");
            }

            Console.WriteLine("\nPresione una tecla para volver al menú...");
            Console.ReadKey();
        }

        /*----------5----------*/
        static void MenuEmitirLiquidacion()
        {
            Console.Clear();
            Console.WriteLine("--- EMITIR LIQUIDACION ---");

            Console.WriteLine("Ingresar nro de cuenta: ");
            int num_cuenta = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Ingresar periodo: ");
            string periodo = Console.ReadLine() ?? "";
            Console.WriteLine("Ingresar fecha de vencimiento: ");
            string fecha_vencimiento = Console.ReadLine() ?? "";
            Console.WriteLine("Ingresar total a pagar: ");
            decimal total_a_pagar = Convert.ToDecimal(Console.ReadLine());
            Console.WriteLine("Ingresar pago minimo: ");
            decimal pago_minimo = Convert.ToDecimal(Console.ReadLine());

            InsertarLiquidacion(num_cuenta,periodo,fecha_vencimiento,total_a_pagar,pago_minimo);

            Console.WriteLine("\nPresione una tecla para volver al menú...");
            Console.ReadKey();
        }

        // =========================================================================
        // MÉTODOS BASE QUE DEBEN COMPLETAR CON LA LÓGICA 
        // =========================================================================

        static void ObtenerYMostrarTarjetas()
        {
            using(MySqlConnection conn = ConexionBD.ObtenerConexion())
            {
                // 1. Abrir conexión
                conn.Open();
                // 2. Definir query
                string sql =  "SELECT num_cuenta,numero_tarjeta,banco_emisor,dni_titular FROM tarjetas"; 
                // 3. Crear comando
                using (MySqlCommand cmd = new MySqlCommand(sql,conn))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Console.WriteLine(
                            "{0,-12}{1,-20}{2,-20}{3,-15}",
                            reader["num_cuenta"],
                            reader["numero_tarjeta"],
                            reader["banco_emisor"],
                            reader["dni_titular"]
                        );
                    }
                }
            }
        
        }
        static void MostrarDetalleCompleto(int cuenta)
        {
            // Completar haciendo un SELECT con JOIN de usuarios y tarjetas WHERE num_cuenta = @cuenta
            using(MySqlConnection conn = ConexionBD.ObtenerConexion())
            {
                // 1. Abrir conexión
                conn.Open();
                // 2. Definir query
                // filtrando por el numCuenta para traer todos los campos (Nombre, Apellido, Email, Saldo, etc.)
                string sql =  "SELECT u.nombre,u.apellido,u.email,t.numero_tarjeta,t.saldo,t.banco_emisor FROM tarjetas t JOIN usuarios u ON u.documento = t.dni_titular WHERE t.num_cuenta = @cuenta"; 
                // 3. Crear comando
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@cuenta",cuenta);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        Console.WriteLine("========================================");
                        Console.WriteLine("--- INFORMACION DE LA CUENTA ---");
                        Console.WriteLine("========================================");
                        Console.WriteLine("{0,-15}{1,-15}{2,-15}{3,-25}{4,-12}{5,-20}","Nombre","Apellido","Email","Num Tarjeta","Saldo","Banco");
                        Console.WriteLine(
                            "{0,-15}{1,-15}{2,-15}{3,-25}{4,-12}{5,-20}",
                            reader["nombre"],
                            reader["apellido"],
                            reader["email"],
                            reader["numero_tarjeta"],
                            reader["saldo"],
                            reader["banco_emisor"] 
                        );
                    }
                    else
                    {
                        Console.WriteLine("No se encontro ninguna tarjeta con ese numero de cuenta");
                    }
                    
                }
                }
                
            }
        }
        static bool DarDeBajaTarjeta(int cuenta)
        {
            // Completar usando un DELETE FROM tarjetas WHERE num_cuenta = @cuenta
            try
            {
                using (MySqlConnection conn = ConexionBD.ObtenerConexion())
                {
                    conn.Open();
                    string sql = "DELETE FROM tarjetas WHERE num_cuenta=@cuenta";
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@cuenta",cuenta);
                        int filasAfectadas = cmd.ExecuteNonQuery();

                        return filasAfectadas>0;    
                    }           
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al eliminar: "+ex.Message);
                return false;
            }
        }
        static void InsertarNuevoUsuarioYTarjeta(string documento,  string tipo_doc,string nombre,string apellido,
                                            string fecha_nacimiento,string email,string usuario,string password,string banco)
        {
            using(MySqlConnection conn = ConexionBD.ObtenerConexion())
            {
                conn.Open();
                MySqlTransaction transaccion = conn.BeginTransaction();
                try
                {
                    //INSERT 1 usuarios
                    string passwordHash = BCrypt.Net.BCrypt.HashPassword(password);

                    string sqlUsuario = @"INSERT INTO usuarios
                                        (documento,tipo_doc,nombre,apellido,fecha_nacimiento,email,usuario,password)
                                        VALUES(@doc,@tipoDoc,@nombre,@apellido,@fechaNac,@email,@usuario,@password)";

                    using (MySqlCommand cmd = new MySqlCommand(sqlUsuario,conn,transaccion))
                    {
                        cmd.Parameters.AddWithValue("@doc",documento);
                        cmd.Parameters.AddWithValue("@tipoDoc",tipo_doc);
                        cmd.Parameters.AddWithValue("@nombre",nombre);
                        cmd.Parameters.AddWithValue("@apellido",apellido);
                        cmd.Parameters.AddWithValue("@fechaNac",fecha_nacimiento);
                        cmd.Parameters.AddWithValue("@email",email);
                        cmd.Parameters.AddWithValue("@usuario",usuario);
                        cmd.Parameters.AddWithValue("@password",passwordHash);
                        cmd.ExecuteNonQuery();
                    }
                    //INSERT 2 tarjeta
                    string  numeroTarjeta = GenerarNumeroTarjeta();
                    string sqlTarjeta = @"INSERT INTO tarjetas 
                    (numero_tarjeta,banco_emisor,estado,saldo,dni_titular)
                    VALUES (@numero,@banco,'Activa',0.00,@dni)";

                    using(MySqlCommand cmd = new MySqlCommand(sqlTarjeta, conn, transaccion))
                    {
                        cmd.Parameters.AddWithValue("@numero",numeroTarjeta);
                        cmd.Parameters.AddWithValue("@banco",banco); 
                        cmd.Parameters.AddWithValue("@dni",documento);
                        cmd.ExecuteNonQuery();
                    }

                    transaccion.Commit();

                    Console.WriteLine("\n Tarjeta emitida correctamente");
                    Console.WriteLine("Numero de tarjeta asignado : "+numeroTarjeta);

                }catch(Exception ex)
                {
                    transaccion.Rollback();
                    Console.WriteLine("Error : "+ex.Message);
                }
            }
        }
        /*static int InsertarTarjeta(string numero_tarjeta,string banco_emisor,string estado,float saldo,int dni_titular)
        {
            
        }*/
        
        static void InsertarLiquidacion(int num_cuenta,string periodo,string fecha_vencimiento,
                                        decimal total_a_pagar,decimal pago_minimo)
        {
            using(MySqlConnection conn = ConexionBD.ObtenerConexion())
            {
                conn.Open();
                MySqlTransaction transaccion = conn.BeginTransaction();
                try
                {
                    string sqlUsuario = @"INSERT INTO liquidaciones
                                        (num_cuenta,periodo,fecha_vencimiento,total_a_pagar,pago_minimo)
                                        VALUES(@numCuenta,@periodo,@fechaVenc,@totalAPagar,@pagoMinimo)";

                    using (MySqlCommand cmd = new MySqlCommand(sqlUsuario,conn,transaccion))
                    {
                        cmd.Parameters.AddWithValue("@numCuenta",num_cuenta);
                        cmd.Parameters.AddWithValue("@periodo",periodo);
                        cmd.Parameters.AddWithValue("@fechaVenc",fecha_vencimiento);
                        cmd.Parameters.AddWithValue("@totalAPagar",total_a_pagar);
                        cmd.Parameters.AddWithValue("@pagoMinimo",pago_minimo);
                        cmd.ExecuteNonQuery();
                    }
                    
                    transaccion.Commit();

                    Console.WriteLine("\n Liquidacion emitida correctamente");
                    Console.WriteLine("Numero de cuenta : "+num_cuenta);

                }catch(Exception ex)
                {
                    transaccion.Rollback();
                    Console.WriteLine("Error : "+ex.Message);
                }
            }
        }

        static string GenerarNumeroTarjeta()
        {
            Random random = new Random();
            return string.Format("{0:0000}{1:0000}{2:0000}{3:0000}",
                random.Next(0000,9999),
                random.Next(0000,9999),
                random.Next(0000,9999),
                random.Next(0000,9999)
            );
        }
    } 
}