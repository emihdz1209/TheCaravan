# Start a Codex session for The Caravan

1. **Before extraction:** create a new **Unity 6.3 LTS → Universal 2D** project called `TheCaravan` in Unity Hub and open it successfully once.
2. Extract **the contents** of this starter pack into the **root** of that existing Unity project. `AGENTS.md` and `THE_CARAVAN_HANDOFF.md` should sit beside `Assets/` and `Packages/`. **Do not nest** a second `TheCaravan` directory under the Unity project.
3. Keep the Unity project open. Install/enable Unity's official Codex plugin if you haven't already (`unity setup codex` or official Codex plugin marketplace). Enable the Unity CLI Pipeline integration and optionally MCP as appropriate to your setup (`unity pipeline install`; `unity mcp configure codex`). See Unity's own current instructions and verify actual commands available.
4. Open Codex pointed at the **Unity project root**. Send this first prompt:

> You are the implementation agent for **The Caravan**. Before modifying anything, read **AGENTS.md** and **THE_CARAVAN_HANDOFF.md** fully, inspect all `DesignReferences/` documents/images, inspect every worksheet of the December 6 recipe workbook, and inventory the current Unity project/assets/plugins/Git state. Follow the handoff's confirmed vs provisional source precedence. Your immediate deliverable is a **working, visually faithful Day 1 vertical slice** in this existing Unity project. Implement in small verifiable milestones, use the active Unity Editor/CLI/MCP and Play Mode, record assumptions/decisions/tests in `development/`, and do not silently invent potion formulas or change the student-authored narrative. First summarize your source and asset audit, propose a short plan, then start implementation.

5. Ask Codex to show evidence of the working scenes after each milestone and retain the original source files. Do not treat uncompiled scripts as completed gameplay.

**This ZIP is a reference/agent handoff bundle, not an existing Unity project or compiled game.**
