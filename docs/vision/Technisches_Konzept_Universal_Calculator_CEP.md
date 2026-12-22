# Universal Calculator Framework
## Technisches Architekturkonzept und Calculator Engine Protocol (CEP) 1.0

| Merkmal | Wert |
|---|---|
| Version | 0.1 – Entwurf zur Abstimmung |
| Datum | 22.12.2026 |
| Projekt | Universal Calculator Framework (Arbeitstitel) |
| Ziel | Plattformübergreifende Emulator- und Simulator-Plattform |
| Primäre Anforderung | Vollständig unabhängige, gleichzeitig betreibbare Taschenrechnerinstanzen |
| Geplante Lizenz | MIT für eigenes Framework und Plugin-SDK; Fremdkomponenten separat |

**Status:** Architekturvorschlag mit normativem Entwurf der CEP-Schnittstelle. Noch keine implementierte oder freigegebene Spezifikation. Zahlenwerte zu Limits, Ressourcen und Tests sind initiale Designentscheidungen bzw. Abnahmeziele, keine bereits gemessenen Eigenschaften.

## Inhaltsverzeichnis

1. Zielsetzung und Anforderungen
2. Technologieentscheidungen
3. Systemarchitektur
4. Domänenmodell und Instanzfähigkeit
5. Gerätemodelle, Skins und Display
6. Auswahl von Emulator und Simulator
7. CEP 1.0: Protokoll und Plugin-Manifest
8. CEP 1.0: Methoden und Datentypen
9. Ausführung, Parallelität und Fehlerisolation
10. Native Schnittstelle und interne .NET-Adapter
11. Persistenz, Paketierung und Sicherheit
12. Lizenzierung
13. Implementierungsplan und Abnahmekriterien
14. Offene Entscheidungen und Referenzen

---

## 1. Zielsetzung und Anforderungen

Das Framework ermöglicht den Betrieb klassischer und moderner Taschenrechner unterschiedlicher Hersteller über ein einheitliches Frontend. Gerätedefinition, visuelle Darstellung, Eingabe- und Displaycontroller sowie Rechen- beziehungsweise Emulationslogik bleiben unabhängig austauschbar.

- **Emulator:** Führt kompatible Original-Firmware auf einer emulierten Hardware beziehungsweise einem nachgebildeten Prozessor aus.
- **Simulator:** Implementiert Bedienverhalten und Rechenfunktionen eigenständig, ohne Original-Firmware auszuführen. Funktionale Abweichungen werden transparent dokumentiert.
- **Engine:** Oberbegriff für Emulator- und Simulator-Backend.

### Funktionale Anforderungen

| ID | Anforderung | Priorität |
|---|---|---|
| F-01 | Unterschiedliche Modelle gleichzeitig betreiben, z. B. HP-35 und HP-48GX. | MUSS |
| F-02 | Mehrere Instanzen desselben Modells und derselben Engine-Version gleichzeitig betreiben. | MUSS |
| F-03 | Unabhängige Eingaben, Register, Speicher, Firmwarebindungen, Zeit, Display und Save States pro Instanz. | MUSS |
| F-04 | Emulatoren und Simulatoren über eine sprachneutrale Schnittstelle integrieren. | MUSS |
| F-05 | Bei gültiger Firmware und kompatibler Engine automatisch Emulationsmodus vorschlagen; bei fehlender Firmware Simulator anbieten, falls verfügbar. | MUSS |
| F-06 | Explizite Wahl des Betriebsmodus und der Engine zulassen; Modus sichtbar machen. | MUSS |
| F-07 | Geräteprofile und Skins unabhängig von Engines installieren und wechseln. | MUSS |
| F-08 | Segmentanzeigen und monochrome beziehungsweise farbige Grafikdisplays unterstützen. | MUSS |
| F-09 | Instanzbezogene Zustände sichern, wiederherstellen und klonen, soweit Engine unterstützt. | MUSS |
| F-10 | Einzelne Geräte starten, pausieren, zurücksetzen und schließen, ohne andere Geräte zu beeinflussen. | MUSS |
| F-11 | Mindestens ein Gerät ohne ROM als Simulator betreiben. | MUSS |
| F-12 | Gerätetypen, ROMs und Engines per Manifest entdecken und Kompatibilität prüfen. | MUSS |
| F-13 | Mehrere Ansichten eines Geräts zulassen, ohne eine zweite Engine-Instanz zu erzeugen. | SOLL |
| F-14 | Spätere Unterstützung von Mobilgeräten, WebAssembly und weiteren Herstellern. | SOLL |
| F-15 | IR-, serielle, USB- oder Netzwerkverbindungen zwischen ausgewählten Instanzen. | SPÄTER |

### Nichtfunktionale Anforderungen

- **Portabilität:** Windows, Linux und macOS als erste Zielplattformen; x64 und ARM64 als angestrebte Architekturvarianten.
- **Isolation:** Absturz, Endlosschleife oder nicht unterstützter Zustand einer Engine darf nicht die gesamte Anwendung oder andere isolierte Instanzen beenden.
- **Wartbarkeit:** Core und Verträge ohne Abhängigkeit von Avalonia. Fremd-Code wird hinter Engine-Adaptern gekapselt.
- **Erweiterbarkeit:** Neue Modelle benötigen bei passender Engine keine Änderung am Host-Quellcode. Neue Engine-Sprachen benötigen keine Änderungen am CEP.
- **Reproduzierbarkeit:** Virtuelle Zeit und Eingaben bilden einen reproduzierbaren Ablauf bei entsprechend deklarierten Engines. RTC und externe Ereignisse werden explizit modelliert.
- **Lizenztransparenz:** Keine pauschale Lizenzierung fremder Engines, Firmware oder Skins als MIT.
- **Sicherheit:** Plugins als ausführbarer Fremdcode behandeln; Datenpakete validieren, Risiken begrenzen.

### Abgrenzung des MVP

Der MVP konzentriert sich auf lokale Rechnerinstanzen, nicht auf Netzwerkdienste, einen Plugin-Marktplatz oder eine originalgetreue Kopie geschützter Produktoberflächen. Gerätebezogene Funktionen werden mit eigenständigen Skins abgebildet; exakte Reproduktionen erfordern eine gesonderte Rechteklärung. Ein Simulator darf zunächst nur einen dokumentierten Teil des Funktionsumfangs implementieren.

## 2. Technologieentscheidungen

| Bereich | Vorschlag |
|---|---|
| Host und Core | C#, .NET 10 LTS |
| GUI | Avalonia UI, MVVM, Custom Controls / DrawingContext |
| Displayrendering | Avalonia DrawingContext; bei Bedarf Skia |
| Geräte- und Skinbeschreibungen | JSON, unabhängig vom GUI-Framework |
| Engine-Protokoll | CEP 1.0, JSON-RPC 2.0 mit festgelegtem Nachrichtenformat |
| Desktop-Transport | Lokale Prozesse, stdin/stdout, UTF-8/NDJSON |
| Native Anbindung | Optionale C-ABI, P/Invoke/NativeLibrary |
| Managed Adapter | In-Process für eigene vertrauenswürdige Engines; optional |
| Browser | Später: WebAssembly-Adapter |
| Mobile | Später: fest mitgelieferte/registrierte Engines; keine Annahme frei nachladbarer Programme |
| Build und Tests | .NET CLI, CMake für native Adapter, xUnit, CI-Matrix |
| Dokumentation | Markdown; JSON Schema und Protokoll-Conformance-Suite in späteren Umsetzungsschritten |

C++20/Qt 6 wäre eine ebenfalls tragfähige Alternative, insbesondere für direkte native Integration. C#/Avalonia wird hier wegen der Entwicklungsproduktivität, MIT-Lizenz des GUI-Kerns und der Unabhängigkeit vom nativen Engine-Code bevorzugt. Die konkrete Performance ist noch zu messen.

## 3. Systemarchitektur

```mermaid
flowchart TD
    UI["Avalonia UI / MVVM"] --> IM["Instance Manager"]
    DM["Device Registry"] --> IM
    SK["Skin Registry"] --> UI
    RM["Firmware Store"] --> IM
    PM["Engine Catalog / Plugin Discovery"] --> IM
    IM --> A["Instance Context A"]
    IM --> B["Instance Context B"]
    IM --> C["Instance Context C"]
    A --> SA["Input / Display / State / Scheduler A"]
    B --> SB["Input / Display / State / Scheduler B"]
    C --> SC["Input / Display / State / Scheduler C"]
    SA --> EA["CEP Adapter A"]
    SB --> EB["CEP Adapter B"]
    SC --> EC["CEP Adapter C"]
    EA --> WA["Worker A: RPN Simulator"]
    EB --> WB["Worker B: RPN Simulator"]
    EC --> WC["Worker C: Emu48"]
    SS["State Store"] --- IM
```

Die Architektur trennt vier Bereiche:

1. **Presentation:** Hauptfenster, Geräteansichten, Skins, Eingabe-Hit-Testing, Displayrenderer. Kein direkter Zugriff auf Engine-internen Speicher.
2. **Application/Core:** Geräte- und Engine-Katalog, Instanzregistry, Lebenszyklus, Scheduling, Eingaberouting, Firmware- und State-Verwaltung.
3. **Contracts/Adapters:** Gemeinsame typisierte Host-Schnittstelle, CEP-Datentypen, Validierung, Transportadapter. Keine GUI-Abhängigkeit.
4. **Engines:** Eigenständige Implementierungen beziehungsweise Wrapper um bestehende Emulatoren. Keine Abhängigkeit von Host, Avalonia oder einer bestimmten Sprache.

### Zentrale Komponenten

| Komponente | Verantwortlichkeit |
|---|---|
| Instance Manager | Erstellt, registriert, schließt und restauriert Instanzen; zentrale Zuordnung von Identitäten. |
| Engine Catalog | Installierte Engine-Pakete und Versionen; liest Manifeste ohne Code auszuführen. |
| Engine Resolver | Prüft Geräteprofil, Modus, Protokollversion, Plattform, Firmware und Benutzerpräferenz. |
| Engine Worker Supervisor | Startet, überwacht und beendet externe Prozesse; verwaltet Fehler und Timeouts. |
| Instance Scheduler | Führt virtuelle Zeit pro Gerät fort; fairer Zugriff bei gemeinsamem Worker. |
| Input Router | Übersetzt Tastatur, Maus und Touch auf physische Key-IDs einer bestimmten Instanz. |
| Display Controller | Übernimmt atomare Frames, puffert letzten Zustand und meldet Änderungen. |
| Skin Renderer | Positioniert Bedienelemente, zeichnet unabhängiges Gehäuse und das Display. |
| Firmware Store | Verwaltet importierte, unveränderliche Firmware-Blobs und Hashwerte. |
| State Store | Persistiert individuelle Einstellungen und undurchsichtige Engine-Snapshots. |

## 4. Domänenmodell und Instanzfähigkeit

### 4.1 Identitäten

| Identität | Gültigkeit | Beispiel |
|---|---|---|
| ModelId | Globale, dauerhaft stabile Identität eines Geräteprofils | hp-35 |
| ProfileVersion | Version des funktionalen Gerätevertrags | 1 |
| EngineId | Stabile Paketidentität | org.calculator.nonpareil |
| EngineVersion | Konkrete Engine-/Adapter-Version | 1.0.0 |
| SkinId / SkinVersion | Visuelles Paket und Version | org.calculator.skin.hp35 / 1.0.0 |
| InstanceId | Persistente Host-UUID; pro eröffnetem Gerät genau eine | 90f4cb69-712e-4ac7-a2c2-9dd032dd4011 |
| ConnectionId | Transiente Host-Kennung eines Worker-/Transportkontexts | worker-17 |
| Generation | Host-seitiger Zähler eines neu gestarteten Transportkontexts | 3 |
| SessionId | Undurchsichtige vom Plugin erzeugte Kennung, nur innerhalb einer Verbindung gültig | s1 |

**Wichtig:** SessionId ist nicht global eindeutig, nicht an einen Skin gebunden und wird nicht persistiert. Der Host routet jede Engine-Operation anhand von (ConnectionId, Generation, SessionId). Eine Antwort einer alten Generation wird verworfen. InstanceId bleibt beim Wiederöffnen einer gespeicherten Instanz erhalten; beim Klonen wird eine neue UUID vergeben.

Ein Plugin-Paket ist kein laufendes Gerät. Eine Engine-Version kann mehrere Modelle unterstützen, und jede Modellwahl kann mehrere laufende Sessions erzeugen. Das Eröffnen eines weiteren Geräts erzeugt stets eine neue InstanceId und eine neue Session; das Öffnen einer zweiten Viewer-Ansicht derselben Instanz dagegen nicht.

### 4.2 Instanzkontext

```text
CalculatorInstance
  InstanceId
  DisplayName
  ModelId + ProfileVersion
  SkinId + SkinVersion
  EngineId + EngineVersion + EngineType
  FirmwareBindings[] (role, SHA-256)
  ConnectionId + Generation + SessionId    (nur zur Laufzeit)
  LifecycleState
  VirtualTimeUs
  SpeedFactor + PauseState
  InputState (physische Tasten, Quelle der Eingabe)
  LatestDisplaySnapshot + Revision
  StateLocation
  InstanceSettings
  CommandQueue / Cancellation
```

Die Instanz enthält alle veränderlichen Daten der Host-Seite. Register, RAM, Hardwarezustand, virtuelle Uhr, ggf. PRNG-Zustand und nichtflüchtiger Speicher in der Engine müssen ebenfalls sessionbezogen sein. Unveränderliche ROM-Bytes dürfen intern gemeinsam genutzt werden, sofern diese gemeinsame Nutzung die Geräte nicht koppelt. Beschreibbare Karten-Images, NVRAM-Dateien, temporäre Daten und Engine-Einstellungen müssen dagegen ausschließlich der Zielinstanz gehören. Ein Worker erhält ein eigenes temporäres Arbeitsverzeichnis; das installierte Engine-Paket bleibt unveränderlich. Bei gemeinsamem Worker ist der Speicher-Namespace explizit pro Session zu implementieren.

### 4.3 Standard: ein Worker-Prozess pro Instanz

Dies ist eine zentrale Designentscheidung für den Desktop-MVP. Viele historische Emulatoren wurden für genau ein Gerät pro Prozess geschrieben und verwenden globale Variablen oder statische Zustände.

- **MUSS:** Pro Instanz eine eigene Engine-Session und ein eigener veränderlicher Zustand.
- **STANDARD:** Ein eigener Worker-Prozess, selbst wenn zwei Instanzen dieselbe Engine-Version verwenden.
- **OPTIONAL:** Mehrere Sessions in einem Worker, nur wenn der Adapter native Instanzfähigkeit deklariert und durch die Conformance-Tests nachweist.
- **NICHT ZULÄSSIG:** Eine globale Engine-Instanz, ein globaler CalculatorState oder ein gemeinsamer Framebuffer für verschiedene Geräte.
- Native In-Process-Adapter ohne echte Instanzfähigkeit dürfen nicht mehrfach parallel im selben Host geladen werden. Mehrfaches Laden derselben Bibliothek garantiert keine getrennten globalen Variablen.

Beispiel mit vier geöffneten Geräten:

| InstanceId (Kurzform) | Modell | Modus | ConnectionId | SessionId |
|---|---|---|---|---|
| A | HP-35 | Simulator | worker-1 | s1 |
| B | HP-35 | Simulator | worker-2 | s1 |
| C | HP-48GX | Emulator | worker-3 | s1 |
| D | HP-35 | Emulator | worker-4 | s1 |

Dies sind vier unabhängige Rechner. Die identische lokale SessionId s1 ist zulässig, weil alle Verbindungen verschieden sind.

Bei einem geprüften Multi-Session-Worker könnten A und B stattdessen dieselbe ConnectionId verwenden, dann aber unterschiedliche SessionIds. Ein Absturz dieses Workers betrifft beide; daher bleibt die separate Ausführung der Normalfall.

### 4.4 Lebenszyklus

```mermaid
stateDiagram-v2
    [*] --> Creating
    Creating --> Paused: Session erfolgreich erstellt
    Creating --> Faulted: Fehler
    Paused --> Running: Start
    Running --> Paused: Pause
    Running --> Faulted: Workerfehler
    Paused --> Faulted: Workerfehler
    Faulted --> Creating: Wiederherstellen
    Running --> Closing: Schließen
    Paused --> Closing: Schließen
    Faulted --> Closing: Schließen
    Closing --> Closed
    Closed --> [*]
```

Start und Pause sind Zustände des Host-Schedulers, keine eigenständige Uhr im Plugin. Reset ist eine Operation innerhalb von Running oder Paused; für die Dauer des Resets wird die jeweilige Queue exklusiv bedient. Eine Engine beginnt nach session.create ohne fortlaufende virtuelle Zeit. Beim Schließen werden nur die Ressourcen der Zielinstanz freigegeben. Ein Worker wird erst beendet, wenn keine Session ihn mehr benutzt.

## 5. Gerätemodelle, Skins und Display

### 5.1 Drei getrennte Pakete

- **Device:** Funktionale Beschreibung eines konkreten Modells (Tasten, Display, Hardware-/Firmwareprofil, ggf. Modellrevisionen).
- **Skin:** Visuelle Beschreibung eines Geräteprofils (Hintergrund, Positionen, Farben, Displayregionen, Tastenflächen, visuelle Zustände), ausschließlich deklarativ.
- **Engine:** Ausführbarer Code; kennt Gerätefunktionen, aber weder Skin-Layout noch GUI-Toolkit.

Die Firmware bildet eine vierte, getrennt verwaltete Ressourcenklasse.

### 5.2 Geräteprofil

Beispiel eines absichtlich reduzierten Entwicklungsprofils. Das produktive HP-35-Profil muss alle Tasten und sämtliche Segment-IDs des tatsächlichen Geräts enthalten.

```json
{
  "schemaVersion": 1,
  "modelId": "hp-35",
  "profileVersion": 1,
  "manufacturer": "HP",
  "modelName": "HP-35",
  "input": {
    "keys": [
      {"id": "enter", "label": "ENTER"},
      {"id": "digit-1", "label": "1"},
      {"id": "digit-2", "label": "2"},
      {"id": "add", "label": "+"}
    ]
  },
  "displays": [
    {
      "displayId": "main",
      "type": "segments",
      "segmentIds": ["digit.0.a", "digit.0.b", "digit.0.c"]
    }
  ]
}
```

Key-IDs bezeichnen physische Bedienelemente pro Geräteprofil, nicht universelle mathematische Aktionen. Ein Engine-Adapter bildet dieselbe Key-ID je nach Hardware auf eine Tastaturmatrix oder Simulatorlogik ab. SHIFT und andere Modifikatortasten sind separate physische Keys. Gerätespezifische Mehrfachbelegung verarbeitet die Engine.

Ein Skin referenziert ModelId und ProfileVersion, Key-IDs und Display-/Segment-IDs. Normalisierte Rechtecke werden im Intervall 0..1 bezogen auf die Skin-Designfläche definiert. Bei einem Skin-Wechsel bleiben SessionId, virtueller Zustand und Eingabequeue unverändert. Kein Asset ist ausführbarer Code.

### 5.3 Display-Vertrag

CEP trennt Descriptor (statische Eigenschaften) und Snapshot (dynamischer Zustand). Eine Session kann mehrere Displays besitzen. Metadaten werden nach Session-Erstellung validiert und bleiben in CEP 1.0 bis zur Freigabe der Session unverändert.

Segmentanzeigen benutzen symbolische IDs. Bitmap-Displays nutzen explizite Pixelparameter. Statussymbole, Cursor und andere Anzeigen werden, sofern nicht bereits Teil des Pixelbildes, über definierte Annunciator-IDs abgebildet. Der Host darf keine Anzeige aus dem Rechenergebnis erraten.

| Format | Bytes / Kodierung |
|---|---|
| segments | Liste aktiver, im Descriptor deklarierter Segment-IDs; nicht genannte IDs aus |
| mono1 | 1 Bit pro Pixel, MSB zuerst innerhalb jedes Bytes; 1 = aktiv |
| gray8 | 1 Byte pro Pixel; 0 = schwarz, 255 = weiß |
| rgb565 | 2 Bytes pro Pixel; 16-Bit Little Endian, R5/G6/B5 |
| rgba8888 | 4 Bytes pro Pixel; R, G, B, A; nicht vormultipliziert |

Bitmaps sind top-down und zeilenweise gespeichert. Der erste Pixel ist links oben. strideBytes ist explizit; Länge = strideBytes × height. Bei mono1 gilt strideBytes ≥ ceil(width/8). Bei anderen Pixelformaten gilt strideBytes ≥ width × Bytes pro Pixel. Paddingbytes werden ignoriert. Farben, Hintergrund, Kontrast, Skalierung und Segmentgeometrien sind Sache des Renderers. Binäre Daten werden im MVP Base64-kodiert; große Blobs für Firmware und Status verwenden ein Chunk-Protokoll.

## 6. Auswahl von Emulator und Simulator

Der Resolver bestimmt zulässige Kandidaten aus ModelId, ProfileVersion, installiertem Engine-Paket, Plattform und bestätigter CEP-Kompatibilität. Firmware ist eine Liste von nach Rolle benannten Blobs, damit auch Geräte mit mehreren ROM-Chips abgebildet werden können.

| Situation | Verhalten im Modus Auto |
|---|---|
| Kompatible Emulator-Engine und vollständige, validierte Firmware | Emulator bevorzugen |
| Kein Firmware-Import für dieses Modell | Simulator anbieten, sofern verfügbar |
| Firmware vorhanden, aber Hash, Größe oder Modell nicht kompatibel | Fehler anzeigen; ausdrücklich Simulatorwahl anbieten, nicht still wechseln |
| Emulator nicht für die Plattform verfügbar | Hinweis, Simulatorwahl anbieten |
| Weder passender Emulator noch Simulator | Gerät ist nicht startbar; Voraussetzungen angeben |

Expliziter Emulator-Modus setzt gültige Firmware und passende Engine voraus. Expliziter Simulator-Modus erhält keine Original-Firmware. Der ausgewählte Modus bleibt pro Instanz bis zum Schließen oder expliziten Neuaufbau fest. Ein Wechsel zwischen Emulator und Simulator ist kein Skin-Wechsel und impliziert keine kompatiblen Save States.

Firmware wird zunächst importiert, lokal anhand von SHA-256 und Größe identifiziert und einer Geräte-/Engine-Rolle zugeordnet. Ein Hash-Match bestätigt bekannte Bytes, nicht urheberrechtliche Berechtigungen. Die Runtime-Engine hat das letzte Wort über technische Kompatibilität.

## 7. CEP 1.0: Protokoll und Plugin-Manifest

Im folgenden Entwurf bedeutet **MUSS** eine verpflichtende Implementierungsvorgabe; **SOLL** bedeutet eine Empfehlung, deren Abweichung dokumentiert wird; **OPTIONAL** ist ausgehandelte Funktionalität. CEP definiert Nachrichten und deren Semantik; JSON-RPC definiert die RPC-Hülle, nicht dieses Fachprotokoll.

### 7.1 Transportprofil stdio-ndjson-v1 (Desktop-MVP)

- Host = JSON-RPC-Client; Engine = Server. Kommunikation über stdin (Host → Engine) und stdout (Engine → Host).
- Jede Nachricht ist genau ein JSON-Objekt, UTF-8 ohne BOM, kompakt in einer Zeile, abgeschlossen durch LF. CRLF darf akzeptiert werden. Mehrzeilige Formatierung in Beispielen dient nur der Lesbarkeit.
- stdout ausschließlich für Protokollnachrichten; Logs ausschließlich über stderr. Host liest beide Streams asynchron und begrenzt Logmengen.
- JSON-RPC-Version ist "2.0"; CEP-Version ist separat. Jede reguläre Anfrage enthält method, params als Objekt und eine eindeutige String-id. Antworten haben dieselbe id und genau eines von result oder error.
- CEP-Clients nutzen im MVP keine Notifications, keine Batch-Anfragen und keine serverinitiierten RPCs. Andere JSON-RPC-Clients sind kein Kompatibilitätsziel. Unzulässige CEP-Anfrageformen werden abgewiesen; für JSON-RPC-Notifications wird keine Antwort erzeugt, entsprechend der RPC-Semantik.
- Pro Verbindung höchstens eine laufende Host-Anfrage. Mehrere unabhängige Verbindungen dürfen parallel laufen. Multi-Session-Worker nutzen einen fairen Verbindungsmultiplexer.
- Initiales Nachrichtenlimit: 8 MiB je Zeile (UTF-8-Bytes ohne LF). Engine und Host müssen das bei der Initialisierung vereinbarte kleinere Limit beachten; Mindestwert für CEP 1.0: 1 MiB. Bei Überschreitung gilt ein Protokollfehler; Verbindung wird beendet. Große Binärdaten nutzen Chunks.
- Keine automatische Wiederholung von fehlgeschlagenen oder zeitüberschrittenen mutierenden Operationen. Die ursprüngliche Ausführung könnte erfolgt sein.
- JSON-Objekte dürfen keine doppelten Property-Namen enthalten. Mandatory-Felder müssen vorhanden und typkorrekt sein, null ist nur explizit erlaubt. Unbekannte zusätzliche Felder ignorieren kompatible Features; unbekannte Pflichtfunktionen müssen abgewiesen werden.

### 7.2 Versionierung und Handshake

ProtocolVersion ist eine Zeichenkette "major.minor". Unterschiedliche Major-Versionen sind inkompatibel. Die Minor-Version darf kompatible optionale Felder/Funktionen ergänzen, nicht die Bedeutung bestehender Felder verändern.

- Host liest Manifest und filtert auf Platform-RID (z. B. win-x64, linux-arm64, osx-arm64) sowie angekündigte Protokollversionen.
- Host startet Worker und sendet als erste Anfrage engine.initialize mit den **explizit** unterstützten Versionen. Engine wählt eine gemeinsame Version; bei keiner Übereinstimmung Fehler -32001.
- Engine antwortet mit ihrer Identität, unterstützten Bindings und tatsächlichen Limits. Host vergleicht diese mit dem Manifest. Abweichungen bei Identität oder benötigtem Binding führen zum Abbruch; die laufende Engine darf weniger optionale Fähigkeiten als angekündigt anbieten.
- Nach erfolgreicher Initialisierung können Blobs und Sessions verwaltet werden. engine.describe liefert denselben Vertragsstand erneut. Eine zweite engine.initialize-Anfrage auf derselben Verbindung ist unzulässig.

### 7.3 Beispiel-Manifest

Beispiel für einen geplanten Adapter; Modelle, Versionsnummern und Fähigkeiten sind exemplarisch, keine fertig implementierten Adaptereigenschaften.

```json
{
  "schemaVersion": 1,
  "id": "org.calculator.nonpareil",
  "name": "Nonpareil adapter",
  "version": "1.0.0",
  "license": "GPL-2.0-only",
  "protocolVersions": ["1.0"],
  "bindings": [
    {
      "modelId": "hp-35",
      "profileVersion": 1,
      "engineType": "emulator",
      "firmwarePolicy": "required"
    },
    {
      "modelId": "hp-15c",
      "profileVersion": 1,
      "engineType": "emulator",
      "firmwarePolicy": "required"
    }
  ],
  "runtime": {
    "transport": "stdio-ndjson-v1",
    "maxSessions": 1,
    "entryPoints": {
      "win-x64": {"file": "bin/win-x64/engine.exe", "args": []},
      "linux-x64": {"file": "bin/linux-x64/engine", "args": []},
      "osx-arm64": {"file": "bin/osx-arm64/engine", "args": []}
    }
  }
}
```

Ein Binding wird eindeutig durch ModelId, ProfileVersion und EngineType identifiziert. Ein Paket kann mehrere Bindings sowie Emulator- und Simulatorvarianten anbieten. EngineType ist "emulator" oder "simulator"; firmwarePolicy ist "required" für original-firmwarebasierte Emulatoren bzw. "none" für Simulatoren. Erweiterungen für Engines mit freier, eingebetteter Firmware sind später explizit zu definieren.

Entry-Point-Pfade sind relativ zum Paket, werden validiert und dürfen dessen Verzeichnis nicht verlassen. Args werden als separate Argumente ohne Shell ausgeführt. Die Plattformkennung folgt im Desktop-Host dem .NET Runtime Identifier; der Protokollvertrag ist dadurch nicht .NET-gebunden.

## 8. CEP 1.0: Methoden und Datentypen

### 8.1 Typkonventionen

In den folgenden Tabellen bezeichnet T? ein optionales Feld (nicht vorhanden, wenn nicht genutzt), T|null ein erforderliches Feld mit zulässigem null. List<T> steht für ein JSON-Array, object für ein JSON-Objekt. Alle Integer sind nichtnegative, exakt darstellbare JSON-Ganzzahlen bis 2^53−1, sofern kein anderer Wertebereich genannt ist. IDs sind nichtleere, case-sensitive Strings (max. 128 UTF-8-Bytes), Hashes 64 kleingeschriebene hexadezimale Zeichen für SHA-256, UUID im üblichen Textformat. Versionsstrings dürfen nicht leer sein. Bytefolgen im JSON sind Standard-Base64 mit Padding, ohne Zeilenumbrüche.

Jede Methode liefert ein JSON-Objekt als result. Bei erfolgreichen Operationen ohne weitere Nutzdaten gilt {"ok":true}. Ein Fehler liefert error, niemals gleichzeitig result. Zeitwerte sind Integer in Mikrosekunden; Dauerangaben sind nicht Wandzeit. Negative Codes sind ganzzahlige JSON-RPC-Fehlermeldungen.

### 8.2 Engine-Methoden

| Methode | params | result / Verhalten |
|---|---|---|
| engine.initialize | protocolVersions: List<string>, maxMessageBytes: integer | EngineInfo; genau einmal zu Beginn, gemeinsame Version und Limits wählen |
| engine.describe | {} | EngineInfo der initialisierten Verbindung |
| engine.shutdown | {} | {"ok":true}; nur wenn keine Session existiert; nach Antwort regulär beenden |

**EngineInfo**

| Feld | Typ / Semantik |
|---|---|
| protocolVersion | string, ausgehandelte CEP-Version |
| engineId | string |
| engineVersion | string |
| maxSessions | integer ≥ 1 |
| bindings | List<BindingInfo> |
| limits | LimitInfo |

**BindingInfo**

| Feld | Typ / Semantik |
|---|---|
| modelId | string |
| profileVersion | integer ≥ 1 |
| engineType | "emulator" oder "simulator" |
| firmwarePolicy | "required" oder "none" |
| firmwareRequirements | List<FirmwareRequirement>; leer für Simulator |
| capabilities | CapabilityInfo |

**FirmwareRequirement:** role (eindeutig pro Binding), minBytes, maxBytes, acceptedSha256 (Liste bekannter akzeptierter Hashes). In CEP 1.0 sind alle angegebenen Rollen erforderlich. Eine leere Hashliste erlaubt der Engine eine eigene dokumentierte Inhaltsvalidierung; sie ist keine pauschale Freigabe unbekannter Firmware. Host prüft bekannte Hashes, die Engine prüft zusätzlich die technische Kompatibilität.

**CapabilityInfo:** saveState (boolean), deterministicExecution (boolean), supportsKeyChord (boolean). Bei saveState=false sind state.save und state.load als nicht unterstützte Feature-Aufrufe zu behandeln. Determinismus gilt nur bei identischem Startzustand, gleicher Firmware, gleicher Implementierung, gleichen Zeit-/Eingabefolgen und gegebenenfalls gleicher vorgegebener Zeitbasis. Weitere Peripherie-Fähigkeiten werden in späteren CEP-Versionen ergänzt.

**LimitInfo:** maxMessageBytes (1..8 MiB), maxBlobBytes, maxTotalBlobBytes, maxChunkBytes, maxAdvanceUs (positiv), maxFrameBytes; alle Limits in Bytes oder explizit angegebenen Mikrosekunden. Vorgeschlagene Anfangswerte: 8 MiB / 64 MiB pro Blob / 128 MiB je Verbindung / 256 KiB pro Chunk / 100.000 µs pro Advance / 4 MiB rohes Framebudget je Session. Limits müssen zueinander konsistent sein und alle für deklarierte Bindings erforderlichen Ressourcen zulassen. Der Host kann strengere Ressourcenlimits durchsetzen. Ausgehandelte oder veröffentlichte Limits gelten auch für Responses.

Handshake-Beispiel für einen geplanten RPN-Simulator:

```json
{"jsonrpc":"2.0","id":"1","method":"engine.initialize","params":{"protocolVersions":["1.0"],"maxMessageBytes":8388608}}
```

```json
{
  "jsonrpc": "2.0",
  "id": "1",
  "result": {
    "protocolVersion": "1.0",
    "engineId": "org.calculator.rpn",
    "engineVersion": "1.0.0",
    "maxSessions": 1,
    "bindings": [
      {
        "modelId": "hp-35",
        "profileVersion": 1,
        "engineType": "simulator",
        "firmwarePolicy": "none",
        "firmwareRequirements": [],
        "capabilities": {
          "saveState": true,
          "deterministicExecution": true,
          "supportsKeyChord": false
        }
      }
    ],
    "limits": {
      "maxMessageBytes": 8388608,
      "maxBlobBytes": 67108864,
      "maxTotalBlobBytes": 134217728,
      "maxChunkBytes": 262144,
      "maxAdvanceUs": 100000,
      "maxFrameBytes": 4194304
    }
  }
}
```

### 8.3 Blob-Methoden (Firmware und Save States)

Blobs haben verbindungslokale, undurchsichtige IDs und sind unabhängig von Geräteidentitäten. Upload erfolgt in Blöcken, damit keine plattformspezifischen Dateipfade oder sehr großen JSON-Nachrichten nötig sind. Die Engine speichert Blobs lokal im Speicher oder einem isolierten temporären Verzeichnis.

| Methode | params | result / Verhalten |
|---|---|---|
| blob.begin | sizeBytes, sha256 | blobId; reserviert ein Upload-Objekt, Size/Quota vorab prüfen |
| blob.write | blobId, offset, data (Base64) | receivedBytes; offset muss bisher empfangener Bytezahl entsprechen, keine Lücken oder Überschreibungen |
| blob.commit | blobId | BlobRef; prüft exakte Länge und SHA-256; macht Blob unveränderlich |
| blob.read | blobId, offset, length | data, offset, eof; nur committed; length 1..maxChunkBytes; am Ende ggf. weniger Bytes |
| blob.release | blobId | {"released":true/false}; auch unvollständiges Upload-Objekt freigeben, idempotent |

BlobRef = {blobId:string, sizeBytes:integer, sha256:string}. Bei blob.read ist offset ≤ sizeBytes; offset = sizeBytes liefert leere Daten und eof=true. blob.write akzeptiert nur nichtleere Chunks ≤ maxChunkBytes und nicht über die reservierte Größe hinaus. Empfangene Bytes bleiben bei fehlgeschlagener Schreiboperation unverändert. blob.commit mit falscher Länge oder Hash meldet Fehler; Host gibt das Objekt frei. Ein bereits erfolgreich committed Blob bleibt unverändert. Überschrittene Quotas werden mit -32008 gemeldet.

Firmware-Blobs bleiben bis zum erfolgreichen session.create beim Upload-Besitzer. Die Engine übernimmt erforderliche Daten intern vor der Antwort; der Host kann anschließend die Blob-Handles freigeben. Intern geteilte unveränderliche Daten müssen referenzgezählt oder gleichwertig verwaltet sein. Das Löschen eines Upload-Handles darf nie eine aktive Session beschädigen.

state.save erzeugt einen committed Blob, dessen Transfer-Handle der Host nach Download und Hashprüfung freigibt. state.load liest einen committed Upload-Blob vor der Antwort. Connection-Ende gibt alle verbleibenden Upload-/Download-Handles frei. Der Host verwendet keine Blob-ID einer anderen Verbindung.

### 8.4 Session-Methoden

| Methode | params | result / Semantik |
|---|---|---|
| session.create | instanceId, modelId, profileVersion, engineType, firmware: List<FirmwareBinding>, options? | sessionId, guestTimeUs, capabilities; neue Session bei virtueller Zeit 0 |
| session.destroy | sessionId | {"ok":true}; gibt ausschließlich die Zielsession frei |
| session.reset | sessionId | guestTimeUs, displayRevision; neuer Boot-Zustand, virtuelle Zeit 0, sämtliche Tasten losgelassen |
| session.advance | sessionId, durationUs | advancedUs, guestTimeUs, displayRevision; synchroner, begrenzter Ausführungsabschnitt |

FirmwareBinding = {role:string, blobId:string}. Eine Firmware-Rolle darf nur einmal erscheinen. Bei Simulator ist firmware=[] erforderlich. Bei Emulator müssen alle erwarteten Rollen committed und kompatibel sein. Fehlende Firmware führt zu -32004, inkompatible zu -32005.

options (optional): {initialUnixTimeMs?:integer} für Engines mit RTC und {seed?:integer} für deterministische PRNG-Initialisierung. Nicht unterstützte Optionen dürfen nicht unbemerkt die Semantik verändern: Engine muss sie mit einem dokumentierten Fehler ablehnen, wenn sie nicht erfüllbar sind. Für den MVP gelten keine weiteren standardisierten options.

session.create darf kein bereits laufendes Gerät verändern. InstanceId muss innerhalb derselben Verbindung eindeutig sein; ein erneuter Create mit bereits aktiver InstanceId ist ein Konflikt (-32011). SessionIds werden innerhalb einer Verbindung nicht erneut vergeben. Die tatsächlichen Capabilities der Session dürfen die beim Handshake angegebenen Fähigkeiten nicht erweitern.

session.reset ist ein Neustart gemäß Geräteprofil; flüchtige Zustände werden zurückgesetzt, modelltypischer nichtflüchtiger Benutzerspeicher bleibt erhalten, sofern das Profil dies vorsieht. Ein späteres Factory Reset wird als eigene Operation definiert. Nach reset beginnt die virtuelle Zeit bei 0. Die Displayrevision bleibt monoton.

session.advance: 1 ≤ durationUs ≤ maxAdvanceUs. Auf Erfolg gilt advancedUs = durationUs exakt und guestTimeUs = vorherige guestTimeUs + advancedUs. Engine trägt ggf. Bruchteile CPU-Zyklen über Aufrufe hinweg. Die Engine darf zwischen Advance-Aufrufen keine virtuelle Zeit fortschreiben. Sie muss auch Timer fortschreiben, wenn keine Taste gedrückt wird. Lange Programmausführungen werden schrittweise abgearbeitet. Host verhindert Überlauf des Zeitwerts.

Beispiel: Zwei Instanzen mit derselben Engine werden je in einem Worker initialisiert. Beide erhalten lokal dieselbe SessionId, aber getrennte InstanceIds.

```json
{"jsonrpc":"2.0","id":"2","method":"session.create","params":{"instanceId":"90f4cb69-712e-4ac7-a2c2-9dd032dd4011","modelId":"hp-35","profileVersion":1,"engineType":"simulator","firmware":[]}}
```

```json
{"jsonrpc":"2.0","id":"2","result":{"sessionId":"s1","guestTimeUs":0,"capabilities":{"saveState":true,"deterministicExecution":true,"supportsKeyChord":false}}}
```

Die zweite Verbindung darf erneut Request-ID "2" und SessionId "s1" verwenden. Der Host unterscheidet beide anhand von ConnectionId und InstanceId.

### 8.5 Eingabe-Methoden

| Methode | params | result |
|---|---|---|
| input.keyDown | sessionId, keyId | {"ok":true}; physische Taste in gedrückten Zustand versetzen |
| input.keyUp | sessionId, keyId | {"ok":true}; physische Taste freigeben |
| input.releaseAll | sessionId | {"ok":true}; alle Tasten der Zielsession freigeben |

Key-IDs müssen im gegebenen Profil definiert sein. Doppelte Down-/Up-Ereignisse für denselben Zustand sind No-ops. Unterstützt die Engine keine gleichzeitigen Tasten, wird eine zweite, unterschiedliche gedrückte Taste mit -32012 abgewiesen, ohne die erste zu beeinflussen. Ein KeyDown wird vor dem nächsten Advance angewendet. Wiederholungen und die Wirkung eines gehaltenen Keys ergeben sich aus dem jeweiligen Geräteverhalten, nicht aus ungefilterten Host-Tastaturwiederholungen.

Bei mehreren Eingabequellen (Tastatur, Touch, Maus oder zwei Ansichten desselben Geräts) verwaltet der Host referenzierte Tastenzustände; erst die letzte Freigabe einer physischen Taste erzeugt KeyUp. Bei Fokusverlust, Verbindungswechsel oder Zerstören einer View wird deren Eingabequelle freigegeben. Hintergrundgeräte können weiterrechnen, erhalten aber keine Tastatureingaben des fokussierten anderen Geräts. Ein sichtbarer Fokusindikator hilft dabei.

### 8.6 Display-Methoden

| Methode | params | result |
|---|---|---|
| display.getDescriptor | sessionId | {"displays": List<DisplayDescriptor>} |
| display.getFrame | sessionId, knownRevision? | DisplaySnapshot |

**DisplayDescriptor:** displayId, type ("segments" oder "bitmap"), annunciatorIds: List<string>. Bei segments zusätzlich segmentIds; bei bitmap zusätzlich width, height, strideBytes, pixelFormat ("mono1", "gray8", "rgb565" oder "rgba8888"). Unpassende Felder zur gewählten type werden nicht gesendet. IDs müssen mit dem funktionalen Geräteprofil kompatibel sein. Alle Display-IDs sind pro Session eindeutig.

**DisplaySnapshot:** revision (integer ≥ 1), guestTimeUs, changed (boolean), frames (bei changed=true erforderliche Liste; bei false nicht vorhanden). Die Engine liefert einen atomaren Gesamtzustand sämtlicher Displays am angegebenen guestTimeUs. Falls knownRevision mit aktueller Revision identisch ist, changed=false, andernfalls changed=true. Ohne knownRevision wird der vollständige Snapshot geliefert. Eine zukünftige knownRevision ist ein Fehler -32602.

**Frame:**
- displayId, annunciators: List<string> (aktive IDs; Rest aus).
- Für Segmentdisplays: litSegments: List<string> (aktive IDs).
- Für Bitmapdisplays: data (Base64-Rohbytes mit exakt strideBytes × height Länge).
- Keine Zwischenbilder oder teilweisen Updates in CEP 1.0. Alle IDs müssen eindeutig und deklariert sein.

Revision startet bei 1. Sie steigt bei sichtbaren Änderungen, einschließlich separater Statussymbole, monoton; Sprünge sind erlaubt, Rücksprünge nicht. Nach reset oder state.load muss Revision steigen, damit der Host keinen veralteten Frame behält. Revision ist sessionlokal und wird nicht aus einem Save State wiederhergestellt. Das Rohframebudget maxFrameBytes zählt alle Bitmapdaten eines Snapshots; die vollständige JSON-Antwort muss zusätzlich maxMessageBytes einhalten.

Beispiel mit reduziertem Geräteprofil:

```json
{"jsonrpc":"2.0","id":"8","method":"display.getFrame","params":{"sessionId":"s1","knownRevision":16}}
```

```json
{
  "jsonrpc": "2.0",
  "id": "8",
  "result": {
    "revision": 17,
    "guestTimeUs": 50000,
    "changed": true,
    "frames": [
      {
        "displayId": "main",
        "annunciators": [],
        "litSegments": ["digit.0.b", "digit.0.c"]
      }
    ]
  }
}
```

Die Engine darf zwischen zwei Abrufen mehrere Frames erzeugt haben. Der Host benötigt normalerweise nur den neuesten Zustand; die Emulationsgeschwindigkeit hängt nicht von der GUI-Rate ab. Gezielte Frame-Zwischenspeicherung für Debugger oder Aufzeichnung ist ein späteres Feature.

### 8.7 State-Methoden

| Methode | params | result |
|---|---|---|
| state.save | sessionId | snapshot: BlobRef, formatVersion:string, guestTimeUs |
| state.load | sessionId, blobId, formatVersion:string | guestTimeUs, displayRevision |

state.save erstellt einen konsistenten, in der Session-Queue serialisierten Zustand. Er beinhaltet alle für eine kompatible Wiederaufnahme erforderlichen Geräteinformationen: CPU/Register, Speicher, Timer, Zeit, Peripherie, gehaltene Tasten, ggf. RTC/PRNG. Firmwarebytes sind nicht Bestandteil des Snapshot-Formats, sondern werden über Firmware-Identität referenziert. Das opaque Engine-Format muss selbst die für die Kompatibilitätsprüfung notwendigen Informationen enthalten (mindestens Modell/Profil, Engine-Format und die Firmware-Rollen/-Hashes). Der Host speichert zusätzlich Modell/Profil, Engine-ID, konkrete Engine-Version und Firmware-Rollen mit Hashes.

state.load validiert Format, Geräteprofil, Engine-Kompatibilität und Firmwarebindung vor der Übernahme. Auf einen fachlich abgewiesenen Load bleibt der alte Zustand erhalten. Kann die Engine die atomare Übernahme nicht garantieren, muss ihr Adapter vorab einen Rollback-Pfad sicherstellen oder state.load nicht anbieten (saveState=false). Ein Absturz ist kein fachlich erfolgreich abgewiesener Load; der Host muss dann Wiederherstellung anbieten.

Der Host lädt standardmäßig nur mit identischer Engine-Version. Migrationspfade zwischen Versionen werden ausdrücklich freigegeben, versioniert und getestet. Der Wechsel zwischen verschiedenen Engine-Implementierungen oder Simulator/Emulator wird nicht als Save-State-kompatibel vorausgesetzt. Für eine interaktive Wiederaufnahme sendet der Host anschließend input.releaseAll zur Vermeidung hängen gebliebener Tasten; reproduzierbare Tests dürfen die im Snapshot enthaltenen gehaltenen Tasten bewusst übernehmen.

### 8.8 Fehlercodes

JSON-RPC-Standardfehler bleiben erhalten (-32700 Parse Error, -32600 Invalid Request, -32601 Method Not Found, -32602 Invalid Params, -32603 Internal Error). CEP reserviert folgende fachliche Codes im anwendungsspezifischen Serverfehlerbereich:

| Code | Bezeichnung | Bedeutung |
|---|---|---|
| -32001 | ProtocolMismatch | Keine gemeinsame CEP-Version |
| -32002 | UnsupportedModel | Modell/Profil/EngineType nicht unterstützt |
| -32003 | UnknownSession | SessionId ungültig oder freigegeben |
| -32004 | FirmwareMissing | Erforderliche Firmware-Rolle fehlt |
| -32005 | FirmwareInvalid | Format, Hash, Größe oder Modell inkompatibel |
| -32006 | UnsupportedCapability | Funktion nicht unterstützt |
| -32007 | StateIncompatible | Snapshot nicht kompatibel oder beschädigt |
| -32008 | ResourceLimit | Session-, Blob- oder Speicherlimit überschritten |
| -32009 | UnknownBlob | Blob-ID ungültig |
| -32010 | BlobInvalid | Offset, Größe, Zustand oder Hash falsch |
| -32011 | InvalidLifecycle | Nicht zulässiger Lebenszyklus oder doppelter Create |
| -32012 | InvalidKey | Unbekannte Taste oder nicht unterstützte Tastenkombination |

error.message ist eine kurze beschreibende Zeichenkette, error.data optional ein Objekt mit maschinenlesbarer Ursache und diagnostischem Kontext. Keine vertraulichen Dateipfade, ROM-Inhalte oder unkontrollierten Stacktraces in Fehlerantworten.

Beispiel:

```json
{
  "jsonrpc": "2.0",
  "id": "12",
  "error": {
    "code": -32003,
    "message": "Unknown session"
  }
}
```

Fachliche Fehler müssen außer bei explizit dokumentierter Ausnahme ohne beobachtbare Änderung der Zielsession zurückgegeben werden. Transportfehler sind keine JSON-RPC-Serverfehler: EOF, Timeout, beschädigte Nachrichten oder falsche Antwort-ID werden von der Adapterebene gemeldet.

## 9. Ausführung, Parallelität und Fehlerisolation

### 9.1 Scheduling-Modell

- Jede Instanz erhält eine eigene asynchrone Command Queue (Actor-/Mailbox-Modell).
- Mutationen wie Advance, Input, Reset und Load werden für eine Session strikt serialisiert. Display und State werden innerhalb derselben Reihenfolge konsistent gelesen.
- GUI-Thread führt keine Engine-Operation synchron aus. Nur die Übernahme eines fertigen Frames und Darstellung erfolgen auf dem jeweiligen UI-Thread.
- Monotone Host-Uhr bestimmt die ausstehende virtuelle Zeit. Je Instanz gelten Pause, Geschwindigkeitsfaktor und eigenes Zeitbudget.
- Initiale Scheduling-Einstellung: Advance-Häppchen von ca. 10–20 ms virtueller Zeit, bei Bedarf kleiner; Display-Polling nur für sichtbare Geräte mit z. B. 30 Hz, adaptiv. Hintergrundgeräte können weiterlaufen, ohne das Display ständig abzufragen.
- Der Scheduler darf bei Überlastung virtuell langsamer laufen; er darf nicht unbemerkt virtuelle Zeit überspringen, Eingaben verlieren oder eine Engine bis zur nächsten GUI-Aktion blockieren.
- Wartende Eingaben gelangen vor nachfolgenden Advance-Häppchen in die Session-Queue. Pro Instanz höchstens ein geplantes Advance ausstehend; Backpressure statt unbegrenzter Queues.
- Ein Multi-Session-Worker ist optional: Der Host teilt seine eine Verbindung fair auf die aktiven Sessions auf. Bei zu langsamen Engines kann der Host auf Einzelprozesse zurückgreifen.
- Pause unterbindet neue Advance-Aufträge nach Abarbeiten der laufenden Anfrage; frei zu gebende Tasten werden trotzdem verarbeitet. Pause anderer Geräte hat keinen Einfluss auf die Zielinstanz.

```text
Host-Runtime (vereinfacht)

Instance A -> Queue A -> Adapter A -> Prozess A
Instance B -> Queue B -> Adapter B -> Prozess B
Instance C -> Queue C -> Adapter C -> Prozess C

UI: erhält immutable Snapshots pro InstanceId
State Store: eigener Namespace pro InstanceId
```

### 9.2 Beispiel eines Ablaufs mit zwei Instanzen

| Zeitliche Reihenfolge | Worker A, Session s1 | Worker B, Session s1 |
|---|---|---|
| 1 | session.create → Zustand A | session.create → Zustand B |
| 2 | input.keyDown(digit-1) | – |
| 3 | advance(50000), keyUp(digit-1) | advance(10000) |
| 4 | display.getFrame | input.keyDown(digit-2) |
| 5 | pause durch Host | advance(50000), keyUp(digit-2) |
| 6 | state.save A | display.getFrame |
| 7 | session.reset A | weiterlaufen |
| 8 | session.destroy A, Worker A beenden | weiterlaufen, Zustand unverändert durch A |

Die beiden Abläufe dürfen sich zeitlich überlappen. Reihenfolge ist nur innerhalb einer einzelnen Session beziehungsweise der geteilten Verbindung relevant. Die Tabelle stellt keine deterministische Wandzeit für das Betriebssystem dar.

### 9.3 Fehler und Wiederanlauf

Host legt je Operation Timeouts fest (Start/Handshake initial 10 s, kleine Befehle 2 s, große Blob-/State-Operationen mit eigenem konfigurierbarem Timeout). Werte sind Zielvorgaben, in echten Adaptern zu messen. Bei Timeout oder ungültiger Antwort ist nicht bestimmbar, ob die Operation ausgeführt wurde. Daher:

1. Verbindung als defekt markieren, neue Operationen daran stoppen.
2. Betroffene Sessions in Faulted überführen, letzte verwertbare Anzeige behalten, Fehler sichtbar machen.
3. Worker kontrolliert beenden, nötigenfalls Prozess terminieren; alte Generation sperren.
4. Neustart mit neuer Connection-/Session-Identität und gegebenenfalls letztem bestätigten Save State anbieten.
5. Keine automatische Wiederholung unbekannt ausgeführter Eingaben.

Alle anderen unabhängigen Worker bleiben aktiv. Bei In-Process-Adapter sind harte Abstürze nicht isolierbar; deshalb nur geprüfte, vertrauenswürdige native Engines oder eigene Managed-Engines im Host-Prozess ausführen.

## 10. Native Schnittstelle und interne .NET-Adapter

### 10.1 Interner Session-Vertrag (C#)

Die C#-Schnittstelle dient dem eigenen Host und seinen Adaptern, nicht als verpflichtende Plugin-Binärschnittstelle. Die konkrete Typdefinition und Fehlerabbildung werden bei Implementierung aus der CEP-Spezifikation abgeleitet.

```csharp
public interface IEngineProvider
{
    Task<EngineDescriptor> DescribeAsync(CancellationToken ct);

    Task<ICalculatorSession> CreateSessionAsync(
        SessionConfiguration configuration, CancellationToken ct);
}

public interface ICalculatorSession : IAsyncDisposable
{
    Guid InstanceId { get; }

    Task ResetAsync(CancellationToken ct);
    Task<AdvanceResult> AdvanceAsync(
        ulong durationUs, CancellationToken ct);

    Task KeyDownAsync(string keyId, CancellationToken ct);
    Task KeyUpAsync(string keyId, CancellationToken ct);
    Task ReleaseAllAsync(CancellationToken ct);

    Task<DisplayDescriptor[]> GetDisplayDescriptorsAsync(
        CancellationToken ct);
    Task<DisplaySnapshot> GetFrameAsync(
        ulong? knownRevision, CancellationToken ct);

    Task<EngineSnapshot> SaveStateAsync(CancellationToken ct);
    Task LoadStateAsync(
        EngineSnapshot snapshot, CancellationToken ct);
}
```

Ein Provider ist eine Factory/Verwaltungsinstanz; er hält keinen gemeinsamen veränderlichen Gerätezustand. Jedes Create erzeugt eine eigene ICalculatorSession. Session-Implementierungen besitzen oder referenzieren Worker-Leases. Der Provider darf Worker erst beenden, wenn alle Sessions geschlossen wurden. Rückgabeobjekte werden nicht nachträglich mutiert; binäre Puffer werden über dokumentierte Eigentums-/Lebensdauerregeln verwaltet.

### 10.2 Optionale C-ABI, Entwurf v1

Native Bibliotheken können denselben CEP-Request-/Response-Vertrag innerhalb eines Prozesses implementieren. Dieselbe logische Handshake-Sequenz gilt; lediglich NDJSON-Framing und Prozess-Start entfallen.

```c
#include <stdint.h>

#ifdef __cplusplus
extern "C" {
#endif

uint32_t cep_get_api_version(void); /* returns 1 */
void* cep_create(void);
int32_t cep_request(
    void* connection,
    const uint8_t* request,
    uint32_t request_length,
    uint8_t** response,
    uint32_t* response_length
);
void cep_free_response(void* connection, uint8_t* response);
void cep_destroy(void* connection);

#ifdef __cplusplus
}
#endif
```

ABI-Regeln:

- Exportnamen unverändert; C-Linkage und C-Aufrufkonvention (auf x86 Windows cdecl, sonst jeweilige Plattform-C-ABI); erforderliche Exportattribute im Build ergänzen. ABI-Version 1 ist unabhängig von CEP-Version 1.0.
- cep_create erzeugt einen isolierten Verbindungs-/Engine-Kontext oder liefert NULL. Pro Kontext gelten dieselben Session-Regeln wie für IPC.
- cep_request verarbeitet exakt einen UTF-8-JSON-Request ohne LF/BOM und liefert eine Antwort als Bytefolge. Rückgabewert 0 bedeutet erfolgreicher Transport, nicht zwingend fachlichen Erfolg; fachliche Fehler stehen in JSON.
- Negative Rückgabewerte bezeichnen ABI-/Transportfehler; der Plugin-Vertrag muss response=NULL und response_length=0 liefern. CEP-Adapter behandelt solche Fehler als Verbindungsfehler.
- Response wird ausschließlich vom Plugin alloziert und ausschließlich mit cep_free_response freigegeben, bevor cep_destroy aufgerufen wird. Nicht-NULL-Response auch bei fehlerhafter Verarbeitung freigeben. Request bleibt Host-Eigentum und ist während des Calls gültig; danach darf das Plugin den Request-Pointer nicht referenzieren.
- Keine C++-Exceptions oder Sprachlaufzeit-Ausnahmen über die ABI-Grenze; kein Export von STL-Typen, C#-Objekten, bool-Layout oder C++-VTables.
- Pro Verbindung serialisierte Calls, verschiedene Kontexte nur parallel, wenn der native Adapter dies tatsächlich unterstützt. Keine Callbacks in v1.
- cep_destroy gibt alle zugehörigen Ressourcen frei. Die Bibliothek darf erst entladen werden, wenn keine Kontext-, Funktions- oder Bufferreferenzen mehr existieren.
- engine.shutdown schließt den Protokollkontext, cep_destroy finalisiert die nativen Ressourcen. Bei einem Shared Worker gilt shutdown erst ohne aktive Sessions.

Für Plattformen ohne generisches Nachladen wird die Engine fest registriert beziehungsweise mitgeliefert, aber dieselbe semantische Schnittstelle verwendet. WASM kann später dieselben JSON-Nachrichten oder eine versionierte binäre Alternative verwenden.

## 11. Persistenz, Paketierung und Sicherheit

### 11.1 Vorschlag für Verzeichnisstruktur

```text
UniversalCalculator/
  LICENSE
  THIRD-PARTY-NOTICES.md
  src/
    Calculator.Contracts/
    Calculator.Core/
    Calculator.EngineProtocol/
    Calculator.Adapters.Stdio/
    Calculator.Adapters.Native/
    Calculator.UI.Avalonia/
    Calculator.Simulator.Rpn/
  plugins/
    engines/<engine-id>/<version>/plugin.json
    devices/<model-id>/<profile-version>/device.json
    skins/<skin-id>/<version>/skin.json
  protocols/
    cep-1.0.md
    schemas/
  tests/
    Core.Tests/
    Protocol.Tests/
    Conformance.Tests/
  docs/
```

Installierte Pakete und Nutzerdaten werden außerhalb des Quellrepositories im plattformüblichen App-Datenbereich gespeichert. Firmware und private Zustände werden nicht mit öffentlichen Paketen ausgeliefert.

```text
<UserData>/
  packages/engines/<engine-id>/<version>/
  packages/devices/<model-id>/<profile-version>/
  packages/skins/<skin-id>/<version>/
  firmware/sha256/<hash>.bin
  instances/<instance-uuid>/
    instance.json
    state/
      current.json
      snapshots/<snapshot-uuid>.bin
    storage/
  logs/
```

### 11.2 Zustandsverwaltung

instance.json enthält InstanceId, DisplayName, Gerät/Profil, Skin, Engine/Version/Modus, Firmware-Hashzuordnung, Einstellungen und Referenz auf einen Snapshot. Kein temporärer Worker- oder Session-Identifier.

Snapshot-Dateien sind unveränderlich und werden über SHA-256 geprüft. Ein Metadatensatz enthält formatVersion, Größe, Hash, Modell/Profil, EngineId/Version, Firmware-Rollen/-Hashes, Erstellungszeit in UTC und guestTimeUs. Bei Save: temporäre Dateien schreiben, prüfen, atomar in das Zielverzeichnis übernehmen, anschließend den current-Zeiger atomar ersetzen. Fehler dürfen den letzten gültigen Zustand nicht überschreiben. Quotas und Aufbewahrung alter Saves sind konfigurierbar.

Klonen einer laufenden Instanz erfordert einen Snapshot und eine neue InstanceId. Die neue Session erhält eine eigene Kopie des veränderlichen Zustands. Gleichzeitige Geräte dürfen sich niemals denselben RAM- oder beschreibbaren Datei-Namespace teilen. Bei Öffnen derselben persistierten InstanceId zeigt der Host die bestehende Instanz an; für eine unabhängige Kopie muss der Benutzer klonen. Schreibsperren verhindern parallele Bearbeitung derselben persistierten Instanz durch unterschiedliche Host-Prozesse.

### 11.3 Sicherheit und Plugin-Lebenszyklus

- Manifeste, JSON-Schemas, Pfade, erwartete Hashes und Dateigrößen vor Start validieren. Manifest-Lizenzangaben sind keine rechtliche Prüfung.
- Pakete versioniert installieren; Updates atomar und nicht während aktiver Nutzung ersetzen. Aktive Sessions bleiben an ihre aktuelle Engine-Version gebunden.
- Unbekannten ausführbaren Code nicht ungefragt starten. Vertrauenswürdige Quellen, Hash-/Signaturprüfung und explizite Zustimmung zu neu installierten Engines.
- Keine Shell-Interpolation. Prozessrechte, Arbeitsverzeichnis, Umgebungsvariablen und Zugriff auf Dateien so stark wie praktikabel begrenzen. Prozesse sind ohne zusätzliche Betriebssystem-Sandbox nicht sicher isoliert.
- Prozess-, Blob-, Ausgabemengen, Dateipfade und Archive begrenzen; Symlinks, Pfadtraversal und ZIP-Bombs berücksichtigen. Keine unkontrollierten Skripte oder externen Ressourcen in Skins.
- Fremd-Engine-Stderr als untrusted Text protokollieren, Rate begrenzen, sensible Daten und Firmwareinhalte nicht standardmäßig loggen.
- ROMs nur lokal transportieren und speichern, keine automatische Veröffentlichung oder Upload. Bei Diagnose oder Remote-Engines ist Einwilligung ein eigener späterer Anwendungsfall.
- Ein Prozess pro Instanz verbessert Absturzisolierung, aber ist weder eine Sandbox noch eine automatische Lizenztrennung.

### 11.4 Plattformstrategie

| Ziel | Strategie |
|---|---|
| Windows | Stdio-Prozesse; native .dll optional |
| Linux | Stdio-Prozesse; native .so optional |
| macOS | Stdio-Prozesse; native .dylib optional, Signierung/Packaging beachten |
| Android | Plattformgeeignete mitgelieferte native/managed Engines, gesonderte Integrationstests |
| iOS/iPadOS | Mitgelieferte, registrierte kompatible Engines; AOT-/Store-Vorgaben prüfen |
| Browser | WASM-Engines und separater Web-Worker-/Adapterentwurf; kein lokales stdin/stdout-Prozessmodell voraussetzen |

Nicht jeder historische Emulator lässt sich auf jede Plattform portieren. Die Desktop-API ist deshalb transportneutral; die Plattformmatrix einer Engine steht in ihrem Manifest. Bei mobilen oder Web-In-Process-Abbildungen müssen Engine-Kontexte tatsächlich mehrfach instanziierbar sein. Kann ein Adapter weder mehrere unabhängige Kontexte noch einen geeigneten separaten Ausführungskontext pro Gerät bereitstellen, ist er auf dieser Plattform nicht für den Mehrinstanzbetrieb freigegeben und darf nicht als vollständig unterstützte Engine ausgewiesen werden. Native AOT kann nachladbare Managed-Assemblys einschränken.

## 12. Lizenzierung

Empfehlung: MIT für selbst entwickelten Framework-Core, UI, CEP-Verträge, SDK und eigene Simulatoren. Eigene visuelle Assets und Dokumentation optional CC BY 4.0, jeweils mit eigenständiger Rechteprüfung. Die MIT-Lizenz erlaubt auch proprietäre Weiterentwicklungen des eigenen Codes.

| Kandidat | Dokumentierte Ausgangslage / Prüfauftrag |
|---|---|
| Nonpareil | GPL-2.0-only für den Emulator-Code; zusätzliche Lizenzangaben für zugehörige Dateien beachten. |
| Emu48 / Emu48+ | GPL; genaue Version/Dateien der gewählten Distribution und Abhängigkeiten prüfen. Emu48-Dokumentation historisch GPLv2 oder später. |
| Emu42 | Laut Handbuch GPL-2.0-or-later. |
| CasioEmuMsvc | Repository GPL-3.0; genaue Datei- und Abhängigkeitslizenzen prüfen. |
| Saturnus | MIT laut Projektangabe; Version und Abhängigkeiten prüfen. |
| Original-ROMs | Nicht durch die Emulatorlizenz abgedeckt; Nutzung und Weiterverbreitung einzeln klären. |
| Skins, Herstellerlogos, Fotos, Schriften | Nicht automatisch durch Ablaufen ursprünglicher Designrechte freigegeben; eigenständige Rechteklärung. |

GPL-2.0-only und GPLv3 können nicht ohne Weiteres in einem einheitlichen abgeleiteten Programm zusammengeführt werden. MIT-Code ist grundsätzlich für beide GPL-Versionen geeignet, aber die konkrete Kombination unterliegt den einschlägigen GPL-Pflichten. IPC oder separate Repositorys allein machen eine Kombination nicht automatisch zulässig. Wirklich eigenständige Programme sowie ihre Distribution und Kopplung sind vor Veröffentlichung zu bewerten; im Konfliktfall alternative Engines, getrennte rechtmäßige Distributionsvarianten oder zusätzliche Genehmigungen vorsehen.

Vor jeder Veröffentlichung: vollständige Third-Party-Notices, Lizenztexte, Quellcode-Angebote und bei Bedarf Build-/Installationsanweisungen sowie ROM- und Asset-Rechte prüfen. Diese Architekturentscheidung ersetzt keine juristische Prüfung.

## 13. Implementierungsplan und Abnahmekriterien

### Phase 0 – Vertrag und Test-Harness

- CEP 1.0 abstimmen, JSON Schemas für Manifeste, Device, Skin und Nachrichten erstellen.
- Minimaler Echo-/Fake-Worker in einer zweiten Sprache, der zwei Sessions unabhängig simuliert.
- Hostseitiges Discovery, Handshake, Protokollvalidierung, Timeouts und Worker-Supervision.
- Mehrinstanztests **vor** GUI- und Hardwareintegration.

### Phase 1 – HP-35 Simulator

- Einfaches funktionales Geräteprofil und eigenständiger Skin.
- RPN-Engine in C# mit gerätebezogener numerischer Genauigkeit, Stack-, Speicher- und Anzeigelogik; Unterschiede dokumentieren.
- Segmentrenderer, Maus-/Keyboard-Routing, Session-State.
- Mehrere unabhängige Instanzen desselben Simulators. Ein eigener Prozess pro Instanz ist der Referenzpfad; optional später sauber isolierte Managed-Engine-Sessions.

### Phase 2 – Erster nativer Emulator

- Nonpareil-Adapter als Prozess-Plugin evaluieren; ROM-Beschaffung und Lizenzen separat klären.
- HP-35 mit Simulator und Emulator über dasselbe Geräteprofil betreiben.
- Wird der HP-35-ROM-Pfad nicht rechtmäßig bzw. technisch realisierbar, alternativ HP-48GX mit Emu48+ anhand verifizierter Firmware-Nutzung als erste Emulation integrieren.
- Host darf für die Engine-Integration keine spezifische Geräteberechnung oder Skin-Änderung benötigen; nur Geräteprofil-Ergänzungen für zuvor fehlende Funktionen sind zulässig.

### Phase 3 – Weitere Geräte

- HP-15C (Segment-LCD); HP-48GX (Matrixdisplay); weitere Emu48/Emu42-Modelle.
- CasioEmuMsvc als herstellerübergreifende Engine evaluieren (mit geprüften Lizenzen/Firmware).
- Diverse Geräte gleichzeitig starten; Lastmessungen und Plattform-Builds.

### Phase 4 – Ausbau

Optionale C-ABI; nachgewiesene Multi-Session-Worker; Mobile-/WebAssembly-Adapter; Peripherie, virtuelle Verbindung mehrerer Instanzen und Debugger. Diese Funktionen gehören nicht zum ersten verbindlichen CEP-1.0-Umfang.

### Abnahmetests mit Schwerpunkt Instanzfähigkeit

| Test-ID | Szenario | Erfolgskriterium |
|---|---|---|
| T-01 | Zwei Instanzen HP-35 / gleiche Engine-Version | Unterschiedliche Rechensequenzen, unabhängig korrekte Display-/Speicherzustände. |
| T-02 | HP-35-Simulator und HP-48GX-Emulator gleichzeitig | Beide lauffähig, unabhängig von Eingabe/GUI-Fokus und Engine-Typ. |
| T-03 | Zwei HP-48GX derselben Engine mit derselben unveränderlichen ROM-Kopie | Kein gemeinsam beschreibbarer Speicher; Programme und Werte unabhängig. |
| T-04 | Vier Geräte gemischt, ≥ 30 Minuten | Kein vermischter Zustand, keine falschen Anzeigen/Inputs, kein gegenseitiges Zurücksetzen; Ressourcen protokolliert. |
| T-05 | Eine Instanz pausieren und eine andere weiterlaufen lassen | Virtuelle Zeit der pausierten Instanz bleibt konstant, andere Zeit schreitet fort. |
| T-06 | Reset und Destroy von A, während B rechnet | B läuft unbeeinflusst weiter; A-Ressourcen freigegeben. |
| T-07 | Save A, B verändert, Restore A | A konsistent wiederhergestellt; B bleibt unverändert. |
| T-08 | Engine-Prozess A gezielt beenden | Host und B bleiben funktionsfähig; A zeigt Faulted und Wiederherstellungsmöglichkeit. |
| T-09 | Timeout nach mutierender Operation | Kein unkontrolliertes Retry; nur betroffener Worker faulted. |
| T-10 | Doppelte SessionId s1 in zwei Workern | Jede Eingabe/Antwort wird der richtigen InstanceId zugeordnet. |
| T-11 | Veraltete Antwort nach Neustart | Host ignoriert alte Generation; neuer Zustand bleibt unverändert. |
| T-12 | Skin wechseln, während Engine weiterläuft | Kein Session-Verlust, keine Änderung der Gerätewerte. |
| T-13 | Firmware fehlt, falscher Hash, beschädigter State | Richtige Fehler; kein stiller Betriebsmoduswechsel und kein unbemerkter State-Verlust. |
| T-14 | Plugin in anderer Sprache (z. B. Python oder C++) | Identischer CEP-Conformance-Test ohne Anpassung der Host-Protokolllogik. |
| T-15 | Zwei Sessions in optionalem Multi-Session-Worker | Unterschiedliche SessionIds; vollständige Tests auf Isolation, Fairness, Freigabe. |
| T-16 | Korrekte/fehlerhafte Segment- und Bitmapframes | Validierung von IDs, Revision, Byteanzahl, Pixelformat und Bounds. |
| T-17 | Blob-Transfer über mehrere Chunks, Prüfsummenfehler | Exakte Reassemblierung; kaputter Blob wird nicht committed. |
| T-18 | Save, Schließen, Neustart der gesamten Anwendung | Persistierte InstanceId, Konfiguration und gültiger Snapshot wieder auffindbar. |
| T-19 | Klonen einer Session und getrennte Bedienung | Neue InstanceId, gleiche Ausgangswerte, danach unabhängig. |
| T-20 | Zwei sichtbare Ansichten derselben Instanz | Beide zeigen denselben Zustand; keine zweite Engine-Session, Eingaben korrekt geroutet. |
| T-21 | Nicht unterstützter CEP-Major / falsche Antwort-ID / übergroße Nachricht | Sauberer Handshake-Abbruch oder Verbindung faulted, kein Host-Crash. |

T-02/T-03 sind erst bei verfügbarer, rechtmäßig nutzbarer Firmware und integriertem Emulator abnehmbar; vorher testet ein Fake-Worker die Transport- und Isolationslogik, nicht die reale Geräteemulation.

### Leistungsziele (vorläufig)

- Mindestens vier gleichzeitig laufende Desktop-Instanzen als erste Mindestabnahme; kein technisch fest codiertes globales Maximum. Ressourcenlimit pro Host/Engine ist konfigurierbar.
- UI bleibt während Start, Save/Load und Emulation bedienbar.
- Ziel für sichtbare einfache Geräte: p95 Eingabe-zu-Display ≤ 100 ms auf einem später festgelegten Referenzrechner bei vier aktiven Instanzen; komplexe Emulation gesondert messen.
- Controller pollt sichtbare Frames adaptiv, Ziel ca. 30 Hz bei Bedarf. Virtuelle Gerätegeschwindigkeit nicht durch dieses Ziel begrenzen.
- Messwerte: CPU-Verbrauch, Arbeitsspeicher je Worker, Queue-Latenz, Display-Latenz und Anzahl Timeouts. Erst auf Grundlage der Messungen über native C-ABI oder Multiplexing optimieren.

## 14. Offene Entscheidungen und Referenzen

### Offene Entscheidungen

- Projektname und verbindliche Paket-/Modell-Namenskonvention bestätigen.
- Exakte HP-35 Funktions-, Anzeige- und Firmwareprofile anhand zulässiger Quellen erstellen; Simulator-Rundung/Genauigkeit testen.
- Rechte und Anpassungsaufwand von Nonpareil, Emu48+ und CasioEmuMsvc im konkreten Commit beurteilen.
- CEP-Fehler, Limits und Speichersemantik vor einem Release durch JSON Schemas und gemeinsame Tests absichern.
- Für mobile Plattformen tatsächliche Mehrinstanzfähigkeit der ausgewählten nativen Engines und App-Distribution evaluieren.
- UI-Ausgestaltung, Fenster-/Tab-Konzept und Verteilung von Hintergrundgeräten sind offen; das Instanzmodell unterstützt mehrere Fenster oder Tabs gleichermaßen.

### Referenzen (Ausgangspunkt für Umsetzung und Prüfung)

- JSON-RPC 2.0: https://www.jsonrpc.org/specification
- Avalonia Framework und Lizenz: https://github.com/AvaloniaUI/Avalonia
- Avalonia unterstützte Plattformen: https://docs.avaloniaui.net/docs/supported-platforms
- Microsoft – native Interoperabilität: https://learn.microsoft.com/dotnet/standard/native-interop/
- Microsoft – Native AOT und Einschränkungen: https://learn.microsoft.com/dotnet/core/deploying/native-aot/
- Nonpareil – Quellcode und Lizenzhinweise: https://github.com/brouhaha/nonpareil
- Emu48 – Entwicklerseite und FAQ: https://hp.giesselink.com/emu48.htm und https://hp.giesselink.com/emu48faq.htm
- Emu42 – Handbuch und Lizenz: https://hp.giesselink.com/Emu42/Emu42.htm
- CasioEmuMsvc: https://github.com/telecomadm1145/CasioEmuMsvc
- Saturnus: https://github.com/ractive/saturnus
- EU-Kommission – Lizenzvergleich: https://interoperable-europe.ec.europa.eu/collection/eupl/solution/licensing-assistant/find-and-compare-software-licenses
- FSFE – Lizenzkompatibilität: https://fsfe.org/freesoftware/legal/faq.en.html
- DPMA – Designschutz: https://www.dpma.de/schuetzen/designs/designschutz

**Kernaussage:** Ein Calculator ist eine konkrete InstanceId mit eigenem, explizitem Lebenszyklus und eigenem Engine-Kontext. Geräteprofile, Skins und Engines sind austauschbare Komponenten; der versionierte CEP-Vertrag verbindet sie, nicht eine bestimmte Sprache oder GUI-Bibliothek. Prozessisolation und einheitliches Scheduling sind die Standardstrategie, um historische Single-Instance-Emulatoren gleichzeitig zuverlässig zu betreiben.
