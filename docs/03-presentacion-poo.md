# Guía de sustentación — Conceptos POO aplicados

**Proyecto:** Sistema de Control de Taller de Bicicletas
**Autor:** Angelo Jiménez Calderón

Este documento explica **dónde** y **cómo** se aplica cada concepto de la Programación
Orientada a Objetos, para defender el proyecto ante el jurado. Se recomienda abrir los
archivos indicados mientras se expone.

---

## 1. Resumen en una frase

El sistema digitaliza la operación de un taller de bicicletas mediante **tres servicios
independientes** (frontend React, API en ASP.NET Core y base de datos SQL Server) y aplica
**POO de forma explícita** en la capa de dominio: una jerarquía de personas, una jerarquía
de reparaciones que calcula costos de manera polimórfica y un ciclo de vida de estados
validado por el propio objeto.

---

## 2. Abstracción

**Idea.** Modelar lo esencial y ocultar el detalle, definiendo "plantillas" (clases
abstractas) que obligan a las subclases a completar el comportamiento.

**Dónde:**

| Elemento | Archivo | Qué define |
|----------|---------|-----------|
| `Persona` (abstracta) | [`Persona.cs`](../backend/src/TallerBicicletas.Domain/Entities/Persona.cs) | Datos comunes (nombre, apellido, teléfono…) y el método abstracto `ObtenerResumen()`. |
| `Reparacion` (abstracta) | [`Reparacion.cs`](../backend/src/TallerBicicletas.Domain/Entities/Reparacion.cs) | Estado, costos, transiciones y el método abstracto `CalcularCostoTotal()`. |

**Cómo defenderlo:** "No se puede instanciar `Persona` ni `Reparacion` directamente, porque
representan conceptos generales. Solo tienen sentido sus versiones concretas: un `Cliente`,
un `Tecnico`, una `ReparacionPreventiva` o una `ReparacionCorrectiva`."

---

## 3. Encapsulamiento

**Idea.** Proteger el estado interno: las propiedades solo se modifican a través de métodos
que validan las reglas del negocio.

**Dónde:**

- Todas las propiedades de las entidades tienen **setter privado o protegido**
  (por ejemplo `public string Nombre { get; protected set; }`).
- Los **constructores validan** y lanzan `DomainException` ante datos inválidos
  (ver [`Persona.cs`](../backend/src/TallerBicicletas.Domain/Entities/Persona.cs) y
  [`Bicicleta.cs`](../backend/src/TallerBicicletas.Domain/Entities/Bicicleta.cs)).
- Los cambios se hacen con **métodos de negocio**, no asignando campos directamente:
  `CambiarEstado`, `RegistrarCostos`, `AsignarTecnico`, `Activar`/`Desactivar`, etc.

**Ejemplo real:** ningún código externo puede poner una reparación "en Entregada" sin pasar
por `CambiarEstado`, que valida la transición y fija la fecha de entrega automáticamente.

**Cómo defenderlo:** "El estado solo cambia por métodos que aplican las reglas; es imposible
dejar un objeto en un estado inconsistente."

---

## 4. Herencia

**Idea.** Reutilizar comportamiento común en una clase base.

**Jerarquía 1 — Personas:**

```
Persona (abstracta)
├── Cliente     -> tiene Bicicletas (1:N)
└── Tecnico     -> tiene Especialidad y Activo
```

**Jerarquía 2 — Reparaciones:**

```
Reparacion (abstracta)
├── ReparacionPreventiva   -> RevisionCompleta, ProximoMantenimiento
└── ReparacionCorrectiva   -> EsGarantia, Severidad
```

**Dónde:** [`Cliente.cs`](../backend/src/TallerBicicletas.Domain/Entities/Cliente.cs),
[`Tecnico.cs`](../backend/src/TallerBicicletas.Domain/Entities/Tecnico.cs),
[`ReparacionPreventiva.cs`](../backend/src/TallerBicicletas.Domain/Entities/ReparacionPreventiva.cs),
[`ReparacionCorrectiva.cs`](../backend/src/TallerBicicletas.Domain/Entities/ReparacionCorrectiva.cs).
Todas llaman al constructor base con `: base(...)`.

**Cómo defenderlo:** "Cliente y Técnico **son** Personas y comparten nombre, apellido y
contacto; no se repite código. Lo mismo pasa con los dos tipos de reparación."

---

## 5. Polimorfismo

**Idea.** Una misma llamada se comporta distinto según el objeto concreto.

**Ejemplo 1 — `ObtenerResumen()`:**

```csharp
Persona cliente = new Cliente("Ana", "Gómez");
Persona tecnico = new Tecnico("Luis", "Pérez", "Frenos");

cliente.ObtenerResumen();  // "Cliente #0: Ana Gómez — 0 bicicleta(s). Tel: N/D"
tecnico.ObtenerResumen();  // "Técnico #0: Luis Pérez (Frenos) — Activo"
```

**Ejemplo 2 — `CalcularCostoTotal()` (el más importante):**

| Subclase | Regla de cálculo |
|----------|------------------|
| `ReparacionPreventiva` | mano de obra + piezas, con **10 % de descuento sobre la mano de obra** si incluye revisión completa. |
| `ReparacionCorrectiva` | solo las piezas; **no cobra mano de obra si está en garantía**. |

El servicio recorre una colección `List<Reparacion>` y llama `CalcularCostoTotal()` sin
saber el tipo concreto: **cada objeto responde según su propia regla**.

**Pruebas que lo demuestran:** ver
[`ReparacionTests.cs`](../backend/tests/TallerBicicletas.Tests/ReparacionTests.cs)
(prueba `CalcularCostoTotal_SeResuelveDeFormaPolimorficaEnUnaColeccionDeReparaciones`) y
[`PersonaTests.cs`](../backend/tests/TallerBicicletas.Tests/PersonaTests.cs)
(prueba `ObtenerResumen_EsPolimorfico_EntreClienteYTecnico`).

**Cómo defenderlo:** "El costo se calcula sin condicionales por tipo: se delega en el propio
objeto. Si mañana aparece una reparación 'express', solo se crea una nueva subclase."

---

## 6. Sobrecarga (overloading)

**Idea.** Un mismo método con distintas firmas (parámetros).

**Dónde:** en [`Reparacion.cs`](../backend/src/TallerBicicletas.Domain/Entities/Reparacion.cs):

```csharp
public abstract decimal CalcularCostoTotal();                 // sin descuento
public decimal CalcularCostoTotal(decimal descuento)          // con descuento (0..1)
```

La segunda versión **valida** que el descuento esté entre 0 y 1 y **reutiliza** la primera
llamando a `CalcularCostoTotal()`; luego aplica `(1 - descuento)` y redondea a 2 decimales.

**Cómo defenderlo:** "Hay dos formas de pedir el costo: la normal y la que aplica un
descuento porcentual. Expuesta en la API como `GET /api/reparaciones/{id}/costo?descuento=0.1`."

---

## 7. Reglas de negocio destacables

| Regla | Dónde se aplica |
|-------|-----------------|
| Transiciones de estado permitidas (RN-06) | `Reparacion.PuedeTransicionarA` / `CambiarEstado` |
| Al entregar se fija la fecha de entrega (RN-09) | `Reparacion.CambiarEstado` |
| No se editan costos ni diagnóstico de órdenes cerradas (RN-08) | `RegistrarCostos` / `RegistrarDiagnostico` |
| Al registrar diagnóstico, la orden pasa de `Recibida` a `EnDiagnostico` | `RegistrarDiagnostico` |
| Montos y descuentos no negativos / dentro de rango | validaciones en constructores y `CalcularCostoTotal(decimal)` |
| No se elimina una bicicleta con reparación activa | `Bicicleta.TieneReparacionActiva()` |

---

## 8. Arquitectura en capas (contexto para la exposición)

```
Domain ──> Application ──> Infrastructure ──> Api        y       Frontend (React) ──HTTP──> Api
```

- **Domain:** entidades y reglas (no depende de nada).
- **Application:** servicios de caso de uso, DTOs y `ServiceResult`.
- **Infrastructure:** Entity Framework Core, repositorios, migraciones y datos semilla.
- **Api:** controladores REST, Swagger y manejo centralizado de errores.
- **Frontend:** React + TypeScript; **solo consume la API por HTTP** (nunca toca la BD).

---

## 9. Guion sugerido de demostración (5 minutos)

1. `docker compose up --build` y abrir **http://localhost:8080**.
2. **Dashboard**: mostrar reparaciones activas, listas para entregar e ingresos del mes.
3. **Clientes / Bicicletas**: crear un cliente y asignarle una bicicleta (relación 1:N).
4. **Bicicletas**: hacer las **dos búsquedas** (por serie y por cliente + marca).
5. **Reparaciones**: crear una orden, registrar diagnóstico (pasa a `EnDiagnostico`),
   avanzar estados hasta `Lista` y mostrar que **no permite** saltarse pasos.
6. **Costo**: comparar una preventiva con revisión completa (descuento 10 %) contra una
   correctiva en garantía (sin mano de obra). Explicar el **polimorfismo**.
7. Abrir **Swagger** (http://localhost:5080/swagger) y probar `GET .../costo?descuento=0.1`
   para mostrar la **sobrecarga**.
8. Ejecutar `dotnet test` y mostrar **60 pruebas aprobadas**.

---

## 10. Preguntas frecuentes del jurado

**¿Por qué el frontend no se conecta a la base de datos?**
Porque la arquitectura es en capas y distribuida: el frontend solo habla con la API por
HTTP/REST. Así la base de datos queda aislada y protegida.

**¿Dónde está el polimorfismo "de verdad"?**
En `CalcularCostoTotal()`: el mismo método produce resultados distintos según el tipo de
reparación, sin `if/switch` en el código que lo invoca.

**¿Por qué usar clases abstractas y no interfaces aquí?**
Porque hay **estado y comportamiento compartido** (por ejemplo, los datos de `Persona`;
los costos y el estado en `Reparacion`) que conviene heredar, además del contrato.

**¿Cómo evitan datos inválidos?**
Con **encapsulamiento**: setters privados y constructores/métodos que validan y lanzan
`DomainException`; la API traduce esa excepción a un error HTTP con mensaje claro.

**¿Qué pasa si SQL Server tarda en arrancar en Docker?**
El `docker-compose` usa un `healthcheck` y la API espera a que la base de datos responda;
además, EF Core reintenta la conexión (`EnableRetryOnFailure`).
