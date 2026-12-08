# Conectar RentTools con MySQL

La aplicación arranca por defecto con una base de datos **en memoria**. Esto permite probar el catálogo, el registro y el panel sin tener MySQL instalado. Los cambios hechos en este modo se pierden al cerrar la aplicación.

## 1. Instalar MySQL

Instala MySQL Server 8 o superior y, opcionalmente, MySQL Workbench. Durante la instalación recuerda el usuario y la contraseña de MySQL.

## 2. Crear la base de datos

Puedes crearla desde MySQL Workbench o desde una terminal:

```sql
CREATE DATABASE ecommerce_rent_tools
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;
```

No es necesario crear manualmente las tablas: Entity Framework las generará mediante una migración.

## 3. Cambiar el proveedor

Abre `appsettings.json` y cambia:

```json
"Database": {
  "Provider": "InMemory"
}
```

por:

```json
"Database": {
  "Provider": "MySql"
}
```

Después modifica `ConnectionStrings:DefaultConnection` con tus datos reales:

```json
"ConnectionStrings": {
  "DefaultConnection": "server=localhost;port=3306;database=ecommerce_rent_tools;user=root;password=TU_PASSWORD;"
}
```

No subas contraseñas reales al repositorio. Para desarrollo puedes guardar la cadena de conexión con `dotnet user-secrets`.

## 4. Crear la migración

Desde la carpeta que contiene `EcommerceRentTools.csproj`, ejecuta:

```powershell
dotnet tool install --global dotnet-ef
dotnet ef migrations add InitialCreate
dotnet ef database update
```

Si `dotnet-ef` ya está instalado, ejecuta solamente los dos últimos comandos.

## 5. Ejecutar el proyecto

```powershell
dotnet run
```

Al iniciar, `SeedData` hará lo siguiente:

- Aplicará las migraciones pendientes.
- Creará los roles `User` y `Admin`.
- Creará el administrador inicial.
- Insertará las herramientas de ejemplo si el catálogo está vacío.

Administrador inicial:

- Correo: `admin@renttools.local`
- Contraseña: `Admin123!`

Cambia esta contraseña antes de publicar la aplicación.

## Volver al modo sin MySQL

Cambia el proveedor a `InMemory`:

```json
"Database": {
  "Provider": "InMemory"
}
```

No necesitas eliminar migraciones ni modificar `ApplicationDbContext`.

## Solución de problemas

- **No se puede conectar a MySQL:** revisa que el servicio MySQL esté iniciado, el puerto sea `3306` y la contraseña sea correcta.
- **La aplicación muestra que falta una migración:** ejecuta `dotnet ef migrations add InitialCreate` y luego `dotnet ef database update`.
- **No aparecen los datos de ejemplo:** elimina la base de datos de desarrollo o vacía la tabla `Tools`; el seed solo inserta ejemplos cuando no hay herramientas.
