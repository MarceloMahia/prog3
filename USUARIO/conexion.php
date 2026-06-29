<?php
function obtenerConexion() {
    $conn = new mysqli("127.0.0.1", "root", "root", "mi_banco_db", 3306);
    
    if ($conn->connect_error) {
        die("Error de conexión: " . $conn->connect_error);
    }
    
    return $conn;
}
?>