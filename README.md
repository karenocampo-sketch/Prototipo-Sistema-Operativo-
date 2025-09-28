# 🖥️ Prototipo Sistema Operativo

> Sistema operativo educacional en C# con comentarios linea por linea

**✨ ESPECIAL: Cada linea de codigo tiene comentarios explicando que hace**

---

## 📋 Que es este Proyecto

Un sistema operativo super simple que simula como funciona Windows, Mac o Linux por dentro. Perfecto para aprender programacion y sistemas operativos.

### 🎯 Lo que Puedes Aprender
- Como funciona la memoria de una computadora
- Como se manejan los programas que corren
- Como se organizan archivos y carpetas
- Como crear una interfaz de comandos
- Como organizar codigo por capas

---

## 💻 Tecnologias Usadas

**Lenguaje:** C# (.NET 7.0)

**Librerias (solo 2):**
```csharp
using System;                     // Para funciones basicas
using System.Collections.Generic; // Para listas y arrays
```

**Herramientas:**
- Visual Studio Code
- Terminal/Consola
- .NET SDK

---

## 🏗️ Componentes del Sistema

| Componente | Que Hace | Como un... |
|------------|----------|------------|
| **Kernel** | Controla todo | Director de empresa |
| **ProcessManager** | Maneja programas | Supervisor de empleados |
| **MemoryManager** | Controla memoria | Administrador de hotel |
| **FileSystem** | Organiza archivos | Archivero gigante |
| **Shell** | Interfaz de comandos | Ventanilla de banco |

---

## 🗺️ Diagrama del Sistema

```
        👤 USUARIO
           │
           ▼
    🖥️ SHELL (Comandos)
           │
           ▼  
     🧠 KERNEL (Cerebro)
       ╱   │   │   ╲
      ▼    ▼   ▼    ▼
   ⚙️PROC 💾MEM 📁FILE 🔧OTHER
```

**Como Funciona:**
1. Usuario escribe comando
2. Shell lo recibe
3. Kernel coordina los componentes
4. Se ejecuta la accion
5. Usuario ve el resultado

## Como usar

### Para compilar:
```
dotnet build
```

### Para ejecutar:
```
dotnet run
```

## Comandos disponibles

- `ayuda` - Muestra todos los comandos
- `info` - Informacion del sistema
- `memoria` - Ve cuanta memoria se usa
- `programas` - Ve que programas estan corriendo
- `archivos` - Ve archivos y carpetas
- `ejecutar [nombre]` - Ejecuta un programa
- `crear [nombre]` - Crea un archivo
- `carpeta [nombre]` - Crea una carpeta
- `apagar` - Apaga el sistema

## Librerias usadas

Solo usamos las librerias basicas de C#:
- `System` - Para funciones basicas
- `System.Collections.Generic` - Para listas y arrays

## Estructura del proyecto

```
PrototipoOS/
├── Kernel/
│   └── Kernel.cs           # Controla todo el sistema
├── ProcessManager/
│   └── ProcessManager.cs   # Maneja programas
├── MemoryManager/
│   └── MemoryManager.cs    # Controla memoria
├── FileSystem/
│   └── FileSystem.cs       # Organiza archivos
├── Shell/
│   └── Shell.cs            # Interfaz de comandos
└── Program.cs              # Programa principal
```

## Como funciona

1. Se enciende el sistema
2. Se cargan todos los componentes
3. El usuario puede escribir comandos
4. El sistema procesa los comandos
5. El usuario puede apagar el sistema

---

## 🛠️ Como se Construyo (Paso a Paso)

### **1. Crear Proyecto (2 min)**
```bash
dotnet new console -n PrototipoOS
mkdir Kernel ProcessManager MemoryManager FileSystem Shell
```

### **2. Desarrollar Componentes (30 min)**
- **Kernel.cs** (5 min) - Encender/apagar sistema
- **MemoryManager.cs** (8 min) - Reservar/liberar memoria 
- **ProcessManager.cs** (8 min) - Iniciar/parar programas
- **FileSystem.cs** (7 min) - Crear/organizar archivos
- **Shell.cs** (15 min) - Interfaz de 9 comandos
- **Program.cs** (2 min) - Iniciar todo el sistema

### **3. Documentar (10 min)**
- Comentarios linea por linea
- README con explicaciones
- Diagramas y ejemplos

**Tiempo Total: ~45 minutos**

---

## 📦 Ubicacion del Proyecto

**Ruta completa en tu Mac:**
```
/Users/karenocampo/Prototipo-Sistema-Operativo/PrototipoOS
```

**Abrir en Visual Studio Code:**
```bash
code /Users/karenocampo/Prototipo-Sistema-Operativo/PrototipoOS
```

---

## 📊 Ejemplo de Uso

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

PrototipoOS > memoria
--- ESTADO DE LA MEMORIA ---
Memoria total: 1024 MB
Memoria usada: 64 MB (6.3%)
Memoria libre: 960 MB

PrototipoOS > apagar
=== APAGANDO SISTEMA ===
Cerrando todos los programas...
Sistema apagado correctamente
```

---

## 🎆 Caracteristicas Especiales

✅ **Comentarios en cada linea** - Facil de entender
✅ **Arquitectura modular** - Cada cosa en su lugar
✅ **Solo 2 librerias** - Super simple
✅ **9 comandos funcionales** - Sistema completo
✅ **Simulacion realista** - Como un OS real
✅ **Codigo educacional** - Perfecto para aprender

---

**🔍 Ver documentacion completa:** `README-COMPLETO.md`

Es un proyecto simple pero muestra como funcionan las partes basicas de un sistema operativo real.
