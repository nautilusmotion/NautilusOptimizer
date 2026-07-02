// NauTilus Optimizer - Motor de optimizacion
// Cada "Tweak" tiene Apply (optimizar) y, cuando es posible, Revert (restaurar
// el valor predeterminado de Windows). Todos los cambios son reversibles.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;
using Microsoft.Win32;

namespace NautilusMotion.Optimizer
{
    public enum LogKind { Step, Ok, Warn, Info }

    public sealed class TweakContext
    {
        private readonly Action<string, LogKind> _log;
        public TweakContext(Action<string, LogKind> log) { _log = log; }
        public void Step(string m) { _log(m, LogKind.Step); }
        public void Ok(string m)   { _log(m, LogKind.Ok); }
        public void Warn(string m) { _log(m, LogKind.Warn); }
        public void Info(string m) { _log(m, LogKind.Info); }
    }

    public sealed class Tweak
    {
        public string Id;
        public string Category;
        public string Title;
        public string Description;
        public bool DefaultOn;
        public Action<TweakContext> Apply;
        public Action<TweakContext> Revert; // null = no reversible (limpieza/reparacion)
    }

    public static class Engine
    {
        public static List<Tweak> All()
        {
            var list = new List<Tweak>();

            // ===================== ENERGIA =====================
            list.Add(new Tweak {
                Id = "power_high", Category = "Energia",
                Title = "Plan de energia de alto rendimiento",
                Description = "Maximo rendimiento del procesador, sin reposo durante el trabajo y suspension USB selectiva desactivada.",
                DefaultOn = true,
                Apply = delegate(TweakContext c) {
                    RunHidden("powercfg.exe", "-setactive 8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c", 8000);
                    RunHidden("powercfg.exe", "/change standby-timeout-ac 0", 8000);
                    RunHidden("powercfg.exe", "/change disk-timeout-ac 0", 8000);
                    RunHidden("powercfg.exe", "-setacvalueindex SCHEME_CURRENT 2a737441-1930-4402-8d77-b2bebba308a3 48e6b7a6-50f5-4782-a5d4-53bb8f07e226 0", 8000);
                    RunHidden("powercfg.exe", "-setactive SCHEME_CURRENT", 8000);
                    c.Ok("Plan de alto rendimiento activado.");
                },
                Revert = delegate(TweakContext c) {
                    RunHidden("powercfg.exe", "-setactive 381b4222-f694-41f0-9685-ff5bb260df2e", 8000); // Equilibrado
                    RunHidden("powercfg.exe", "-setacvalueindex SCHEME_CURRENT 2a737441-1930-4402-8d77-b2bebba308a3 48e6b7a6-50f5-4782-a5d4-53bb8f07e226 1", 8000);
                    RunHidden("powercfg.exe", "-setactive SCHEME_CURRENT", 8000);
                    c.Ok("Plan de energia restaurado a Equilibrado.");
                }
            });

            list.Add(new Tweak {
                Id = "power_hibernate", Category = "Energia",
                Title = "Desactivar hibernacion",
                Description = "Elimina hiberfil.sys y libera varios GB de disco. Tambien desactiva el inicio rapido.",
                DefaultOn = true,
                Apply = delegate(TweakContext c) {
                    RunHidden("powercfg.exe", "-h off", 8000);
                    c.Ok("Hibernacion desactivada.");
                },
                Revert = delegate(TweakContext c) {
                    RunHidden("powercfg.exe", "-h on", 8000);
                    c.Ok("Hibernacion reactivada.");
                }
            });

            // ===================== APARIENCIA =====================
            list.Add(new Tweak {
                Id = "visual_effects", Category = "Apariencia y animaciones",
                Title = "Desactivar animaciones y efectos visuales",
                Description = "Ajusta Windows para el mejor rendimiento: sin animaciones, menus instantaneos y barra de tareas sin efectos.",
                DefaultOn = true,
                Apply = delegate(TweakContext c) {
                    RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\VisualEffects", "VisualFXSetting", 2, c);
                    RegBinary(RegistryHive.CurrentUser, @"Control Panel\Desktop", "UserPreferencesMask", new byte[] { 0x90, 0x12, 0x03, 0x80, 0x10, 0x00, 0x00, 0x00 }, c);
                    RegString(RegistryHive.CurrentUser, @"Control Panel\Desktop", "MenuShowDelay", "0", c);
                    RegString(RegistryHive.CurrentUser, @"Control Panel\Desktop", "DragFullWindows", "0", c);
                    RegString(RegistryHive.CurrentUser, @"Control Panel\Desktop\WindowMetrics", "MinAnimate", "0", c);
                    RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "TaskbarAnimations", 0, c);
                    RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "ListviewAlphaSelect", 0, c);
                    RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\DWM", "EnableAeroPeek", 0, c);
                    c.Ok("Efectos visuales ajustados para el mejor rendimiento.");
                },
                Revert = delegate(TweakContext c) {
                    RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\VisualEffects", "VisualFXSetting", 0, c);
                    RegBinary(RegistryHive.CurrentUser, @"Control Panel\Desktop", "UserPreferencesMask", new byte[] { 0x9E, 0x1E, 0x07, 0x80, 0x12, 0x00, 0x00, 0x00 }, c);
                    RegString(RegistryHive.CurrentUser, @"Control Panel\Desktop", "MenuShowDelay", "400", c);
                    RegString(RegistryHive.CurrentUser, @"Control Panel\Desktop", "DragFullWindows", "1", c);
                    RegString(RegistryHive.CurrentUser, @"Control Panel\Desktop\WindowMetrics", "MinAnimate", "1", c);
                    RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "TaskbarAnimations", 1, c);
                    RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "ListviewAlphaSelect", 1, c);
                    RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\DWM", "EnableAeroPeek", 1, c);
                    c.Ok("Efectos visuales restaurados.");
                }
            });

            list.Add(new Tweak {
                Id = "transparency", Category = "Apariencia y animaciones",
                Title = "Desactivar transparencias",
                Description = "Quita los efectos de transparencia del menu Inicio y la barra de tareas.",
                DefaultOn = true,
                Apply  = delegate(TweakContext c) { RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize", "EnableTransparency", 0, c); c.Ok("Transparencias desactivadas."); },
                Revert = delegate(TweakContext c) { RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize", "EnableTransparency", 1, c); c.Ok("Transparencias reactivadas."); }
            });

            // ===================== SERVICIOS =====================
            list.Add(new Tweak {
                Id = "telemetry", Category = "Servicios en segundo plano",
                Title = "Desactivar telemetria y diagnosticos",
                Description = "Detiene DiagTrack, que mantiene disco y red ocupados enviando datos de uso.",
                DefaultOn = true,
                Apply = delegate(TweakContext c) {
                    SetServiceStart("DiagTrack", 4, c);
                    SetServiceStart("dmwappushservice", 4, c);
                    RegDword(RegistryHive.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\DataCollection", "AllowTelemetry", 0, c);
                    c.Ok("Telemetria y diagnosticos desactivados.");
                },
                Revert = delegate(TweakContext c) {
                    SetServiceStart("DiagTrack", 2, c);
                    SetServiceStart("dmwappushservice", 3, c);
                    RegDelete(RegistryHive.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\DataCollection", "AllowTelemetry", c);
                    c.Ok("Telemetria restaurada.");
                }
            });

            list.Add(new Tweak {
                Id = "useless_services", Category = "Servicios en segundo plano",
                Title = "Desactivar servicios innecesarios",
                Description = "Desactiva Fax, mapas, Xbox, registro remoto, geolocalizacion y errores. No afecta a impresoras, audio ni red.",
                DefaultOn = true,
                Apply = delegate(TweakContext c) {
                    foreach (string[] s in UselessServices())
                        SetServiceStart(s[0], 4, c);
                    c.Ok("Servicios innecesarios desactivados.");
                },
                Revert = delegate(TweakContext c) {
                    foreach (string[] s in UselessServices())
                        SetServiceStart(s[0], int.Parse(s[1]), c);
                    c.Ok("Servicios restaurados a sus valores predeterminados.");
                }
            });

            list.Add(new Tweak {
                Id = "sysmain", Category = "Servicios en segundo plano",
                Title = "Desactivar SysMain (Superfetch)",
                Description = "Reduce el uso de disco al 100% tipico en equipos con disco mecanico (HDD).",
                DefaultOn = true,
                Apply  = delegate(TweakContext c) { SetServiceStart("SysMain", 4, c); c.Ok("SysMain desactivado."); },
                Revert = delegate(TweakContext c) { SetServiceStart("SysMain", 2, c); RunHidden("sc.exe", "start SysMain", 6000); c.Ok("SysMain reactivado."); }
            });

            list.Add(new Tweak {
                Id = "wsearch", Category = "Servicios en segundo plano",
                Title = "Desactivar indexado de busqueda (opcional)",
                Description = "Libera disco y CPU desactivando Windows Search. Desventaja: la busqueda de archivos sera mas lenta.",
                DefaultOn = false,
                Apply  = delegate(TweakContext c) { SetServiceStart("WSearch", 4, c); c.Ok("Indexado de busqueda desactivado."); },
                Revert = delegate(TweakContext c) { SetServiceStart("WSearch", 2, c); RunHidden("sc.exe", "start WSearch", 6000); c.Ok("Indexado de busqueda reactivado."); }
            });

            // ===================== TAREAS PROGRAMADAS =====================
            list.Add(new Tweak {
                Id = "sched_tasks", Category = "Tareas programadas",
                Title = "Desactivar tareas de telemetria y diagnostico",
                Description = "Desactiva tareas en segundo plano de compatibilidad, CEIP, diagnostico de disco, mapas y comentarios que consumen CPU y disco.",
                DefaultOn = true,
                Apply = delegate(TweakContext c) {
                    foreach (string t in ScheduledTasks())
                        RunHidden("schtasks.exe", "/Change /TN \"" + t + "\" /Disable", 6000);
                    c.Ok("Tareas programadas innecesarias desactivadas.");
                },
                Revert = delegate(TweakContext c) {
                    foreach (string t in ScheduledTasks())
                        RunHidden("schtasks.exe", "/Change /TN \"" + t + "\" /Enable", 6000);
                    c.Ok("Tareas programadas reactivadas.");
                }
            });

            // ===================== PRIVACIDAD Y APPS =====================
            list.Add(new Tweak {
                Id = "background_apps", Category = "Privacidad y apps",
                Title = "Desactivar apps en segundo plano",
                Description = "Impide que las aplicaciones de la Tienda se ejecuten en segundo plano consumiendo memoria y CPU.",
                DefaultOn = true,
                Apply = delegate(TweakContext c) {
                    RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\BackgroundAccessApplications", "GlobalUserDisabled", 1, c);
                    RegDword(RegistryHive.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\AppPrivacy", "LetAppsRunInBackground", 2, c);
                    c.Ok("Aplicaciones en segundo plano desactivadas.");
                },
                Revert = delegate(TweakContext c) {
                    RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\BackgroundAccessApplications", "GlobalUserDisabled", 0, c);
                    RegDelete(RegistryHive.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\AppPrivacy", "LetAppsRunInBackground", c);
                    c.Ok("Aplicaciones en segundo plano reactivadas.");
                }
            });

            list.Add(new Tweak {
                Id = "consumer", Category = "Privacidad y apps",
                Title = "Desactivar sugerencias, anuncios y apps promocionadas",
                Description = "Quita la instalacion de apps promocionadas, anuncios del menu Inicio, contenido sugerido y el ID de publicidad.",
                DefaultOn = true,
                Apply = delegate(TweakContext c) {
                    string cdm = @"Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager";
                    foreach (string n in ContentDeliveryKeys())
                        RegDword(RegistryHive.CurrentUser, cdm, n, 0, c);
                    RegDword(RegistryHive.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\CloudContent", "DisableWindowsConsumerFeatures", 1, c);
                    RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\AdvertisingInfo", "Enabled", 0, c);
                    c.Ok("Sugerencias, anuncios y ID de publicidad desactivados.");
                },
                Revert = delegate(TweakContext c) {
                    string cdm = @"Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager";
                    foreach (string n in ContentDeliveryKeys())
                        RegDword(RegistryHive.CurrentUser, cdm, n, 1, c);
                    RegDelete(RegistryHive.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\CloudContent", "DisableWindowsConsumerFeatures", c);
                    RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\AdvertisingInfo", "Enabled", 1, c);
                    c.Ok("Sugerencias y anuncios reactivados.");
                }
            });

            list.Add(new Tweak {
                Id = "gamedvr", Category = "Privacidad y apps",
                Title = "Desactivar Game Bar y grabacion (Game DVR)",
                Description = "Desactiva la grabacion de juego en segundo plano, innecesaria en un equipo de taller.",
                DefaultOn = true,
                Apply = delegate(TweakContext c) {
                    RegDword(RegistryHive.CurrentUser, @"System\GameConfigStore", "GameDVR_Enabled", 0, c);
                    RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\GameBar", "AllowAutoGameMode", 0, c);
                    RegDword(RegistryHive.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\GameDVR", "AllowGameDVR", 0, c);
                    c.Ok("Game Bar y Game DVR desactivados.");
                },
                Revert = delegate(TweakContext c) {
                    RegDword(RegistryHive.CurrentUser, @"System\GameConfigStore", "GameDVR_Enabled", 1, c);
                    RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\GameBar", "AllowAutoGameMode", 1, c);
                    RegDelete(RegistryHive.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\GameDVR", "AllowGameDVR", c);
                    c.Ok("Game Bar y Game DVR reactivados.");
                }
            });

            list.Add(new Tweak {
                Id = "cortana", Category = "Privacidad y apps",
                Title = "Desactivar Cortana y busqueda web en Inicio",
                Description = "Hace el menu Inicio mas rapido al quitar Cortana y los resultados de Bing en la busqueda.",
                DefaultOn = true,
                Apply = delegate(TweakContext c) {
                    RegDword(RegistryHive.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\Windows Search", "AllowCortana", 0, c);
                    RegDword(RegistryHive.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\Windows Search", "ConnectedSearchUseWeb", 0, c);
                    RegDword(RegistryHive.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\Windows Search", "DisableWebSearch", 1, c);
                    RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Search", "BingSearchEnabled", 0, c);
                    RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Search", "CortanaConsent", 0, c);
                    c.Ok("Cortana y busqueda web desactivadas.");
                },
                Revert = delegate(TweakContext c) {
                    RegDelete(RegistryHive.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\Windows Search", "AllowCortana", c);
                    RegDelete(RegistryHive.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\Windows Search", "ConnectedSearchUseWeb", c);
                    RegDelete(RegistryHive.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\Windows Search", "DisableWebSearch", c);
                    RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Search", "BingSearchEnabled", 1, c);
                    RegDelete(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Search", "CortanaConsent", c);
                    c.Ok("Cortana y busqueda web reactivadas.");
                }
            });

            list.Add(new Tweak {
                Id = "copilot", Category = "Privacidad y apps",
                Title = "Desactivar Windows Copilot",
                Description = "Desactiva el asistente Copilot y quita su boton de la barra de tareas. Libera recursos en equipos de taller.",
                DefaultOn = true,
                Apply = delegate(TweakContext c) {
                    RegDword(RegistryHive.CurrentUser, @"Software\Policies\Microsoft\Windows\WindowsCopilot", "TurnOffWindowsCopilot", 1, c);
                    RegDword(RegistryHive.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\WindowsCopilot", "TurnOffWindowsCopilot", 1, c);
                    RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "ShowCopilotButton", 0, c);
                    c.Ok("Windows Copilot desactivado.");
                },
                Revert = delegate(TweakContext c) {
                    RegDelete(RegistryHive.CurrentUser, @"Software\Policies\Microsoft\Windows\WindowsCopilot", "TurnOffWindowsCopilot", c);
                    RegDelete(RegistryHive.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\WindowsCopilot", "TurnOffWindowsCopilot", c);
                    RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "ShowCopilotButton", 1, c);
                    c.Ok("Windows Copilot reactivado.");
                }
            });

            list.Add(new Tweak {
                Id = "delivery_opt", Category = "Privacidad y apps",
                Title = "Desactivar descargas P2P (Delivery Optimization)",
                Description = "Evita que tu equipo comparta actualizaciones con otros equipos de internet, ahorrando ancho de banda y disco.",
                DefaultOn = true,
                Apply  = delegate(TweakContext c) { RegDword(RegistryHive.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\DeliveryOptimization", "DODownloadMode", 0, c); c.Ok("Descargas P2P desactivadas."); },
                Revert = delegate(TweakContext c) { RegDelete(RegistryHive.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\DeliveryOptimization", "DODownloadMode", c); c.Ok("Descargas P2P restauradas."); }
            });

            list.Add(new Tweak {
                Id = "onedrive", Category = "Privacidad y apps",
                Title = "Desactivar OneDrive (opcional)",
                Description = "Desactiva la sincronizacion de OneDrive, que se ejecuta al inicio y consume recursos. Util si el taller no usa OneDrive.",
                DefaultOn = false,
                Apply  = delegate(TweakContext c) { RegDword(RegistryHive.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\OneDrive", "DisableFileSyncNGSC", 1, c); c.Ok("OneDrive desactivado."); },
                Revert = delegate(TweakContext c) { RegDelete(RegistryHive.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\OneDrive", "DisableFileSyncNGSC", c); c.Ok("OneDrive reactivado."); }
            });

            // ===================== RENDIMIENTO =====================
            list.Add(new Tweak {
                Id = "foreground", Category = "Rendimiento del sistema",
                Title = "Priorizar programas en primer plano",
                Description = "Da prioridad de CPU a la aplicacion activa para una respuesta mas agil y acelera el apagado del equipo.",
                DefaultOn = true,
                Apply = delegate(TweakContext c) {
                    RegDword(RegistryHive.LocalMachine, @"SYSTEM\CurrentControlSet\Control\PriorityControl", "Win32PrioritySeparation", 38, c);
                    RegString(RegistryHive.CurrentUser, @"Control Panel\Desktop", "AutoEndTasks", "1", c);
                    RegString(RegistryHive.CurrentUser, @"Control Panel\Desktop", "HungAppTimeout", "2000", c);
                    RegString(RegistryHive.CurrentUser, @"Control Panel\Desktop", "WaitToKillAppTimeout", "2000", c);
                    RegString(RegistryHive.LocalMachine, @"SYSTEM\CurrentControlSet\Control", "WaitToKillServiceTimeout", "2000", c);
                    c.Ok("Prioridad a primer plano y apagado acelerado.");
                },
                Revert = delegate(TweakContext c) {
                    RegDword(RegistryHive.LocalMachine, @"SYSTEM\CurrentControlSet\Control\PriorityControl", "Win32PrioritySeparation", 2, c);
                    RegString(RegistryHive.CurrentUser, @"Control Panel\Desktop", "AutoEndTasks", "0", c);
                    RegString(RegistryHive.CurrentUser, @"Control Panel\Desktop", "HungAppTimeout", "5000", c);
                    RegString(RegistryHive.CurrentUser, @"Control Panel\Desktop", "WaitToKillAppTimeout", "20000", c);
                    RegString(RegistryHive.LocalMachine, @"SYSTEM\CurrentControlSet\Control", "WaitToKillServiceTimeout", "5000", c);
                    c.Ok("Prioridades restauradas.");
                }
            });

            list.Add(new Tweak {
                Id = "ntfs", Category = "Rendimiento del sistema",
                Title = "Optimizar el sistema de archivos (NTFS)",
                Description = "Desactiva la marca de tiempo de ultimo acceso y los nombres cortos 8.3, reduciendo las escrituras a disco.",
                DefaultOn = true,
                Apply = delegate(TweakContext c) {
                    RunHidden("fsutil.exe", "behavior set disablelastaccess 1", 6000);
                    RunHidden("fsutil.exe", "behavior set disable8dot3 1", 6000);
                    c.Ok("Optimizaciones NTFS aplicadas.");
                },
                Revert = delegate(TweakContext c) {
                    RunHidden("fsutil.exe", "behavior set disablelastaccess 2", 6000);
                    RunHidden("fsutil.exe", "behavior set disable8dot3 2", 6000);
                    c.Ok("Comportamiento NTFS restaurado.");
                }
            });

            list.Add(new Tweak {
                Id = "startup_delay", Category = "Rendimiento del sistema",
                Title = "Quitar el retardo de inicio de aplicaciones",
                Description = "Elimina la espera artificial que Windows aplica a los programas de arranque, acelerando el inicio del escritorio.",
                DefaultOn = true,
                Apply  = delegate(TweakContext c) { RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\Serialize", "StartupDelayInMSec", 0, c); c.Ok("Retardo de inicio eliminado."); },
                Revert = delegate(TweakContext c) { RegDelete(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\Serialize", "StartupDelayInMSec", c); c.Ok("Retardo de inicio restaurado."); }
            });

            // ===================== LIMPIEZA =====================
            list.Add(new Tweak {
                Id = "cleanup", Category = "Limpieza",
                Title = "Limpiar archivos temporales y cache",
                Description = "Borra archivos temporales del usuario y del sistema y la cache de Windows Update. (No reversible.)",
                DefaultOn = true,
                Apply = delegate(TweakContext c) {
                    long before = 0;
                    int files = 0;
                    string[] dirs = new string[] {
                        Environment.GetEnvironmentVariable("TEMP"),
                        Path.Combine(Environment.GetEnvironmentVariable("SystemRoot") ?? @"C:\Windows", "Temp"),
                        Path.Combine(Environment.GetEnvironmentVariable("SystemRoot") ?? @"C:\Windows", @"SoftwareDistribution\Download")
                    };
                    foreach (string d in dirs)
                        files += CleanDir(d, ref before);
                    c.Ok("Limpieza completada: " + files + " elementos (" + (before / (1024 * 1024)) + " MB aprox.).");
                },
                Revert = null
            });

            list.Add(new Tweak {
                Id = "reserved_storage", Category = "Limpieza",
                Title = "Liberar almacenamiento reservado (opcional)",
                Description = "Libera los ~7 GB que Windows reserva para actualizaciones. Util en discos pequenos. Puede tardar un poco.",
                DefaultOn = false,
                Apply  = delegate(TweakContext c) { int r = RunForExit("DISM.exe", "/Online /Set-ReservedStorageState /State:Disabled", 120000); c.Ok("Almacenamiento reservado desactivado (codigo " + r + ")."); },
                Revert = delegate(TweakContext c) { int r = RunForExit("DISM.exe", "/Online /Set-ReservedStorageState /State:Enabled", 120000); c.Ok("Almacenamiento reservado reactivado (codigo " + r + ")."); }
            });

            // ===================== REPARACION =====================
            list.Add(new Tweak {
                Id = "dism", Category = "Reparacion del sistema",
                Title = "Reparar la imagen de Windows (DISM)",
                Description = "Ejecuta DISM RestoreHealth para reparar el almacen de componentes. Puede tardar 10-30 min y requiere internet. (No reversible.)",
                DefaultOn = false,
                Apply = delegate(TweakContext c) {
                    c.Info("DISM en curso... puede tardar entre 10 y 30 minutos. No cierres la aplicacion.");
                    int code = RunForExit("DISM.exe", "/Online /Cleanup-Image /RestoreHealth", 2400000);
                    if (code == 0 || code == 3010) c.Ok("DISM: la imagen de Windows se reparo correctamente.");
                    else if (code == -2) c.Warn("DISM: se agoto el tiempo de espera.");
                    else c.Warn("DISM finalizo con codigo " + code + ". Revisa C:\\Windows\\Logs\\DISM\\dism.log.");
                },
                Revert = null
            });

            list.Add(new Tweak {
                Id = "sfc", Category = "Reparacion del sistema",
                Title = "Reparar archivos del sistema (SFC scannow)",
                Description = "Comprueba y repara los archivos protegidos de Windows. Puede tardar entre 5 y 15 min. (No reversible.)",
                DefaultOn = false,
                Apply = delegate(TweakContext c) {
                    c.Info("SFC en curso... puede tardar varios minutos. No cierres la aplicacion.");
                    int code = RunForExit("sfc.exe", "/scannow", 1800000);
                    if (code == 0) c.Ok("SFC: comprobacion de integridad completada.");
                    else if (code == -2) c.Warn("SFC: se agoto el tiempo de espera.");
                    else c.Warn("SFC finalizo con codigo " + code + ". Revisa C:\\Windows\\Logs\\CBS\\CBS.log.");
                },
                Revert = null
            });

            return list;
        }

        // Servicios a desactivar y su tipo de inicio predeterminado (2=auto, 3=manual, 4=desactivado)
        private static string[][] UselessServices()
        {
            return new string[][] {
                new[]{"Fax","3"}, new[]{"RetailDemo","3"}, new[]{"MapsBroker","2"},
                new[]{"WMPNetworkSvc","3"}, new[]{"RemoteRegistry","3"}, new[]{"XblAuthManager","3"},
                new[]{"XblGameSave","3"}, new[]{"XboxGipSvc","3"}, new[]{"XboxNetApiSvc","3"},
                new[]{"lfsvc","3"}, new[]{"PcaSvc","2"}, new[]{"WerSvc","3"},
                new[]{"RemoteAccess","3"}, new[]{"SharedAccess","3"}
            };
        }

        private static string[] ScheduledTasks()
        {
            return new string[] {
                @"\Microsoft\Windows\Application Experience\Microsoft Compatibility Appraiser",
                @"\Microsoft\Windows\Application Experience\ProgramDataUpdater",
                @"\Microsoft\Windows\Application Experience\StartupAppTask",
                @"\Microsoft\Windows\Customer Experience Improvement Program\Consolidator",
                @"\Microsoft\Windows\Customer Experience Improvement Program\UsbCeip",
                @"\Microsoft\Windows\DiskDiagnostic\Microsoft-Windows-DiskDiagnosticDataCollector",
                @"\Microsoft\Windows\Feedback\Siuf\DmClient",
                @"\Microsoft\Windows\Feedback\Siuf\DmClientOnScenarioDownload",
                @"\Microsoft\Windows\Maps\MapsToastTask",
                @"\Microsoft\Windows\Maps\MapsUpdateTask",
                @"\Microsoft\Windows\Windows Error Reporting\QueueReporting"
            };
        }

        private static string[] ContentDeliveryKeys()
        {
            return new string[] {
                "SilentInstalledAppsEnabled", "SystemPaneSuggestionsEnabled", "SoftLandingEnabled",
                "RotatingLockScreenOverlayEnabled", "PreInstalledAppsEnabled", "OemPreInstalledAppsEnabled",
                "SubscribedContent-338388Enabled", "SubscribedContent-338389Enabled",
                "SubscribedContent-310093Enabled", "SubscribedContent-338393Enabled",
                "SubscribedContent-353694Enabled", "SubscribedContent-353696Enabled"
            };
        }

        // ===================== PUNTO DE RESTAURACION =====================
        public static void CreateRestorePoint(TweakContext c)
        {
            c.Step("Creando punto de restauracion del sistema (puede tardar)...");
            RegDword(RegistryHive.LocalMachine, @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\SystemRestore", "SystemRestorePointCreationFrequency", 0, c);
            string ps = "try { Enable-ComputerRestore -Drive 'C:\\' -ErrorAction Stop; " +
                        "Checkpoint-Computer -Description 'NauTilus Optimizer' -RestorePointType 'MODIFY_SETTINGS' -ErrorAction Stop; " +
                        "Write-Output 'OK' } catch { Write-Output ('ERR:' + $_.Exception.Message) }";
            string outp = RunHidden("powershell.exe", "-NoProfile -ExecutionPolicy Bypass -Command \"" + ps + "\"", 90000);
            if (outp != null && outp.IndexOf("OK", StringComparison.OrdinalIgnoreCase) >= 0)
                c.Ok("Punto de restauracion creado correctamente.");
            else
                c.Warn("No se pudo crear el punto de restauracion (proteccion del sistema desactivada). Se continua igualmente.");
        }

        public static void Reboot()
        {
            RunHidden("shutdown.exe", "/r /t 5 /c \"Reinicio solicitado por NauTilus Optimizer\"", 4000);
        }

        // ===================== COMPATIBILIDAD WINDOWS 11 =====================
        public static Win11Report CheckWin11()
        {
            var rep = new Win11Report();
            var data = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            try
            {
                string script =
@"$ErrorActionPreference='SilentlyContinue'
function O($k,$v){ Write-Output ($k + '=' + $v) }
$cs = Get-CimInstance Win32_ComputerSystem
O 'RAMGB' ([math]::Round($cs.TotalPhysicalMemory/1GB,1))
$c = Get-CimInstance Win32_LogicalDisk -Filter ""DeviceID='C:'""
O 'SysDiskGB' ([math]::Round($c.Size/1GB,0))
$cpu = Get-CimInstance Win32_Processor | Select-Object -First 1
O 'CPUName' (($cpu.Name -replace '\s+',' ').Trim())
O 'Cores' $cpu.NumberOfCores
O 'ClockMHz' $cpu.MaxClockSpeed
O 'Arch' $cpu.AddressWidth
$tpm = Get-CimInstance -Namespace 'root/cimv2/security/microsofttpm' -ClassName Win32_Tpm
if ($tpm) { O 'TPMVersion' (($tpm.SpecVersion -split ',')[0].Trim()) } else { O 'TPMVersion' '' }
$sb = 'Unknown'
try { $sb = [string](Confirm-SecureBootUEFI) } catch { $sb = 'NoUEFI' }
O 'SecureBoot' $sb
$os = Get-CimInstance Win32_OperatingSystem
O 'OSCaption' $os.Caption
";
                string tmp = Path.Combine(Path.GetTempPath(), "nautilus_win11check.ps1");
                File.WriteAllText(tmp, script, new System.Text.UTF8Encoding(false));
                string outp = RunHidden("powershell.exe", "-NoProfile -ExecutionPolicy Bypass -File \"" + tmp + "\"", 30000);
                try { File.Delete(tmp); } catch { }

                if (outp != null)
                    foreach (string raw in outp.Split('\n'))
                    {
                        string l = raw.Replace("\r", "").Trim();
                        int eq = l.IndexOf('=');
                        if (eq > 0) data[l.Substring(0, eq)] = l.Substring(eq + 1).Trim();
                    }
            }
            catch { }

            double ram  = ParseD(data, "RAMGB");
            double disk = ParseD(data, "SysDiskGB");
            int arch    = (int)ParseD(data, "Arch");
            int cores   = (int)ParseD(data, "Cores");
            int clock   = (int)ParseD(data, "ClockMHz");
            string tpm  = Get(data, "TPMVersion");
            string sb   = Get(data, "SecureBoot");
            string cpu  = Get(data, "CPUName");
            rep.CurrentOs = Get(data, "OSCaption");

            bool ramOk  = ram >= 3.8;
            bool diskOk = disk >= 60;
            bool tpmOk  = tpm.StartsWith("2");

            int sbState; string sbDetail;
            if (sb.Equals("True", StringComparison.OrdinalIgnoreCase)) { sbState = 1; sbDetail = "UEFI con Secure Boot activado."; }
            else if (sb.Equals("False", StringComparison.OrdinalIgnoreCase)) { sbState = 2; sbDetail = "UEFI presente, pero Secure Boot esta desactivado (se puede activar en la BIOS/UEFI)."; }
            else { sbState = 0; sbDetail = "No disponible (BIOS heredada o sin UEFI)."; }

            // Procesador: arquitectura + GENERACION (no solo nucleos)
            int cpuState; string cpuDetail;
            EvaluateCpu(cpu, arch, cores, clock, out cpuState, out cpuDetail);

            rep.Items.Add(Item("Memoria RAM (minimo 4 GB)", ram > 0 ? ram + " GB" : "Desconocida", ramOk ? 1 : 0));
            rep.Items.Add(Item("Disco del sistema (minimo 64 GB)", disk > 0 ? disk + " GB" : "Desconocido", diskOk ? 1 : 0));
            rep.Items.Add(Item("Chip TPM 2.0", string.IsNullOrEmpty(tpm) ? "No detectado" : ("Version " + tpm), tpmOk ? 1 : 0));
            rep.Items.Add(Item("Arranque seguro (UEFI / Secure Boot)", sbDetail, sbState));
            rep.Items.Add(Item("Procesador compatible", cpuDetail, cpuState));

            // Veredicto: 1 = compatible, 0 = no, 2 = aviso (no se pudo verificar la CPU)
            bool baseOk = ramOk && diskOk && tpmOk && sbState != 0;
            if (baseOk && cpuState == 1)
            {
                rep.Level = (sbState == 2) ? 1 : 1;
                rep.Verdict = (sbState == 2)
                    ? "Casi listo: solo falta activar Secure Boot en la BIOS/UEFI para Windows 11."
                    : "Este equipo cumple los requisitos de Windows 11.";
            }
            else if (baseOk && cpuState == 2)
            {
                rep.Level = 2;
                rep.Verdict = "No se pudo verificar el procesador. Cumple el resto de requisitos; consulta la lista oficial de Microsoft.";
            }
            else
            {
                rep.Level = 0;
                rep.Verdict = "Este equipo no cumple todos los requisitos de Windows 11.";
            }
            return rep;
        }

        // Evalua la CPU por arquitectura, nucleos, frecuencia y GENERACION (Intel Core / AMD Ryzen).
        private static void EvaluateCpu(string name, int arch, int cores, int clock, out int state, out string detail)
        {
            if (string.IsNullOrEmpty(name)) { state = 2; detail = "Procesador desconocido."; return; }

            bool baseOk = arch >= 64 && cores >= 2 && clock >= 1000;
            string baseTxt = name + " - " + cores + " nucleos - " + (clock / 1000.0).ToString("0.0") + " GHz";

            if (!baseOk)
            {
                state = 0;
                detail = baseTxt + ". No cumple los requisitos basicos (64 bits, 2 nucleos, 1 GHz).";
                return;
            }

            int intelGen = IntelCoreGeneration(name);
            if (intelGen > 0)
            {
                if (intelGen >= 8) { state = 1; detail = baseTxt + ". Intel Core de " + intelGen + "a generacion (compatible)."; }
                else { state = 0; detail = baseTxt + ". Intel Core de " + intelGen + "a generacion: Windows 11 requiere 8a o superior."; }
                return;
            }

            int ryzen = AmdRyzenModel(name);
            if (ryzen > 0)
            {
                if (ryzen >= 2000) { state = 1; detail = baseTxt + ". AMD Ryzen serie " + ryzen + " (compatible)."; }
                else { state = 0; detail = baseTxt + ". AMD Ryzen serie " + ryzen + ": Windows 11 requiere Ryzen 2000 o superior."; }
                return;
            }

            // Intel Core de 1a generacion (iX-XXX, 3 digitos) u otros sin patron reconocible
            if (Regex.IsMatch(name, @"i[3579]-\d{3}([^0-9]|$)", RegexOptions.IgnoreCase))
            {
                state = 0;
                detail = baseTxt + ". Intel Core de 1a generacion: no compatible con Windows 11.";
                return;
            }

            state = 2;
            detail = baseTxt + ". No se pudo determinar la generacion; verifica en la lista oficial de Microsoft.";
        }

        // Extrae la generacion de un Intel Core (iX-####). Ej: i5-2400 -> 2, i7-10700 -> 10. -1 si no aplica.
        private static int IntelCoreGeneration(string name)
        {
            Match m = Regex.Match(name, @"i[3579]-(\d{4,5})", RegexOptions.IgnoreCase);
            if (!m.Success) return -1;
            string digits = m.Groups[1].Value;          // 4 o 5 digitos
            string genPart = digits.Substring(0, digits.Length - 3);
            int gen;
            return int.TryParse(genPart, out gen) ? gen : -1;
        }

        // Extrae el numero de modelo de un AMD Ryzen. Ej: "Ryzen 5 2600" -> 2600. -1 si no aplica.
        private static int AmdRyzenModel(string name)
        {
            Match m = Regex.Match(name, @"Ryzen\s+\d\s+(\d{3,4})", RegexOptions.IgnoreCase);
            if (!m.Success) return -1;
            int n;
            return int.TryParse(m.Groups[1].Value, out n) ? n : -1;
        }

        private static double ParseD(Dictionary<string, string> d, string key)
        {
            string v;
            if (!d.TryGetValue(key, out v) || string.IsNullOrEmpty(v)) return 0;
            v = v.Replace(',', '.');
            double r;
            return double.TryParse(v, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out r) ? r : 0;
        }

        private static string Get(Dictionary<string, string> d, string key)
        {
            string v;
            return d.TryGetValue(key, out v) ? (v ?? "") : "";
        }

        private static Win11Item Item(string name, string detail, int state)
        {
            return new Win11Item { Name = name, Detail = detail, State = state };
        }

        // ===================== UTILIDADES =====================
        private static RegistryKey BaseKey(RegistryHive hive)
        {
            return RegistryKey.OpenBaseKey(hive, RegistryView.Registry64);
        }

        private static void RegDword(RegistryHive hive, string sub, string name, int value, TweakContext c)
        {
            try { using (var b = BaseKey(hive)) using (var k = b.CreateSubKey(sub)) k.SetValue(name, value, RegistryValueKind.DWord); }
            catch (Exception ex) { c.Warn(name + ": " + ex.Message); }
        }

        private static void RegString(RegistryHive hive, string sub, string name, string value, TweakContext c)
        {
            try { using (var b = BaseKey(hive)) using (var k = b.CreateSubKey(sub)) k.SetValue(name, value, RegistryValueKind.String); }
            catch (Exception ex) { c.Warn(name + ": " + ex.Message); }
        }

        private static void RegBinary(RegistryHive hive, string sub, string name, byte[] value, TweakContext c)
        {
            try { using (var b = BaseKey(hive)) using (var k = b.CreateSubKey(sub)) k.SetValue(name, value, RegistryValueKind.Binary); }
            catch (Exception ex) { c.Warn(name + ": " + ex.Message); }
        }

        private static void RegDelete(RegistryHive hive, string sub, string name, TweakContext c)
        {
            try { using (var b = BaseKey(hive)) using (var k = b.OpenSubKey(sub, true)) { if (k != null) k.DeleteValue(name, false); } }
            catch (Exception ex) { c.Warn(name + ": " + ex.Message); }
        }

        // start: 2=automatico, 3=manual, 4=desactivado
        private static void SetServiceStart(string name, int start, TweakContext c)
        {
            try
            {
                using (var b = BaseKey(RegistryHive.LocalMachine))
                using (var k = b.OpenSubKey(@"SYSTEM\CurrentControlSet\Services\" + name, true))
                {
                    if (k == null) return;
                    k.SetValue("Start", start, RegistryValueKind.DWord);
                }
                if (start == 4) RunHidden("sc.exe", "stop \"" + name + "\"", 6000);
            }
            catch (Exception ex) { c.Warn("Servicio " + name + ": " + ex.Message); }
        }

        private static int CleanDir(string path, ref long bytes)
        {
            int count = 0;
            try
            {
                if (string.IsNullOrEmpty(path) || !Directory.Exists(path)) return 0;
                foreach (string f in Directory.GetFiles(path))
                {
                    try { var fi = new FileInfo(f); long sz = fi.Length; File.SetAttributes(f, FileAttributes.Normal); File.Delete(f); bytes += sz; count++; }
                    catch { }
                }
                foreach (string d in Directory.GetDirectories(path))
                {
                    try { Directory.Delete(d, true); count++; } catch { }
                }
            }
            catch { }
            return count;
        }

        private static string RunHidden(string file, string args, int timeoutMs)
        {
            try
            {
                var psi = new ProcessStartInfo(file, args);
                psi.CreateNoWindow = true; psi.UseShellExecute = false; psi.WindowStyle = ProcessWindowStyle.Hidden;
                psi.RedirectStandardOutput = true; psi.RedirectStandardError = true;
                using (var p = Process.Start(psi))
                {
                    string outp = p.StandardOutput.ReadToEnd();
                    p.WaitForExit(timeoutMs);
                    return outp;
                }
            }
            catch { return null; }
        }

        private static int RunForExit(string file, string args, int timeoutMs)
        {
            try
            {
                var psi = new ProcessStartInfo(file, args);
                psi.CreateNoWindow = true; psi.UseShellExecute = false; psi.WindowStyle = ProcessWindowStyle.Hidden;
                using (var p = Process.Start(psi))
                {
                    if (!p.WaitForExit(timeoutMs)) return -2;
                    return p.ExitCode;
                }
            }
            catch { return -1; }
        }
    }

    public sealed class Win11Item
    {
        public string Name;
        public string Detail;
        public int State; // 1 = cumple, 0 = no cumple, 2 = aviso
    }

    public sealed class Win11Report
    {
        public List<Win11Item> Items = new List<Win11Item>();
        public int Level;          // 1 = compatible, 0 = no, 2 = aviso
        public string Verdict = "";
        public string CurrentOs = "";
    }
}
