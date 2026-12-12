# Diagramas del Sistema — Mermaid

**Proyecto:** Sistema de Control de Taller de Bicicletas
**Fase:** 1 (Requerimientos y diagramas)

Este documento contiene el **diagrama de clases** (modelo orientado a objetos) y el **diagrama entidad-relación** (modelo de base de datos), además del **diagrama de estados** de la reparación. Todos están escritos en Mermaid y se renderizan directamente en GitHub o en cualquier visor de Mermaid.

---

## 1. Diagrama de clases

Modelo del dominio con la jerarquía `Persona → {Cliente, Tecnico}` y `Reparacion → {ReparacionPreventiva, ReparacionCorrectiva}`. Se muestran los enums, la relación 1:1 con `Diagnostico` y las interfaces de servicio que exponen las **sobrecargas** de búsqueda y de cálculo de costo.

```mermaid
classDiagram
    direction TB

    class Persona {
        <<abstract>>
        +int Id
        +string Nombre
        +string Apellido
        +string Telefono
        +string Email
        +string Direccion
        +DateTime FechaRegistro
        +ObtenerResumen()* string
    }

    class Cliente {
        +ICollection~Bicicleta~ Bicicletas
        +ObtenerResumen() string
    }

    class Tecnico {
        +string Especialidad
        +bool Activo
        +ICollection~Reparacion~ Reparaciones
        +ObtenerResumen() string
    }

    class Bicicleta {
        +int Id
        +string Marca
        +string Modelo
        +string Color
        +string NumeroSerie
        +string Descripcion
        +DateTime FechaIngreso
        +int ClienteId
        +Cliente Cliente
        +ICollection~Reparacion~ Reparaciones
        +ObtenerResumen() string
    }

    class Reparacion {
        <<abstract>>
        +int Id
        +string NumeroOrden
        +int BicicletaId
        +int TecnicoId
        +EstadoReparacion Estado
        +TipoReparacion Tipo
        +DateTime FechaRecepcion
        +DateTime? FechaEntrega
        +decimal ManoDeObra
        +decimal CostoPiezas
        +Diagnostico? Diagnostico
        +CalcularCostoTotal()* decimal
        +CalcularCostoTotal(decimal descuento) decimal
        +PuedeTransicionarA(EstadoReparacion nuevo) bool
    }

    class ReparacionPreventiva {
        +bool RevisionCompleta
        +DateTime? ProximoMantenimiento
        +CalcularCostoTotal() decimal
    }

    class ReparacionCorrectiva {
        +bool EsGarantia
        +SeveridadDanio Severidad
        +CalcularCostoTotal() decimal
    }

    class Diagnostico {
        +int Id
        +int ReparacionId
        +string Descripcion
        +string Recomendaciones
        +decimal CostoEstimado
        +DateTime FechaDiagnostico
    }

    class EstadoReparacion {
        <<enumeration>>
        Recibida
        EnDiagnostico
        EnReparacion
        Lista
        Entregada
        Cancelada
    }

    class TipoReparacion {
        <<enumeration>>
        Preventiva
        Correctiva
    }

    class SeveridadDanio {
        <<enumeration>>
        Baja
        Media
        Alta
    }

    class IBicicletaServicio {
        <<interface>>
        +BuscarPorNumeroSerie(string numeroSerie) Bicicleta?
        +BuscarPorClienteYMarca(int clienteId, string marca) List~Bicicleta~
    }

    class IReparacionServicio {
        <<interface>>
        +Crear(Reparacion reparacion) Reparacion
        +CambiarEstado(int id, EstadoReparacion nuevo) Reparacion
        +CalcularCosto(int id) decimal
        +CalcularCosto(int id, decimal descuento) decimal
    }

    Persona <|-- Cliente
    Persona <|-- Tecnico
    Reparacion <|-- ReparacionPreventiva
    Reparacion <|-- ReparacionCorrectiva
    Cliente "1" --> "0..*" Bicicleta : posee
    Bicicleta "1" --> "0..*" Reparacion : tiene
    Tecnico "1" --> "0..*" Reparacion : atiende
    Reparacion "1" --> "0..1" Diagnostico : incluye
    Reparacion --> EstadoReparacion
    Reparacion --> TipoReparacion
    ReparacionCorrectiva --> SeveridadDanio
    IBicicletaServicio ..> Bicicleta
    IReparacionServicio ..> Reparacion

    note for Persona "Método abstracto ObtenerResumen()\nlo implementan Cliente y Tecnico (polimorfismo)"
    note for Reparacion "CalcularCostoTotal() es abstracto.\nLa sobrecarga con descuento reutiliza el cálculo base.\nLos estados se validan con PuedeTransicionarA()."
    note for IBicicletaServicio "Sobrecarga real de búsqueda\nde bicicletas."
    note for IReparacionServicio "Sobrecarga real del cálculo\nde costo con y sin descuento."
```

---

## 2. Diagrama entidad-relación (ER)

Modelo físico en SQL Server. Se usa **table-per-type (TPT)** en las dos jerarquías de herencia: `PERSONAS` guarda los datos comunes y `CLIENTES`/`TECNICOS` extienden; de igual forma `REPARACIONES` guarda los datos comunes y `REPARACIONES_PREVENTIVAS`/`REPARACIONES_CORRECTIVAS` extienden con sus campos propios. Así la herencia del dominio se ve reflejada en la base de datos.

```mermaid
erDiagram
    PERSONAS ||--o| CLIENTES : "se especializa en"
    PERSONAS ||--o| TECNICOS : "se especializa en"
    CLIENTES ||--o{ BICICLETAS : "posee"
    BICICLETAS ||--o{ REPARACIONES : "tiene"
    TECNICOS ||--o{ REPARACIONES : "atiende"
    REPARACIONES ||--o| DIAGNOSTICOS : "incluye"
    REPARACIONES ||--o| REPARACIONES_PREVENTIVAS : "se especializa en"
    REPARACIONES ||--o| REPARACIONES_CORRECTIVAS : "se especializa en"

    PERSONAS {
        int Id PK
        string Nombre
        string Apellido
        string Telefono
        string Email
        string Direccion
        datetime FechaRegistro
    }

    CLIENTES {
        int Id PK, FK
    }

    TECNICOS {
        int Id PK, FK
        string Especialidad
        bit Activo
    }

    BICICLETAS {
        int Id PK
        string Marca
        string Modelo
        string Color
        string NumeroSerie UK
        string Descripcion
        datetime FechaIngreso
        int ClienteId FK
    }

    REPARACIONES {
        int Id PK
        string NumeroOrden UK
        int BicicletaId FK
        int TecnicoId FK
        string Tipo
        string Estado
        datetime FechaRecepcion
        datetime FechaEntrega
        decimal ManoDeObra
        decimal CostoPiezas
    }

    REPARACIONES_PREVENTIVAS {
        int Id PK, FK
        bit RevisionCompleta
        datetime ProximoMantenimiento
    }

    REPARACIONES_CORRECTIVAS {
        int Id PK, FK
        bit EsGarantia
        string Severidad
    }

    DIAGNOSTICOS {
        int Id PK
        int ReparacionId FK, UK
        string Descripcion
        string Recomendaciones
        decimal CostoEstimado
        datetime FechaDiagnostico
    }
```

**Notas del modelo ER**

- Cada relación `||--o{` representa **uno-a-muchos** y `||--o|` representa **uno-a-uno opcional**.
- `NumeroSerie` y `NumeroOrden` son **claves únicas** (restricciones UNIQUE).
- `DIAGNOSTICOS.ReparacionId` es FK con **índice único**, garantizando la relación 1:1.
- Las tablas de subtipos comparten la PK con `REPARACIONES` (patrón TPT).

---

## 3. Diagrama de estados de la reparación

Refleja la regla **RN-06**. `Entregada` y `Cancelada` son estados finales.

```mermaid
stateDiagram-v2
    [*] --> Recibida
    Recibida --> EnDiagnostico
    Recibida --> Cancelada
    EnDiagnostico --> EnReparacion
    EnDiagnostico --> Cancelada
    EnReparacion --> Lista
    EnReparacion --> Cancelada
    Lista --> Entregada
    Entregada --> [*]
    Cancelada --> [*]
```

---

## 4. Arquitectura de despliegue (3 servicios)

```mermaid
flowchart LR
    U[Usuario / Navegador] -->|HTTP :3000| FE[Frontend React + Vite]
    FE -->|REST / JSON :8080| API[API ASP.NET Core .NET 8]
    API -->|EF Core :1433| DB[(SQL Server)]
```

Cada componente se ejecuta como un contenedor independiente orquestado por `docker-compose`. El frontend solo conoce la URL de la API; la API es la única que accede a la base de datos.

---

*Fin de los diagramas — Fase 1.*
