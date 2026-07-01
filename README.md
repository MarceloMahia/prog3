# 💳 Mis Tarjetas — Sistema de Consulta de Liquidaciones
### Realizado por : Marcelo Mahia
 
---
 
## 📌 Descripción
 
Sistema integrador que simula el circuito financiero real de la tarjeta **Progra3card**, donde una aplicación de escritorio y un portal web comparten la misma base de datos relacional.
 
---
 
## 🗺️ Flujo del Sistema
 
```
[C# Consola - Banco]                    [PHP Web - Cliente]
       │                                        │
       ├── Alta de cliente (usuarios)           ├── registro.html  →  altas.php
       ├── Emisión de tarjeta (tarjetas)        ├── ingreso.html   →  ingreso.php
       └── Carga de liquidaciones               └── resumen.php
```
 
1. **Fase Administrativa (C#):** El banco registra al cliente, emite la tarjeta y carga los resúmenes mensuales.
2. **Activación Web (PHP):** El titular valida su identidad en `registro.html` y activa su cuenta con usuario y contraseña.
3. **Portal del Cliente (PHP):** El titular inicia sesión y consulta su tarjeta e historial de liquidaciones.
---
 
## 🗄️ Base de Datos — `mi_banco_db`
 
| Tabla | Descripción |
|---|---|
| `usuarios` | Datos personales del cliente. `usuario` y `password` inician en `NULL` hasta la activación web. PK: `documento` |
| `tarjetas` | Datos del plástico: `numero_tarjeta`, `banco_emisor` (ENUM), `saldo`, `estado`. FK: `dni_titular → usuarios.documento` |
| `liquidaciones` | Cabeceras de resúmenes: `periodo` (YYYY-MM), `fecha_vencimiento`, `total_a_pagar`, `pago_minimo` |
 
> La relación entre `usuarios` y `tarjetas` es estricta **1:1**.
 
---
 
## 📂 Estructura del Proyecto
 
```
📁 prog3/
│
├── 📄 mi_banco_db.sql       # Script de creación de tablas y datos de prueba
│
├── 📄 conexion.php          # Función reutilizable de conexión a MySQL
├── 📄 registro.html         # Formulario de activación de usuario
├── 📄 altas.php             # Backend: valida identidad y activa la cuenta
├── 📄 ingreso.html          # Formulario de login
├── 📄 ingreso.php           # Backend: autenticación y manejo de sesión
├── 📄 resumen.php           # Panel del cliente: tarjeta + historial de liquidaciones
├── 📄 logout.php            # Cierre de sesión
│
└── 📄 Progra3card.cs        # Aplicación de consola C# (emisión y gestión)