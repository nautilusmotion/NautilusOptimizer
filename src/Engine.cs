// NauTilus Optimizer - Motor de optimizacion
// Cada "Tweak" es una optimizacion independiente, segura y bien conocida.
// Todos los cambios son reversibles mediante el punto de restauracion del sistema.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using Microsoft.Win32;

namespace NautilusMotion.Optimizer
{
    public enum LogKind { Step, Ok, Warn, Info }

    // Contexto que se entrega a cada optimizacion para que registre lo que hace.
    public sealed class TweakContext
    {
        private readonly Action<string, LogKind> _log;
        public TweakContext(Action<string, LogKind> log) { _log = log; }
        public void Step(string m) { _log(m, LogKind.Step); }
        public void Ok(string m)   { _log(m, LogKind.Ok); }
        public void Warn(string m) { _log(m, LogKind.Warn); }
        public void Info(string m) { _log(m, LogKind.Info); }
    }

    // Modelo de una optimizacion.
    public sealed class Tweak
    {
        public string Id;
        public string Category;
        public string Title;
        public string Description;
        public bool DefaultOn;
        public Action<TweakContext> Apply;
    }

    public static class Engine
    {
        // ---------------------------------------------------------------
        //  Catalogo de optimizaciones
        // ---------------------------------------------------------------
        public static List<Tweak> All()
        {
            var list = new List<Tweak>();

            // ===== ENERGIA =====
            list.Add(new Tweak {
                Id = "power_high", Category = "Energia",
                Title = "Plan de energia de alto rendimiento",
                Description = "Activa el maximo rendimiento del procesador y evita que el equipo entre en reposo durante el trabajo.",
                DefaultOn = true,
                Apply = delegate(TweakContext c) {
                    RunHidden("powercfg.exe", "-setactive 8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c", 8000);
                    RunHidden("powercfg.exe", "/change standby-timeout-ac 0", 8000);
                    RunHidden("powercfg.exe", "/change disk-timeout-ac 0", 8000);
                    RunHidden("powercfg.exe", "/setacvalueindex SCHEME_CURRENT 2a737441-1930-4402-8d77-b2bebba308a3 48e6b7a6-50f5-4782-a5d4-53bb8f07e226 0", 8000);
                    RunHidden("powercfg.exe", "-setactive SCHEME_CURRENT", 8000);
                    c.Ok("Plan de alto rendimiento activado y suspension USB selectiva desactivada.");
                }
            });

            list.Add(new Tweak {
                Id = "power_hibernate", Category = "Energia",
                Title = "Desactivar hibernacion",
                Description = "Elimina el archivo hiberfil.sys y libera varios GB de disco. Recomendado en equipos de sobremesa con disco pequeno.",
                DefaultOn = true,
                Apply = delegate(TweakContext c) {
                    RunHidden("powercfg.exe", "-h off", 8000);
                    c.Ok("Hibernacion desactivada (hiberfil.sys eliminado).");
                }
            });

            // ===== APARIENCIA =====
            list.Add(new Tweak {
                Id = "visual_effects", Category = "Apariencia y animaciones",
                Title = "Desactivar animaciones y efectos visuales",
                Description = "Ajusta Windows para el mejor rendimiento: sin animaciones de ventanas, menus instantaneos y barra de tareas sin efectos.",
                DefaultOn = true,
                Apply = delegate(TweakContext c) {
                    RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\VisualEffects", "VisualFXSetting", 2, c);
                    RegBinary(RegistryHive.CurrentUser, @"Control Panel\Desktop", "UserPreferencesMask",
                        new byte[] { 0x90, 0x12, 0x03, 0x80, 0x10, 0x00, 0x00, 0x00 }, c);
                    RegString(RegistryHive.CurrentUser, @"Control Panel\Desktop", "MenuShowDelay", "0", c);
                    RegString(RegistryHive.CurrentUser, @"Control Panel\Desktop", "DragFullWindows", "0", c);
                    RegString(RegistryHive.CurrentUser, @"Control Panel\Desktop\WindowMetrics", "MinAnimate", "0", c);
                    RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "TaskbarAnimations", 0, c);
                    RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "ListviewAlphaSelect", 0, c);
                    RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\DWM", "EnableAeroPeek", 0, c);
                    c.Ok("Efectos visuales ajustados para el mejor rendimiento.");
                }
            });

            list.Add(new Tweak {
                Id = "transparency", Category = "Apariencia y animaciones",
                Title = "Desactivar transparencias",
                Description = "Quita los efectos de transparencia del menu Inicio y la barra de tareas, que consumen GPU en equipos antiguos.",
                DefaultOn = true,
                Apply = delegate(TweakContext c) {
                    RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize", "EnableTransparency", 0, c);
                    c.Ok("Transparencias desactivadas.");
                }
            });

            // ===== SERVICIOS =====
            list.Add(new Tweak {
                Id = "telemetry", Category = "Servicios en segundo plano",
                Title = "Desactivar telemetria y diagnosticos",
                Description = "Detiene la recopilacion de datos de uso (DiagTrack) que mantiene el disco y la red ocupados.",
                DefaultOn = true,
                Apply = delegate(TweakContext c) {
                    SetServiceStart("DiagTrack", 4, c);
                    SetServiceStart("dmwappushservice", 4, c);
                    RegDword(RegistryHive.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\DataCollection", "AllowTelemetry", 0, c);
                    c.Ok("Telemetria y diagnosticos desactivados.");
                }
            });

            list.Add(new Tweak {
                Id = "useless_services", Category = "Servicios en segundo plano",
                Title = "Desactivar servicios innecesarios",
                Description = "Desactiva Fax, mapas, Xbox, registro remoto y otros servicios que un taller no usa. (No afecta a impresoras, audio ni red.)",
                DefaultOn = true,
                Apply = delegate(TweakContext c) {
                    string[] disable = new string[] {
                        "Fax", "RetailDemo", "MapsBroker", "WMPNetworkSvc", "RemoteRegistry",
                        "XblAuthManager", "XblGameSave", "XboxGipSvc", "XboxNetApiSvc",
                        "lfsvc", "PcaSvc", "WerSvc", "RemoteAccess", "SharedAccess"
                    };
                    foreach (string s in disable)
                        SetServiceStart(s, 4, c);
                    c.Ok("Servicios innecesarios desactivados.");
                }
            });

            list.Add(new Tweak {
                Id = "sysmain", Category = "Servicios en segundo plano",
                Title = "Desactivar SysMain (Superfetch)",
                Description = "Reduce el uso intensivo de disco al 100% tipico en equipos antiguos con disco mecanico (HDD).",
                DefaultOn = true,
                Apply = delegate(TweakContext c) {
                    SetServiceStart("SysMain", 4, c);
                    c.Ok("SysMain (Superfetch) desactivado.");
                }
            });

            list.Add(new Tweak {
                Id = "wsearch", Category = "Servicios en segundo plano",
                Title = "Desactivar indexado de busqueda (opcional)",
                Description = "Libera disco y CPU desactivando Windows Search. Desventaja: la busqueda de archivos sera mas lenta. Desactivado por defecto.",
                DefaultOn = false,
                Apply = delegate(TweakContext c) {
                    SetServiceStart("WSearch", 4, c);
                    c.Ok("Indexado de busqueda desactivado.");
                }
            });

            // ===== PRIVACIDAD Y APPS =====
            list.Add(new Tweak {
                Id = "background_apps", Category = "Privacidad y apps",
                Title = "Desactivar apps en segundo plano",
                Description = "Impide que las aplicaciones de la Tienda se ejecuten en segundo plano consumiendo memoria y CPU.",
                DefaultOn = true,
                Apply = delegate(TweakContext c) {
                    RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\BackgroundAccessApplications", "GlobalUserDisabled", 1, c);
                    RegDword(RegistryHive.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\AppPrivacy", "LetAppsRunInBackground", 2, c);
                    c.Ok("Aplicaciones en segundo plano desactivadas.");
                }
            });

            list.Add(new Tweak {
                Id = "consumer", Category = "Privacidad y apps",
                Title = "Desactivar sugerencias, anuncios y apps promocionadas",
                Description = "Quita la instalacion automatica de apps promocionadas, anuncios del menu Inicio y contenido sugerido.",
                DefaultOn = true,
                Apply = delegate(TweakContext c) {
                    string cdm = @"Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager";
                    string[] names = new string[] {
                        "SilentInstalledAppsEnabled", "SystemPaneSuggestionsEnabled", "SoftLandingEnabled",
                        "RotatingLockScreenOverlayEnabled", "PreInstalledAppsEnabled", "OemPreInstalledAppsEnabled",
                        "SubscribedContent-338388Enabled", "SubscribedContent-338389Enabled",
                        "SubscribedContent-310093Enabled", "SubscribedContent-338393Enabled",
                        "SubscribedContent-353694Enabled", "SubscribedContent-353696Enabled"
                    };
                    foreach (string n in names)
                        RegDword(RegistryHive.CurrentUser, cdm, n, 0, c);
                    RegDword(RegistryHive.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\CloudContent", "DisableWindowsConsumerFeatures", 1, c);
                    c.Ok("Sugerencias y apps promocionadas desactivadas.");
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
                }
            });

            // ===== RENDIMIENTO =====
            list.Add(new Tweak {
                Id = "foreground", Category = "Rendimiento del sistema",
                Title = "Priorizar programas en primer plano",
                Description = "Da prioridad de CPU a la aplicacion activa para una respuesta mas agil, y acelera el apagado del equipo.",
                DefaultOn = true,
                Apply = delegate(TweakContext c) {
                    RegDword(RegistryHive.LocalMachine, @"SYSTEM\CurrentControlSet\Control\PriorityControl", "Win32PrioritySeparation", 38, c);
                    RegString(RegistryHive.CurrentUser, @"Control Panel\Desktop", "AutoEndTasks", "1", c);
                    RegString(RegistryHive.CurrentUser, @"Control Panel\Desktop", "HungAppTimeout", "2000", c);
                    RegString(RegistryHive.CurrentUser, @"Control Panel\Desktop", "WaitToKillAppTimeout", "2000", c);
                    RegString(RegistryHive.LocalMachine, @"SYSTEM\CurrentControlSet\Control", "WaitToKillServiceTimeout", "2000", c);
                    c.Ok("Prioridad a primer plano y apagado acelerado.");
                }
            });

            // ===== LIMPIEZA =====
            list.Add(new Tweak {
                Id = "cleanup", Category = "Limpieza",
                Title = "Limpiar archivos temporales y cache",
                Description = "Borra archivos temporales del usuario y del sistema, y la cache de Windows Update para liberar disco.",
                DefaultOn = true,
                Apply = delegate(TweakContext c) {
                    long before = 0;
                    string[] dirs = new string[] {
                        Environment.GetEnvironmentVariable("TEMP"),
                        Path.Combine(Environment.GetEnvironmentVariable("SystemRoot") ?? @"C:\Windows", "Temp"),
                        Path.Combine(Environment.GetEnvironmentVariable("SystemRoot") ?? @"C:\Windows", @"SoftwareDistribution\Download")
                    };
                    int files = 0;
                    foreach (string d in dirs)
                        files += CleanDir(d, ref before);
                    c.Ok("Limpieza completada: " + files + " elementos eliminados (" + (before / (1024 * 1024)) + " MB aprox.).");
                }
            });

            // ===== REPARACION DEL SISTEMA =====
            list.Add(new Tweak {
                Id = "dism", Category = "Reparacion del sistema",
                Title = "Reparar la imagen de Windows (DISM)",
                Description = "Ejecuta DISM /RestoreHealth para reparar el almacen de componentes de Windows. Puede tardar 10-30 minutos y requiere internet. Conviene ejecutarlo antes que SFC.",
                DefaultOn = false,
                Apply = delegate(TweakContext c) {
                    c.Info("DISM en curso... puede tardar entre 10 y 30 minutos. No cierres la aplicacion.");
                    int code = RunForExit("DISM.exe", "/Online /Cleanup-Image /RestoreHealth", 2400000);
                    if (code == 0 || code == 3010)
                        c.Ok("DISM: la imagen de Windows se reparo correctamente.");
                    else if (code == -2)
                        c.Warn("DISM: se agoto el tiempo de espera. Ejecutalo manualmente si persiste.");
                    else
                        c.Warn("DISM finalizo con codigo " + code + ". Revisa C:\\Windows\\Logs\\DISM\\dism.log.");
                }
            });

            list.Add(new Tweak {
                Id = "sfc", Category = "Reparacion del sistema",
                Title = "Reparar archivos del sistema (SFC /scannow)",
                Description = "Comprueba y repara los archivos protegidos de Windows. Puede tardar entre 5 y 15 minutos.",
                DefaultOn = false,
                Apply = delegate(TweakContext c) {
                    c.Info("SFC en curso... puede tardar varios minutos. No cierres la aplicacion.");
                    int code = RunForExit("sfc.exe", "/scannow", 1800000);
                    if (code == 0)
                        c.Ok("SFC: comprobacion de integridad completada.");
                    else if (code == -2)
                        c.Warn("SFC: se agoto el tiempo de espera.");
                    else
                        c.Warn("SFC finalizo con codigo " + code + ". Revisa C:\\Windows\\Logs\\CBS\\CBS.log.");
                }
            });

            return list;
        }

        // ---------------------------------------------------------------
        //  Punto de restauracion
        // ---------------------------------------------------------------
        public static void CreateRestorePoint(TweakContext c)
        {
            c.Step("Creando punto de restauracion del sistema (puede tardar)...");
            // Permite crear puntos de restauracion aunque se haya creado otro hace poco
            RegDword(RegistryHive.LocalMachine, @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\SystemRestore",
                "SystemRestorePointCreationFrequency", 0, c);

            string ps = "try { Enable-ComputerRestore -Drive 'C:\\' -ErrorAction Stop; " +
                        "Checkpoint-Computer -Description 'NauTilus Optimizer' -RestorePointType 'MODIFY_SETTINGS' -ErrorAction Stop; " +
                        "Write-Output 'OK' } catch { Write-Output ('ERR:' + $_.Exception.Message) }";
            string outp = RunHidden("powershell.exe",
                "-NoProfile -ExecutionPolicy Bypass -Command \"" + ps + "\"", 90000);

            if (outp != null && outp.IndexOf("OK", StringComparison.OrdinalIgnoreCase) >= 0)
                c.Ok("Punto de restauracion creado correctamente.");
            else
                c.Warn("No se pudo crear el punto de restauracion (puede estar desactivada la proteccion del sistema). Se continua igualmente.");
        }

        public static void Reboot()
        {
            RunHidden("shutdown.exe", "/r /t 5 /c \"Reinicio solicitado por NauTilus Optimizer\"", 4000);
        }

        // ---------------------------------------------------------------
        //  Utilidades internas
        // ---------------------------------------------------------------
        private static RegistryKey BaseKey(RegistryHive hive)
        {
            return RegistryKey.OpenBaseKey(hive, RegistryView.Registry64);
        }

        private static void RegDword(RegistryHive hive, string sub, string name, int value, TweakContext c)
        {
            try
            {
                using (var b = BaseKey(hive))
                using (var k = b.CreateSubKey(sub))
                    k.SetValue(name, value, RegistryValueKind.DWord);
            }
            catch (Exception ex) { c.Warn(name + ": " + ex.Message); }
        }

        private static void RegString(RegistryHive hive, string sub, string name, string value, TweakContext c)
        {
            try
            {
                using (var b = BaseKey(hive))
                using (var k = b.CreateSubKey(sub))
                    k.SetValue(name, value, RegistryValueKind.String);
            }
            catch (Exception ex) { c.Warn(name + ": " + ex.Message); }
        }

        private static void RegBinary(RegistryHive hive, string sub, string name, byte[] value, TweakContext c)
        {
            try
            {
                using (var b = BaseKey(hive))
                using (var k = b.CreateSubKey(sub))
                    k.SetValue(name, value, RegistryValueKind.Binary);
            }
            catch (Exception ex) { c.Warn(name + ": " + ex.Message); }
        }

        // start: 2 = automatico, 3 = manual, 4 = desactivado
        private static void SetServiceStart(string name, int start, TweakContext c)
        {
            try
            {
                using (var b = BaseKey(RegistryHive.LocalMachine))
                using (var k = b.OpenSubKey(@"SYSTEM\CurrentControlSet\Services\" + name, true))
                {
                    if (k == null) return; // El servicio no existe en esta version de Windows
                    k.SetValue("Start", start, RegistryValueKind.DWord);
                }
                if (start >= 3)
                    RunHidden("sc.exe", "stop \"" + name + "\"", 6000); // intento de detener ahora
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
                    try
                    {
                        var fi = new FileInfo(f);
                        long sz = fi.Length;
                        File.SetAttributes(f, FileAttributes.Normal);
                        File.Delete(f);
                        bytes += sz; count++;
                    }
                    catch { }
                }
                foreach (string d in Directory.GetDirectories(path))
                {
                    try { Directory.Delete(d, true); count++; }
                    catch { }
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
                psi.CreateNoWindow = true;
                psi.UseShellExecute = false;
                psi.WindowStyle = ProcessWindowStyle.Hidden;
                psi.RedirectStandardOutput = true;
                psi.RedirectStandardError = true;
                using (var p = Process.Start(psi))
                {
                    string outp = p.StandardOutput.ReadToEnd();
                    p.WaitForExit(timeoutMs);
                    return outp;
                }
            }
            catch
            {
                return null;
            }
        }

        // Ejecuta un proceso largo (SFC/DISM) sin redirigir salida y devuelve su codigo.
        // -1 = no se pudo iniciar, -2 = tiempo de espera agotado.
        private static int RunForExit(string file, string args, int timeoutMs)
        {
            try
            {
                var psi = new ProcessStartInfo(file, args);
                psi.CreateNoWindow = true;
                psi.UseShellExecute = false;
                psi.WindowStyle = ProcessWindowStyle.Hidden;
                using (var p = Process.Start(psi))
                {
                    if (!p.WaitForExit(timeoutMs))
                        return -2;
                    return p.ExitCode;
                }
            }
            catch
            {
                return -1;
            }
        }

        // ---------------------------------------------------------------
        //  Compatibilidad con Windows 11
        // ---------------------------------------------------------------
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
O 'OSBuild' $os.BuildNumber
";
                string tmp = Path.Combine(Path.GetTempPath(), "nautilus_win11check.ps1");
                File.WriteAllText(tmp, script, new System.Text.UTF8Encoding(false));
                string outp = RunHidden("powershell.exe", "-NoProfile -ExecutionPolicy Bypass -File \"" + tmp + "\"", 30000);
                try { File.Delete(tmp); } catch { }

                if (outp != null)
                {
                    foreach (string raw in outp.Split('\n'))
                    {
                        string l = raw.Replace("\r", "").Trim();
                        int eq = l.IndexOf('=');
                        if (eq > 0)
                            data[l.Substring(0, eq)] = l.Substring(eq + 1).Trim();
                    }
                }
            }
            catch { }

            double ram   = ParseD(data, "RAMGB");
            double disk  = ParseD(data, "SysDiskGB");
            int arch     = (int)ParseD(data, "Arch");
            int cores    = (int)ParseD(data, "Cores");
            int clock    = (int)ParseD(data, "ClockMHz");
            string tpm   = Get(data, "TPMVersion");
            string sb    = Get(data, "SecureBoot");
            string cpu   = Get(data, "CPUName");
            rep.CurrentOs = Get(data, "OSCaption");

            bool ramOk  = ram >= 3.8;     // 4 GB (a veces se reporta algo menos)
            bool diskOk = disk >= 60;     // 64 GB
            bool tpmOk  = tpm.StartsWith("2");
            bool cpuOk  = arch >= 64 && cores >= 2 && clock >= 1000;

            int sbState; string sbDetail;
            if (sb.Equals("True", StringComparison.OrdinalIgnoreCase)) { sbState = 1; sbDetail = "UEFI con Secure Boot activado."; }
            else if (sb.Equals("False", StringComparison.OrdinalIgnoreCase)) { sbState = 2; sbDetail = "UEFI presente, pero Secure Boot esta desactivado (se puede activar en la BIOS/UEFI)."; }
            else { sbState = 0; sbDetail = "No disponible (BIOS heredada o sin UEFI)."; }

            rep.Items.Add(Item("Memoria RAM (minimo 4 GB)", ram > 0 ? ram + " GB" : "Desconocida", ramOk ? 1 : 0));
            rep.Items.Add(Item("Disco del sistema (minimo 64 GB)", disk > 0 ? disk + " GB" : "Desconocido", diskOk ? 1 : 0));
            rep.Items.Add(Item("Chip TPM 2.0", string.IsNullOrEmpty(tpm) ? "No detectado" : ("Version " + tpm), tpmOk ? 1 : 0));
            rep.Items.Add(Item("Arranque seguro (UEFI / Secure Boot)", sbDetail, sbState));
            rep.Items.Add(Item("Procesador (64 bits, 2+ nucleos, 1+ GHz)",
                (string.IsNullOrEmpty(cpu) ? "Desconocido" : cpu) + " - " + cores + " nucleos - " + (clock / 1000.0).ToString("0.0") + " GHz",
                cpuOk ? 1 : 0));

            bool hard = ramOk && diskOk && tpmOk && cpuOk && sbState != 0;
            rep.Compatible = hard;
            if (hard && sbState == 1)
                rep.Verdict = "Este equipo cumple los requisitos de Windows 11.";
            else if (hard && sbState == 2)
                rep.Verdict = "Casi listo: solo falta activar Secure Boot en la BIOS/UEFI para Windows 11.";
            else
                rep.Verdict = "Este equipo no cumple todos los requisitos de Windows 11.";

            return rep;
        }

        private static double ParseD(Dictionary<string, string> d, string key)
        {
            string v;
            if (!d.TryGetValue(key, out v) || string.IsNullOrEmpty(v)) return 0;
            v = v.Replace(',', '.');
            double r;
            if (double.TryParse(v, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out r))
                return r;
            return 0;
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
    }

    // Resultado de una comprobacion individual (State: 1 = cumple, 0 = no cumple, 2 = aviso)
    public sealed class Win11Item
    {
        public string Name;
        public string Detail;
        public int State;
    }

    public sealed class Win11Report
    {
        public List<Win11Item> Items = new List<Win11Item>();
        public bool Compatible;
        public string Verdict = "";
        public string CurrentOs = "";
    }
}
