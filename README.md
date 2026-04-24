# 🚀 TaskFlowAPI

API REST desarrollada con ASP.NET Core para la gestión de tareas, con soporte de jerarquía (tareas padre e hijas), autenticación mediante JWT, filtros dinámicos, paginación, ordenamiento y validaciones de negocio.

---

## 🧠 Descripción

TaskFlowAPI permite gestionar tareas asociadas a un usuario autenticado, incluyendo:

- Creación, edición y eliminación de tareas
- Organización de tareas en estructura jerárquica (subtareas)
- Filtrado, ordenamiento y paginación de resultados
- Aplicación de validaciones de negocio para asegurar consistencia de datos

---

## ⚙️ Tecnologías utilizadas

- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- AutoMapper
- JWT (JSON Web Tokens)
- LINQ
- Swagger (OpenAPI)

---

## 🔐 Autenticación

La API utiliza autenticación basada en JWT.

### Flujo

1. Registro o login de usuario
2. Obtención de token
3. Uso del token en los endpoints protegidos

```http
Authorization: Bearer {token}
```

---

## 📦 Funcionalidades principales

### 📝 Gestión de tareas

- Crear tareas  
- Editar tareas  
- Eliminar tareas  
- Obtener tareas del usuario autenticado  

---

### 🌳 Jerarquía de tareas

- Soporte de tareas padre e hijas  
- Relación recursiva entre tareas  

**Ejemplo:**

```
Tarea A
 └── Tarea B
      └── Tarea C
```

---

### 🔍 Filtros

Se pueden aplicar filtros mediante query params:

- Nombre  
- Estado  
- Prioridad  

---

### 📊 Paginación

- Control de página y cantidad de registros  
- Header de respuesta:

```
cantidad-total-registros
```

---

### 🔽 Ordenamiento

Soporte de ordenamiento por:

- Nombre  
- Fecha límite  
- Estado  
- Prioridad  

**Dirección:**

- Ascendente  
- Descendente  

---

## 🧠 Validaciones de negocio implementadas

### 🔁 Prevención de ciclos

No se permite asignar como tarea padre una tarea que genere una relación circular.

---

### 📌 Subtareas pendientes

No se puede marcar una tarea como terminada si tiene subtareas pendientes.

---

### 🗑 Eliminación controlada

No se permite eliminar una tarea si tiene subtareas asociadas.

---

### 📅 Reglas de fechas

- La fecha de término no puede ser menor a la fecha límite  
- Solo tareas terminadas pueden tener fecha de término real  

---

### 🔒 Restricciones sobre tareas terminadas

Una tarea terminada:

- No puede cambiar de estado  
- No puede modificar su fecha de término  

---

## 📁 Estructura del proyecto

```
Controllers/
Servicios/
DTOs/
Models/
Utilidades/
```

---

## 🧪 Ejemplos de endpoints

### Obtener tareas

```
GET /api/Tareas?pagina=1&recordsPorPagina=5
```

### Crear tarea

```
POST /api/Tareas
```

### Editar tarea

```
PUT /api/Tareas/{id}
```

### Eliminar tarea

```
DELETE /api/Tareas/{id}
```

---

## 🚀 Ejecución del proyecto

### 1. Clonar repositorio

```bash
git clone https://github.com/JgTito/TaskFlowAPI.git
```

### 2. Configurar base de datos

Editar `appsettings.json` con la cadena de conexión correspondiente.

### 3. Ejecutar migraciones

```bash
dotnet ef database update
```

### 4. Ejecutar la aplicación

```bash
dotnet run
```

---

## 👨‍💻 Autor

Proyecto desarrollado como práctica de backend enfocado en:

- Diseño de APIs REST  
- Manejo de datos con Entity Framework  
- Implementación de reglas de negocio  
- Integración con frontend (Angular)  
