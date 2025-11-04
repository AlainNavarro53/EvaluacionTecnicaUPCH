# Evaluación Técnica - Backend (.NET 9)

API REST para CRUD de Autos.

---

## Requisitos

- .NET 9 SDK
- SQL Server
- Visual Studio 2022 / VS Code
- Postman (para probar los endpoints)

---

## Configuración de la base de datos

1. Abrir SQL Server Management Studio (SSMS) o cualquier cliente de SQL Server.
2. Ejecutar el script que crea la base de datos y la tabla `Autos`.  
   El script se encuentra en: backend-upch/scripts/script_bd.sql

3. Actualizar `appsettings.json` con la cadena de conexión proporcionada:

```json
"ConnectionStrings": {
  "DefaultConnection": "Data Source=<SERVIDOR>;Initial Catalog=EvaluacionTecnica;Integrated Security=True;TrustServerCertificate=True;"
}
```

4. Guardar los cambios y verificar que la base de datos se creó correctamente ejecutando:

SELECT * FROM dbo.Auto;

Ejecutar la API localmente
Desde la raíz del proyecto Backend:
cd Backend
dotnet restore
dotnet build
dotnet run

- La API se ejecutará en:
http://localhost:5075
https://localhost:5076

- Swagger disponible en:
http://localhost:5075/swagger/index.html


Uso de Postman
1. Importar la colección EvaluacionTecnica.postman_collection.json.
2. Configurar la variable {{baseUrl}} como:
http://localhost:5075/api/autos

3. Probar los endpoints según corresponda (GET, POST, PUT, DELETE).
Ejemplo body para POST/PUT:

{
  "id": 1,
  "marca": "Ford",
  "modelo": "Focus Updated",
  "año": 2020,
  "tipoAuto": "Sedan",
  "cantidadAsientos": 5,
  "color": "Rojo",
  "vin": "F12345678987546235",
  "precio": 22500.75
}


Notas adicionales

- Se recomienda usar Swagger para pruebas rápidas.
- Asegúrate de que los DTOs tengan constructor vacío y setters públicos para que AutoMapper funcione correctamente.