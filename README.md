# Vikings Valhalla Frontend

Aplicación web SPA en Blazor WebAssembly para gestión de vikingos y su entrada al Valhalla.

## Arquitectura

### Arquitectura del Frontend
- **Framework**: Blazor WebAssembly .NET 10
- **Patrón**: Componentes desacoplados con comunicación vía parámetros y eventos
- **Estado**: Gestionado en componentes padre con inyección de dependencias
- **Servicios**: Cliente HTTP con manejo centralizado de errores
- **UI**: Bootstrap para diseño responsivo

### Estructura de Componentes
- **Vikings.razor**: Página principal con estado y lógica
- **VikingsList.razor**: Componente para mostrar la lista de vikingos
- **VikingForm.razor**: Componente para crear/editar vikingos
- **Servicios**: VikingService para comunicación con API

### Principios Aplicados
- **SOLID**: Servicios con responsabilidad única, inyección de dependencias
- **Componentes Reutilizables**: Separación de UI en componentes modulares
- **Manejo de Estado**: Estado inmutable, actualizaciones reactivas
- **Validación**: DataAnnotations con mensajes de error

## Puntos de Entrada

### URLs
- **Aplicación**: `http://localhost:5066`
- **Página Principal**: `/vikings` - Gestión completa de vikingos
- **API Backend**: Configurado en `wwwroot/appsettings.json`

## Modelo Viking (DTO)

```csharp
{
  "id": 1,
  "nombre": "string",
  "numeroBatallasGanadas": 0,
  "aniosServicio": 0,
  "sacrificiosADioses": false,
  "hazañaEspecial": false,
  "armaFavorita": "string",
  "nivelHonor": 0, // 0=Bajo, 1=Medio, 2=Alto
  "causaMuerteGloriosa": "string",
  "categoriaDios": 0, // 0=Thor, 1=Freyja, 2=Odin
  "categoria": "string", // Calculado por API
  "puntajeTotal": 0, // Calculado por API
  "aprobado": false // Calculado por API
}
```

## Funcionalidades

### Gestión de Vikingos
- ✅ **Lista Interactiva**: Tabla con vikingos, categorías y estados
- ✅ **Crear Vikingo**: Formulario con validación completa
- ✅ **Editar Vikingo**: Modificación con datos precargados
- ✅ **Eliminar Vikingo**: Con confirmación de usuario
- ✅ **Estados Visuales**: Aprobado/Pendiente con colores

### Interfaz de Usuario
- ✅ **Responsive**: Diseño adaptable con Bootstrap
- ✅ **Feedback Visual**: Spinners, alertas, mensajes de éxito/error
- ✅ **Navegación**: Limpia entre lista y formulario
- ✅ **Validación**: Mensajes de error en tiempo real

### Manejo de Errores
- ✅ **Errores de Red**: Capturados y mostrados al usuario
- ✅ **Validación de Formularios**: DataAnnotations con mensajes
- ✅ **Estados de Carga**: Indicadores durante operaciones
- ✅ **Confirmaciones**: Diálogos para acciones destructivas

## Ejecutar el Proyecto

### Prerrequisitos
- .NET 10 SDK instalado
- Backend API ejecutándose en `http://localhost:5169`
- Navegador web moderno

### Instrucciones de Uso
1. **Navegar** al directorio `VikingsValhalla.Client`
2. **Ejecutar** `dotnet run`
3. **Abrir navegador** en `http://localhost:5066`
4. **Navegar** a `/vikings` para gestionar vikingos

```bash
cd VikingsValhalla.Client
dotnet run
```

La aplicación estará en: `http://localhost:5066`

## Configuración

### API URL
Configurado en `wwwroot/appsettings.json`:
```json
{
  "ApiUrl": "http://localhost:5169"
}
```

### Variables de Entorno
- **ASPNETCORE_ENVIRONMENT**: Development/Production
- **ApiUrl**: URL del backend (sobreescribe appsettings.json)

## Despliegue

### Producción
```bash
dotnet publish -c Release
```
Desplegar los archivos de `bin/Release/net10.0/browser-wasm/publish/wwwroot` en un servidor web estático.

### Configuración de Producción
- Actualizar `ApiUrl` en `appsettings.json` para apuntar al backend en producción
- Configurar CORS en el backend para el dominio de producción
- Usar HTTPS en producción

## Testing

### Manual
- Crear, editar y eliminar vikingos
- Verificar validaciones de formulario
- Probar con backend caído (errores de red)
- Verificar estados de carga y mensajes

### Automatizado
- Pruebas de componentes (futuro)
- Pruebas de integración con API (futuro)

## Dependencias

- **Microsoft.AspNetCore.Components.WebAssembly**: Framework Blazor
- **Microsoft.AspNetCore.Components.WebAssembly.DevServer**: Servidor de desarrollo
- **System.Net.Http.Json**: Para llamadas HTTP
- **Bootstrap**: Framework CSS (incluido en wwwroot/lib)

## Mensajes Especiales

Cuando un vikingo es aprobado, se muestra:
```
¡Listo para el banquete en Valhalla! Categoría: {Categoria}
```</content>
<parameter name="filePath">d:\Proyectos\VikingsValhalla.Client\README.md