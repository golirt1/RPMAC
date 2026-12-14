// RPMac - Internationalization (i18n)
// Copyright (C) 2026 golirino - GPL-2.0-only. Ver LICENSE y NOTICE.
//
// Lightweight string lookup: no .resx files, no Visual Studio, no dependencies.
// Keys are the English strings themselves, so the existing code reads naturally
// and the fallback is always the original text.
//
// Usage:
//   I18n.SetLanguage("it");           // set current language
//   Text = I18n.T("Settings");        // get translated string
//   I18n.T("Fan {0}: ...", n, ...);   // format with args

using System;
using System.Collections.Generic;

namespace RPMac {

    static class I18n {

        static string _lang = "en";

        // English is the source language — the key itself IS the English text,
        // so the English dictionary is built implicitly (fallback returns the key).
        static readonly Dictionary<string, string> IT = new Dictionary<string, string> {
            // ---- Nav rail ----
            { "Fans", "Ventole" },
            { "Sensors", "Sensori" },
            { "Presets", "Preset" },
            { "Settings", "Impostazioni" },

            // ---- Fan modes ----
            { "Auto", "Auto" },
            { "Max", "Max" },
            { "Manual", "Manuale" },
            { "Curve", "Curva" },

            // ---- Fan card ----
            { "RPM", "RPM" },
            { "Sensor", "Sensore" },
            { "Apply RPM", "Applica RPM" },
            { "Apply curve", "Applica curva" },
            { "Copy to all fans", "Copia in tutte le ventole" },
            { "Highest temp (any sensor)", "Temp max (ogni sensore)" },
            { "{0:0}–{1:0} RPM range", "{0:0}–{1:0} range RPM" },
            { "Target {0:0} RPM · {1}", "Target {0:0} RPM · {1}" },
            { "controlled by RPMac", "controllato da RPMac" },
            { "controlled by the Mac", "controllato dal Mac" },

            // ---- Curve editor ----
            { "Drag a point to move it · double-click the graph to add one · right-click a point to remove it",
              "Trascina un punto per spostarlo · doppio clic sul grafico per aggiungerne uno · clic destro su un punto per rimuoverlo" },
            { "A curve needs at least two points.", "Una curva richiede almeno due punti." },
            { "Curve: needs at least two points.", "Curva: richiede almeno due punti." },
            { "Curve: pick a sensor first.", "Curva: seleziona prima un sensore." },
            { "Fan {0}: curve on · {1} · {2} points, {3:0}–{4:0} RPM", "Ventola {0}: curva attiva · {1} · {2} punti, {3:0}–{4:0} RPM" },
            { "Curve copied to {0} other fan.", "Curva copiata in {0} altra ventola." },
            { "Curve copied to {0} other fans.", "Curva copiata in altre {0} ventole." },
            { "{0} → {1:0}", "{0} → {1:0}" },

            // ---- History graph ----
            { "Last 5 minutes", "Ultimi 5 minuti" },
            { "Hottest sensor", "Sensore più caldo" },
            { "Fan RPM", "RPM ventola" },
            { "Hottest sensor  ", "Sensore più caldo  " },
            { "Fan RPM  ", "RPM ventola  " },

            // ---- Sensors page ----
            { "Live temperatures", "Temperature live" },
            { "All sensors (raw)", "Tutti i sensori (raw)" },
            { "No sensors detected.", "Nessun sensore rilevato." },
            { "None detected", "Non rilevati" },
            { "No known sensors detected on this Mac.", "Nessun sensore noto rilevato su questo Mac." },
            { "Every temperature key the SMC reports, including ones RPMac can't name.",
              "Ogni chiave di temperatura riportata dal SMC, incluse quelle che RPMac non sa nominare." },
            { "Some Macs expose sensors RPMac doesn't have a name for. Give one a name and it becomes a normal sensor: usable in curves, \"Highest temp\", the overlay, the tray and the CSV.",
              "Alcuni Mac espongono sensori per cui RPMac non ha un nome. Assegnane uno e diventerà un sensore normale: utilizzabile in curve, \"Temp max\", overlay, tray e CSV." },
            { "The list fills in once you press \"Show all sensors (raw)\" above.",
              "L'elenco si compila dopo aver premuto \"Mostra tutti i sensori (raw)\" sopra." },
            { "Detecting sensors… (raw, unverified list)", "Rilevamento sensori… (elenco raw non verificato)" },

            // ---- Custom sensor ----
            { "Name a sensor of your own", "Dai un nome a un sensore" },
            { "Add", "Aggiungi" },
            { "Remove", "Rimuovi" },
            { "Press \"Show all sensors (raw)\" first, then pick a key.",
              "Premi prima \"Mostra tutti i sensori (raw)\", poi scegli una chiave." },
            { "Give the sensor a name first.", "Dai prima un nome al sensore." },
            { "Show all sensors (raw)", "Mostra tutti i sensori (raw)" },

            // ---- Settings page ----
            { "Start with Windows", "Avvia con Windows" },
            { "Automatically opens the app at sign-in.", "Apre automaticamente l'app all'accesso." },
            { "Start minimized to tray", "Avvia minimizzato nel tray" },
            { "Launch hidden in the system tray (next to the clock).",
              "Avvia nascosto nel tray di sistema (accanto all'orologio)." },
            { "Show temperatures in °F", "Mostra temperature in °F" },
            { "Display temperatures in Fahrenheit instead of Celsius.",
              "Mostra le temperature in Fahrenheit invece di Celsius." },
            { "Smooth fan changes", "Variazioni graduali delle ventole" },
            { "Ignore tiny temperature wobbles and ease the fan down slowly, so a curve doesn't make it audibly hunt up and down.",
              "Ignora piccole oscillazioni di temperatura e riduce la ventola lentamente, così una curva non la fa cercare su e giù in modo udibile." },

            // ---- Emergency cooling ----
            { "Emergency cooling", "Raffreddamento di emergenza" },
            { "If any sensor reaches {0}, every fan goes to maximum until it cools down — whatever mode it's in.",
              "Se un sensore raggiunge {0}, tutte le ventole vanno al massimo finché non si raffredda — in qualsiasi modalità siano." },
            { "Trigger at", "Attiva a" },

            // ---- Emergency shutdown ----
            { "Emergency shutdown", "Spegnimento di emergenza" },
            { "Shut down at", "Spegni a" },
            { "Also shut down if a fan stalls", "Spegni anche se una ventola si ferma" },
            { "Below", "Sotto" },
            { "Command", "Comando" },
            { "shutdown.exe", "shutdown.exe" },
            { "For a machine nobody is watching. If the hottest sensor stays at {0} or above for {1} seconds — with the fans already at maximum — Windows is told to shut down cleanly instead of waiting for the CPU to cut power on its own.",
              "Per un computer non sorvegliato. Se il sensore più caldo resta a {0} o più per {1} secondi — con le ventole già al massimo — Windows viene spento in modo pulito invece di aspettare che la CPU tagli l'alimentazione da sola." },
            { "A dying fan can cook the machine long before any one sensor hits the limit above. This only counts a fan as stalled when it is being asked to spin faster than {0} RPM and reads below it anyway, for {1} seconds — so a fan that is idle on purpose never triggers it.",
              "Una ventola guasta può surriscaldare il computer molto prima che un sensore raggiunga il limite sopra. Una ventola viene considerata ferma solo quando le viene chiesto di girare a più di {0} RPM ma legge comunque sotto, per {1} secondi — così una ventola intenzionalmente ferma non lo attiva mai." },
            { "/s shuts down, /f forces programs to close, /t 30 waits 30 seconds first. During that wait you can still cancel it from a command prompt with  shutdown /a . Every shutdown RPMac starts is written to shutdown.log next to the CSV, so you can see why it happened.",
              "/s spegne, /f forza la chiusura dei programmi, /t 30 aspetta prima 30 secondi. Durante l'attesa puoi ancora annullarlo dal prompt dei comandi con  shutdown /a . Ogni spegnimento avviato da RPMac viene registrato in shutdown.log accanto al CSV, così puoi vedere perché è successo." },

            // ---- CSV logging ----
            { "Record to a CSV file", "Registra su file CSV" },
            { "Append every reading to history.csv, so you can look back at what ran hot during a game or a long render.",
              "Aggiunge ogni lettura a history.csv, per poter rivedere cosa si è surriscaldato durante un gioco o un render lungo." },
            { "Open the folder", "Apri la cartella" },
            { "Couldn't open the folder: ", "Impossibile aprire la cartella: " },

            // ---- Tray ----
            { "Show in tray", "Mostra nel tray" },
            { "Choose what the tray icon displays — the app icon, nothing, or a live temperature.",
              "Scegli cosa mostra l'icona nel tray — l'icona dell'app, niente, o una temperatura live." },
            { "App Icon", "Icona app" },
            { "None", "Niente" },
            { "Highest Temp", "Temp max" },
            { "Open", "Apri" },
            { "Quit", "Esci" },
            { "(no presets yet)", "(nessun preset)" },
            { "Toggle Overlay", "Attiva/disattiva overlay" },

            // ---- Overlay ----
            { "On-screen overlay", "Overlay a schermo" },
            { "Show fan RPM and temperatures on top of everything (top-right corner).",
              "Mostra RPM ventole e temperature sopra tutto (angolo in alto a destra)." },
            { "Overlay layout", "Layout overlay" },
            { "Vertical", "Verticale" },
            { "Horizontal", "Orizzontale" },
            { "Show in overlay", "Mostra nell'overlay" },

            // ---- Presets page ----
            { "Save your current fan setup as a profile and switch with one click.",
              "Salva la configurazione attuale delle ventole come profilo e cambialo con un clic." },
            { "SAVE CURRENT SETUP", "SALVA CONFIGURAZIONE" },
            { "Profile name (e.g. Gaming)", "Nome profilo (es. Gaming)" },
            { "No profiles yet. Set your fans up on the Fans page, then save the setup here.",
              "Nessun profilo. Configura le ventole nella pagina Ventole, poi salvi qui la configurazione." },
            { "Save", "Salva" },
            { "Active", "Attivo" },
            { "Applied preset: ", "Preset applicato: " },
            { "Type a name for the preset first.", "Digita prima un nome per il preset." },
            { "Saved preset: ", "Preset salvato: " },
            { "Deleted preset: ", "Preset eliminato: " },
            { "Apply on startup", "Applica all'avvio" },
            { "Apply on startup: ", "Applica all'avvio: " },
            { "Preset applied when RPMac launches. None restores the last-used settings.", "Preset applicato all'avvio di RPMac. Con «Niente» vengono ripristinate le ultime impostazioni." },

            // ---- Themes ----
            { "Theme", "Tema" },
            { "Theme: ", "Tema: " },
            { "Dark", "Scuro" },
            { "Light", "Chiaro" },
            { "Nature", "Natura" },
            { "Japan", "Giappone" },

            // ---- Status bar ----
            { "Starting…", "Avvio…" },
            { "Read-only on this hardware — ", "Sola lettura su questo hardware — " },
            { "Driver OK · ", "Driver OK · " },
            { "Resumed — settings reapplied · ", "Ripreso — impostazioni riapplicate · " },
            { "SMC recovered — settings reapplied · ", "SMC ripristinato — impostazioni riapplicate · " },
            { "SMC not responding — retrying · ", "SMC non risponde — nuovo tentativo · " },
            { "SMC not responding — change not applied. Retrying automatically.",
              "SMC non risponde — modifica non applicata. Nuovo tentativo automatico." },
            { "Start with Windows: enabled", "Avvio con Windows: attivo" },
            { "Start with Windows: disabled", "Avvio con Windows: disattivo" },
            { "Start minimized: on", "Avvio minimizzato: attivo" },
            { "Start minimized: off", "Avvio minimizzato: disattivo" },
            { "Temperatures: °F", "Temperature: °F" },
            { "Temperatures: °C", "Temperature: °C" },
            { "Smoothing: on", "Variazioni graduali: attive" },
            { "Smoothing: off", "Variazioni graduali: disattive" },
            { "Emergency cooling: on", "Raffreddamento di emergenza: attivo" },
            { "Emergency cooling: off", "Raffreddamento di emergenza: disattivo" },
            { "Emergency shutdown: on", "Spegnimento di emergenza: attivo" },
            { "Emergency shutdown: off", "Spegnimento di emergenza: disattivo" },
            { "Fan-stall shutdown: on", "Spegnimento per ventola ferma: attivo" },
            { "Fan-stall shutdown: off", "Spegnimento per ventola ferma: disattivo" },
            { "Recording stopped", "Registrazione fermata" },
            { "Overlay: on", "Overlay: attivo" },
            { "Overlay: off", "Overlay: disattivo" },
            { "Show in tray: ", "Mostra nel tray: " },
            { "Error: ", "Errore: " },

            // ---- Emergency shutdown messages ----
            { "EMERGENCY SHUTDOWN — ", "SPEGNIMENTO DI EMERGENZA — " },
            { "Emergency shutdown was triggered but shutdown.exe failed: ",
              "Spegnimento di emergenza attivato ma shutdown.exe ha fallito: " },
            { "RPMac is shutting this PC down", "RPMac sta spegnendo questo PC" },

            // ---- Read-only / errors ----
            { "⚠  Read-only mode", "⚠  Modalità sola lettura" },
            { "Couldn't open the I/O driver (InpOut).\nRun the app as administrator.",
              "Impossibile aprire il driver I/O (InpOut).\nEsegui l'app come amministratore." },

            // ---- T2: installing PawnIO ----
            { "This Mac has a T2 chip. RPMac reaches its SMC through PawnIO, a free signed driver by namazso (pawnio.eu) that isn't installed yet. This button runs PawnIO's official installer, which came with RPMac. PawnIO is provided as is, and you can remove it later from Settings > Apps.",
              "Questo Mac ha un chip T2. RPMac raggiunge il suo SMC tramite PawnIO, un driver gratuito e firmato di namazso (pawnio.eu) che non è ancora installato. Questo pulsante avvia l'installer ufficiale di PawnIO, incluso con RPMac. PawnIO è fornito così com'è e potrai rimuoverlo in seguito da Impostazioni > App." },
            { "Install PawnIO", "Installa PawnIO" },
            { "Installing PawnIO…", "Installazione di PawnIO…" },
            { "PawnIO is installed. Connecting to the T2…", "PawnIO è installato. Connessione al T2…" },
            { "PawnIO is installed. Restart Windows to finish, then open RPMac again.",
              "PawnIO è installato. Riavvia Windows per completare, poi riapri RPMac." },
            { "PawnIO couldn't be installed: ", "Impossibile installare PawnIO: " },
            { "PawnIO was installed but isn't running yet. Restart Windows, then open RPMac again.",
              "PawnIO è stato installato ma non è ancora attivo. Riavvia Windows, poi riapri RPMac." },
            { "PawnIO is installed but isn't running. Restart Windows; if RPMac still can't reach it, reinstall PawnIO from pawnio.eu.",
              "PawnIO è installato ma non è attivo. Riavvia Windows; se RPMac continua a non raggiungerlo, reinstalla PawnIO da pawnio.eu." },
            { "This Mac has a T2 chip, and RPMac reaches it through PawnIO, which needs 64-bit Windows 10 1809 or later.",
              "Questo Mac ha un chip T2 e RPMac lo raggiunge tramite PawnIO, che richiede Windows 10 1809 o successivo a 64 bit." },
            { "Install PawnIO from pawnio.eu; RPMac connects to the T2 by itself as soon as it's running.",
              "Installa PawnIO da pawnio.eu; RPMac si collega al T2 da solo appena è attivo." },
            { "{0} is not the official PawnIO {1} installer that came with RPMac. Install PawnIO from pawnio.eu instead.",
              "{0} non è l'installer ufficiale di PawnIO {1} incluso con RPMac. Installa PawnIO da pawnio.eu." },
            { "PawnIO's installer is already running. Wait for it to finish.",
              "L'installer di PawnIO è già in esecuzione. Attendi che finisca." },
            { "PawnIO's installer is still running. Wait for it to finish, then reopen RPMac.",
              "L'installer di PawnIO è ancora in esecuzione. Attendi che finisca, poi riapri RPMac." },
            { "an earlier PawnIO removal is still waiting for a restart. Restart Windows, then try again.",
              "una rimozione precedente di PawnIO attende ancora un riavvio. Riavvia Windows e riprova." },
            { "PawnIO is already installed. Restart Windows; if RPMac still can't reach it, reinstall PawnIO from pawnio.eu.",
              "PawnIO è già installato. Riavvia Windows; se RPMac continua a non raggiungerlo, reinstalla PawnIO da pawnio.eu." },
            { "PawnIO needs 64-bit Windows 10 1809 or later.", "PawnIO richiede Windows 10 1809 o successivo a 64 bit." },
            { "PawnIO's installer failed (code {0}: {1}).", "L'installer di PawnIO non è riuscito (codice {0}: {1})." },

            // ---- Sensor group names ----
            { "CPU", "CPU" },
            { "GPU", "GPU" },
            { "SYSTEM", "SISTEMA" },

            // ---- Sensor labels (CURATED) ----
            { "CPU (die)", "CPU (die)" },
            { "CPU (heatsink)", "CPU (dissipatore)" },
            { "CPU (proximity)", "CPU (prossimità)" },
            { "CPU (PECI)", "CPU (PECI)" },
            { "CPU A (die)", "CPU A (die)" },
            { "CPU A (heatsink)", "CPU A (dissipatore)" },
            { "CPU B (die)", "CPU B (die)" },
            { "CPU B (heatsink)", "CPU B (dissipatore)" },
            { "GPU (PECI)", "GPU (PECI)" },
            { "GPU 1 (die)", "GPU 1 (die)" },
            { "GPU 1 (heatsink)", "GPU 1 (dissipatore)" },
            { "GPU 1 (proximity)", "GPU 1 (prossimità)" },
            { "GPU 2 (die)", "GPU 2 (die)" },
            { "GPU 2 (heatsink)", "GPU 2 (dissipatore)" },
            { "GPU 2 (proximity)", "GPU 2 (prossimità)" },
            { "Memory", "Memoria" },
            { "Memory slot", "Slot memoria" },
            { "Memory 2", "Memoria 2" },
            { "Ambient", "Ambiente" },
            { "Ambient 2", "Ambiente 2" },
            { "Power (PCH)", "Potenza (PCH)" },
            { "Hard drive", "Hard disk" },
            { "Northbridge (die)", "Northbridge (die)" },
            { "Northbridge (proximity)", "Northbridge (prossimità)" },
            { "Northbridge (heatsink)", "Northbridge (dissipatore)" },
            { "Thunderbolt", "Thunderbolt" },
            { "Battery", "Batteria" },
            { "Wi-Fi", "Wi-Fi" },

            // ---- Language setting ----
            { "Language", "Lingua" },
            { "Choose the interface language.", "Scegli la lingua dell'interfaccia." },

            // ---- Status bar fragments ----
            { "Added ", "Aggiunto " },
            { "Removed ", "Rimosso " },
            { "FAN ", "VENTOLA " },
            { " isn't reading a temperature right now.", " non sta leggendo una temperatura in questo momento." },
            { " · hottest: ", " · più caldo: " },
            { " sensors", " sensori" },
            { " · updated ", " · aggiornato " },
            { "   ·   ", "   ·   " },
            { " fan", " ventola" },
            { " fans", " ventole" },
            { "Apply", "Applica" },
            { "Curve ", "Curva " },
            { "Fan ", "Ventola " },
            { ". Run  shutdown /a  to cancel.", ". Esegui  shutdown /a  per annullare." },
            { "\r\nRun  shutdown /a  to cancel.", "\r\nEsegui  shutdown /a  per annullare." },

            // ---- Format strings (temperature) ----
            // These contain format placeholders and are used as-is in both languages
            // (the °C/°F and numbers are universal)
        };

        // Simplified Chinese (zh-CN). Same keys as the Italian table above.
        static readonly Dictionary<string, string> ZH = new Dictionary<string, string> {
            // ---- Nav rail ----
            { "Fans", "风扇" },
            { "Sensors", "传感器" },
            { "Presets", "预设" },
            { "Settings", "设置" },

            // ---- Fan modes ----
            { "Auto", "自动" },
            { "Max", "最高" },
            { "Manual", "手动" },
            { "Curve", "曲线" },

            // ---- Fan card ----
            { "RPM", "RPM" },
            { "Sensor", "传感器" },
            { "Apply RPM", "应用转速" },
            { "Apply curve", "应用曲线" },
            { "Copy to all fans", "复制到所有风扇" },
            { "Highest temp (any sensor)", "最高温度（任意传感器）" },
            { "{0:0}–{1:0} RPM range", "{0:0}–{1:0} RPM 范围" },
            { "Target {0:0} RPM · {1}", "目标 {0:0} RPM · {1}" },
            { "controlled by RPMac", "由 RPMac 控制" },
            { "controlled by the Mac", "由 Mac 控制" },

            // ---- Curve editor ----
            { "Drag a point to move it · double-click the graph to add one · right-click a point to remove it",
              "拖动控制点可移动 · 双击图表添加控制点 · 右键点击控制点可删除" },
            { "A curve needs at least two points.", "曲线至少需要两个控制点。" },
            { "Curve: needs at least two points.", "曲线：至少需要两个控制点。" },
            { "Curve: pick a sensor first.", "曲线：请先选择传感器。" },
            { "Fan {0}: curve on · {1} · {2} points, {3:0}–{4:0} RPM", "风扇 {0}：曲线已启用 · {1} · {2} 个控制点，{3:0}–{4:0} RPM" },
            { "Curve copied to {0} other fan.", "曲线已复制到 {0} 个其他风扇。" },
            { "Curve copied to {0} other fans.", "曲线已复制到 {0} 个其他风扇。" },
            { "{0} → {1:0}", "{0} → {1:0}" },

            // ---- History graph ----
            { "Last 5 minutes", "最近 5 分钟" },
            { "Hottest sensor", "最热的传感器" },
            { "Fan RPM", "风扇转速" },
            { "Hottest sensor  ", "最热的传感器  " },
            { "Fan RPM  ", "风扇转速  " },

            // ---- Sensors page ----
            { "Live temperatures", "实时温度" },
            { "All sensors (raw)", "所有传感器（原始）" },
            { "No sensors detected.", "未检测到传感器。" },
            { "None detected", "未检测到" },
            { "No known sensors detected on this Mac.", "此 Mac 上未检测到已知传感器。" },
            { "Every temperature key the SMC reports, including ones RPMac can't name.",
              "SMC 报告的每一个温度键，包括 RPMac 无法命名的键。" },
            { "Some Macs expose sensors RPMac doesn't have a name for. Give one a name and it becomes a normal sensor: usable in curves, \"Highest temp\", the overlay, the tray and the CSV.",
              "有些 Mac 会提供 RPMac 叫不出名字的传感器。给它起个名字，它就会成为普通传感器：可用于曲线、「最高温度」、悬浮窗、托盘和 CSV。" },
            { "The list fills in once you press \"Show all sensors (raw)\" above.",
              "按下上方的「显示所有传感器（原始）」后，列表才会填充。" },
            { "Detecting sensors… (raw, unverified list)", "正在检测传感器…（原始，未验证列表）" },

            // ---- Custom sensor ----
            { "Name a sensor of your own", "为自己的传感器命名" },
            { "Add", "添加" },
            { "Remove", "移除" },
            { "Press \"Show all sensors (raw)\" first, then pick a key.",
              "请先按下「显示所有传感器（原始）」，然后选择一个键。" },
            { "Give the sensor a name first.", "请先为传感器命名。" },
            { "Show all sensors (raw)", "显示所有传感器（原始）" },

            // ---- Settings page ----
            { "Start with Windows", "开机启动" },
            { "Automatically opens the app at sign-in.", "登录时自动打开应用。" },
            { "Start minimized to tray", "启动时最小化到托盘" },
            { "Launch hidden in the system tray (next to the clock).",
              "在系统托盘（时钟旁）中隐藏启动。" },
            { "Show temperatures in °F", "以 °F 显示温度" },
            { "Display temperatures in Fahrenheit instead of Celsius.",
              "以华氏度而非摄氏度显示温度。" },
            { "Smooth fan changes", "风扇平滑调节" },
            { "Ignore tiny temperature wobbles and ease the fan down slowly, so a curve doesn't make it audibly hunt up and down.",
              "忽略微小的温度波动并缓慢降低转速，避免曲线让风扇声音忽高忽低。" },

            // ---- Emergency cooling ----
            { "Emergency cooling", "紧急降温" },
            { "If any sensor reaches {0}, every fan goes to maximum until it cools down — whatever mode it's in.",
              "如果任一传感器达到 {0}，所有风扇都会转到最高转速，直到温度降下来——无论处于哪种模式。" },
            { "Trigger at", "触发温度" },

            // ---- Emergency shutdown ----
            { "Emergency shutdown", "紧急关机" },
            { "Shut down at", "关机温度" },
            { "Also shut down if a fan stalls", "风扇停转时也关机" },
            { "Below", "低于" },
            { "Command", "命令" },
            { "shutdown.exe", "shutdown.exe" },
            { "For a machine nobody is watching. If the hottest sensor stays at {0} or above for {1} seconds — with the fans already at maximum — Windows is told to shut down cleanly instead of waiting for the CPU to cut power on its own.",
              "用于无人值守的机器。如果最热的传感器在风扇已达最高转速的情况下仍持续 {1} 秒不低于 {0}，就通知 Windows 正常关机，而不是等 CPU 自行断电。" },
            { "A dying fan can cook the machine long before any one sensor hits the limit above. This only counts a fan as stalled when it is being asked to spin faster than {0} RPM and reads below it anyway, for {1} seconds — so a fan that is idle on purpose never triggers it.",
              "故障风扇可能在某个传感器达到上面的上限之前很久就烧毁机器。只有当风扇被要求以高于 {0} RPM 旋转却仍读到低于该值，并持续 {1} 秒时，才判定为停转——因此故意停转的风扇永远不会触发。" },
            { "/s shuts down, /f forces programs to close, /t 30 waits 30 seconds first. During that wait you can still cancel it from a command prompt with  shutdown /a . Every shutdown RPMac starts is written to shutdown.log next to the CSV, so you can see why it happened.",
              "/s 关机，/f 强制关闭程序，/t 30 先等待 30 秒。等待期间仍可在命令提示符中用  shutdown /a  取消。RPMac 发起的每次关机都会写入 CSV 旁边的 shutdown.log，方便查看原因。" },

            // ---- CSV logging ----
            { "Record to a CSV file", "记录到 CSV 文件" },
            { "Append every reading to history.csv, so you can look back at what ran hot during a game or a long render.",
              "把每次读数追加到 history.csv，方便回看游戏或长时间渲染时哪些部件过热。" },
            { "Open the folder", "打开文件夹" },
            { "Couldn't open the folder: ", "无法打开文件夹：" },

            // ---- Tray ----
            { "Show in tray", "在托盘中显示" },
            { "Choose what the tray icon displays — the app icon, nothing, or a live temperature.",
              "选择托盘图标显示的内容——应用图标、不显示，或实时温度。" },
            { "App Icon", "应用图标" },
            { "None", "无" },
            { "Highest Temp", "最高温度" },
            { "Open", "打开" },
            { "Quit", "退出" },
            { "(no presets yet)", "（暂无预设）" },
            { "Toggle Overlay", "切换悬浮窗" },

            // ---- Overlay ----
            { "On-screen overlay", "屏幕悬浮窗" },
            { "Show fan RPM and temperatures on top of everything (top-right corner).",
              "在所有窗口之上显示风扇转速和温度（右上角）。" },
            { "Overlay layout", "悬浮窗布局" },
            { "Vertical", "纵向" },
            { "Horizontal", "横向" },
            { "Show in overlay", "在悬浮窗中显示" },

            // ---- Presets page ----
            { "Save your current fan setup as a profile and switch with one click.",
              "把当前风扇设置保存为配置，一键切换。" },
            { "SAVE CURRENT SETUP", "保存当前设置" },
            { "Profile name (e.g. Gaming)", "配置名称（例如 游戏）" },
            { "No profiles yet. Set your fans up on the Fans page, then save the setup here.",
              "暂无配置。在风扇页面设置好风扇，然后在这里保存。" },
            { "Save", "保存" },
            { "Active", "使用中" },
            { "Applied preset: ", "已应用预设：" },
            { "Type a name for the preset first.", "请先输入预设名称。" },
            { "Saved preset: ", "已保存预设：" },
            { "Deleted preset: ", "已删除预设：" },
            { "Apply on startup", "启动时应用" },
            { "Apply on startup: ", "启动时应用：" },
            { "Preset applied when RPMac launches. None restores the last-used settings.", "RPMac 启动时应用的预设。选择「无」则恢复上次使用的设置。" },

            // ---- Themes ----
            { "Theme", "主题" },
            { "Theme: ", "主题：" },
            { "Dark", "深色" },
            { "Light", "浅色" },
            { "Nature", "自然" },
            { "Japan", "日本" },

            // ---- Status bar ----
            { "Starting…", "正在启动…" },
            { "Read-only on this hardware — ", "此硬件为只读模式 — " },
            { "Driver OK · ", "驱动正常 · " },
            { "Resumed — settings reapplied · ", "已恢复 — 设置已重新应用 · " },
            { "SMC recovered — settings reapplied · ", "SMC 已恢复 — 设置已重新应用 · " },
            { "SMC not responding — retrying · ", "SMC 无响应 — 正在重试 · " },
            { "SMC not responding — change not applied. Retrying automatically.",
              "SMC 无响应 — 修改未应用。正在自动重试。" },
            { "Start with Windows: enabled", "开机启动：已启用" },
            { "Start with Windows: disabled", "开机启动：已禁用" },
            { "Start minimized: on", "启动时最小化：开" },
            { "Start minimized: off", "启动时最小化：关" },
            { "Temperatures: °F", "温度单位：°F" },
            { "Temperatures: °C", "温度单位：°C" },
            { "Smoothing: on", "平滑调节：开" },
            { "Smoothing: off", "平滑调节：关" },
            { "Emergency cooling: on", "紧急降温：开" },
            { "Emergency cooling: off", "紧急降温：关" },
            { "Emergency shutdown: on", "紧急关机：开" },
            { "Emergency shutdown: off", "紧急关机：关" },
            { "Fan-stall shutdown: on", "风扇停转关机：开" },
            { "Fan-stall shutdown: off", "风扇停转关机：关" },
            { "Recording stopped", "记录已停止" },
            { "Overlay: on", "悬浮窗：开" },
            { "Overlay: off", "悬浮窗：关" },
            { "Show in tray: ", "托盘显示：" },
            { "Error: ", "错误：" },

            // ---- Emergency shutdown messages ----
            { "EMERGENCY SHUTDOWN — ", "紧急关机 — " },
            { "Emergency shutdown was triggered but shutdown.exe failed: ",
              "已触发紧急关机，但 shutdown.exe 失败：" },
            { "RPMac is shutting this PC down", "RPMac 正在关闭此电脑" },

            // ---- Read-only / errors ----
            { "⚠  Read-only mode", "⚠  只读模式" },
            { "Couldn't open the I/O driver (InpOut).\nRun the app as administrator.",
              "无法打开 I/O 驱动（InpOut）。\n请以管理员身份运行应用。" },

            // ---- T2: installing PawnIO ----
            { "This Mac has a T2 chip. RPMac reaches its SMC through PawnIO, a free signed driver by namazso (pawnio.eu) that isn't installed yet. This button runs PawnIO's official installer, which came with RPMac. PawnIO is provided as is, and you can remove it later from Settings > Apps.",
              "此 Mac 带有 T2 芯片。RPMac 通过 PawnIO 访问其 SMC——PawnIO 是 namazso（pawnio.eu）提供的免费签名驱动，目前尚未安装。此按钮会运行随 RPMac 一同提供的 PawnIO 官方安装程序。PawnIO 按原样提供，日后可在「设置 > 应用」中卸载。" },
            { "Install PawnIO", "安装 PawnIO" },
            { "Installing PawnIO…", "正在安装 PawnIO…" },
            { "PawnIO is installed. Connecting to the T2…", "PawnIO 已安装。正在连接 T2…" },
            { "PawnIO is installed. Restart Windows to finish, then open RPMac again.",
              "PawnIO 已安装。请重启 Windows 完成安装，然后重新打开 RPMac。" },
            { "PawnIO couldn't be installed: ", "无法安装 PawnIO：" },
            { "PawnIO was installed but isn't running yet. Restart Windows, then open RPMac again.",
              "PawnIO 已安装但尚未运行。请重启 Windows，然后重新打开 RPMac。" },
            { "PawnIO is installed but isn't running. Restart Windows; if RPMac still can't reach it, reinstall PawnIO from pawnio.eu.",
              "PawnIO 已安装但未运行。请重启 Windows；如果 RPMac 仍无法连接，请从 pawnio.eu 重新安装 PawnIO。" },
            { "This Mac has a T2 chip, and RPMac reaches it through PawnIO, which needs 64-bit Windows 10 1809 or later.",
              "此 Mac 带有 T2 芯片，RPMac 通过 PawnIO 访问它；PawnIO 需要 64 位 Windows 10 1809 或更高版本。" },
            { "Install PawnIO from pawnio.eu; RPMac connects to the T2 by itself as soon as it's running.",
              "请从 pawnio.eu 安装 PawnIO；它一运行，RPMac 就会自动连接到 T2。" },
            { "{0} is not the official PawnIO {1} installer that came with RPMac. Install PawnIO from pawnio.eu instead.",
              "{0} 不是随 RPMac 提供的官方 PawnIO {1} 安装程序。请改为从 pawnio.eu 安装 PawnIO。" },
            { "PawnIO's installer is already running. Wait for it to finish.",
              "PawnIO 安装程序已在运行。请等待其完成。" },
            { "PawnIO's installer is still running. Wait for it to finish, then reopen RPMac.",
              "PawnIO 安装程序仍在运行。请等待其完成，然后重新打开 RPMac。" },
            { "an earlier PawnIO removal is still waiting for a restart. Restart Windows, then try again.",
              "此前的 PawnIO 卸载仍在等待重启。请重启 Windows 后再试。" },
            { "PawnIO is already installed. Restart Windows; if RPMac still can't reach it, reinstall PawnIO from pawnio.eu.",
              "PawnIO 已安装。请重启 Windows；如果 RPMac 仍无法连接，请从 pawnio.eu 重新安装 PawnIO。" },
            { "PawnIO needs 64-bit Windows 10 1809 or later.", "PawnIO 需要 64 位 Windows 10 1809 或更高版本。" },
            { "PawnIO's installer failed (code {0}: {1}).", "PawnIO 安装程序失败（代码 {0}：{1}）。" },

            // ---- Sensor group names ----
            { "CPU", "CPU" },
            { "GPU", "GPU" },
            { "SYSTEM", "系统" },

            // ---- Sensor labels (CURATED) ----
            { "CPU (die)", "CPU（核心）" },
            { "CPU (heatsink)", "CPU（散热片）" },
            { "CPU (proximity)", "CPU（邻近）" },
            { "CPU (PECI)", "CPU（PECI）" },
            { "CPU A (die)", "CPU A（核心）" },
            { "CPU A (heatsink)", "CPU A（散热片）" },
            { "CPU B (die)", "CPU B（核心）" },
            { "CPU B (heatsink)", "CPU B（散热片）" },
            { "GPU (PECI)", "GPU（PECI）" },
            { "GPU 1 (die)", "GPU 1（核心）" },
            { "GPU 1 (heatsink)", "GPU 1（散热片）" },
            { "GPU 1 (proximity)", "GPU 1（邻近）" },
            { "GPU 2 (die)", "GPU 2（核心）" },
            { "GPU 2 (heatsink)", "GPU 2（散热片）" },
            { "GPU 2 (proximity)", "GPU 2（邻近）" },
            { "Memory", "内存" },
            { "Memory slot", "内存插槽" },
            { "Memory 2", "内存 2" },
            { "Ambient", "环境" },
            { "Ambient 2", "环境 2" },
            { "Power (PCH)", "供电（PCH）" },
            { "Hard drive", "硬盘" },
            { "Northbridge (die)", "北桥（核心）" },
            { "Northbridge (proximity)", "北桥（邻近）" },
            { "Northbridge (heatsink)", "北桥（散热片）" },
            { "Thunderbolt", "雷雳" },
            { "Battery", "电池" },
            { "Wi-Fi", "Wi-Fi" },

            // ---- Language setting ----
            { "Language", "语言" },
            { "Choose the interface language.", "选择界面语言。" },

            // ---- Status bar fragments ----
            { "Added ", "已添加 " },
            { "Removed ", "已移除 " },
            { "FAN ", "风扇 " },
            { " isn't reading a temperature right now.", " 当前没有读取到温度。" },
            { " · hottest: ", " · 最热：" },
            { " sensors", " 个传感器" },
            { " · updated ", " · 已更新 " },
            { "   ·   ", "   ·   " },
            { " fan", " 个风扇" },
            { " fans", " 个风扇" },
            { "Apply", "应用" },
            { "Curve ", "曲线 " },
            { "Fan ", "风扇 " },
            { ". Run  shutdown /a  to cancel.", "。运行  shutdown /a  以取消。" },
            { "\r\nRun  shutdown /a  to cancel.", "\r\n运行  shutdown /a  以取消。" }
        };

        public static void SetLanguage(string lang) {
            if (lang == null) lang = "en";
            lang = lang.ToLowerInvariant();
            if (lang != "en" && lang != "it" && lang != "zh") lang = "en";
            _lang = lang;
        }

        public static string CurrentLanguage { get { return _lang; } }

        static Dictionary<string, string> CurrentDict {
            get {
                if (_lang == "it") return IT;
                if (_lang == "zh") return ZH;
                return null;  // en: key is the value
            }
        }

        /// <summary>
        /// Get the translated string for the given key (the English text).
        /// Falls back to the key itself if no translation is found.
        /// </summary>
        public static string T(string key) {
            if (key == null) return null;
            var dict = CurrentDict;
            if (dict != null) {
                string val;
                if (dict.TryGetValue(key, out val)) return val;
            }
            return key;  // fallback: English
        }

        /// <summary>
        /// Get a translated format string and apply string.Format with the given args.
        /// </summary>
        public static string T(string key, params object[] args) {
            return string.Format(T(key), args);
        }

        /// <summary>
        /// Returns true if the given language code is supported.
        /// </summary>
        public static bool IsSupported(string lang) {
            return lang == "en" || lang == "it" || lang == "zh";
        }
    }
}