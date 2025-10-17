# Seguros Vida API - Prueba Técnica

## 🚀 Descripción
API REST para gestión de pólizas de seguros de vida con atributos dinámicos, desarrollada en .NET 8 con arquitectura en capas.

## 🏗️ Arquitectura y Decisiones Técnicas

### Stack Tecnológico
- **Backend**: .NET 8 Web API
- **Base de Datos**: SQL Server + Entity Framework Core
- **Autenticación**: JWT Bearer Tokens
- **Documentación**: Swagger/OpenAPI
- **Testing**: xUnit + Moq

### Estructura en Capas

SegurosVidaAPI.Prueba2/
├── SegurosVida.API/ # Presentación (Controllers, DTOs)
├── SegurosVida.Application/ # Lógica de Aplicación (Services, CQRS)
├── SegurosVida.Domain/ # Dominio (Entities, Interfaces)
├── SegurosVida.Infrastructure/ # Infraestructura (Data, Repositories)
└── SegurosVida.Tests/ # Tests Unitarios

### 🔍 Decisiones Técnicas Clave

#### 1. Estrategia de Atributos Dinámicos
**Opción Elegida**: Columna JSON en lugar de tabla pivote

**Justificación**:
- **Menor complejidad** para el scope de la prueba
- **Flexibilidad** para agregar atributos sin migraciones
- **Mejor performance** en lecturas/escrituras
- **Mantenimiento simplificado**

***Implementación**:
```csharp
public class Persona
{
    public int Id { get; set; }
    public string NombreCompleto { get; set; }
    public string Identificacion { get; set; }
    public int Edad { get; set; }
    public Genero Genero { get; set; }
    public bool Estado { get; set; }
    public AtributosAdicionales AtributosAdicionales { get; set; } // JSON serializado
}

public class AtributosAdicionales
{
    public bool Maneja { get; set; }
    public bool UsaLentes { get; set; }
    public bool Diabetico { get; set; }
    public string? OtrasEnfermedades { get; set; }
}


Configuración e Instalación

Prerrequisitos
    .NET 8 SDK
    Visual Studio 2022 o VS Code

Pasos de Instalación
    1- Clonar o extraer el proyecto
    2- Restaurar paquetes NuGet
    3- Aplicar migraciones de base de datos
    4- Ejecutar la aplicación
    5- Acceder a Swagger:
        https://localhost:5086/swagger
        http://localhost:7000/swagger


Endpoints Principales
    Autenticación
        POST /api/Auth/login - Obtener token JWT

    Personas
        GET /api/Personas - Listar todas las personas

        GET /api/Personas/{id} - Obtener persona por ID

        POST /api/Personas - Crear nueva persona (Requiere rol Admin)

        PUT /api/Personas/{id} - Actualizar persona (Requiere rol Admin)

        DELETE /api/Personas/{id} - Eliminar persona (Requiere rol Admin)

        GET /api/Personas/search - Búsqueda con filtros

Credenciales de Prueba
{
  "admin": {"username": "admin", "password": "admin123", "rol": "Admin"},
  "consultor": {"username": "consultor", "password": "consultor123", "rol": "Consultor"}
}

Ejecutar Tests
    cd SegurosVida.Tests
    dotnet test

    Resultados de Tests
        Total de tests: 8

        Tests exitosos: 8 ✅

        Tests fallidos: 0

        Duración: ~623ms

Modelo de Datos

    Personas
├── Id (PK)
├── NombreCompleto (string)
├── Identificacion (string, unique)
├── Edad (int)
├── Genero (enum: Masculino, Femenino, Otro)
├── Estado (bool)
└── AtributosAdicionales (JSON)

Usuarios
├── Id (PK)
├── Username (string, unique)
├── PasswordHash (string)
└── Rol (string)

Seguridad
    Autenticación JWT con expiración de 2 horas

Autorización por roles (Admin, Consultor)

Validación de modelos automática

Manejo centralizado de excepciones

Logging de actividades sensibles
