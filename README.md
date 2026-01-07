# 🗂️ Neatarea

<p align="center">
  <img src="logo.jpeg" alt="Neatarea Logo" width="128" height="128">
</p>

<p align="center">
  <strong>Organizador de escritorio con vallas</strong>
</p>

<p align="center">
  <a href="https://mellow-sprite-8626bb.netlify.app">🌐 Sitio Web</a> •
  <a href="https://github.com/Axel-the/Neatarea/releases">📦 Descargar</a> •
  <a href="#-demo">🎬 Demo</a>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/version-1.0.0-blue.svg" alt="Version">
  <img src="https://img.shields.io/badge/platform-Windows-0078D6.svg" alt="Platform">
  <img src="https://img.shields.io/badge/.NET-8.0-512BD4.svg" alt=".NET">
  <img src="https://img.shields.io/badge/license-MIT-green.svg" alt="License">
</p>

---

## 📖 ¿Qué es Neatarea?

**Neatarea** es una aplicación para Windows que muestra el contenido de carpetas en ventanas flotantes llamadas "vallas". Cada valla se vincula a una carpeta y muestra sus archivos y subcarpetas con iconos.

---

## ✨ Funcionalidades

### 📁 Vallas de Carpetas
- Cada valla muestra el contenido de una carpeta específica
- Muestra archivos y subcarpetas con sus iconos de Windows
- Puedes crear múltiples vallas

### 🎬 Animación de Persiana
- Las vallas se colapsan mostrando solo la barra de título
- Al pasar el mouse se expanden mostrando el contenido
- Dos modos de expansión:
  - **Down**: Crece hacia abajo
  - **Up**: Crece hacia arriba (la ventana sube)

### 🗂️ Navegación
- Clic en una carpeta para entrar en ella
- Botón ← para volver a la carpeta anterior
- Clic en un archivo para abrirlo

### ⚙️ Personalización
- Cambiar la opacidad del fondo
- Cambiar el color del título
- Ocultar/mostrar el título cuando está colapsada
- Elegir dirección de expansión (Up/Down)

### 🖱️ Interacción
- Arrastrar la barra de título para mover la valla
- Redimensionar desde la esquina inferior derecha
- Arrastrar archivos desde el explorador hacia la valla

### 📌 Bandeja del Sistema
- Ícono en el área de notificaciones
- Crear nuevas vallas desde el menú
- Bloquear/desbloquear vallas
- Salir de la aplicación

---

## 🎬 Demo

<p align="center">
  <video src="tuto.mp4" width="600" controls>
    Tu navegador no soporta el elemento de video.
  </video>
</p>

> 💡 Si el video no carga, puedes [descargarlo aquí](tuto.mp4).

---

## 🚀 Instalación

### Opción 1: Ejecutable
1. Descarga `Neatarea.exe` desde [Releases](../../releases)
2. Ejecuta el archivo
3. El ícono aparecerá en la bandeja del sistema

### Opción 2: Compilar
```bash
git clone https://github.com/Axel-the/Neatarea.git
cd Neatarea

dotnet publish LiteFences.csproj -c Release

# El ejecutable estará en:
# bin/Release/net8.0-windows/win-x64/publish/Neatarea.exe
```

---

## 📋 Requisitos

| Requisito | Detalle |
|-----------|---------|
| **Sistema** | Windows 10/11 (64-bit) |
| **RAM** | 2 GB |
| **Disco** | 100 MB |

El ejecutable incluye el runtime de .NET, no necesitas instalarlo por separado.

---

## 🎮 Uso

### Crear valla
- Clic derecho en el ícono de la bandeja → "Nueva Valla"

### Personalizar
- Clic derecho sobre la valla → "Personalizar"

### Navegar
- Clic en carpeta = entrar
- Clic en ← = volver
- Clic en archivo = abrir

### Cerrar valla
- Pasar el mouse sobre la barra → Clic en ×

---

## 📁 Datos

La configuración se guarda en:
```
%LOCALAPPDATA%\Neatarea\fences.json
```

---

## 🛠️ Desarrollo

### Tecnologías
- C# / WPF
- .NET 8.0
- Windows Shell API para iconos

### Estructura
```
├── App.xaml              # Entrada
├── MainWindow.xaml       # Ventana de valla
├── FenceSettingsWindow   # Personalización
├── SettingsWindow        # Administrador
├── Models/               # Modelos de datos
└── Services/             # Configuración e iconos
```

---

## 📄 Licencia

MIT - Ver [LICENSE](LICENSE)

---

<p align="center">
  Neatarea v1.0.0
</p>
