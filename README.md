# ✈️ Bitácora de Viajes y Lugares Visitados

Aplicación de escritorio desarrollada en **C# con WinForms** y conexión a base de datos **MySQL**. Permite registrar, visualizar, editar y eliminar viajes visitados.

## 🖥️ Vista previa

[![imagen-2026-03-26-215227737.png](https://i.postimg.cc/DzQ1hn8T/imagen-2026-03-26-215227737.png)](https://postimg.cc/5H0XqcB7)

## 🚀 Funcionalidades
- ➕ Registrar nuevos viajes con lugar, descripción, fecha, número y costo
- 📋 Visualizar todos los registros en una tabla (DataGridView)
- ✏️ Editar un viaje haciendo doble clic en la tabla
- 🗑️ Eliminar viajes seleccionados
- 🔌 Verificación de conexión a la base de datos

## 🛠️ Tecnologías usadas
- C# .NET — WinForms
- MySQL
- MySql.Data (conector oficial)

## ⚙️ Requisitos para correrlo
- Visual Studio 2022 o superior
- MySQL Server corriendo localmente
- Paquete NuGet: `MySql.Data`

## 🗄️ Estructura de la base de datos
```sql
CREATE TABLE viajes (
  numero_viaje INT PRIMARY KEY,
  lugar        VARCHAR(100),
  descripcion  VARCHAR(255),
  fecha        DATE,
  costo        DOUBLE
);
```

## 📁 Estructura del proyecto
```
proyectf/
├── Form1.cs          — Formulario principal
├── Clases/
│   ├── CAlumnos.cs   — Lógica CRUD de viajes
│   └── CConexion.cs  — Conexión a MySQL
```


## 👨‍💻 Autor
**Steven Herrarte Aquino**  
Estudiante de Ingeniería en Sistemas — Universidad Mariano Gálvez  
📧 antonyaquino444@gmail.com
