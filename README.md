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
| **Servicios en segundo plano** | Telemetría/diagnósticos, servicios innecesarios (Fax, mapas, Xbox, registro remoto, geolocalización…), SysMain/Superfetch e indexado de búsqueda |
| **Tareas programadas** | Desactiva tareas de fondo de compatibilidad, CEIP, diagnóstico de disco, mapas y comentarios que consumen CPU y disco |
| **Privacidad y apps** | Apps en segundo plano, sugerencias/anuncios, ID de publicidad, **Windows Copilot**, Game Bar, Cortana, descargas P2P (Delivery Optimization) y OneDrive (opcional) |
| **Rendimiento del sistema** | Prioridad de CPU a la app activa, apagado más rápido, optimizaciones NTFS (último acceso y nombres 8.3) y eliminación del retardo de inicio |
| **Limpieza** | Borrado de temporales y caché de Windows Update, y liberación del almacenamiento reservado (opcional) |
| **Reparación del sistema** | `DISM /RestoreHealth` (repara la imagen de Windows) y `SFC /scannow` (repara los archivos del sistema) |

Cada optimización es un **interruptor independiente**: actívalas o desactívalas según el equipo. Atajos rápidos: **Recomendado**, **Seleccionar todo** y **Ninguno**.

> Las tareas de reparación (DISM y SFC) y las opciones marcadas como *(opcional)* vienen **desactivadas por defecto**, ya que pueden tardar varios minutos o no ser deseables en todos los equipos.

#### Reversible: botón "Restaurar valores de Windows"

Casi todas las optimizaciones se pueden **deshacer**. Marca las opciones que quieras revertir y pulsa **Restaurar valores de Windows**: la app las devuelve a su estado original de Windows (reactiva servicios, animaciones, etc.). Las tareas de limpieza y reparación no son reversibles (así se indica en cada una).

### 2. Compatibilidad con Windows 11

Un comprobador integrado que analiza si el equipo cumple los **requisitos mínimos oficiales** de Windows 11 y muestra, punto por punto, qué cumple y qué no:

- Memoria RAM (≥ 4 GB)
- Disco del sistema (≥ 64 GB)
- Chip **TPM 2.0**
- **UEFI con Secure Boot**
- **Procesador compatible**: 64 bits, 2+ núcleos, 1+ GHz **y generación adecuada** — Intel Core 8.ª generación o superior, AMD Ryzen 2000 o superior. (Un Intel de 2.ª/3.ª generación, aunque tenga 4 núcleos, se marca correctamente como **no compatible**.)

> La comprobación de TPM y Secure Boot necesita permisos de administrador (que la app ya solicita). La verificación del procesador es una estimación por generación; Microsoft mantiene además una lista propia de modelos, por lo que casos límite pueden requerir confirmación manual.

![Comprobador de Windows 11](docs/screenshot-win11.png)

## Seguridad y reversibilidad

- **Restaurar valores de Windows**: la mayoría de cambios se pueden deshacer desde la propia app (ver arriba).
- Junto al botón de optimizar hay una opción para **crear un punto de restauración del sistema** antes de aplicar cambios. Viene **desactivada por defecto**; actívala si quieres una red de seguridad adicional desde *Protección del sistema* de Windows.
- No toca servicios críticos: **impresoras, audio, red y Plug and Play se mantienen intactos**.
- Todas las acciones quedan registradas en el panel **Registro** durante la ejecución.

> **Reinicia el equipo al terminar.** Si no reinicias, es posible que no se apliquen todos los cambios.

## Requisitos

- Windows 10 o Windows 11 (también funciona en 7/8.1).
- .NET Framework 4.x — **ya viene incluido en Windows 10 y 11**, no hay que instalar nada.
- Permisos de administrador (la app los solicita automáticamente mediante UAC).

## Instalación y uso

1. Copia `NautilusOptimizer.exe` al equipo (no necesita instalación).
2. Haz doble clic. Acepta el aviso de control de cuentas de usuario (UAC).
3. Revisa las optimizaciones (opcionalmente activa *Crear punto de restauración*) y pulsa **Optimizar ahora**.
4. **Reinicia el equipo** cuando termine para que se apliquen todos los cambios.

El ejecutable es un único archivo de ~74 KB, sin dependencias externas.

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
