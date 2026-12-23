# Universal Calculator Framework
## Technical Architecture Concept and Calculator Engine Protocol (CEP) 1.0

> English translation of [Technisches_Konzept_Universal_Calculator_CEP.md](Technisches_Konzept_Universal_Calculator_CEP.md), made on 2026-12-23. If the two differ, the German original applies.

| Property | Value |
|---|---|
| Version | 0.1 – draft for discussion |
| Date | 2026-12-22 |
| Project | Universal Calculator Framework (working title) |
| Goal | Cross-platform emulator and simulator platform |
| Primary requirement | Fully independent calculator instances that can run at the same time |
| Planned license | MIT for the own framework and plugin SDK; third-party components separate |

**Status:** Architecture proposal with a normative draft of the CEP interface. Not yet an implemented or approved specification. Figures for limits, resources, and tests are initial design decisions or acceptance targets, not properties that have already been measured.

## Table of contents

1. Goals and requirements
2. Technology decisions
3. System architecture
4. Domain model and support for multiple instances
5. Device models, skins, and display
6. Selection of emulator and simulator
7. CEP 1.0: protocol and plugin manifest
8. CEP 1.0: methods and data types
9. Execution, concurrency, and fault isolation
10. Native interface and internal .NET adapters
11. Persistence, packaging, and security
12. Licensing
13. Implementation plan and acceptance criteria
14. Open decisions and references

---

## 1. Goals and requirements

The framework makes it possible to run classic and modern calculators from different manufacturers through one uniform frontend. The device definition, visual presentation, input and display controllers, and calculation or emulation logic remain independently replaceable.

- **Emulator:** Runs compatible original firmware on emulated hardware or a recreated processor.
- **Simulator:** Implements the operating behaviour and calculation functions on its own, without running original firmware. Functional deviations are documented transparently.
- **Engine:** Generic term for an emulator or simulator backend.

### Functional requirements

| ID | Requirement | Priority |
|---|---|---|
| F-01 | Run different models at the same time, e.g. HP-35 and HP-48GX. | MUST |
| F-02 | Run several instances of the same model and the same engine version at the same time. | MUST |
| F-03 | Independent inputs, registers, memory, firmware bindings, time, display, and save states per instance. | MUST |
| F-04 | Integrate emulators and simulators through a language-neutral interface. | MUST |
| F-05 | With valid firmware and a compatible engine, automatically suggest emulation mode; if firmware is missing, offer the simulator if available. | MUST |
| F-06 | Allow an explicit choice of operating mode and engine; make the mode visible. | MUST |
| F-07 | Install and switch device profiles and skins independently of engines. | MUST |
| F-08 | Support segment displays and monochrome or colour graphics displays. | MUST |
| F-09 | Save, restore, and clone states per instance, as far as the engine supports it. | MUST |
| F-10 | Start, pause, reset, and close individual devices without affecting other devices. | MUST |
| F-11 | Run at least one device without a ROM, as a simulator. | MUST |
| F-12 | Discover device types, ROMs, and engines by manifest and check compatibility. | MUST |
| F-13 | Allow several views of one device without creating a second engine instance. | SHOULD |
| F-14 | Later support for mobile devices, WebAssembly, and further manufacturers. | SHOULD |
| F-15 | IR, serial, USB, or network connections between selected instances. | LATER |

### Non-functional requirements

- **Portability:** Windows, Linux, and macOS as the first target platforms; x64 and ARM64 as the intended architecture variants.
- **Isolation:** A crash, endless loop, or unsupported state of an engine must not terminate the whole application or other isolated instances.
- **Maintainability:** Core and contracts without a dependency on Avalonia. Third-party code is encapsulated behind engine adapters.
- **Extensibility:** With a suitable engine, new models need no change to the host source code. New engine languages need no changes to CEP.
- **Reproducibility:** Virtual time and inputs form a reproducible sequence for engines that declare this. RTC and external events are modelled explicitly.
- **License transparency:** No blanket licensing of third-party engines, firmware, or skins as MIT.
- **Security:** Treat plugins as executable third-party code; validate data packages, limit risks.

### Scope of the MVP

The MVP concentrates on local calculator instances, not on network services, a plugin marketplace, or a faithful copy of protected product surfaces. Device-specific functions are presented with independent skins; exact reproductions require a separate clearance of rights. A simulator may at first implement only a documented part of the range of functions.

## 2. Technology decisions

| Area | Proposal |
|---|---|
| Host and core | C#, .NET 10 LTS |
| GUI | Avalonia UI, MVVM, custom controls / DrawingContext |
| Display rendering | Avalonia DrawingContext; Skia if needed |
| Device and skin descriptions | JSON, independent of the GUI framework |
| Engine protocol | CEP 1.0, JSON-RPC 2.0 with a fixed message format |
| Desktop transport | Local processes, stdin/stdout, UTF-8/NDJSON |
| Native integration | Optional C ABI, P/Invoke/NativeLibrary |
| Managed adapters | In-process for own trusted engines; optional |
| Browser | Later: WebAssembly adapter |
| Mobile | Later: bundled/registered engines; no assumption that programs can be loaded freely |
| Build and tests | .NET CLI, CMake for native adapters, xUnit, CI matrix |
| Documentation | Markdown; JSON Schema and protocol conformance suite in later implementation steps |

C++20/Qt 6 would be an equally viable alternative, especially for direct native integration. C#/Avalonia is preferred here because of development productivity, the MIT license of the GUI core, and independence from the native engine code. The actual performance still has to be measured.

## 3. System architecture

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

The architecture separates four areas:

1. **Presentation:** Main window, device views, skins, input hit testing, display renderers. No direct access to engine-internal memory.
2. **Application/Core:** Device and engine catalog, instance registry, lifecycle, scheduling, input routing, firmware and state management.
3. **Contracts/Adapters:** Common typed host interface, CEP data types, validation, transport adapters. No GUI dependency.
4. **Engines:** Independent implementations or wrappers around existing emulators. No dependency on the host, Avalonia, or a particular language.

### Central components

| Component | Responsibility |
|---|---|
| Instance Manager | Creates, registers, closes, and restores instances; central assignment of identities. |
| Engine Catalog | Installed engine packages and versions; reads manifests without executing code. |
| Engine Resolver | Checks device profile, mode, protocol version, platform, firmware, and user preference. |
| Engine Worker Supervisor | Starts, monitors, and terminates external processes; manages errors and timeouts. |
| Instance Scheduler | Advances virtual time per device; fair access when a worker is shared. |
| Input Router | Translates keyboard, mouse, and touch into physical key IDs of a particular instance. |
| Display Controller | Takes over atomic frames, buffers the last state, and reports changes. |
| Skin Renderer | Positions controls, draws an independent case and the display. |
| Firmware Store | Manages imported, immutable firmware blobs and hash values. |
| State Store | Persists individual settings and opaque engine snapshots. |

## 4. Domain model and support for multiple instances

### 4.1 Identities

| Identity | Validity | Example |
|---|---|---|
| ModelId | Global, permanently stable identity of a device profile | hp-35 |
| ProfileVersion | Version of the functional device contract | 1 |
| EngineId | Stable package identity | org.calculator.nonpareil |
| EngineVersion | Concrete engine/adapter version | 1.0.0 |
| SkinId / SkinVersion | Visual package and version | org.calculator.skin.hp35 / 1.0.0 |
| InstanceId | Persistent host UUID; exactly one per opened device | 90f4cb69-712e-4ac7-a2c2-9dd032dd4011 |
| ConnectionId | Transient host identifier of a worker/transport context | worker-17 |
| Generation | Host-side counter of a restarted transport context | 3 |
| SessionId | Opaque identifier generated by the plugin, valid only within one connection | s1 |

**Important:** SessionId is not globally unique, is not bound to a skin, and is not persisted. The host routes every engine operation by (ConnectionId, Generation, SessionId). A response from an old generation is discarded. InstanceId is kept when a saved instance is reopened; cloning assigns a new UUID.

A plugin package is not a running device. One engine version can support several models, and each choice of model can create several running sessions. Opening another device always creates a new InstanceId and a new session; opening a second viewer of the same instance does not.

### 4.2 Instance context

```text
CalculatorInstance
  InstanceId
  DisplayName
  ModelId + ProfileVersion
  SkinId + SkinVersion
  EngineId + EngineVersion + EngineType
  FirmwareBindings[] (role, SHA-256)
  ConnectionId + Generation + SessionId    (at runtime only)
  LifecycleState
  VirtualTimeUs
  SpeedFactor + PauseState
  InputState (physical keys, source of the input)
  LatestDisplaySnapshot + Revision
  StateLocation
  InstanceSettings
  CommandQueue / Cancellation
```

The instance contains all mutable data on the host side. Registers, RAM, hardware state, virtual clock, PRNG state if any, and non-volatile memory in the engine must also belong to the session. Immutable ROM bytes may be shared internally as long as this sharing does not couple the devices. Writable card images, NVRAM files, temporary data, and engine settings, however, must belong exclusively to the target instance. A worker gets its own temporary working directory; the installed engine package remains immutable. With a shared worker, the storage namespace has to be implemented explicitly per session.

### 4.3 Default: one worker process per instance

This is a central design decision for the desktop MVP. Many historical emulators were written for exactly one device per process and use global variables or static state.

- **MUST:** A separate engine session and separate mutable state per instance.
- **DEFAULT:** A separate worker process, even if two instances use the same engine version.
- **OPTIONAL:** Several sessions in one worker, only if the adapter declares native support for multiple instances and proves it with the conformance tests.
- **NOT PERMITTED:** A global engine instance, a global CalculatorState, or a shared framebuffer for different devices.
- Native in-process adapters without real support for multiple instances must not be loaded several times in parallel in the same host. Loading the same library several times does not guarantee separate global variables.

Example with four open devices:

| InstanceId (short form) | Model | Mode | ConnectionId | SessionId |
|---|---|---|---|---|
| A | HP-35 | Simulator | worker-1 | s1 |
| B | HP-35 | Simulator | worker-2 | s1 |
| C | HP-48GX | Emulator | worker-3 | s1 |
| D | HP-35 | Emulator | worker-4 | s1 |

These are four independent calculators. The identical local SessionId s1 is permitted because all connections are different.

With a verified multi-session worker, A and B could use the same ConnectionId instead, but then with different SessionIds. A crash of this worker affects both; separate execution therefore remains the normal case.

### 4.4 Lifecycle

```mermaid
stateDiagram-v2
    [*] --> Creating
    Creating --> Paused: Session created successfully
    Creating --> Faulted: Error
    Paused --> Running: Start
    Running --> Paused: Pause
    Running --> Faulted: Worker error
    Paused --> Faulted: Worker error
    Faulted --> Creating: Restore
    Running --> Closing: Close
    Paused --> Closing: Close
    Faulted --> Closing: Close
    Closing --> Closed
    Closed --> [*]
```

Start and pause are states of the host scheduler, not a clock of its own in the plugin. Reset is an operation within Running or Paused; for the duration of the reset, the respective queue is served exclusively. After session.create, an engine starts without advancing virtual time. Closing releases only the resources of the target instance. A worker is terminated only when no session uses it any more.

## 5. Device models, skins, and display

### 5.1 Three separate packages

- **Device:** Functional description of a concrete model (keys, display, hardware/firmware profile, model revisions if any).
- **Skin:** Visual description of a device profile (background, positions, colours, display regions, key areas, visual states), purely declarative.
- **Engine:** Executable code; knows the device functions, but neither the skin layout nor the GUI toolkit.

The firmware forms a fourth, separately managed class of resources.

### 5.2 Device profile

Example of a deliberately reduced development profile. The production HP-35 profile must contain all keys and all segment IDs of the actual device.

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

Key IDs denote physical controls per device profile, not universal mathematical actions. Depending on the hardware, an engine adapter maps the same key ID to a keyboard matrix or to simulator logic. SHIFT and other modifier keys are separate physical keys. The engine handles device-specific multiple assignments.

A skin references ModelId and ProfileVersion, key IDs, and display/segment IDs. Normalized rectangles are defined in the interval 0..1 relative to the design area of the skin. When the skin is switched, SessionId, virtual state, and input queue remain unchanged. No asset is executable code.

### 5.3 Display contract

CEP separates descriptor (static properties) and snapshot (dynamic state). A session can have several displays. Metadata is validated after the session is created and remains unchanged in CEP 1.0 until the session is released.

Segment displays use symbolic IDs. Bitmap displays use explicit pixel parameters. Status symbols, cursors, and other indicators are mapped through defined annunciator IDs, unless they are already part of the pixel image. The host must not guess any display content from the calculation result.

| Format | Bytes / encoding |
|---|---|
| segments | List of active segment IDs declared in the descriptor; IDs not named are off |
| mono1 | 1 bit per pixel, MSB first within each byte; 1 = active |
| gray8 | 1 byte per pixel; 0 = black, 255 = white |
| rgb565 | 2 bytes per pixel; 16-bit little endian, R5/G6/B5 |
| rgba8888 | 4 bytes per pixel; R, G, B, A; not premultiplied |

Bitmaps are stored top-down and row by row. The first pixel is at the top left. strideBytes is explicit; length = strideBytes × height. For mono1, strideBytes ≥ ceil(width/8) applies. For other pixel formats, strideBytes ≥ width × bytes per pixel applies. Padding bytes are ignored. Colours, background, contrast, scaling, and segment geometries are the responsibility of the renderer. In the MVP, binary data is Base64-encoded; large blobs for firmware and state use a chunk protocol.

## 6. Selection of emulator and simulator

The resolver determines permitted candidates from ModelId, ProfileVersion, installed engine package, platform, and confirmed CEP compatibility. Firmware is a list of blobs named by role, so that devices with several ROM chips can be represented as well.

| Situation | Behaviour in Auto mode |
|---|---|
| Compatible emulator engine and complete, validated firmware | Prefer the emulator |
| No firmware import for this model | Offer the simulator if available |
| Firmware present, but hash, size, or model not compatible | Show an error; explicitly offer the choice of the simulator, do not switch silently |
| Emulator not available for the platform | Notice, offer the choice of the simulator |
| Neither a suitable emulator nor a simulator | The device cannot be started; state the prerequisites |

Explicit emulator mode requires valid firmware and a suitable engine. Explicit simulator mode receives no original firmware. The selected mode stays fixed per instance until it is closed or explicitly rebuilt. A switch between emulator and simulator is not a skin switch and does not imply compatible save states.

Firmware is first imported, identified locally by SHA-256 and size, and assigned to a device/engine role. A hash match confirms known bytes, not copyright permissions. The runtime engine has the final say on technical compatibility.

## 7. CEP 1.0: protocol and plugin manifest

In the following draft, **MUST** means a mandatory implementation rule; **SHOULD** means a recommendation, deviations from which are documented; **OPTIONAL** is negotiated functionality. CEP defines messages and their semantics; JSON-RPC defines the RPC envelope, not this domain protocol.

### 7.1 Transport profile stdio-ndjson-v1 (desktop MVP)

- Host = JSON-RPC client; engine = server. Communication over stdin (host → engine) and stdout (engine → host).
- Each message is exactly one JSON object, UTF-8 without BOM, compact on one line, terminated by LF. CRLF may be accepted. Multi-line formatting in examples only serves readability.
- stdout exclusively for protocol messages; logs exclusively over stderr. The host reads both streams asynchronously and limits log volumes.
- The JSON-RPC version is "2.0"; the CEP version is separate. Every regular request contains method, params as an object, and a unique string id. Responses have the same id and exactly one of result or error.
- In the MVP, CEP clients use no notifications, no batch requests, and no server-initiated RPCs. Other JSON-RPC clients are not a compatibility goal. Impermissible forms of CEP requests are rejected; no response is generated for JSON-RPC notifications, in line with the RPC semantics.
- At most one host request in progress per connection. Several independent connections may run in parallel. Multi-session workers use a fair connection multiplexer.
- Initial message limit: 8 MiB per line (UTF-8 bytes without LF). Engine and host must observe the smaller limit agreed at initialization; minimum value for CEP 1.0: 1 MiB. Exceeding it is a protocol error; the connection is terminated. Large binary data uses chunks.
- No automatic repetition of mutating operations that failed or timed out. The original execution might have taken place.
- JSON objects must not contain duplicate property names. Mandatory fields must be present and of the correct type; null is permitted only explicitly. Compatible features ignore unknown additional fields; unknown mandatory functions must be rejected.

### 7.2 Versioning and handshake

ProtocolVersion is a string "major.minor". Different major versions are incompatible. The minor version may add compatible optional fields/functions, but not change the meaning of existing fields.

- The host reads the manifest and filters by platform RID (e.g. win-x64, linux-arm64, osx-arm64) and announced protocol versions.
- The host starts the worker and sends engine.initialize as the first request with the **explicitly** supported versions. The engine chooses a common version; if there is no match, error -32001.
- The engine responds with its identity, supported bindings, and actual limits. The host compares these with the manifest. Deviations in the identity or in a required binding lead to an abort; the running engine may offer fewer optional capabilities than announced.
- After successful initialization, blobs and sessions can be managed. engine.describe returns the same state of the contract again. A second engine.initialize request on the same connection is not permitted.

### 7.3 Example manifest

Example of a planned adapter; models, version numbers, and capabilities are examples, not properties of a finished adapter.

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

A binding is uniquely identified by ModelId, ProfileVersion, and EngineType. A package can offer several bindings as well as emulator and simulator variants. EngineType is "emulator" or "simulator"; firmwarePolicy is "required" for emulators based on original firmware, or "none" for simulators. Extensions for engines with free, embedded firmware are to be defined explicitly later.

Entry point paths are relative to the package, are validated, and must not leave its directory. Args are executed as separate arguments without a shell. In the desktop host, the platform identifier follows the .NET Runtime Identifier; this does not tie the protocol contract to .NET.

## 8. CEP 1.0: methods and data types

### 8.1 Type conventions

In the following tables, T? denotes an optional field (absent if not used), T|null a required field for which null is permitted. List<T> stands for a JSON array, object for a JSON object. All integers are non-negative, exactly representable JSON integers up to 2^53−1, unless another range is stated. IDs are non-empty, case-sensitive strings (max. 128 UTF-8 bytes), hashes are 64 lower-case hexadecimal characters for SHA-256, UUIDs use the usual text format. Version strings must not be empty. Byte sequences in JSON are standard Base64 with padding, without line breaks.

Each method returns a JSON object as result. Successful operations without further payload return {"ok":true}. An error returns error, never result at the same time. Time values are integers in microseconds; durations are not wall time. Negative codes are integer JSON-RPC error messages.

### 8.2 Engine methods

| Method | params | result / behaviour |
|---|---|---|
| engine.initialize | protocolVersions: List<string>, maxMessageBytes: integer | EngineInfo; exactly once at the start, choose common version and limits |
| engine.describe | {} | EngineInfo of the initialized connection |
| engine.shutdown | {} | {"ok":true}; only if no session exists; terminate normally after the response |

**EngineInfo**

| Field | Type / semantics |
|---|---|
| protocolVersion | string, negotiated CEP version |
| engineId | string |
| engineVersion | string |
| maxSessions | integer ≥ 1 |
| bindings | List<BindingInfo> |
| limits | LimitInfo |

**BindingInfo**

| Field | Type / semantics |
|---|---|
| modelId | string |
| profileVersion | integer ≥ 1 |
| engineType | "emulator" or "simulator" |
| firmwarePolicy | "required" or "none" |
| firmwareRequirements | List<FirmwareRequirement>; empty for a simulator |
| capabilities | CapabilityInfo |

**FirmwareRequirement:** role (unique per binding), minBytes, maxBytes, acceptedSha256 (list of known accepted hashes). In CEP 1.0, all stated roles are required. An empty hash list allows the engine to use its own documented validation of the content; it is not a blanket approval of unknown firmware. The host checks known hashes; the engine additionally checks technical compatibility.

**CapabilityInfo:** saveState (boolean), deterministicExecution (boolean), supportsKeyChord (boolean). With saveState=false, state.save and state.load are to be treated as unsupported feature calls. Determinism applies only with an identical initial state, the same firmware, the same implementation, the same time/input sequences, and, where applicable, the same given time base. Further peripheral capabilities are added in later CEP versions.

**LimitInfo:** maxMessageBytes (1..8 MiB), maxBlobBytes, maxTotalBlobBytes, maxChunkBytes, maxAdvanceUs (positive), maxFrameBytes; all limits in bytes or explicitly stated microseconds. Proposed initial values: 8 MiB / 64 MiB per blob / 128 MiB per connection / 256 KiB per chunk / 100,000 µs per advance / 4 MiB raw frame budget per session. Limits must be consistent with each other and allow all resources required for declared bindings. The host can enforce stricter resource limits. Negotiated or published limits also apply to responses.

Handshake example for a planned RPN simulator:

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

### 8.3 Blob methods (firmware and save states)

Blobs have connection-local, opaque IDs and are independent of device identities. Uploads take place in chunks, so that no platform-specific file paths or very large JSON messages are needed. The engine stores blobs locally in memory or in an isolated temporary directory.

| Method | params | result / behaviour |
|---|---|---|
| blob.begin | sizeBytes, sha256 | blobId; reserves an upload object, check size/quota in advance |
| blob.write | blobId, offset, data (Base64) | receivedBytes; offset must match the number of bytes received so far, no gaps or overwrites |
| blob.commit | blobId | BlobRef; checks exact length and SHA-256; makes the blob immutable |
| blob.read | blobId, offset, length | data, offset, eof; committed only; length 1..maxChunkBytes; possibly fewer bytes at the end |
| blob.release | blobId | {"released":true/false}; also release an incomplete upload object, idempotent |

BlobRef = {blobId:string, sizeBytes:integer, sha256:string}. For blob.read, offset ≤ sizeBytes; offset = sizeBytes returns empty data and eof=true. blob.write accepts only non-empty chunks ≤ maxChunkBytes and not beyond the reserved size. Bytes already received remain unchanged if a write operation fails. blob.commit with a wrong length or hash reports an error; the host releases the object. A blob that has already been committed successfully remains unchanged. Exceeded quotas are reported with -32008.

Firmware blobs remain with the upload owner until session.create succeeds. The engine takes over the required data internally before the response; the host can then release the blob handles. Immutable data shared internally must be reference-counted or managed in an equivalent way. Deleting an upload handle must never damage an active session.

state.save creates a committed blob whose transfer handle the host releases after download and hash check. state.load reads a committed upload blob before the response. The end of the connection releases all remaining upload/download handles. The host uses no blob ID of another connection.

### 8.4 Session methods

| Method | params | result / semantics |
|---|---|---|
| session.create | instanceId, modelId, profileVersion, engineType, firmware: List<FirmwareBinding>, options? | sessionId, guestTimeUs, capabilities; new session at virtual time 0 |
| session.destroy | sessionId | {"ok":true}; releases only the target session |
| session.reset | sessionId | guestTimeUs, displayRevision; new boot state, virtual time 0, all keys released |
| session.advance | sessionId, durationUs | advancedUs, guestTimeUs, displayRevision; synchronous, limited section of execution |

FirmwareBinding = {role:string, blobId:string}. A firmware role may appear only once. For a simulator, firmware=[] is required. For an emulator, all expected roles must be committed and compatible. Missing firmware leads to -32004, incompatible firmware to -32005.

options (optional): {initialUnixTimeMs?:integer} for engines with an RTC and {seed?:integer} for deterministic PRNG initialization. Unsupported options must not change the semantics unnoticed: the engine must reject them with a documented error if it cannot fulfil them. No further standardized options apply to the MVP.

session.create must not change a device that is already running. InstanceId must be unique within the same connection; another create with an InstanceId that is already active is a conflict (-32011). SessionIds are not reassigned within a connection. The actual capabilities of the session must not extend the capabilities stated in the handshake.

session.reset is a restart according to the device profile; volatile state is reset, non-volatile user memory typical of the model is kept if the profile provides for this. A later factory reset is defined as an operation of its own. After reset, virtual time starts at 0. The display revision remains monotonic.

session.advance: 1 ≤ durationUs ≤ maxAdvanceUs. On success, advancedUs = durationUs exactly, and guestTimeUs = previous guestTimeUs + advancedUs. The engine carries any fractions of CPU cycles across calls. The engine must not advance virtual time between advance calls. It must also advance timers when no key is pressed. Long program runs are processed step by step. The host prevents an overflow of the time value.

Example: Two instances with the same engine are each initialized in one worker. Both receive the same SessionId locally, but separate InstanceIds.

```json
{"jsonrpc":"2.0","id":"2","method":"session.create","params":{"instanceId":"90f4cb69-712e-4ac7-a2c2-9dd032dd4011","modelId":"hp-35","profileVersion":1,"engineType":"simulator","firmware":[]}}
```

```json
{"jsonrpc":"2.0","id":"2","result":{"sessionId":"s1","guestTimeUs":0,"capabilities":{"saveState":true,"deterministicExecution":true,"supportsKeyChord":false}}}
```

The second connection may use request ID "2" and SessionId "s1" again. The host distinguishes the two by ConnectionId and InstanceId.

### 8.5 Input methods

| Method | params | result |
|---|---|---|
| input.keyDown | sessionId, keyId | {"ok":true}; put a physical key into the pressed state |
| input.keyUp | sessionId, keyId | {"ok":true}; release a physical key |
| input.releaseAll | sessionId | {"ok":true}; release all keys of the target session |

Key IDs must be defined in the given profile. Duplicate down/up events for the same state are no-ops. If the engine does not support simultaneous keys, a second, different pressed key is rejected with -32012 without affecting the first. A KeyDown is applied before the next advance. Repetitions and the effect of a held key result from the behaviour of the respective device, not from unfiltered keyboard repeats of the host.

With several input sources (keyboard, touch, mouse, or two views of the same device), the host manages referenced key states; only the last release of a physical key generates KeyUp. On loss of focus, change of connection, or destruction of a view, its input source is released. Background devices can continue calculating, but receive no keyboard input of the other, focused device. A visible focus indicator helps with this.

### 8.6 Display methods

| Method | params | result |
|---|---|---|
| display.getDescriptor | sessionId | {"displays": List<DisplayDescriptor>} |
| display.getFrame | sessionId, knownRevision? | DisplaySnapshot |

**DisplayDescriptor:** displayId, type ("segments" or "bitmap"), annunciatorIds: List<string>. For segments, additionally segmentIds; for bitmap, additionally width, height, strideBytes, pixelFormat ("mono1", "gray8", "rgb565", or "rgba8888"). Fields that do not fit the chosen type are not sent. IDs must be compatible with the functional device profile. All display IDs are unique per session.

**DisplaySnapshot:** revision (integer ≥ 1), guestTimeUs, changed (boolean), frames (list required if changed=true; absent if false). The engine returns an atomic overall state of all displays at the stated guestTimeUs. If knownRevision is identical to the current revision, changed=false, otherwise changed=true. Without knownRevision, the complete snapshot is returned. A future knownRevision is an error -32602.

**Frame:**
- displayId, annunciators: List<string> (active IDs; the rest are off).
- For segment displays: litSegments: List<string> (active IDs).
- For bitmap displays: data (Base64 raw bytes with a length of exactly strideBytes × height).
- No intermediate images or partial updates in CEP 1.0. All IDs must be unique and declared.

Revision starts at 1. It increases monotonically with visible changes, including separate status symbols; jumps forward are permitted, jumps back are not. After reset or state.load, revision must increase so that the host does not keep an outdated frame. Revision is local to the session and is not restored from a save state. The raw frame budget maxFrameBytes counts all bitmap data of a snapshot; the complete JSON response must also stay within maxMessageBytes.

Example with a reduced device profile:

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

The engine may have generated several frames between two requests. The host normally needs only the latest state; the emulation speed does not depend on the GUI rate. Targeted buffering of frames for debuggers or recording is a later feature.

### 8.7 State methods

| Method | params | result |
|---|---|---|
| state.save | sessionId | snapshot: BlobRef, formatVersion:string, guestTimeUs |
| state.load | sessionId, blobId, formatVersion:string | guestTimeUs, displayRevision |

state.save creates a consistent state, serialized in the session queue. It includes all device information required for a compatible resumption: CPU/registers, memory, timers, time, peripherals, held keys, RTC/PRNG if any. Firmware bytes are not part of the snapshot format, but are referenced by firmware identity. The opaque engine format must itself contain the information needed for the compatibility check (at least model/profile, engine format, and the firmware roles/hashes). The host additionally stores model/profile, engine ID, concrete engine version, and firmware roles with hashes.

state.load validates format, device profile, engine compatibility, and firmware binding before taking over the state. If a load is rejected for a domain reason, the old state is kept. If the engine cannot guarantee an atomic takeover, its adapter must ensure a rollback path in advance or not offer state.load (saveState=false). A crash is not a load that was properly rejected; in that case, the host must offer recovery.

By default, the host loads only with an identical engine version. Migration paths between versions are explicitly approved, versioned, and tested. Switching between different engine implementations or between simulator and emulator is not assumed to be save-state compatible. For an interactive resumption, the host then sends input.releaseAll to avoid stuck keys; reproducible tests may deliberately take over the held keys contained in the snapshot.

### 8.8 Error codes

JSON-RPC standard errors are retained (-32700 Parse Error, -32600 Invalid Request, -32601 Method Not Found, -32602 Invalid Params, -32603 Internal Error). CEP reserves the following domain codes in the application-specific server error range:

| Code | Name | Meaning |
|---|---|---|
| -32001 | ProtocolMismatch | No common CEP version |
| -32002 | UnsupportedModel | Model/profile/EngineType not supported |
| -32003 | UnknownSession | SessionId invalid or released |
| -32004 | FirmwareMissing | Required firmware role is missing |
| -32005 | FirmwareInvalid | Format, hash, size, or model incompatible |
| -32006 | UnsupportedCapability | Function not supported |
| -32007 | StateIncompatible | Snapshot not compatible or damaged |
| -32008 | ResourceLimit | Session, blob, or memory limit exceeded |
| -32009 | UnknownBlob | Blob ID invalid |
| -32010 | BlobInvalid | Offset, size, state, or hash wrong |
| -32011 | InvalidLifecycle | Impermissible lifecycle or duplicate create |
| -32012 | InvalidKey | Unknown key or unsupported key combination |

error.message is a short descriptive string, error.data optionally an object with a machine-readable cause and diagnostic context. No confidential file paths, ROM contents, or uncontrolled stack traces in error responses.

Example:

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

Except where an exception is explicitly documented, domain errors must be returned without an observable change to the target session. Transport errors are not JSON-RPC server errors: EOF, timeout, damaged messages, or a wrong response ID are reported by the adapter layer.

## 9. Execution, concurrency, and fault isolation

### 9.1 Scheduling model

- Each instance gets its own asynchronous command queue (actor/mailbox model).
- Mutations such as advance, input, reset, and load are strictly serialized for a session. Display and state are read consistently within the same order.
- The GUI thread executes no engine operation synchronously. Only the takeover of a finished frame and its presentation take place on the respective UI thread.
- A monotonic host clock determines the outstanding virtual time. Pause, speed factor, and a separate time budget apply per instance.
- Initial scheduling setting: advance slices of approx. 10–20 ms of virtual time, smaller if needed; display polling only for visible devices at e.g. 30 Hz, adaptive. Background devices can continue running without constantly querying the display.
- Under overload, the scheduler may run virtually slower; it must not skip virtual time unnoticed, lose inputs, or block an engine until the next GUI action.
- Waiting inputs enter the session queue before subsequent advance slices. At most one planned advance outstanding per instance; backpressure instead of unlimited queues.
- A multi-session worker is optional: the host divides its one connection fairly among the active sessions. If engines are too slow, the host can fall back to separate processes.
- Pause prevents new advance jobs after the current request has been processed; keys to be released are still processed. Pausing other devices has no influence on the target instance.

```text
Host runtime (simplified)

Instance A -> Queue A -> Adapter A -> Process A
Instance B -> Queue B -> Adapter B -> Process B
Instance C -> Queue C -> Adapter C -> Process C

UI: receives immutable snapshots per InstanceId
State Store: separate namespace per InstanceId
```

### 9.2 Example of a sequence with two instances

| Order in time | Worker A, session s1 | Worker B, session s1 |
|---|---|---|
| 1 | session.create → state A | session.create → state B |
| 2 | input.keyDown(digit-1) | – |
| 3 | advance(50000), keyUp(digit-1) | advance(10000) |
| 4 | display.getFrame | input.keyDown(digit-2) |
| 5 | pause by the host | advance(50000), keyUp(digit-2) |
| 6 | state.save A | display.getFrame |
| 7 | session.reset A | continue running |
| 8 | session.destroy A, terminate worker A | continue running, state unchanged by A |

The two sequences may overlap in time. The order matters only within a single session or the shared connection. The table does not represent a deterministic wall time for the operating system.

### 9.3 Errors and restart

The host sets timeouts per operation (start/handshake initially 10 s, small commands 2 s, large blob/state operations with their own configurable timeout). The values are targets, to be measured in real adapters. After a timeout or an invalid response, it cannot be determined whether the operation was executed. Therefore:

1. Mark the connection as defective, stop new operations on it.
2. Move affected sessions to Faulted, keep the last usable display, make the error visible.
3. Terminate the worker in a controlled way, kill the process if necessary; block the old generation.
4. Offer a restart with a new connection/session identity and, where applicable, the last confirmed save state.
5. No automatic repetition of inputs whose execution is unknown.

All other independent workers remain active. With in-process adapters, hard crashes cannot be isolated; therefore run only verified, trusted native engines or own managed engines in the host process.

## 10. Native interface and internal .NET adapters

### 10.1 Internal session contract (C#)

The C# interface serves the own host and its adapters, not as a mandatory binary interface for plugins. The concrete type definition and error mapping are derived from the CEP specification during implementation.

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

A provider is a factory/management instance; it holds no shared mutable device state. Each create generates its own ICalculatorSession. Session implementations own or reference worker leases. The provider may terminate workers only when all sessions have been closed. Returned objects are not mutated afterwards; binary buffers are managed by documented ownership/lifetime rules.

### 10.2 Optional C ABI, draft v1

Native libraries can implement the same CEP request/response contract within one process. The same logical handshake sequence applies; only the NDJSON framing and the process start are omitted.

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

ABI rules:

- Export names unchanged; C linkage and C calling convention (cdecl on x86 Windows, otherwise the respective platform C ABI); add required export attributes in the build. ABI version 1 is independent of CEP version 1.0.
- cep_create creates an isolated connection/engine context or returns NULL. The same session rules apply per context as for IPC.
- cep_request processes exactly one UTF-8 JSON request without LF/BOM and returns one response as a byte sequence. Return value 0 means successful transport, not necessarily success in the domain; domain errors are in the JSON.
- Negative return values denote ABI/transport errors; the plugin contract must return response=NULL and response_length=0. The CEP adapter treats such errors as connection errors.
- The response is allocated exclusively by the plugin and released exclusively with cep_free_response before cep_destroy is called. Release a non-NULL response even if processing failed. The request remains the property of the host and is valid during the call; afterwards, the plugin must not reference the request pointer.
- No C++ exceptions or language runtime exceptions across the ABI boundary; no export of STL types, C# objects, bool layout, or C++ vtables.
- Serialized calls per connection, different contexts in parallel only if the native adapter actually supports this. No callbacks in v1.
- cep_destroy releases all associated resources. The library may be unloaded only when no context, function, or buffer references exist any more.
- engine.shutdown closes the protocol context, cep_destroy finalizes the native resources. With a shared worker, shutdown applies only without active sessions.

For platforms without generic dynamic loading, the engine is registered permanently or bundled, but the same semantic interface is used. WASM can later use the same JSON messages or a versioned binary alternative.

## 11. Persistence, packaging, and security

### 11.1 Proposed directory structure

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

Installed packages and user data are stored outside the source repository in the usual app data area of the platform. Firmware and private states are not shipped with public packages.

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

### 11.2 State management

instance.json contains InstanceId, DisplayName, device/profile, skin, engine/version/mode, firmware hash assignment, settings, and a reference to a snapshot. No temporary worker or session identifier.

Snapshot files are immutable and are checked by SHA-256. A metadata record contains formatVersion, size, hash, model/profile, EngineId/version, firmware roles/hashes, creation time in UTC, and guestTimeUs. On save: write temporary files, check them, move them atomically into the target directory, then replace the current pointer atomically. Errors must not overwrite the last valid state. Quotas and retention of old saves are configurable.

Cloning a running instance requires a snapshot and a new InstanceId. The new session gets its own copy of the mutable state. Simultaneous devices must never share the same RAM or writable file namespace. When the same persisted InstanceId is opened, the host shows the existing instance; for an independent copy, the user has to clone. Write locks prevent different host processes from editing the same persisted instance in parallel.

### 11.3 Security and plugin lifecycle

- Validate manifests, JSON schemas, paths, expected hashes, and file sizes before the start. License statements in manifests are not a legal review.
- Install packages by version; replace updates atomically and not during active use. Active sessions remain bound to their current engine version.
- Do not start unknown executable code without asking. Trusted sources, hash/signature checks, and explicit consent to newly installed engines.
- No shell interpolation. Limit process rights, working directory, environment variables, and access to files as far as practicable. Without an additional operating system sandbox, processes are not securely isolated.
- Limit processes, blobs, output volumes, file paths, and archives; consider symlinks, path traversal, and ZIP bombs. No uncontrolled scripts or external resources in skins.
- Log stderr of third-party engines as untrusted text, limit the rate, do not log sensitive data and firmware contents by default.
- Transport and store ROMs only locally, no automatic publication or upload. For diagnostics or remote engines, consent is a separate later use case.
- One process per instance improves crash isolation, but is neither a sandbox nor an automatic separation of licenses.

### 11.4 Platform strategy

| Target | Strategy |
|---|---|
| Windows | Stdio processes; native .dll optional |
| Linux | Stdio processes; native .so optional |
| macOS | Stdio processes; native .dylib optional, consider signing/packaging |
| Android | Bundled native/managed engines suited to the platform, separate integration tests |
| iOS/iPadOS | Bundled, registered compatible engines; check AOT/store requirements |
| Browser | WASM engines and a separate web worker/adapter design; do not assume a local stdin/stdout process model |

Not every historical emulator can be ported to every platform. The desktop API is therefore transport-neutral; the platform matrix of an engine is in its manifest. In mobile or web in-process mappings, it must actually be possible to instantiate engine contexts several times. If an adapter can provide neither several independent contexts nor a suitable separate execution context per device, it is not approved for multi-instance operation on this platform and must not be presented as a fully supported engine. Native AOT can restrict loadable managed assemblies.

## 12. Licensing

Recommendation: MIT for the self-developed framework core, UI, CEP contracts, SDK, and own simulators. Own visual assets and documentation optionally CC BY 4.0, each with an independent check of rights. The MIT license also permits proprietary further development of the own code.

| Candidate | Documented starting point / item to check |
|---|---|
| Nonpareil | GPL-2.0-only for the emulator code; observe additional license statements for associated files. |
| Emu48 / Emu48+ | GPL; check the exact version/files of the chosen distribution and dependencies. Emu48 documentation historically GPLv2 or later. |
| Emu42 | GPL-2.0-or-later according to the manual. |
| CasioEmuMsvc | Repository GPL-3.0; check exact file and dependency licenses. |
| Saturnus | MIT according to the project; check version and dependencies. |
| Original ROMs | Not covered by the emulator license; clarify use and redistribution individually. |
| Skins, manufacturer logos, photos, fonts | Not automatically released by the expiry of original design rights; independent clearance of rights. |

GPL-2.0-only and GPLv3 cannot readily be merged in one uniform derived program. MIT code is in principle suitable for both GPL versions, but the concrete combination is subject to the relevant GPL obligations. IPC or separate repositories alone do not automatically make a combination permissible. Truly independent programs, as well as their distribution and coupling, are to be assessed before publication; in case of conflict, plan for alternative engines, separate lawful distribution variants, or additional permissions.

Before each publication: check complete third-party notices, license texts, source code offers, and, if needed, build/installation instructions, as well as ROM and asset rights. This architecture decision does not replace a legal review.

## 13. Implementation plan and acceptance criteria

### Phase 0 – Contract and test harness

- Agree on CEP 1.0, create JSON schemas for manifests, device, skin, and messages.
- Minimal echo/fake worker in a second language that simulates two sessions independently.
- Host-side discovery, handshake, protocol validation, timeouts, and worker supervision.
- Multi-instance tests **before** GUI and hardware integration.

### Phase 1 – HP-35 simulator

- Simple functional device profile and an independent skin.
- RPN engine in C# with device-specific numerical precision, stack, memory, and display logic; document differences.
- Segment renderer, mouse/keyboard routing, session state.
- Several independent instances of the same simulator. A separate process per instance is the reference path; optionally, cleanly isolated managed engine sessions later.

### Phase 2 – First native emulator

- Evaluate a Nonpareil adapter as a process plugin; clarify ROM procurement and licenses separately.
- Run the HP-35 with simulator and emulator through the same device profile.
- If the HP-35 ROM path is not feasible legally or technically, alternatively integrate the HP-48GX with Emu48+ as the first emulation, based on verified firmware use.
- The host must not need a device-specific calculation or a skin change for the engine integration; only additions to the device profile for functions that were missing before are permitted.

### Phase 3 – Further devices

- HP-15C (segment LCD); HP-48GX (matrix display); further Emu48/Emu42 models.
- Evaluate CasioEmuMsvc as an engine across manufacturers (with checked licenses/firmware).
- Start various devices at the same time; load measurements and platform builds.

### Phase 4 – Expansion

Optional C ABI; proven multi-session workers; mobile/WebAssembly adapters; peripherals, virtual connection of several instances, and debugger. These functions are not part of the first binding CEP 1.0 scope.

### Acceptance tests with a focus on multiple instances

| Test ID | Scenario | Success criterion |
|---|---|---|
| T-01 | Two HP-35 instances / same engine version | Different calculation sequences, independently correct display/memory states. |
| T-02 | HP-35 simulator and HP-48GX emulator at the same time | Both work, independently of input/GUI focus and engine type. |
| T-03 | Two HP-48GX of the same engine with the same immutable ROM copy | No shared writable memory; programs and values independent. |
| T-04 | Four mixed devices, ≥ 30 minutes | No mixed state, no wrong displays/inputs, no mutual reset; resources logged. |
| T-05 | Pause one instance and let another continue | Virtual time of the paused instance stays constant, the other time advances. |
| T-06 | Reset and destroy A while B calculates | B continues unaffected; A resources released. |
| T-07 | Save A, B changed, restore A | A restored consistently; B remains unchanged. |
| T-08 | Deliberately terminate engine process A | Host and B remain functional; A shows Faulted and an option to restore. |
| T-09 | Timeout after a mutating operation | No uncontrolled retry; only the affected worker is faulted. |
| T-10 | Duplicate SessionId s1 in two workers | Each input/response is assigned to the correct InstanceId. |
| T-11 | Outdated response after a restart | The host ignores the old generation; the new state remains unchanged. |
| T-12 | Switch the skin while the engine keeps running | No loss of the session, no change to the device values. |
| T-13 | Firmware missing, wrong hash, damaged state | Correct errors; no silent change of operating mode and no unnoticed loss of state. |
| T-14 | Plugin in another language (e.g. Python or C++) | Identical CEP conformance test without adapting the host protocol logic. |
| T-15 | Two sessions in an optional multi-session worker | Different SessionIds; complete tests for isolation, fairness, release. |
| T-16 | Correct/faulty segment and bitmap frames | Validation of IDs, revision, number of bytes, pixel format, and bounds. |
| T-17 | Blob transfer over several chunks, checksum error | Exact reassembly; a broken blob is not committed. |
| T-18 | Save, close, restart of the whole application | Persisted InstanceId, configuration, and valid snapshot can be found again. |
| T-19 | Clone a session and operate it separately | New InstanceId, same initial values, independent afterwards. |
| T-20 | Two visible views of the same instance | Both show the same state; no second engine session, inputs routed correctly. |
| T-21 | Unsupported CEP major / wrong response ID / oversized message | Clean handshake abort or connection faulted, no host crash. |

T-02/T-03 can be accepted only once lawfully usable firmware is available and an emulator is integrated; before that, a fake worker tests the transport and isolation logic, not the real device emulation.

### Performance targets (preliminary)

- At least four desktop instances running at the same time as the first minimum acceptance; no global maximum hard-coded in the technology. The resource limit per host/engine is configurable.
- The UI remains usable during start, save/load, and emulation.
- Target for visible simple devices: p95 input-to-display ≤ 100 ms on a reference computer to be defined later, with four active instances; measure complex emulation separately.
- The controller polls visible frames adaptively, target approx. 30 Hz when needed. Do not limit the virtual device speed by this target.
- Measured values: CPU consumption, memory per worker, queue latency, display latency, and number of timeouts. Optimize through a native C ABI or multiplexing only on the basis of the measurements.

## 14. Open decisions and references

### Open decisions

- Confirm the project name and a binding naming convention for packages/models.
- Create exact HP-35 function, display, and firmware profiles from permissible sources; test simulator rounding/precision.
- Assess the rights and adaptation effort of Nonpareil, Emu48+, and CasioEmuMsvc at the concrete commit.
- Secure CEP errors, limits, and memory semantics with JSON schemas and common tests before a release.
- For mobile platforms, evaluate the actual multi-instance capability of the selected native engines and app distribution.
- The UI design, window/tab concept, and distribution of background devices are open; the instance model supports several windows or tabs equally.

### References (starting point for implementation and review)

- JSON-RPC 2.0: https://www.jsonrpc.org/specification
- Avalonia framework and license: https://github.com/AvaloniaUI/Avalonia
- Avalonia supported platforms: https://docs.avaloniaui.net/docs/supported-platforms
- Microsoft – native interoperability: https://learn.microsoft.com/dotnet/standard/native-interop/
- Microsoft – Native AOT and limitations: https://learn.microsoft.com/dotnet/core/deploying/native-aot/
- Nonpareil – source code and license notes: https://github.com/brouhaha/nonpareil
- Emu48 – developer page and FAQ: https://hp.giesselink.com/emu48.htm and https://hp.giesselink.com/emu48faq.htm
- Emu42 – manual and license: https://hp.giesselink.com/Emu42/Emu42.htm
- CasioEmuMsvc: https://github.com/telecomadm1145/CasioEmuMsvc
- Saturnus: https://github.com/ractive/saturnus
- European Commission – license comparison: https://interoperable-europe.ec.europa.eu/collection/eupl/solution/licensing-assistant/find-and-compare-software-licenses
- FSFE – license compatibility: https://fsfe.org/freesoftware/legal/faq.en.html
- DPMA – design protection: https://www.dpma.de/schuetzen/designs/designschutz

**Key message:** A calculator is a concrete InstanceId with its own explicit lifecycle and its own engine context. Device profiles, skins, and engines are replaceable components; the versioned CEP contract connects them, not a particular language or GUI library. Process isolation and uniform scheduling are the default strategy for running historical single-instance emulators reliably at the same time.
