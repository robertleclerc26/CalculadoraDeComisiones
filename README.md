# Calculadora de Comisiones de Ventas

Aplicación web desarrollada en **Blazor WebAssembly (.NET 8)** que permite a los vendedores calcular de forma rápida, clara y transparente sus comisiones en función de sus ventas, país y reglas configurables.

---

## Descripción

La **Calculadora de Comisiones de Ventas** es una SPA (Single Page Application) que funciona completamente en el navegador utilizando WebAssembly, sin necesidad de backend.

El sistema permite:

* Calcular comisiones automáticamente
* Aplicar tasas por país
* Gestionar bonus por rendimiento
* Guardar historial de transacciones
* Administrar países y configuraciones
* Manejar autenticación básica por roles

---

## Características principales

Cálculo automático de comisiones
Sistema de bonus por umbral de ventas
Persistencia en `localStorage`
Arquitectura en capas (Presentación, Lógica, Datos)
Autenticación con roles (Admin / Vendedor)
Panel administrativo para gestión de países
Historial de cálculos realizados
Interfaz clara con desglose de resultados

---

## Fórmula de cálculo

```
Comisión = (Ventas Totales − Descuentos) × TasaBase
```

Si se supera el umbral de bonus:

```
Comisión += (Ventas Netas × TasaBonus)
```

---

## Arquitectura

El proyecto sigue una **arquitectura en capas (Layered Architecture)**:

### 1. Capa de Presentación

* Componentes Blazor (.razor)
* Formularios y UI
* Navegación y layouts

### 2. Capa de Lógica de Negocio

* Cálculo de comisiones
* Validaciones
* Autenticación
* Manejo de transacciones

### 3. Capa de Datos

* Modelos (Nacion, Vendedor, etc.)
* Persistencia en `localStorage`

---

## Estructura del Proyecto

```
CalculadoraDeComisiones/
│
├── Core/
│   ├── Nacion.cs
│   ├── Vendedor.cs
│   └── Dtos/
│
├── Aplicacion/
│   ├── LogicaComisionImpl.cs
│   ├── DatosPaisesImpl.cs
│   ├── ServicioTransaccionesImpl.cs
│   └── ServicioAutenticacionUsuarioImpl.cs
│
├── Presentacion/
│   ├── Vistas/
│   │   ├── Inicio.razor
│   │   ├── Acceso.razor
│   │   ├── HistorialTransacciones.razor
│   │   └── PanelControl.razor
│   │
│   └── AreaAdmin/
│       └── AdministradorPaises.razor
│
├── Layout/
│   ├── MainLayout.razor
│   └── NavMenu.razor
│
├── wwwroot/
│   ├── index.html
│   └── Estilos/
│
└── Program.cs
```

---

## Tecnologías utilizadas

* .NET 8
* Blazor WebAssembly
* Bootstrap 5
* Blazored.LocalStorage
* C#

---

## Cómo ejecutar el proyecto

```bash
cd CalculadoraDeComisiones
dotnet restore
dotnet run
```

Luego abrir en el navegador:

```
https://localhost:5001
```

---

## 🌍 Ejemplo de configuración de países

| País                 | Tasa Base | Bonus | Umbral     |
| -------------------- | --------- | ----- | ---------- |
| República Dominicana | 14%       | +3.5% | RD$100,000 |
| Estados Unidos       | 15%       | +2%   | $50,000    |
| India                | 10%       | +2%   | ₹100,000   |
| Reino Unido          | 12%       | +2.5% | £40,000    |

---

## Ejemplo de cálculo

**Datos:**

* Ventas Totales: RD$9,500
* Descuentos: RD$10
* País: República Dominicana

**Resultado:**

```
Ventas Netas = 9,490
Comisión = 9,490 × 0.14 = RD$1,328.60
```

---

## Roles del sistema

* **Admin**

  * Gestiona países y tasas
  * Accede al panel de control

* **Vendedor**

  * Calcula comisiones
  * Consulta historial

---

## Principios aplicados

* SOLID
* Separación de responsabilidades (SoC)
* Inyección de dependencias (DI)
* Arquitectura limpia

---

## Persistencia

* Uso de `localStorage`
* No requiere base de datos
* Datos persistentes entre sesiones

---

## Despliegue

La aplicación puede desplegarse en cualquier servidor estático:

* GitHub Pages
* Netlify
* IIS
* Nginx
* Apache

---

## Autor

**Robert Francisco Leclerc Dionisio**
Matrícula: 2025-1390
Asignatura: Programación II

---

## Notas finales

Este proyecto demuestra la implementación de una arquitectura bien estructurada en Blazor WebAssembly, priorizando:

* Claridad
* Mantenibilidad
* Extensibilidad
* Experiencia de usuario

---

## Repositorio

> *(Agrega aquí el link de tu repositorio cuando lo subas)*

---
