# NauTilus Optimizer

**Optimizador de equipos para talleres** — una aplicación ligera para acelerar y aligerar ordenadores antiguos, **reparar el sistema** y **comprobar la compatibilidad con Windows 11**. Compatible con **Windows 10 y Windows 11**.

Desarrollado por **[NauTilus Motion](https://nautilusmotion.com)** · Código abierto · Licencia MIT

![Captura de NauTilus Optimizer](docs/screenshot.png)

---

## ¿Qué hace?

La app tiene dos apartados, accesibles desde las pestañas superiores:

### 1. Optimización

Aplica, con un solo clic, un conjunto de optimizaciones seguras y bien conocidas pensadas para equipos modestos de taller:

| Categoría | Optimizaciones |
|-----------|----------------|
| **Energía** | Plan de alto rendimiento, sin reposo durante el trabajo, suspensión USB selectiva desactivada, hibernación desactivada (libera disco) |
| **Apariencia y animaciones** | Efectos visuales ajustados al máximo rendimiento, menús instantáneos, sin transparencias |
| **Servicios en segundo plano** | Telemetría/diagnósticos desactivados, servicios innecesarios (Fax, mapas, Xbox, registro remoto…), SysMain/Superfetch e indexado de búsqueda opcionales |
| **Privacidad y apps** | Apps en segundo plano, sugerencias/anuncios, Game Bar y Cortana desactivados |
| **Rendimiento del sistema** | Prioridad de CPU a la app activa y apagado más rápido |
| **Limpieza** | Borrado de archivos temporales y caché de Windows Update |
| **Reparación del sistema** | `DISM /RestoreHealth` (repara la imagen de Windows) y `SFC /scannow` (repara los archivos del sistema) |

Cada optimización es un **interruptor independiente**: actívalas o desactívalas según el equipo. Atajos rápidos: **Recomendado**, **Seleccionar todo** y **Ninguno**.

> Las tareas de reparación (DISM y SFC) vienen **desactivadas por defecto** porque pueden tardar entre 5 y 30 minutos. Actívalas cuando un equipo dé errores o se comporte de forma inestable.

### 2. Compatibilidad con Windows 11

Un comprobador integrado que analiza si el equipo cumple los **requisitos mínimos oficiales** de Windows 11 y muestra, punto por punto, qué cumple y qué no:

- Memoria RAM (≥ 4 GB)
- Disco del sistema (≥ 64 GB)
- Chip **TPM 2.0**
- **UEFI con Secure Boot**
- Procesador de 64 bits, 2+ núcleos y 1+ GHz

> La comprobación de TPM y Secure Boot necesita permisos de administrador (que la app ya solicita). La generación exacta del procesador no se verifica, ya que Microsoft mantiene una lista propia de modelos compatibles.

![Comprobador de Windows 11](docs/screenshot-win11.png)

## Seguridad y reversibilidad

- Antes de aplicar nada, la app puede **crear un punto de restauración del sistema** (activado por defecto). Si algo no te convence, puedes volver atrás desde *Protección del sistema* de Windows.
- No toca servicios críticos: **impresoras, audio, red y Plug and Play se mantienen intactos**.
- Todas las acciones quedan registradas en el panel **Registro** durante la ejecución.

> Se recomienda **reiniciar** el equipo al terminar para que se apliquen todos los cambios.

## Requisitos

- Windows 10 o Windows 11 (también funciona en 7/8.1).
- .NET Framework 4.x — **ya viene incluido en Windows 10 y 11**, no hay que instalar nada.
- Permisos de administrador (la app los solicita automáticamente mediante UAC).

## Instalación y uso

1. Copia `NautilusOptimizer.exe` al equipo (no necesita instalación).
2. Haz doble clic. Acepta el aviso de control de cuentas de usuario (UAC).
3. Revisa las optimizaciones, deja activado *Crear punto de restauración* y pulsa **Optimizar ahora**.
4. Reinicia el equipo cuando termine.

El ejecutable es un único archivo de ~58 KB, sin dependencias externas.

## Compilar desde el código fuente

No necesitas Visual Studio ni el SDK de .NET: se usa el compilador de C# (`csc.exe`) que ya incluye Windows.

```powershell
powershell -ExecutionPolicy Bypass -File build.ps1
```

El ejecutable se genera en `dist\NautilusOptimizer.exe`.

## Estructura del proyecto

```
NautilusOptimizer/
├─ src/
│  ├─ Program.cs        Punto de entrada y modo captura
│  ├─ MainWindow.cs     Interfaz (WPF construida en código)
│  ├─ Engine.cs         Catálogo de optimizaciones y motor
│  ├─ ToggleSwitch.cs   Interruptor personalizado de marca
│  └─ Theme.cs          Paleta y estilos (estética NauTilus Motion)
├─ build/
│  └─ app.manifest      Manifiesto UAC + compatibilidad Win10/11 + DPI
├─ build.ps1            Script de compilación (sin SDK)
├─ docs/screenshot.png  Captura de la interfaz
├─ LICENSE              Licencia MIT
└─ README.md
```

## Tecnología

- **C# + WPF** sobre .NET Framework 4.x (preinstalado en Windows).
- Interfaz construida íntegramente en código, sin XAML, para un ejecutable mínimo y autónomo.
- Sin telemetría, sin conexiones a internet, sin librerías de terceros.

## Licencia

Distribuido bajo licencia **MIT**. Eres libre de usar, modificar y redistribuir el software citando la autoría. Consulta el archivo [LICENSE](LICENSE).

---

<p align="center">Hecho con cariño por <strong>NauTilus Motion</strong> · <a href="https://nautilusmotion.com">nautilusmotion.com</a></p>
