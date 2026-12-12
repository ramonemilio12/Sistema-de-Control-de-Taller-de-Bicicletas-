# Sistema de Control de Taller de Bicicletas — Documento de Requerimientos

**Proyecto final universitario**
**Autor:** Angelo Jiménez Calderón
**Versión:** 1.0 (Fase 1)
**Fecha:** 2026-12-12

---

## 1. Introducción

El presente documento define los requerimientos del **Sistema de Control de Taller de Bicicletas**, una aplicación web distribuida destinada a la gestión integral de un taller de reparación de bicicletas. El sistema permite administrar clientes, sus bicicletas, los técnicos del taller y las órdenes de reparación, incluyendo diagnósticos, costos y el ciclo de vida completo de cada orden.

El documento sirve como contrato base para el desarrollo y como guía para la sustentación académica: aquí se establecen el problema, los objetivos, el alcance, los actores, los requisitos funcionales y no funcionales, los casos de uso y las reglas de negocio que el software debe cumplir.

---

## 2. Idea del proyecto y problemática

**Idea.** Digitalizar la operación de un taller de bicicletas mediante una API REST con base de datos relacional y una interfaz web en español, de manera que el taller deje atrás el registro en papel o en hojas de cálculo.

**Problemática.** Los talleres pequeños suelen registrar los trabajos de forma manual, lo que provoca:

- Pérdida de información sobre el historial de cada bicicleta.
- Errores y retrasos en el cálculo de costos (mano de obra y piezas).
- Falta de control sobre el estado real de cada reparación (¿está en diagnóstico?, ¿lista?, ¿entregada?).
- Ausencia de visibilidad gerencial: no se sabe cuánto se ingresó en el mes ni cuántos trabajos están activos.

**Solución propuesta.** Un sistema con tres servicios independientes (frontend, API y base de datos) que centraliza la información, valida las reglas del taller y ofrece un tablero con indicadores en tiempo real.

---

## 3. Objetivos

### 3.1 Objetivo general

Diseñar y construir un sistema web distribuido que gestione de forma ordenada clientes, bicicletas, técnicos y órdenes de reparación de un taller de bicicletas, aplicando de forma explícita los principios de la Programación Orientada a Objetos (encapsulamiento, herencia, polimorfismo, abstracción y sobrecarga) sobre una arquitectura en capas.

### 3.2 Objetivos específicos

1. Modelar el dominio del taller con clases, herencia y enums coherentes con el negocio real.
2. Aplicar herencia (clase abstracta `Persona`) y polimorfismo (clase abstracta `Reparacion`).
3. Implementar sobrecarga de métodos con sentido real (cálculo de costo con descuento y búsqueda de bicicletas).
4. Persistir la información en SQL Server mediante Entity Framework Core (Code First + migraciones).
5. Exponer una API REST documentada con Swagger y con manejo centralizado de errores.
6. Construir un frontend responsive en React + TypeScript que consuma la API.
7. Desplegar los tres servicios con Docker Compose y publicar el proyecto en GitHub.

---

## 4. Alcance

### 4.1 Incluido en el alcance

- Gestión (CRUD) de **clientes**, **bicicletas** y **técnicos**.
- Relación **un cliente → varias bicicletas**.
- Creación de **órdenes de reparación** de tipo preventivo y correctivo.
- Asignación de técnico y **registro de diagnóstico**.
- Ciclo de vida de la reparación con **estados validados** (transiciones controladas).
- Registro de **costos**: mano de obra, piezas y total en pesos dominicanos (RD$).
- **Historial de reparaciones** por bicicleta.
- **Búsqueda y filtros** por cliente, estado, técnico y rango de fechas.
- **Dashboard** con reparaciones activas, listas para entregar e ingresos del mes.
- Frontend en español con formularios validados, mensajes de error y estados de carga.
- Documentación, datos de prueba y despliegue con Docker Compose.

### 4.2 Fuera del alcance (v1)

- Autenticación y roles (login de usuarios). Se asume un usuario operador único. *(Mejora futura.)*
- Facturación fiscal / comprobantes de pago.
- Inventario detallado de piezas con control de stock. *(Los costos de piezas se registran como monto.)*
- Notificaciones por correo o SMS al cliente.
- Aplicación móvil nativa.

---

## 5. Actores

| Actor | Descripción | Interacción principal |
|-------|-------------|------------------------|
| **Administrador / Recepcionista** | Opera el taller a nivel administrativo. | CRUD de clientes, bicicletas y técnicos; crea órdenes; consulta dashboard. |
| **Técnico** | Realiza el trabajo mecánico. | Registra diagnóstico, costos y avanza los estados de la reparación. |
| **Sistema** | Programa que aplica las reglas de negocio. | Valida transiciones de estado, calcula costos e indicadores. |

> Nota: para la v1 los actores se distinguen a nivel conceptual (no hay autenticación); cualquier operador puede realizar cualquiera de las acciones permitidas por las reglas de negocio.

---

## 6. Requisitos funcionales

### 6.1 Clientes

| ID | Requisito |
|----|-----------|
| RF-01 | Registrar un cliente con nombre, apellido (obligatorios) y teléfono, email y dirección (opcionales). |
| RF-02 | Listar y consultar clientes por identificador. |
| RF-03 | Editar los datos de un cliente existente. |
| RF-04 | Eliminar un cliente, siempre que no tenga reparaciones activas. |

### 6.2 Bicicletas

| ID | Requisito |
|----|-----------|
| RF-05 | Registrar una bicicleta asociada a un cliente (marca, modelo y número de serie obligatorios). |
| RF-06 | Listar todas las bicicletas y consultar una por identificador. |
| RF-07 | Listar las bicicletas de un cliente específico. |
| RF-08 | **Buscar bicicletas por número de serie** (resultado único). |
| RF-09 | **Buscar bicicletas por cliente y marca** (resultado múltiple). |
| RF-10 | Editar y eliminar bicicletas (no se elimina si tiene reparaciones activas). |

### 6.3 Técnicos

| ID | Requisito |
|----|-----------|
| RF-11 | Registrar un técnico con nombre, apellido, especialidad y estado activo/inactivo. |
| RF-12 | Listar, consultar, editar y eliminar técnicos. |

### 6.4 Órdenes de reparación

| ID | Requisito |
|----|-----------|
| RF-13 | Crear una orden de reparación de tipo **preventiva** o **correctiva**, con número de orden único. |
| RF-14 | Asignar un **técnico activo** a la orden. |
| RF-15 | Registrar el **diagnóstico** de la reparación (descripción, recomendaciones, costo estimado y fecha). |
| RF-16 | Cambiar el **estado** de la orden validando las transiciones permitidas. |
| RF-17 | Registrar **mano de obra** y **costo de piezas**; el sistema calcula el **total**. |
| RF-18 | Calcular el costo total con **descuento** aplicado (sobrecarga de método). |
| RF-19 | Consultar el **historial de reparaciones** de una bicicleta. |
| RF-20 | Filtrar reparaciones por **cliente, estado, técnico y rango de fechas**. |

### 6.5 Dashboard

| ID | Requisito |
|----|-----------|
| RF-21 | Mostrar el número de **reparaciones activas** (Recibida, EnDiagnóstico, EnReparación, Lista). |
| RF-22 | Mostrar las **reparaciones listas para entregar**. |
| RF-23 | Mostrar los **ingresos del mes** (suma de los totales de reparaciones entregadas en el mes en curso). |

---

## 7. Requisitos no funcionales

| ID | Categoría | Requisito |
|----|-----------|-----------|
| RNF-01 | Interfaz | La API expone servicios REST en JSON con códigos HTTP correctos (200, 201, 204, 400, 404, 409). |
| RNF-02 | Documentación | La API se documenta automáticamente con Swagger/OpenAPI. |
| RNF-03 | Validación | Las entradas se validan con DataAnnotations y un patrón `ServiceResult` uniforme. |
| RNF-04 | Errores | Manejo centralizado de errores mediante middleware, con respuestas JSON consistentes. |
| RNF-05 | Arquitectura | Arquitectura en capas desacoplada: Domain, Application, Infrastructure y API, unidas por interfaces. |
| RNF-06 | Persistencia | SQL Server con Entity Framework Core (Code First y migraciones versionadas). |
| RNF-07 | Seguridad de config. | Sin credenciales en el repositorio: uso de variables de entorno y secretos locales. |
| RNF-08 | Despliegue | Los tres servicios (frontend, API, base de datos) se levantan con `docker-compose`. |
| RNF-09 | Usabilidad | Interfaz en español, limpia y responsive, con mensajes de error y estados de carga. |
| RNF-10 | Rendimiento | Respuesta de la API por debajo de 2 segundos en condiciones locales normales. |
| RNF-11 | Mantenibilidad | Código comentado en español; POO claramente visible para efectos de sustentación. |
| RNF-12 | Pruebas | Pruebas unitarias de las reglas de negocio clave (transiciones y cálculo de costos). |
| RNF-13 | Portabilidad | Ejecutable en Windows/Linux mediante contenedores; sin dependencias locales obligatorias. |

---

## 8. Casos de uso

### 8.1 Resumen

| CU | Nombre | Actor principal |
|----|--------|-----------------|
| CU-01 | Registrar cliente | Recepcionista |
| CU-02 | Registrar bicicleta de un cliente | Recepcionista |
| CU-03 | Registrar técnico | Administrador |
| CU-04 | Crear orden de reparación | Recepcionista |
| CU-05 | Registrar diagnóstico | Técnico |
| CU-06 | Cambiar estado de la reparación | Técnico |
| CU-07 | Consultar historial de una bicicleta | Recepcionista / Técnico |
| CU-08 | Consultar dashboard | Administrador |
| CU-09 | Buscar y filtrar reparaciones | Recepcionista |

### 8.2 CU-04 — Crear orden de reparación (detallado)

- **Actor:** Recepcionista
- **Precondiciones:** El cliente y su bicicleta existen; existe al menos un técnico activo.
- **Flujo principal:**
  1. El actor selecciona la bicicleta y el tipo de reparación (preventiva/correctiva).
  2. El sistema genera un número de orden único y fija el estado en `Recibida`.
  3. El actor asigna un técnico activo.
  4. El sistema registra la fecha de recepción y guarda la orden.
  5. El sistema confirma la creación y devuelve la orden creada.
- **Flujos alternativos:**
  - *3a. El técnico no está activo:* el sistema rechaza la asignación y muestra un error.
  - *1a. La bicicleta no existe:* el sistema muestra un error de validación.

### 8.3 CU-05 — Registrar diagnóstico (detallado)

- **Actor:** Técnico
- **Precondiciones:** La orden existe y está en estado `Recibida` o `EnDiagnóstico`.
- **Flujo principal:**
  1. El actor abre la orden y registra descripción, recomendaciones y costo estimado.
  2. El sistema valida los datos y guarda el diagnóstico (relación 1:1 con la orden).
  3. El sistema mueve la orden a `EnDiagnóstico` (si venía de `Recibida`).
- **Flujos alternativos:**
  - *1a. La orden ya fue entregada o cancelada:* el sistema no permite registrar diagnóstico.

### 8.4 CU-06 — Cambiar estado de la reparación (detallado)

- **Actor:** Técnico
- **Precondiciones:** La orden existe.
- **Flujo principal:**
  1. El actor selecciona el nuevo estado.
  2. El sistema valida que la transición esté permitida (ver §9, RN-06).
  3. El sistema actualiza el estado; si pasa a `Entregada`, registra la fecha de entrega.
  4. El sistema confirma el cambio.
- **Flujos alternativos:**
  - *2a. Transición no permitida:* el sistema rechaza la operación y explica el motivo.

---

## 9. Reglas de negocio

| ID | Regla |
|----|-------|
| RN-01 | Nombre y apellido de un cliente son obligatorios. |
| RN-02 | Un cliente puede tener cero o varias bicicletas (1:N). |
| RN-03 | Toda bicicleta pertenece obligatoriamente a un cliente. |
| RN-04 | El número de serie de una bicicleta es obligatorio y **único** en el sistema. |
| RN-05 | Toda reparación pertenece a una bicicleta y tiene un técnico asignado. |
| RN-06 | Solo se permiten las transiciones de estado definidas en la §10. |
| RN-07 | Costo total = mano de obra + costo de piezas, ajustado por las reglas del tipo de reparación (RN-17 y RN-18). Con descuento, este se aplica sobre el subtotal y debe estar entre 0 % y 100 %. |
| RN-08 | No se pueden modificar diagnóstico ni costos de una orden `Entregada` o `Cancelada`. |
| RN-09 | Al pasar a `Entregada`, se fija automáticamente la fecha de entrega. |
| RN-10 | `Entregada` y `Cancelada` son estados finales (no admiten más cambios de estado). |
| RN-11 | Una bicicleta con al menos una reparación activa no puede eliminarse. |
| RN-12 | Un cliente con al menos una reparación activa no puede eliminarse. |
| RN-13 | Solo técnicos con `Activo = true` pueden asignarse a órdenes nuevas o en curso. |
| RN-14 | Los **ingresos del mes** consideran únicamente órdenes en estado `Entregada` con fecha de entrega dentro del mes en curso. |
| RN-15 | Todos los montos se manejan en pesos dominicanos (RD$) con dos decimales. |
| RN-16 | El tipo de reparación (preventiva/correctiva) se determina por la subclase concreta creada. |
| RN-17 | Reparación **preventiva**: si incluye revisión completa, se aplica un **10 % de descuento sobre la mano de obra** (paquete de mantenimiento). |
| RN-18 | Reparación **correctiva**: si está **en garantía**, no se cobra la mano de obra; solo se cobran las piezas. |

---

## 10. Modelo de estados de la reparación

Estados: `Recibida`, `EnDiagnostico`, `EnReparacion`, `Lista`, `Entregada`, `Cancelada`.

Transiciones permitidas:

| Desde | Hacia permitidos |
|-------|------------------|
| Recibida | EnDiagnostico, Cancelada |
| EnDiagnostico | EnReparacion, Cancelada |
| EnReparacion | Lista, Cancelada |
| Lista | Entregada |
| Entregada | *(estado final)* |
| Cancelada | *(estado final)* |

Cualquier otra transición debe ser rechazada por la API con un mensaje claro.

---

## 11. Supuestos y restricciones

- **Supuestos:** el talleres atiende bicicletas de clientes registrados; cada orden se asigna a un único técnico; un cliente puede tener varias bicicletas.
- **Restricciones:** desarrollo en .NET 8 (C#), SQL Server, React + TypeScript; proyecto en un repositorio Git público; sin secretos en el código.

---

## 12. Tecnologías

| Capa | Tecnología |
|------|------------|
| Frontend | React + TypeScript (Vite), cliente HTTP contra la API REST |
| API | ASP.NET Core Web API (.NET 8), Swagger |
| Aplicación | Servicios y DTOs, validaciones y reglas de negocio |
| Dominio | Entidades, enums e interfaces |
| Infraestructura | Entity Framework Core, repositorios, migraciones |
| Base de datos | SQL Server |
| Despliegue | Docker + Docker Compose (3 servicios independientes) |
| Control de versiones | Git / GitHub |

---

## 13. Trazabilidad de los requisitos de POO

| Concepto POO | Dónde se aplica |
|--------------|-----------------|
| **Abstracción** | Clases abstractas `Persona` (con `ObtenerResumen()`) y `Reparacion` (con `CalcularCostoTotal()`). |
| **Herencia** | `Cliente` y `Tecnico` heredan de `Persona`; `ReparacionPreventiva` y `ReparacionCorrectiva` heredan de `Reparacion`. |
| **Polimorfismo** | `CalcularCostoTotal()` se resuelve en tiempo de ejecución según el tipo concreto de reparación. |
| **Encapsulamiento** | Constructores que validan y propiedades controladas en las entidades. |
| **Sobrecarga** | `CalcularCostoTotal()` y `CalcularCostoTotal(decimal descuento)`; búsqueda por número de serie y por cliente+marca. |
| **Interfaces** | Repositorios y servicios desacoplados por interfaces (`IBicicletaRepository`, `IReparacionService`, etc.). |

---

*Fin del documento de requerimientos — Fase 1.*
