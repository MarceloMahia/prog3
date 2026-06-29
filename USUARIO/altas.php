<?php
session_start();
require_once "conexion.php";

if (isset($_POST["registrar"])) {

    $documento = $_POST["documento"];
    $tipo_doc  = $_POST["tipo_doc"];
    $usuario   = $_POST["usuario"];
    $password  = $_POST["password"];

    $conn = obtenerConexion();

    // 1. Verificar que el DNI ya tiene una tarjeta cargada por el banco
    $sqlVerificar = "SELECT u.documento FROM usuarios u
                     JOIN tarjetas t ON t.dni_titular = u.documento
                     WHERE u.documento = ? AND u.tipo_doc = ?";

    $stmt = $conn->prepare($sqlVerificar);
    $stmt->bind_param("ss", $documento, $tipo_doc);
    $stmt->execute();
    $result = $stmt->get_result();

    if ($result->num_rows > 0) {
        // 2. Existe → activar cuenta con UPDATE
        $sqlActivar = "UPDATE usuarios SET usuario = ?, password = ?
                       WHERE documento = ?";

        $stmt2 = $conn->prepare($sqlActivar);
        $stmt2->bind_param("sss", $usuario, $password, $documento);
        $stmt2->execute();

        // Redirigir al login
        header("Location: ingreso.php?activado=1");
        exit();
    } else {
        // No existe → no tiene tarjeta emitida
        header("Location: registro.html?error=1");
        exit();
    }

    $conn->close();
}
?>