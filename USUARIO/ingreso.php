<?php
/*ini_set('display_errors', 1);
error_reporting(E_ALL);
*/
session_start();
require_once "conexion.php";

if (isset($_POST["ingresar"])) {

    $usuario   = $_POST["usuario"];
    $password  = $_POST["password"];
    $documento = $_POST["documento"];
    $tipo_doc  = $_POST["tipo_doc"];

    $conn = obtenerConexion();

    $sql = "SELECT u.nombre, u.documento,u.password, t.num_cuenta
            FROM usuarios u
            JOIN tarjetas t ON t.dni_titular = u.documento
            WHERE u.usuario = ?
              AND u.documento = ?
              AND u.tipo_doc = ?
            LIMIT 1";

    $stmt = $conn->prepare($sql);

    if(!$stmt){
        die("Error en prepare: ".$conn->error);
    }

    $stmt->bind_param("sss", $usuario, $documento, $tipo_doc);
    $stmt->execute();
    $result = $stmt->get_result();

    if ($result->num_rows > 0) {
        $fila = $result->fetch_assoc();
    
        if(password_verify($password, $fila["password"])){
        // Guardar en sesión
        $_SESSION["usuario"]    = $usuario;
        $_SESSION["nombre"]     = $fila["nombre"];
        $_SESSION["documento"]  = $fila["documento"];
        $_SESSION["num_cuenta"] = $fila["num_cuenta"];
        $conn->close();
        header("Location: resumen.php");
        exit();
        }
    } else {
        $conn->close();    
        header("Location: ingreso.php?error=1");
        exit();
    }
    $conn->close();
}
?>
<!-- Si no vino un POST, mostrar el formulario -->
<!DOCTYPE html>
<html lang="es">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Mis Tarjetas - Ingreso</title>
    <script src="https://cdn.tailwindcss.com"></script>
</head>
<body class="bg-gray-100 font-sans min-h-screen flex flex-col justify-between">

    <header class="bg-[#004691] text-white text-center py-4 shadow-md">
        <h1 class="text-xl font-semibold">Mis <span class="font-bold">Tarjetas</span></h1>
    </header>

    <main class="flex-grow flex flex-col md:flex-row items-stretch">
        <div class="hidden md:flex md:w-1/2 bg-gradient-to-tr from-gray-200 to-gray-50 flex-col justify-center px-16 relative overflow-hidden">
            <div class="z-10">
                <p class="text-gray-500 text-lg">Mis Tarjetas</p>
                <h2 class="text-[#004691] text-4xl font-bold mt-2 leading-tight">Consultá tus liquidaciones en tiempo real.</h2>
            </div>
        </div>
        
        <div class="w-full md:w-1/2 flex items-center justify-center p-8 bg-white">
            <div class="max-w-md w-full">
                <h2 class="text-2xl font-bold text-gray-800 mb-6">Ingresar a tu cuenta</h2>
                <?php if (isset($_GET["activado"])): ?>
                    <p class="text-green-600 text-sm text-center">¡Cuenta activada! Ya podés ingresar.</p>
                    <p><a href="ingreso.html">Iniciar Sesión</a></p>
                <?php endif; ?>
                <?php if (isset($_GET["error"])): ?>
                    <p class="text-red-500 text-sm text-center">Usuario o contraseña incorrectos.</p>
                <?php endif; ?>
                
                <form action="ingreso.php" method="POST" class="space-y-4">
                    <div class="grid grid-cols-1 sm:grid-cols-2 gap-4">
                        <div>
                            <label class="block text-xs font-semibold text-gray-500 uppercase mb-1">Tipo de doc.</label>
                            <select name="tipo_doc" class="w-full p-3 border border-gray-300 rounded focus:outline-none focus:border-blue-500 bg-gray-50 text-gray-700">
                                <option value="DNI">DNI</option>
                                <option value="PASAPORTE">Pasaporte</option>
                            </select>
                        </div>
                        <div>
                            <label class="block text-xs font-semibold text-gray-500 uppercase mb-1">Documento</label>
                            <input type="text" name="documento" required class="w-full p-3 border border-gray-300 rounded focus:outline-none focus:border-blue-500 bg-gray-50">
                        </div>
                    </div>

                    <div>
                        <label class="block text-xs font-semibold text-gray-500 uppercase mb-1">Usuario Web</label>
                        <input type="text" name="usuario" required class="w-full p-3 border border-gray-300 rounded focus:outline-none focus:border-blue-500 bg-gray-50">
                    </div>

                    <div>
                        <label class="block text-xs font-semibold text-gray-500 uppercase mb-1">Contraseña</label>
                        <input type="password" name="password" required class="w-full p-3 border border-gray-300 rounded focus:outline-none focus:border-blue-500 bg-gray-50">
                    </div>

                    <button type="submit" name="ingresar" class="w-full bg-[#004691] hover:bg-blue-800 text-white font-medium py-3 rounded-full mt-6 transition duration-200">
                        Ingresar
                    </button>
                </form>

                <div class="mt-6 text-center space-y-2 text-xs">
                    <p><a href="registro.html" class="text-[#004691] font-semibold hover:underline">¿No tenés una cuenta? Registrate</a></p>
                </div>
                

            </div>
        </div>
    </main>

    <footer class="bg-gray-50 text-[10px] text-gray-500 text-center p-4 border-t border-gray-200">
        Portal Oficial de Consultas de Liquidaciones Progra3card.
    </footer>
</body>
</html>>
<!-- acá va el mismo HTML de ingreso.html con este agregado: -->
