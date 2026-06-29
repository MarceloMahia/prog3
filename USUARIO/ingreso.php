<?php
session_start();
require_once "conexion.php";

if (isset($_POST["ingresar"])) {

    $usuario   = $_POST["usuario"];
    $password  = $_POST["password"];
    $documento = $_POST["documento"];
    $tipo_doc  = $_POST["tipo_doc"];

    $conn = obtenerConexion();

    $sql = "SELECT u.nombre, u.documento, t.num_cuenta
            FROM usuarios u
            JOIN tarjetas t ON t.dni_titular = u.documento
            WHERE u.usuario = ?
              AND u.password = ?
              AND u.documento = ?
              AND u.tipo_doc = ?
            LIMIT 1";

    $stmt = $conn->prepare($sql);
    $stmt->bind_param("ssss", $usuario, $password, $documento, $tipo_doc);
    $stmt->execute();
    $result = $stmt->get_result();

    if ($result->num_rows > 0) {
        $fila = $result->fetch_assoc();

        // Guardar en sesión
        $_SESSION["usuario"]    = $usuario;
        $_SESSION["nombre"]     = $fila["nombre"];
        $_SESSION["documento"]  = $fila["documento"];
        $_SESSION["num_cuenta"] = $fila["num_cuenta"];

        header("Location: resumen.php");
        exit();
    } else {
        header("Location: ingreso.php?error=1");
        exit();
    }

    $conn->close();
}
?>
<!-- Si no vino un POST, mostrar el formulario -->
<!DOCTYPE html>
<html lang="es">
<!-- acá va el mismo HTML de ingreso.html con este agregado: -->
<?php if (isset($_GET["activado"])): ?>
    <p class="text-green-600 text-sm text-center">¡Cuenta activada! Ya podés ingresar.</p>
<?php endif; ?>
<?php if (isset($_GET["error"])): ?>
    <p class="text-red-500 text-sm text-center">Usuario o contraseña incorrectos.</p>
<?php endif; ?>