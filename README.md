# React UPCH App - Sistema de Gestión de Autos

Aplicación React moderna para la gestión de autos, integrada con backend .NET 9, siguiendo las mejores prácticas de desarrollo frontend.

## Características

- ✅ **Componentización**: Arquitectura modular con componentes reutilizables
- ✅ **Manejo de Estado**: Context API para estado global
- ✅ **Consumo de API**: Servicio API configurable con manejo de errores
- ✅ **Validaciones**: Validación completa de formularios en cliente
- ✅ **Accesibilidad**: Implementación de ARIA labels, roles y navegación por teclado
- ✅ **Responsive**: Diseño adaptable a diferentes tamaños de pantalla
- ✅ **Loading States**: Indicadores de carga y estados de error
- ✅ **Tabla Interactiva**: Paginación, ordenamiento y selección múltiple

## Requisitos Previos

- Node.js >= 18.0.0
- npm >= 9.0.0 o yarn >= 1.22.0
- Backend .NET 9 ejecutándose (opcional - puede usar datos mock)

## Instalación

1. Clonar el repositorio:
```bash
git clone <url-del-repositorio>
cd react-upch-app
```

2. Instalar dependencias:
```bash
npm install
```

3. Configurar variables de entorno (REQUERIDO):
```bash
# Copiar el archivo de ejemplo
cp .env.example .env
```

Editar `.env` y configurar la URL de la API del backend:
```env
VITE_API_BASE_URL=http://localhost:5000/api
```

**IMPORTANTE:** Esta aplicación requiere que el backend .NET esté ejecutándose. La variable `VITE_API_BASE_URL` es obligatoria.

**Nota sobre archivos de entorno:**
- **`.env`** - Se carga siempre (recomendado para desarrollo simple)
- **`.env.development`** - Se carga solo con `npm run dev`
- **`.env.production`** - Se carga solo con `npm run build`
- Los archivos `.env*` NO se suben al repositorio (están en .gitignore)

**Para renombrar el archivo en Windows:**
```bash
# Desde PowerShell en la carpeta react-upch-app:
ren env .env
```

## 🚀 Ejecución

### Desarrollo

Ejecutar el servidor de desarrollo:

```bash
npm run dev
```

La aplicación estará disponible en `http://localhost:5173`

### Producción

Generar build de producción:

```bash
npm run build
```

El build se generará en la carpeta `dist/`

### Preview del build

Ver el build de producción localmente:

```bash
npm run preview
```

## 📁 Estructura del Proyecto

```
react-upch-app/
├── src/
│   ├── components/          # Componentes React
│   │   ├── Navbar.jsx      # Barra de navegación
│   │   ├── Filters.jsx     # Componente de filtros
│   │   ├── AutosTable.jsx  # Tabla de autos
│   │   └── EditAutoModal.jsx # Modal de edición
│   ├── context/            # Context API
│   │   └── AutosContext.jsx
│   ├── hooks/              # Hooks personalizados
│   │   └── useAutos.js
│   ├── services/           # Servicios API
│   │   └── api.js
│   ├── utils/              # Utilidades
│   │   └── validations.js
│   ├── App.jsx             # Componente principal
│   ├── App.css             # Estilos de la aplicación
│   ├── main.jsx            # Punto de entrada
│   └── index.css           # Estilos globales
├── public/                 # Archivos estáticos
├── .env.example           # Ejemplo de variables de entorno
├── .gitignore             # Archivos ignorados por Git
├── package.json           # Dependencias del proyecto
├── vite.config.js         # Configuración de Vite
└── README.md              # Este archivo
```

## 🔌 Consumo de API

### Endpoints del Backend

La aplicación consume los siguientes endpoints REST del backend .NET 9:

#### 1. Obtener Lista de Autos

**GET** `/api/Auto`

Obtiene la lista de autos con paginación y filtros opcionales.

**Query Parameters:**
- `PageNumber` (opcional): Número de página (base 0, por defecto: 0)
- `PageSize` (opcional): Tamaño de página (0 = mostrar todos, por defecto: 10)
- `SortField` (opcional): Campo por el cual ordenar
- `SortType` (opcional): Tipo de ordenamiento (0 = Asc, 1 = Desc)
- `Marca` (opcional): Filtro por marca
- `Modelo` (opcional): Filtro por modelo
- `Año` (opcional): Filtro por año
- `TipoAuto` (opcional): Filtro por tipo de auto
- `Color` (opcional): Filtro por color
- `PrecioMinimo` (opcional): Precio mínimo
- `PrecioMaximo` (opcional): Precio máximo

**Ejemplo de Request:**
```bash
GET /api/Auto?PageNumber=0&PageSize=10&Marca=Toyota
```

**Ejemplo de Response:**
```json
{
  "success": true,
  "data": {
    "count": 1,
    "entities": [
      {
        "id": 1,
        "marca": "Toyota",
        "modelo": "Corolla",
        "año": 2023,
        "tipoAuto": "Sedan",
        "cantidadAsientos": 5,
        "color": "Blanco",
        "vin": "1HGBH41JXMN109186",
        "precio": 25000.00
      }
    ]
  }
}
```

#### 2. Obtener Auto por ID

**GET** `/api/Auto/:id`

Obtiene un auto específico por su ID.

**Ejemplo de Response:**
```json
{
  "success": true,
  "data": {
    "id": 1,
    "marca": "Toyota",
    "modelo": "Corolla",
    "año": 2023,
    "tipoAuto": "Sedan",
    "cantidadAsientos": 5,
    "color": "Blanco",
    "vin": "1HGBH41JXMN109186",
    "precio": 25000.00
  }
}
```

#### 3. Crear Auto

**POST** `/api/Auto`

Crea un nuevo auto.

**Request Body:**
```json
{
  "marca": "Honda",
  "modelo": "Civic",
  "año": 2023,
  "tipoAuto": "Sedan",
  "cantidadAsientos": 5,
  "color": "Negro",
  "vin": "19XFC2F59NE234567",
  "precio": 24000.00
}
```

**Campos requeridos:**
- `marca` (string, max 100 caracteres)
- `modelo` (string, max 100 caracteres)
- `año` (short, entre 1900 y año actual + 1)

**Campos opcionales:**
- `tipoAuto` (string, max 50 caracteres)
- `cantidadAsientos` (short, entre 1 y 50)
- `color` (string, max 50 caracteres)
- `vin` (string, max 50 caracteres, debe tener 17 caracteres alfanuméricos sin I, O, Q)
- `precio` (decimal, mayor a 0)

**Response:**
```json
{
  "success": true,
  "data": "Proceso completado exitosamente"
}
```

#### 4. Actualizar Auto

**PUT** `/api/Auto`

Actualiza un auto existente.

**Request Body:**
```json
{
  "id": 1,
  "marca": "Toyota",
  "modelo": "Corolla",
  "año": 2023,
  "tipoAuto": "Sedan",
  "cantidadAsientos": 5,
  "color": "Rojo",
  "vin": "1HGBH41JXMN109186",
  "precio": 26000.00
}
```

**Campos requeridos:**
- `id` (int)
- `marca` (string, max 100 caracteres)
- `modelo` (string, max 100 caracteres)
- `año` (short, entre 1900 y año actual + 1)

**Response:**
```json
{
  "success": true,
  "data": "Proceso completado exitosamente"
}
```

#### 5. Eliminar Auto

**DELETE** `/api/Auto/:id`

Elimina un auto específico por su ID.

**Response:**
```json
{
  "success": true,
  "data": "Proceso completado exitosamente"
}
```

### Formato de Errores

El backend devuelve errores en el siguiente formato:

```json
{
  "success": false,
  "data": {
    "message": "Mensaje de error descriptivo",
    "errors": [
      {
        "field": "marca",
        "message": "La marca es requerida"
      }
    ]
  }
}
```

**Códigos de Estado HTTP:**
- `200` - Éxito
- `400` - Solicitud inválida (validación fallida)
- `404` - No encontrado
- `500` - Error del servidor

### Validaciones del Backend

El backend implementa las siguientes validaciones:

#### Validaciones de Request (FluentValidation)
- **Marca**: Requerida, máximo 100 caracteres
- **Modelo**: Requerido, máximo 100 caracteres
- **Año**: Requerido, entre 1900 y año actual + 1
- **TipoAuto**: Opcional, máximo 50 caracteres
- **CantidadAsientos**: Opcional, entre 1 y 50
- **Color**: Opcional, máximo 50 caracteres
- **VIN**: Opcional, máximo 50 caracteres
- **Precio**: Opcional, mayor a 0

#### Validaciones de Dominio
- **VIN**: Debe tener exactamente 17 caracteres alfanuméricos (sin I, O, Q)
- **VIN**: Debe ser único en la base de datos
- **Año**: No puede ser mayor al año actual + 1

### Requisitos del Backend

Esta aplicación **requiere** que el backend .NET 9 esté ejecutándose y accesible en la URL configurada en `VITE_API_BASE_URL`. La aplicación no funcionará sin una conexión válida al backend.

Asegúrate de:
1. Tener el backend ejecutándose en el puerto configurado (por defecto: 5000)
2. Que el backend tenga CORS configurado para permitir solicitudes desde el frontend
3. Que la URL en `VITE_API_BASE_URL` sea correcta (incluye `/api` al final)

## Desarrollo

### Scripts Disponibles

- `npm run dev` - Inicia servidor de desarrollo
- `npm run build` - Genera build de producción
- `npm run preview` - Previsualiza build de producción
- `npm run lint` - Ejecuta el linter

### Validaciones Implementadas

#### Frontend (Cliente)
- **Marca**: Requerida, mínimo 2 caracteres, máximo 100 caracteres
- **Modelo**: Requerido, mínimo 2 caracteres, máximo 100 caracteres
- **Año**: Requerido, entre 1900 y año actual + 1
- **TipoAuto**: Opcional, máximo 50 caracteres
- **CantidadAsientos**: Opcional, entre 1 y 50
- **Color**: Opcional, máximo 50 caracteres
- **VIN**: Opcional, formato válido (17 caracteres alfanuméricos sin I, O, Q)
- **Precio**: Opcional, mayor a 0, máximo 10,000,000

#### Backend (Servidor)
Las validaciones del backend se ejecutan además de las del frontend, proporcionando una capa adicional de seguridad.

## Accesibilidad

La aplicación incluye:

- **ARIA Labels**: Etiquetas descriptivas para lectores de pantalla
- **Roles Semánticos**: Uso correcto de roles HTML
- **Navegación por Teclado**: Todos los elementos son accesibles con teclado
- **Feedback Visual**: Indicadores claros de estado y errores
- **Contraste**: Cumplimiento de estándares WCAG

## Tecnologías Utilizadas

- **React 19** - Biblioteca UI
- **Vite** - Build tool y dev server
- **React Bootstrap** - Componentes UI
- **Bootstrap 5** - Framework CSS
- **React Data Table Component** - Tabla de datos
- **SweetAlert2** - Alertas y confirmaciones
- **Bootstrap Icons** - Iconografía

## Notas Importantes

1. **Variables de Entorno**: `VITE_API_BASE_URL` es **OBLIGATORIA**. La aplicación no funcionará sin una conexión válida al backend.
2. **CORS**: Asegúrate de que el backend tenga configurado CORS correctamente para permitir solicitudes desde el frontend (http://localhost:5173)
3. **Autenticación**: Si tu API requiere autenticación, agrega los headers necesarios en `src/services/api.js`
4. **Puerto del Backend**: Por defecto, el backend .NET se ejecuta en el puerto 5000. Ajusta `VITE_API_BASE_URL` según tu configuración.
5. **Paginación**: La paginación se maneja completamente en el backend. Los filtros también se aplican en el servidor.
6. **Botón Agregar**: El botón "Agregar Auto" está disponible en la interfaz principal para registrar nuevos autos.

## Integración con Backend

Este frontend está diseñado para trabajar con el backend .NET 9 ubicado en el proyecto `backend-upch`. 

**Configuración recomendada:**
1. Ejecuta el backend en `http://localhost:5000`
2. Configura `VITE_API_BASE_URL=http://localhost:5000/api` en tu archivo `.env`
3. Asegúrate de que el backend tenga CORS configurado para permitir solicitudes desde `http://localhost:5173`

## Contribuir

1. Fork el proyecto
2. Crea una rama para tu feature (`git checkout -b feature/AmazingFeature`)
3. Commit tus cambios (`git commit -m 'Add some AmazingFeature'`)
4. Push a la rama (`git push origin feature/AmazingFeature`)
5. Abre un Pull Request

## Licencia

Este proyecto está bajo la Licencia MIT.

## Autor

Desarrollado como parte del proyecto de prueba UPCH.

## Soporte

Para soporte, por favor abre un issue en el repositorio.
