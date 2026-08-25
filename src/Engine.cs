// NauTilus Optimizer - Motor de optimizacion
// Los textos (titulo, descripcion, categoria, logs) se resuelven por Loc segun idioma.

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
        public string CatKey;      // clave de categoria (Loc)
        public bool DefaultOn;
        public int Risk = 1;       // 1 = bajo, 2 = medio
        public Action<TweakContext> Apply;
        public Action<TweakContext> Revert; // null = no reversible

        public string Title() { return Loc.T("tw." + Id + ".t"); }
        public string Description() { return Loc.T("tw." + Id + ".d"); }
    }

    public static class Engine
    {
        private static void Applied(TweakContext c) { c.Ok(Loc.T("log.applied")); }
        private static void Restored(TweakContext c) { c.Ok(Loc.T("log.restored")); }

        public static List<Tweak> All()
        {
            var list = new List<Tweak>();

            // ===================== ENERGIA =====================
            list.Add(new Tweak {
                Id = "power_high", CatKey = "cat.energy", DefaultOn = true,
                Apply = delegate(TweakContext c) {
                    RunHidden("powercfg.exe", "-setactive 8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c", 8000);
                    RunHidden("powercfg.exe", "/change standby-timeout-ac 0", 8000);
                    RunHidden("powercfg.exe", "/change disk-timeout-ac 0", 8000);
                    RunHidden("powercfg.exe", "-setacvalueindex SCHEME_CURRENT 2a737441-1930-4402-8d77-b2bebba308a3 48e6b7a6-50f5-4782-a5d4-53bb8f07e226 0", 8000);
                    RunHidden("powercfg.exe", "-setactive SCHEME_CURRENT", 8000);
                    Applied(c);
                },
                Revert = delegate(TweakContext c) {
                    RunHidden("powercfg.exe", "-setactive 381b4222-f694-41f0-9685-ff5bb260df2e", 8000);
                    RunHidden("powercfg.exe", "-setacvalueindex SCHEME_CURRENT 2a737441-1930-4402-8d77-b2bebba308a3 48e6b7a6-50f5-4782-a5d4-53bb8f07e226 1", 8000);
                    RunHidden("powercfg.exe", "-setactive SCHEME_CURRENT", 8000);
                    Restored(c);
                }
            });

            list.Add(new Tweak {
                Id = "power_hibernate", CatKey = "cat.energy", DefaultOn = true,
                Apply  = delegate(TweakContext c) { RunHidden("powercfg.exe", "-h off", 8000); Applied(c); },
                Revert = delegate(TweakContext c) { RunHidden("powercfg.exe", "-h on", 8000); Restored(c); }
            });

            // ===================== APARIENCIA =====================
            list.Add(new Tweak {
                Id = "visual_effects", CatKey = "cat.appearance", DefaultOn = true,
                Apply = delegate(TweakContext c) {
                    RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\VisualEffects", "VisualFXSetting", 2, c);
                    RegBinary(RegistryHive.CurrentUser, @"Control Panel\Desktop", "UserPreferencesMask", new byte[] { 0x90, 0x12, 0x03, 0x80, 0x10, 0x00, 0x00, 0x00 }, c);
                    RegString(RegistryHive.CurrentUser, @"Control Panel\Desktop", "MenuShowDelay", "0", c);
                    RegString(RegistryHive.CurrentUser, @"Control Panel\Desktop", "DragFullWindows", "0", c);
                    RegString(RegistryHive.CurrentUser, @"Control Panel\Desktop\WindowMetrics", "MinAnimate", "0", c);
                    RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "TaskbarAnimations", 0, c);
                    RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "ListviewAlphaSelect", 0, c);
                    RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\DWM", "EnableAeroPeek", 0, c);
                    Applied(c);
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
                    Restored(c);
                }
            });

            list.Add(new Tweak {
                Id = "transparency", CatKey = "cat.appearance", DefaultOn = true,
                Apply  = delegate(TweakContext c) { RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize", "EnableTransparency", 0, c); Applied(c); },
                Revert = delegate(TweakContext c) { RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize", "EnableTransparency", 1, c); Restored(c); }
            });

            list.Add(new Tweak {
                Id = "widgets", CatKey = "cat.appearance", DefaultOn = true,
                Apply = delegate(TweakContext c) {
                    RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "TaskbarDa", 0, c);
                    RegDword(RegistryHive.LocalMachine, @"SOFTWARE\Policies\Microsoft\Dsh", "AllowNewsAndInterests", 0, c);
                    Applied(c);
                },
                Revert = delegate(TweakContext c) {
                    RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "TaskbarDa", 1, c);
                    RegDelete(RegistryHive.LocalMachine, @"SOFTWARE\Policies\Microsoft\Dsh", "AllowNewsAndInterests", c);
                    Restored(c);
                }
            });

            list.Add(new Tweak {
                Id = "declutter", CatKey = "cat.appearance", DefaultOn = true,
                Apply = delegate(TweakContext c) {
                    RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "TaskbarMn", 0, c);
                    RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "Start_IrisRecommendations", 0, c);
                    RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "Start_AccountNotifications", 0, c);
                    RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\SearchSettings", "IsDynamicSearchBoxEnabled", 0, c);
                    Applied(c);
                },
                Revert = delegate(TweakContext c) {
                    RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "TaskbarMn", 1, c);
                    RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "Start_IrisRecommendations", 1, c);
                    RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "Start_AccountNotifications", 1, c);
                    RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\SearchSettings", "IsDynamicSearchBoxEnabled", 1, c);
                    Restored(c);
                }
            });

            list.Add(new Tweak {
                Id = "explorer_thispc", CatKey = "cat.appearance", DefaultOn = false,
                Apply  = delegate(TweakContext c) { RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "LaunchTo", 1, c); Applied(c); },
                Revert = delegate(TweakContext c) { RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "LaunchTo", 2, c); Restored(c); }
            });

            // ===================== SERVICIOS =====================
            list.Add(new Tweak {
                Id = "telemetry", CatKey = "cat.services", DefaultOn = true,
                Apply = delegate(TweakContext c) {
                    SetServiceStart("DiagTrack", 4, c);
                    SetServiceStart("dmwappushservice", 4, c);
                    RegDword(RegistryHive.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\DataCollection", "AllowTelemetry", 0, c);
                    Applied(c);
                },
                Revert = delegate(TweakContext c) {
                    SetServiceStart("DiagTrack", 2, c);
                    SetServiceStart("dmwappushservice", 3, c);
                    RegDelete(RegistryHive.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\DataCollection", "AllowTelemetry", c);
                    Restored(c);
                }
            });

            list.Add(new Tweak {
                Id = "useless_services", CatKey = "cat.services", DefaultOn = true, Risk = 2,
                Apply = delegate(TweakContext c) {
                    foreach (string[] s in UselessServices()) SetServiceStart(s[0], 4, c);
                    Applied(c);
                },
                Revert = delegate(TweakContext c) {
                    foreach (string[] s in UselessServices()) SetServiceStart(s[0], int.Parse(s[1]), c);
                    Restored(c);
                }
            });

            list.Add(new Tweak {
                Id = "sysmain", CatKey = "cat.services", DefaultOn = true,
                Apply  = delegate(TweakContext c) { SetServiceStart("SysMain", 4, c); Applied(c); },
                Revert = delegate(TweakContext c) { SetServiceStart("SysMain", 2, c); RunHidden("sc.exe", "start SysMain", 6000); Restored(c); }
            });

            list.Add(new Tweak {
                Id = "wsearch", CatKey = "cat.services", DefaultOn = false, Risk = 2,
                Apply  = delegate(TweakContext c) { SetServiceStart("WSearch", 4, c); Applied(c); },
                Revert = delegate(TweakContext c) { SetServiceStart("WSearch", 2, c); RunHidden("sc.exe", "start WSearch", 6000); Restored(c); }
            });

            // ===================== TAREAS PROGRAMADAS =====================
            list.Add(new Tweak {
                Id = "sched_tasks", CatKey = "cat.tasks", DefaultOn = true,
                Apply = delegate(TweakContext c) {
                    foreach (string t in ScheduledTasks()) RunHidden("schtasks.exe", "/Change /TN \"" + t + "\" /Disable", 6000);
                    Applied(c);
                },
                Revert = delegate(TweakContext c) {
                    foreach (string t in ScheduledTasks()) RunHidden("schtasks.exe", "/Change /TN \"" + t + "\" /Enable", 6000);
                    Restored(c);
                }
            });

            // ===================== PRIVACIDAD Y APPS =====================
            list.Add(new Tweak {
                Id = "background_apps", CatKey = "cat.privacy", DefaultOn = true,
                Apply = delegate(TweakContext c) {
                    RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\BackgroundAccessApplications", "GlobalUserDisabled", 1, c);
                    RegDword(RegistryHive.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\AppPrivacy", "LetAppsRunInBackground", 2, c);
                    Applied(c);
                },
                Revert = delegate(TweakContext c) {
                    RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\BackgroundAccessApplications", "GlobalUserDisabled", 0, c);
                    RegDelete(RegistryHive.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\AppPrivacy", "LetAppsRunInBackground", c);
                    Restored(c);
                }
            });

            list.Add(new Tweak {
                Id = "consumer", CatKey = "cat.privacy", DefaultOn = true,
                Apply = delegate(TweakContext c) {
                    string cdm = @"Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager";
                    foreach (string n in ContentDeliveryKeys()) RegDword(RegistryHive.CurrentUser, cdm, n, 0, c);
                    RegDword(RegistryHive.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\CloudContent", "DisableWindowsConsumerFeatures", 1, c);
                    RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\AdvertisingInfo", "Enabled", 0, c);
                    Applied(c);
                },
                Revert = delegate(TweakContext c) {
                    string cdm = @"Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager";
                    foreach (string n in ContentDeliveryKeys()) RegDword(RegistryHive.CurrentUser, cdm, n, 1, c);
                    RegDelete(RegistryHive.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\CloudContent", "DisableWindowsConsumerFeatures", c);
                    RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\AdvertisingInfo", "Enabled", 1, c);
                    Restored(c);
                }
            });

            list.Add(new Tweak {
                Id = "copilot", CatKey = "cat.privacy", DefaultOn = true,
                Apply = delegate(TweakContext c) {
                    RegDword(RegistryHive.CurrentUser, @"Software\Policies\Microsoft\Windows\WindowsCopilot", "TurnOffWindowsCopilot", 1, c);
                    RegDword(RegistryHive.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\WindowsCopilot", "TurnOffWindowsCopilot", 1, c);
                    RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "ShowCopilotButton", 0, c);
                    Applied(c);
                },
                Revert = delegate(TweakContext c) {
                    RegDelete(RegistryHive.CurrentUser, @"Software\Policies\Microsoft\Windows\WindowsCopilot", "TurnOffWindowsCopilot", c);
                    RegDelete(RegistryHive.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\WindowsCopilot", "TurnOffWindowsCopilot", c);
                    RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "ShowCopilotButton", 1, c);
                    Restored(c);
                }
            });

            list.Add(new Tweak {
                Id = "recall", CatKey = "cat.privacy", DefaultOn = true,
                Apply = delegate(TweakContext c) {
                    RegDword(RegistryHive.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\WindowsAI", "DisableAIDataAnalysis", 1, c);
                    RegDword(RegistryHive.CurrentUser, @"Software\Policies\Microsoft\Windows\WindowsAI", "DisableAIDataAnalysis", 1, c);
                    Applied(c);
                },
                Revert = delegate(TweakContext c) {
                    RegDelete(RegistryHive.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\WindowsAI", "DisableAIDataAnalysis", c);
                    RegDelete(RegistryHive.CurrentUser, @"Software\Policies\Microsoft\Windows\WindowsAI", "DisableAIDataAnalysis", c);
                    Restored(c);
                }
            });

            list.Add(new Tweak {
                Id = "gamedvr", CatKey = "cat.privacy", DefaultOn = true,
                Apply = delegate(TweakContext c) {
                    RegDword(RegistryHive.CurrentUser, @"System\GameConfigStore", "GameDVR_Enabled", 0, c);
                    RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\GameBar", "AllowAutoGameMode", 0, c);
                    RegDword(RegistryHive.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\GameDVR", "AllowGameDVR", 0, c);
                    Applied(c);
                },
                Revert = delegate(TweakContext c) {
                    RegDword(RegistryHive.CurrentUser, @"System\GameConfigStore", "GameDVR_Enabled", 1, c);
                    RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\GameBar", "AllowAutoGameMode", 1, c);
                    RegDelete(RegistryHive.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\GameDVR", "AllowGameDVR", c);
                    Restored(c);
                }
            });

            list.Add(new Tweak {
                Id = "cortana", CatKey = "cat.privacy", DefaultOn = true,
                Apply = delegate(TweakContext c) {
                    RegDword(RegistryHive.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\Windows Search", "AllowCortana", 0, c);
                    RegDword(RegistryHive.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\Windows Search", "ConnectedSearchUseWeb", 0, c);
                    RegDword(RegistryHive.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\Windows Search", "DisableWebSearch", 1, c);
                    RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Search", "BingSearchEnabled", 0, c);
                    RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Search", "CortanaConsent", 0, c);
                    Applied(c);
                },
                Revert = delegate(TweakContext c) {
                    RegDelete(RegistryHive.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\Windows Search", "AllowCortana", c);
                    RegDelete(RegistryHive.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\Windows Search", "ConnectedSearchUseWeb", c);
                    RegDelete(RegistryHive.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\Windows Search", "DisableWebSearch", c);
                    RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Search", "BingSearchEnabled", 1, c);
                    RegDelete(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Search", "CortanaConsent", c);
                    Restored(c);
                }
            });

            list.Add(new Tweak {
                Id = "delivery_opt", CatKey = "cat.privacy", DefaultOn = true,
                Apply  = delegate(TweakContext c) { RegDword(RegistryHive.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\DeliveryOptimization", "DODownloadMode", 0, c); Applied(c); },
                Revert = delegate(TweakContext c) { RegDelete(RegistryHive.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\DeliveryOptimization", "DODownloadMode", c); Restored(c); }
            });

            list.Add(new Tweak {
                Id = "onedrive", CatKey = "cat.privacy", DefaultOn = false, Risk = 2,
                Apply  = delegate(TweakContext c) { RegDword(RegistryHive.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\OneDrive", "DisableFileSyncNGSC", 1, c); Applied(c); },
                Revert = delegate(TweakContext c) { RegDelete(RegistryHive.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\OneDrive", "DisableFileSyncNGSC", c); Restored(c); }
            });

            list.Add(new Tweak {
                Id = "tailored", CatKey = "cat.privacy", DefaultOn = true,
                Apply = delegate(TweakContext c) {
                    RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Privacy", "TailoredExperiencesWithDiagnosticDataEnabled", 0, c);
                    RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\UserProfileEngagement", "ScoobeSystemSettingEnabled", 0, c);
                    Applied(c);
                },
                Revert = delegate(TweakContext c) {
                    RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Privacy", "TailoredExperiencesWithDiagnosticDataEnabled", 1, c);
                    RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\UserProfileEngagement", "ScoobeSystemSettingEnabled", 1, c);
                    Restored(c);
                }
            });

            // ===================== RENDIMIENTO =====================
            list.Add(new Tweak {
                Id = "foreground", CatKey = "cat.performance", DefaultOn = true,
                Apply = delegate(TweakContext c) {
                    RegDword(RegistryHive.LocalMachine, @"SYSTEM\CurrentControlSet\Control\PriorityControl", "Win32PrioritySeparation", 38, c);
                    RegString(RegistryHive.CurrentUser, @"Control Panel\Desktop", "AutoEndTasks", "1", c);
                    RegString(RegistryHive.CurrentUser, @"Control Panel\Desktop", "HungAppTimeout", "2000", c);
                    RegString(RegistryHive.CurrentUser, @"Control Panel\Desktop", "WaitToKillAppTimeout", "2000", c);
                    RegString(RegistryHive.LocalMachine, @"SYSTEM\CurrentControlSet\Control", "WaitToKillServiceTimeout", "2000", c);
                    Applied(c);
                },
                Revert = delegate(TweakContext c) {
                    RegDword(RegistryHive.LocalMachine, @"SYSTEM\CurrentControlSet\Control\PriorityControl", "Win32PrioritySeparation", 2, c);
                    RegString(RegistryHive.CurrentUser, @"Control Panel\Desktop", "AutoEndTasks", "0", c);
                    RegString(RegistryHive.CurrentUser, @"Control Panel\Desktop", "HungAppTimeout", "5000", c);
                    RegString(RegistryHive.CurrentUser, @"Control Panel\Desktop", "WaitToKillAppTimeout", "20000", c);
                    RegString(RegistryHive.LocalMachine, @"SYSTEM\CurrentControlSet\Control", "WaitToKillServiceTimeout", "5000", c);
                    Restored(c);
                }
            });

            list.Add(new Tweak {
                Id = "ntfs", CatKey = "cat.performance", DefaultOn = true, Risk = 2,
                Apply = delegate(TweakContext c) {
                    RunHidden("fsutil.exe", "behavior set disablelastaccess 1", 6000);
                    RunHidden("fsutil.exe", "behavior set disable8dot3 1", 6000);
                    Applied(c);
                },
                Revert = delegate(TweakContext c) {
                    RunHidden("fsutil.exe", "behavior set disablelastaccess 2", 6000);
                    RunHidden("fsutil.exe", "behavior set disable8dot3 2", 6000);
                    Restored(c);
                }
            });

            list.Add(new Tweak {
                Id = "startup_delay", CatKey = "cat.performance", DefaultOn = true,
                Apply  = delegate(TweakContext c) { RegDword(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\Serialize", "StartupDelayInMSec", 0, c); Applied(c); },
                Revert = delegate(TweakContext c) { RegDelete(RegistryHive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\Serialize", "StartupDelayInMSec", c); Restored(c); }
            });

            list.Add(new Tweak {
                Id = "boot_timeout", CatKey = "cat.performance", DefaultOn = true,
                Apply  = delegate(TweakContext c) { RunHidden("bcdedit.exe", "/timeout 3", 6000); Applied(c); },
                Revert = delegate(TweakContext c) { RunHidden("bcdedit.exe", "/timeout 30", 6000); Restored(c); }
            });

            list.Add(new Tweak {
                Id = "trim", CatKey = "cat.performance", DefaultOn = true,
                Apply  = delegate(TweakContext c) { RunHidden("fsutil.exe", "behavior set DisableDeleteNotify 0", 6000); Applied(c); },
                Revert = null
            });

            // ===================== LIMPIEZA =====================
            list.Add(new Tweak {
                Id = "cleanup", CatKey = "cat.cleanup", DefaultOn = true, Risk = 2,
                Apply = delegate(TweakContext c) {
                    long before = 0; int files = 0;
                    string[] dirs = new string[] {
                        Environment.GetEnvironmentVariable("TEMP"),
                        Path.Combine(Environment.GetEnvironmentVariable("SystemRoot") ?? @"C:\Windows", "Temp"),
                        Path.Combine(Environment.GetEnvironmentVariable("SystemRoot") ?? @"C:\Windows", @"SoftwareDistribution\Download")
                    };
                    foreach (string d in dirs) files += CleanDir(d, ref before);
                    Applied(c);
                },
                Revert = null
            });

            list.Add(new Tweak {
                Id = "reserved_storage", CatKey = "cat.cleanup", DefaultOn = false, Risk = 2,
                Apply  = delegate(TweakContext c) { RunForExit("DISM.exe", "/Online /Set-ReservedStorageState /State:Disabled", 120000); Applied(c); },
                Revert = delegate(TweakContext c) { RunForExit("DISM.exe", "/Online /Set-ReservedStorageState /State:Enabled", 120000); Restored(c); }
            });

            // ===================== REPARACION =====================
            list.Add(new Tweak {
                Id = "dism", CatKey = "cat.repair", DefaultOn = false, Risk = 2,
                Apply = delegate(TweakContext c) {
                    c.Info(Loc.T("dism.info"));
                    int code = RunForExit("DISM.exe", "/Online /Cleanup-Image /RestoreHealth", 2400000);
                    if (code == 0 || code == 3010) Applied(c);
                    else if (code == -2) c.Warn(Loc.T("log.timeout"));
                    else c.Warn("DISM: " + Loc.T("log.error") + " (" + code + ")");
                },
                Revert = null
            });

            list.Add(new Tweak {
                Id = "sfc", CatKey = "cat.repair", DefaultOn = false, Risk = 2,
                Apply = delegate(TweakContext c) {
                    c.Info(Loc.T("sfc.info"));
                    int code = RunForExit("sfc.exe", "/scannow", 1800000);
                    if (code == 0) Applied(c);
                    else if (code == -2) c.Warn(Loc.T("log.timeout"));
                    else c.Warn("SFC: " + Loc.T("log.error") + " (" + code + ")");
                },
                Revert = null
            });

            return list;
        }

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
            c.Step(Loc.T("rp.creating"));
            RegDword(RegistryHive.LocalMachine, @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\SystemRestore", "SystemRestorePointCreationFrequency", 0, c);
            string ps = "try { Enable-ComputerRestore -Drive 'C:\\' -ErrorAction Stop; " +
                        "Checkpoint-Computer -Description 'NauTilus Optimizer' -RestorePointType 'MODIFY_SETTINGS' -ErrorAction Stop; " +
                        "Write-Output 'OK' } catch { Write-Output ('ERR:' + $_.Exception.Message) }";
            string outp = RunHidden("powershell.exe", "-NoProfile -ExecutionPolicy Bypass -Command \"" + ps + "\"", 90000);
            if (outp != null && outp.IndexOf("OK", StringComparison.OrdinalIgnoreCase) >= 0)
                c.Ok(Loc.T("rp.ok"));
            else
                c.Warn(Loc.T("rp.fail"));
        }

        public static void Reboot()
        {
            RunHidden("shutdown.exe", "/r /t 5 /c \"NauTilus Optimizer\"", 4000);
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
            if (sb.Equals("True", StringComparison.OrdinalIgnoreCase)) { sbState = 1; sbDetail = Loc.T("win11.sb.on"); }
            else if (sb.Equals("False", StringComparison.OrdinalIgnoreCase)) { sbState = 2; sbDetail = Loc.T("win11.sb.off"); }
            else { sbState = 0; sbDetail = Loc.T("win11.sb.no"); }

            int cpuState; string cpuDetail;
            EvaluateCpu(cpu, arch, cores, clock, out cpuState, out cpuDetail);

            string gb = " GB";
            rep.Items.Add(Item(Loc.T("win11.item.ram"), ram > 0 ? ram + gb : Loc.T("win11.unknown"), ramOk ? 1 : 0));
            rep.Items.Add(Item(Loc.T("win11.item.disk"), disk > 0 ? disk + gb : Loc.T("win11.unknown"), diskOk ? 1 : 0));
            rep.Items.Add(Item(Loc.T("win11.item.tpm"), string.IsNullOrEmpty(tpm) ? Loc.T("win11.tpm.none") : (Loc.T("win11.tpm.ver") + tpm), tpmOk ? 1 : 0));
            rep.Items.Add(Item(Loc.T("win11.item.sb"), sbDetail, sbState));
            rep.Items.Add(Item(Loc.T("win11.item.cpu"), cpuDetail, cpuState));

            bool baseOk = ramOk && diskOk && tpmOk && sbState != 0;
            if (baseOk && cpuState == 1)
            {
                rep.Level = 1;
                rep.Verdict = (sbState == 2) ? Loc.T("win11.verdict.almost") : Loc.T("win11.verdict.ok");
            }
            else if (baseOk && cpuState == 2)
            {
                rep.Level = 2;
                rep.Verdict = Loc.T("win11.verdict.warn");
            }
            else
            {
                rep.Level = 0;
                rep.Verdict = Loc.T("win11.verdict.no");
            }
            return rep;
        }

        // ===================== COMPONENTES DEL SISTEMA =====================
        public static SysReport GetSystemInfo()
        {
            var rep = new SysReport();
            var data = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var disks = new List<string>();

            try
            {
                string script =
@"$ErrorActionPreference='SilentlyContinue'
function O($k,$v){ Write-Output ($k + '=' + $v) }
$cpu = Get-CimInstance Win32_Processor | Select-Object -First 1
O 'CPUName' (($cpu.Name -replace '\s+',' ').Trim())
O 'Cores' $cpu.NumberOfCores
O 'Threads' $cpu.NumberOfLogicalProcessors
O 'ClockMHz' $cpu.MaxClockSpeed
$cs = Get-CimInstance Win32_ComputerSystem
O 'RAMGB' ([math]::Round($cs.TotalPhysicalMemory/1GB,1))
$mem = @(Get-CimInstance Win32_PhysicalMemory)
O 'RAMModules' $mem.Count
O 'RAMSpeed' (($mem | Measure-Object -Property Speed -Maximum).Maximum)
$gpu = @(Get-CimInstance Win32_VideoController | Where-Object { $_.Name } | ForEach-Object { $_.Name })
O 'GPU' ($gpu -join ' / ')
try { Get-PhysicalDisk | ForEach-Object { O 'DISK' ($_.FriendlyName + '|' + $_.MediaType + '|' + [math]::Round($_.Size/1GB,0)) } } catch {}
$os = Get-CimInstance Win32_OperatingSystem
O 'OSCaption' $os.Caption
O 'OSBuild' $os.BuildNumber
$bb = Get-CimInstance Win32_BaseBoard
O 'Board' (($bb.Manufacturer + ' ' + $bb.Product).Trim())
";
                string tmp = Path.Combine(Path.GetTempPath(), "nautilus_sysinfo.ps1");
                File.WriteAllText(tmp, script, new System.Text.UTF8Encoding(false));
                string outp = RunHidden("powershell.exe", "-NoProfile -ExecutionPolicy Bypass -File \"" + tmp + "\"", 30000);
                try { File.Delete(tmp); } catch { }

                if (outp != null)
                    foreach (string raw in outp.Split('\n'))
                    {
                        string l = raw.Replace("\r", "").Trim();
                        int eq = l.IndexOf('=');
                        if (eq <= 0) continue;
                        string k = l.Substring(0, eq);
                        string v = l.Substring(eq + 1).Trim();
                        if (k.Equals("DISK", StringComparison.OrdinalIgnoreCase)) { if (v.Length > 0) disks.Add(v); }
                        else data[k] = v;
                    }
            }
            catch { }

            string cpuName = Get(data, "CPUName");
            int cores = (int)ParseD(data, "Cores");
            int threads = (int)ParseD(data, "Threads");
            int clock = (int)ParseD(data, "ClockMHz");
            double ram = ParseD(data, "RAMGB");
            int ramSpeed = (int)ParseD(data, "RAMSpeed");
            int ramMods = (int)ParseD(data, "RAMModules");
            string gpu = Get(data, "GPU");
            string osCap = Get(data, "OSCaption");
            string osBuild = Get(data, "OSBuild");
            string board = Get(data, "Board");
            rep.CurrentOs = osCap;

            string cpuVal = string.IsNullOrEmpty(cpuName) ? Loc.T("win11.unknown") : cpuName;
            if (cores > 0) cpuVal += "  ·  " + cores + " " + Loc.T("win11.cores") + (threads > 0 ? " / " + threads + " " + Loc.T("sys.threads") : "");
            if (clock > 0) cpuVal += "  ·  " + (clock / 1000.0).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + " GHz";
            rep.Items.Add(new SysItem { Name = Loc.T("sys.cpu"), Value = cpuVal });

            rep.Items.Add(new SysItem { Name = Loc.T("sys.gpu"), Value = string.IsNullOrEmpty(gpu) ? Loc.T("win11.unknown") : gpu });

            string ramVal = ram > 0 ? ram + " GB" : Loc.T("win11.unknown");
            if (ramSpeed > 0) ramVal += "  ·  " + ramSpeed + " MHz";
            if (ramMods > 0) ramVal += "  ·  " + ramMods + " " + Loc.T("sys.modules");
            rep.Items.Add(new SysItem { Name = Loc.T("sys.ram"), Value = ramVal });

            bool hasSsd = false;
            var sb = new System.Text.StringBuilder();
            foreach (string d in disks)
            {
                string[] parts = d.Split('|');
                string model = parts.Length > 0 ? parts[0] : "";
                string type = parts.Length > 1 ? parts[1] : "";
                string size = parts.Length > 2 ? parts[2] : "";
                if (type.IndexOf("SSD", StringComparison.OrdinalIgnoreCase) >= 0) hasSsd = true;
                if (sb.Length > 0) sb.Append("\n");
                sb.Append(model);
                if (!string.IsNullOrEmpty(type) && !type.Equals("Unspecified", StringComparison.OrdinalIgnoreCase)) sb.Append("  ·  " + type);
                if (!string.IsNullOrEmpty(size)) sb.Append("  ·  " + size + " GB");
            }
            rep.Items.Add(new SysItem { Name = Loc.T("sys.storage"), Value = sb.Length > 0 ? sb.ToString() : Loc.T("win11.unknown") });

            string osVal = string.IsNullOrEmpty(osCap) ? Loc.T("win11.unknown") : osCap;
            if (!string.IsNullOrEmpty(osBuild)) osVal += "  ·  build " + osBuild;
            rep.Items.Add(new SysItem { Name = Loc.T("sys.os"), Value = osVal });

            if (!string.IsNullOrEmpty(board))
                rep.Items.Add(new SysItem { Name = Loc.T("sys.board"), Value = board });

            string gu = (gpu ?? "").ToUpperInvariant();
            bool dedicated = gu.Contains("NVIDIA") || gu.Contains("GEFORCE") || gu.Contains("QUADRO") || gu.Contains("RADEON RX") || gu.Contains("INTEL ARC");
            string tier;
            if (dedicated && ram >= 15 && cores >= 6) tier = "gaming";
            else if (ram >= 8 && hasSsd && cores >= 4) tier = "office";
            else if (ram >= 8 && cores >= 4) tier = "everyday";
            else if (ram >= 4) tier = "basic";
            else tier = "limited";
            rep.Verdict = Loc.T("sys.verdict." + tier);
            rep.Level = (tier == "limited") ? 0 : (tier == "basic" ? 2 : 1);
            return rep;
        }

        private static void EvaluateCpu(string name, int arch, int cores, int clock, out int state, out string detail)
        {
            if (string.IsNullOrEmpty(name)) { state = 2; detail = Loc.T("win11.cpu.unknown"); return; }

            bool baseOk = arch >= 64 && cores >= 2 && clock >= 1000;
            string baseTxt = name + " - " + cores + " " + Loc.T("win11.cores") + " - " +
                             (clock / 1000.0).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + " GHz";

            if (!baseOk) { state = 0; detail = baseTxt + ". " + Loc.T("win11.cpu.baseFail"); return; }

            int intelGen = IntelCoreGeneration(name);
            if (intelGen > 0)
            {
                if (intelGen >= 8) { state = 1; detail = baseTxt + ". " + Loc.T("win11.cpu.intelOk").Replace("{n}", intelGen.ToString()); }
                else { state = 0; detail = baseTxt + ". " + Loc.T("win11.cpu.intelBad").Replace("{n}", intelGen.ToString()); }
                return;
            }

            int ryzen = AmdRyzenModel(name);
            if (ryzen > 0)
            {
                if (ryzen >= 2000) { state = 1; detail = baseTxt + ". " + Loc.T("win11.cpu.ryzenOk").Replace("{n}", ryzen.ToString()); }
                else { state = 0; detail = baseTxt + ". " + Loc.T("win11.cpu.ryzenBad").Replace("{n}", ryzen.ToString()); }
                return;
            }

            if (Regex.IsMatch(name, @"i[3579]-\d{3}([^0-9]|$)", RegexOptions.IgnoreCase))
            {
                state = 0; detail = baseTxt + ". " + Loc.T("win11.cpu.gen1"); return;
            }

            state = 2; detail = baseTxt + ". " + Loc.T("win11.cpu.unknownGen");
        }

        private static int IntelCoreGeneration(string name)
        {
            Match m = Regex.Match(name, @"i[3579]-(\d{4,5})", RegexOptions.IgnoreCase);
            if (!m.Success) return -1;
            string digits = m.Groups[1].Value;
            string genPart = digits.Substring(0, digits.Length - 3);
            int gen;
            return int.TryParse(genPart, out gen) ? gen : -1;
        }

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
            catch (Exception ex) { c.Warn("Service " + name + ": " + ex.Message); }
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
        public int State;
    }

    public sealed class Win11Report
    {
        public List<Win11Item> Items = new List<Win11Item>();
        public int Level;
        public string Verdict = "";
        public string CurrentOs = "";
    }

    public sealed class SysItem
    {
        public string Name;
        public string Value;
    }

    public sealed class SysReport
    {
        public List<SysItem> Items = new List<SysItem>();
        public int Level;
        public string Verdict = "";
        public string CurrentOs = "";
    }
}
