# 🖥️ Prototipo Sistema Operativo

> Un sistema operativo educacional super simple desarrollado en C# para entender como funcionan las computadoras por dentro.

**✨ ESPECIAL: Cada linea de codigo tiene comentarios explicando exactamente que hace**

---

## 📖 Tabla de Contenido
- [Descripcion del Proyecto](#descripcion-del-proyecto)
- [Lenguaje y Tecnologias](#lenguaje-y-tecnologias)
- [Arquitectura del Sistema](#arquitectura-del-sistema)
- [Diagrama del Proyecto](#diagrama-del-proyecto)
- [Paso a Paso - Como se Construyo](#paso-a-paso---como-se-construyo)
- [Instalacion y Uso](#instalacion-y-uso)
- [Comandos Disponibles](#comandos-disponibles)
- [Estructura de Archivos](#estructura-de-archivos)

---

## 📋 Descripcion del Proyecto

Este es un sistema operativo en miniatura que simula las funciones basicas de un OS real como Windows, macOS o Linux. Fue diseñado con fines educativos para mostrar como funcionan los componentes fundamentales de un sistema operativo.

### 🎯 Objetivo
Aprender y enseñar los conceptos basicos de:
- Gestion de memoria
- Manejo de procesos  
- Sistema de archivos
- Interfaz de usuario (Shell)
- Arquitectura por capas

---

## 💻 Lenguaje y Tecnologias

### **Lenguaje Principal:**
- **C#** (.NET 7.0) - Lenguaje de programacion orientado a objetos

### **Librerias Utilizadas:**
```csharp
using System;                           // Funciones basicas de C#
using System.Collections.Generic;       // Para listas y colecciones
```

**¿Por que estas librerias?**
- `System` - Contiene funciones esenciales como Console.WriteLine()
- `System.Collections.Generic` - Para usar List<string> y manejar colecciones de datos

### **Herramientas de Desarrollo:**
- **.NET SDK 7.0** - Framework de desarrollo
- **Visual Studio Code** - Editor de codigo
- **Terminal/Consola** - Para ejecutar comandos

---

## 🏗️ Arquitectura del Sistema

### **5 Componentes Principales:**

| Componente | Funcion | Analogia |
|------------|---------|----------|
| **Kernel** | Controla todo el sistema | Director de una empresa |
| **ProcessManager** | Maneja programas en ejecucion | Supervisor de empleados |
| **MemoryManager** | Administra la memoria RAM | Administrador de hotel |
| **FileSystem** | Organiza archivos y carpetas | Archivero gigante |
| **Shell** | Interfaz para comandos del usuario | Ventanilla de banco |

---

## 🗺️ Diagrama del Proyecto

### **Arquitectura por Capas:**
```
┌──────────────────────────────────────────────────────────┐
│                        👤 USUARIO                          │
└────────────────────┬─────────────────────────────────────┘
                      │ Escribe comandos
                      ▼
┌──────────────────────────────────────────────────────────┐
│                    🖥️ SHELL (Interfaz)                     │
│ • Recibe comandos del usuario                               │
│ • Traduce comandos a acciones                              │
│ • Muestra resultados                                        │
└────────────────────┬─────────────────────────────────────┘
                      │ Procesa comandos
                      ▼
┌──────────────────────────────────────────────────────────┐
│                   🧠 KERNEL (Cerebro)                      │
│ • Controla todo el sistema                                  │
│ • Coordina los componentes                                  │
│ • Maneja el arranque y apagado                             │
└─┬────────────────┬─────────────────┬─────────────────────┬─┘
  │                 │                 │                     │
  ▼                 ▼                 ▼                     ▼
┌─────────┐ ┌─────────────┐ ┌─────────────┐ ┌─────────────────┐
│⚙️ PROC. │ │💾 MEMORIA   │ │📁 ARCHIVOS  │ │🔧 OTROS         │
│MANAGER  │ │MANAGER      │ │SYSTEM       │ │SERVICIOS        │
├─────────┤ ├─────────────┤ ├─────────────┤ ├─────────────────┤
│• Inicia │ │• Reserva    │ │• Crea       │ │• Futuras        │
│  progs  │ │  memoria    │ │  archivos   │ │  mejoras        │
│• Para   │ │• Libera     │ │• Organiza   │ │• Extensiones    │
│  progs  │ │  memoria    │ │  carpetas   │ │• Plugins        │
│• Lista  │ │• Calcula    │ │• Busca      │ │                 │
│  progs  │ │  uso        │ │  archivos   │ │                 │
└─────────┘ └─────────────┘ └─────────────┘ └─────────────────┘
```

### **Flujo de Comunicacion:**
```
1. Usuario escribe: "ejecutar calculadora"
   ↓
2. Shell recibe el comando
   ↓  
3. Shell le dice al MemoryManager: "Reserva 64MB"
   ↓
4. MemoryManager verifica si hay memoria disponible
   ↓
5. Si hay memoria, Shell le dice al ProcessManager: "Inicia calculadora"
   ↓
6. ProcessManager agrega "calculadora" a la lista de programas corriendo
   ↓
7. Shell muestra al usuario: "Programa iniciado: calculadora (PID: 3)"
```

---

## 🛠️ Paso a Paso - Como se Construyo

### **Fase 1: Planificacion (5 minutos)**
1. ✅ Definir los 5 componentes principales
2. ✅ Crear estructura de carpetas por capas
3. ✅ Decidir que librerias usar (solo las basicas)

### **Fase 2: Configuracion del Proyecto (2 minutos)**
```bash
# Crear proyecto de consola en C#
dotnet new console -n PrototipoOS

# Crear estructura de carpetas
mkdir Kernel ProcessManager MemoryManager FileSystem Shell
```

### **Fase 3: Desarrollo por Componentes (30 minutos)**

#### **3.1 Kernel.cs** (5 minutos)
- ✅ Funcion para encender sistema
- ✅ Funcion para apagar sistema  
- ✅ Variable para saber si esta encendido
- ✅ Funcion para mostrar info del sistema

#### **3.2 MemoryManager.cs** (8 minutos)
- ✅ Variables para memoria total y usada (1024 MB)
- ✅ Funcion para reservar memoria
- ✅ Funcion para liberar memoria
- ✅ Funcion para mostrar estado de memoria
- ✅ Calculo de porcentajes

#### **3.3 ProcessManager.cs** (8 minutos) 
- ✅ Lista para guardar programas corriendo
- ✅ Variable para asignar IDs unicos
- ✅ Funcion para iniciar programas
- ✅ Funcion para parar programas
- ✅ Funcion para mostrar lista de programas

#### **3.4 FileSystem.cs** (7 minutos)
- ✅ Listas separadas para archivos y carpetas
- ✅ Carpetas basicas del sistema (Sistema, Usuarios, Programas)
- ✅ Funcion para crear archivos
- ✅ Funcion para crear carpetas
- ✅ Funcion para mostrar todo el contenido

#### **3.5 Shell.cs** (15 minutos)
- ✅ Variables para conectar con todos los componentes
- ✅ Funcion para mostrar interfaz de bienvenida
- ✅ Loop principal para escuchar comandos
- ✅ Switch para procesar cada comando
- ✅ Funcion de ayuda con lista de comandos
- ✅ 9 comandos funcionales

#### **3.6 Program.cs** (2 minutos)
- ✅ Crear instancia del Shell
- ✅ Iniciar el sistema
- ✅ Manejo de errores con try-catch

### **Fase 4: Documentacion (10 minutos)**
- ✅ Comentarios linea por linea en todo el codigo
- ✅ README completo con diagramas
- ✅ Explicaciones sencillas sin tildes complicadas

### **Fase 5: Pruebas (5 minutos)**
```bash
# Compilar proyecto
dotnet build

# Ejecutar y probar todos los comandos
dotnet run
```

**Tiempo Total: ~52 minutos** ⏱️

---

## 📦 Instalacion y Uso

### **Requisitos Previos:**
- .NET SDK 7.0 o superior
- Terminal/Consola
- Editor de codigo (recomendado: Visual Studio Code)

### **Instalacion:**
```bash
# 1. Navegar al directorio del proyecto
cd /Users/karenocampo/Prototipo-Sistema-Operativo/PrototipoOS

# 2. Restaurar dependencias (si es necesario)
dotnet restore

# 3. Compilar el proyecto
dotnet build
```

### **Ejecutar el Sistema:**
```bash
# Ejecutar el sistema operativo
dotnet run
```

### **Salida Esperada:**
```
===============================
    PROTOTIPO SISTEMA OPERATIVO
    Escribe 'ayuda' para ver comandos
===============================
=== ENCENDIENDO SISTEMA OPERATIVO ===
1. Iniciando memoria...
2. Preparando archivos...
3. Cargando programas del sistema...
4. Listo para usar!

PrototipoOS > 
```

---

## 💻 Comandos Disponibles

| Comando | Descripcion | Ejemplo |
|---------|-------------|---------|
| `ayuda` | Muestra lista de comandos | `ayuda` |
| `info` | Informacion del sistema | `info` |
| `memoria` | Estado de la memoria RAM | `memoria` |
| `programas` | Lista de programas corriendo | `programas` |
| `archivos` | Muestra archivos y carpetas | `archivos` |
| `ejecutar [nombre]` | Inicia un nuevo programa | `ejecutar calculadora` |
| `crear [nombre]` | Crea un nuevo archivo | `crear documento.txt` |
| `carpeta [nombre]` | Crea una nueva carpeta | `carpeta MisCosas` |
| `apagar` | Apaga el sistema | `apagar` |

### **Ejemplo de Uso:**
```bash
PrototipoOS > ayuda
=== COMANDOS DISPONIBLES ===
ayuda           - Muestra esta lista
info            - Informacion del sistema
memoria         - Estado de la memoria
...

PrototipoOS > ejecutar calculadora
Memoria reservada para calculadora: 64 MB
Programa iniciado: calculadora
ID del programa: 1

PrototipoOS > programas
--- PROGRAMAS CORRIENDO ---
   1. calculadora

PrototipoOS > apagar
=== APAGANDO SISTEMA ===
Cerrando todos los programas...
Sistema apagado correctamente
```

---

## 📁 Estructura de Archivos

```
PrototipoOS/                              # 📂 Directorio principal
├── 📁 Kernel/                            # Nucleo del sistema
│   └── Kernel.cs                         # Controla todo el sistema
├── 📁 ProcessManager/                    # Gestion de procesos
│   └── ProcessManager.cs                 # Maneja programas corriendo
├── 📁 MemoryManager/                     # Gestion de memoria
│   └── MemoryManager.cs                  # Administra memoria RAM
├── 📁 FileSystem/                        # Sistema de archivos
│   └── FileSystem.cs                     # Organiza archivos y carpetas
├── 📁 Shell/                             # Interfaz de usuario
│   └── Shell.cs                          # Procesa comandos del usuario
├── 📄 Program.cs                         # Programa principal
├── 📄 PrototipoOS.csproj                 # Configuracion del proyecto
├── 📁 bin/                               # Archivos compilados
│   └── Debug/net7.0/
│       ├── PrototipoOS                   # Ejecutable del sistema
│       ├── PrototipoOS.dll              # Libreria compilada
│       └── PrototipoOS.pdb              # Informacion de debug
├── 📁 obj/                               # Archivos temporales
│   └── Debug/net7.0/                     # Archivos de compilacion
└── 📄 README.md                          # Documentacion del proyecto
```

### **Descripcion de Carpetas:**

#### **📁 Carpetas de Codigo Fuente:**
- **Kernel/** - El cerebro del sistema, controla todo
- **ProcessManager/** - Maneja que programas estan corriendo
- **MemoryManager/** - Administra cuanta memoria se usa
- **FileSystem/** - Organiza archivos como un archivero
- **Shell/** - La ventanilla donde el usuario escribe comandos

#### **📁 Carpetas Generadas:**
- **bin/** - Contiene tu programa ya compilado y listo para ejecutar
- **obj/** - Archivos temporales durante la compilacion (se puede borrar)

#### **📄 Archivos Importantes:**
- **Program.cs** - El archivo principal que inicia todo
- **PrototipoOS.csproj** - Configuracion del proyecto (como el plano de una casa)

---

## 🎯 Caracteristicas Especiales

### **1. Comentarios Linea por Linea**
```csharp
using System; // Importa funciones basicas de C#
private bool sistemaEncendido = false; // Variable que guarda si el sistema esta encendido
Console.WriteLine("Hola"); // Muestra mensaje en pantalla
```

### **2. Arquitectura Modular**
- Cada componente tiene su propia carpeta
- Facil de entender y modificar
- Se puede agregar nuevos componentes facilmente

### **3. Simulacion Realista**
- Manejo de memoria como sistemas reales
- Gestion de procesos con IDs unicos
- Sistema de archivos virtual funcional

### **4. Interfaz Interactiva**
- Shell funcional con 9 comandos
- Respuestas inmediatas del sistema
- Mensajes claros y faciles de entender

---

## 🚀 Posibles Mejoras Futuras

### **Funcionalidades Adicionales:**
- [ ] Comando `cp` para copiar archivos
- [ ] Comando `mv` para mover archivos  
- [ ] Sistema de permisos de usuario
- [ ] Multiples usuarios simultaneos
- [ ] Persistencia de datos entre ejecuciones
- [ ] Interfaz grafica simple
- [ ] Red y comunicacion entre sistemas
- [ ] Programacion de tareas automaticas

### **Mejoras Tecnicas:**
- [ ] Uso de hilos reales para procesos
- [ ] Base de datos para almacenamiento
- [ ] Sistema de logs detallado
- [ ] Tests automatizados
- [ ] Documentacion de API

---

## 👨‍💻 Para Desarrolladores

### **Como Extender el Sistema:**

#### **Agregar un Nuevo Comando:**
1. Abrir `Shell/Shell.cs`
2. Agregar nuevo case en el switch:
```csharp
case "micomando":
    // Tu logica aqui
    Console.WriteLine("Comando ejecutado!");
    break;
```
3. Agregar descripcion en `MostrarAyuda()`

#### **Agregar un Nuevo Servicio:**
1. Crear nueva carpeta: `MiServicio/`
2. Crear archivo: `MiServicio.cs`
3. Conectarlo en `Shell.cs`
4. Usarlo en los comandos

### **Buenas Practicas del Proyecto:**
- ✅ Un archivo por clase
- ✅ Nombres descriptivos en español
- ✅ Comentarios en cada linea importante
- ✅ Funciones pequeñas y claras
- ✅ Manejo basico de errores

---

## 📚 Recursos de Aprendizaje

### **Conceptos que Puedes Aprender:**
1. **Programacion Orientada a Objetos** - Clases, objetos, encapsulacion
2. **Arquitectura de Software** - Separacion por capas, modularidad
3. **Sistemas Operativos** - Gestion de memoria, procesos, archivos
4. **Algoritmos** - Busqueda, organizacion, gestion de recursos
5. **Interfaz de Usuario** - Procesamiento de comandos, interaccion

### **Preguntas para Reflexionar:**
- ¿Como mejorarias la gestion de memoria?
- ¿Que otros comandos seria util agregar?
- ¿Como harias que persistan los archivos?
- ¿Como implementarias usuarios y permisos?
- ¿Que pasa si se llena la memoria?

---

## 🤝 Contribuir

### **Como Contribuir:**
1. Hacer fork del proyecto
2. Crear una rama para tu funcionalidad
3. Agregar comentarios linea por linea
4. Probar que todo funciona
5. Hacer pull request

### **Tipos de Contribuciones Bienvenidas:**
- 🐛 Reportar bugs
- ✨ Nuevas funcionalidades
- 📝 Mejorar documentacion
- 🎨 Mejorar interfaz
- 🧪 Agregar tests

---

## ✨ Creditos

**Desarrollado con fines educativos**
- Lenguaje: C# (.NET 7.0)
- Comentarios: Linea por linea para facil comprension
- Arquitectura: Por capas modulares
- Tiempo de desarrollo: ~1 hora
- Nivel: Principiante/Intermedio

**¡Perfecto para aprender como funcionan los sistemas operativos!** 🎓
