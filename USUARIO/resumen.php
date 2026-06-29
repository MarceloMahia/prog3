<?php
session_start();
require_once "conexion.php";

// Si no está logueado, redirigir al login
if (!isset($_SESSION["num_cuenta"])) {
    header("Location: ingreso.php");
    exit();
}

$num_cuenta = $_SESSION["num_cuenta"];
$nombre     = $_SESSION["nombre"];

$conn = obtenerConexion();

// Traer datos de la tarjeta
$sqlTarjeta = "SELECT t.numero_tarjeta, t.banco_emisor, t.saldo, t.estado
               FROM tarjetas t
               WHERE t.num_cuenta = ?";

$stmt = $conn->prepare($sqlTarjeta);
$stmt->bind_param("i", $num_cuenta);
$stmt->execute();
$tarjeta = $stmt->get_result()->fetch_assoc();

// Traer liquidaciones ordenadas por periodo descendente
$sqlLiquidaciones = "SELECT periodo, fecha_vencimiento, total_a_pagar, pago_minimo
                     FROM liquidaciones
                     WHERE num_cuenta = ?
                     ORDER BY periodo DESC";

$stmt2 = $conn->prepare($sqlLiquidaciones);
$stmt2->bind_param("i", $num_cuenta);
$stmt2->execute();
$liquidaciones = $stmt2->get_result();
?>

<!DOCTYPE html>
<html lang="es">
<head>
    <meta charset="UTF-8">
    <title>Mi Resumen - Progra3Card</title>
    <script src="https://cdn.tailwindcss.com"></script>
</head>
<body class="bg-gray-100">
    <header class="bg-[#004691] text-white text-center py-4">
        <h1 class="text-xl font-semibold">Mis <span class="font-bold">Tarjetas</span></h1>
    </header>

    <main class="max-w-3xl mx-auto mt-8 p-4">
        <h2 class="text-2xl font-bold text-gray-800 mb-2">Bienvenido, <?= htmlspecialchars($nombre) ?></h2>

        <!-- Datos de la tarjeta -->
        <div class="bg-white rounded-xl shadow p-6 mb-6">
            <h3 class="text-lg font-semibold text-[#004691] mb-4">Tu Tarjeta</h3>
            <div class="grid grid-cols-2 gap-4 text-sm text-gray-700">
                <div><span class="font-semibold">Número:</span> <?= $tarjeta["numero_tarjeta"] ?></div>
                <div><span class="font-semibold">Banco:</span> <?= $tarjeta["banco_emisor"] ?></div>
                <div><span class="font-semibold">Saldo:</span> $<?= number_format($tarjeta["saldo"], 2) ?></div>
                <div><span class="font-semibold">Estado:</span> <?= $tarjeta["estado"] ?></div>
            </div>
        </div>

        <!-- Liquidaciones -->
        <div class="bg-white rounded-xl shadow p-6">
            <h3 class="text-lg font-semibold text-[#004691] mb-4">Historial de Liquidaciones</h3>
            <table class="w-full text-sm text-gray-700">
                <thead>
                    <tr class="border-b text-left text-gray-500 uppercase text-xs">
                        <th class="pb-2">Período</th>
                        <th class="pb-2">Vencimiento</th>
                        <th class="pb-2">Total</th>
                        <th class="pb-2">Pago Mínimo</th>
                    </tr>
                </thead>
                <tbody>
                    <?php while ($liq = $liquidaciones->fetch_assoc()): ?>
                    <tr class="border-b hover:bg-gray-50">
                        <td class="py-2"><?= $liq["periodo"] ?></td>
                        <td class="py-2"><?= $liq["fecha_vencimiento"] ?></td>
                        <td class="py-2">$<?= number_format($liq["total_a_pagar"], 2) ?></td>
                        <td class="py-2">$<?= number_format($liq["pago_minimo"], 2) ?></td>
                    </tr>
                    <?php endwhile; ?>
                </tbody>
            </table>
        </div>

        <div class="mt-4 text-right">
            <a href="logout.php" class="text-sm text-red-500 hover:underline">Cerrar sesión</a>
        </div>
    </main>
</body>
</html>