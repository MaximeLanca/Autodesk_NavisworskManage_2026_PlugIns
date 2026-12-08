# Lab 02 – Plugins

**Status: done** (Navisworks Manage 2026, Visual Studio 2022, .NET Framework 4.8)
Working code: [`src/HelloHelp.cs`](src/HelloHelp.cs)

---

## 1. Goal

1. Create an **AddInPlugin**: a button that shows a message box.
2. Create a **DockPanePlugin**: a dockable panel whose button runs the first plugin by its ID.

## 2. What was learned

- A plugin is a public class that derives from a plugin base class (`AddInPlugin`, `DockPanePlugin`…) and carries a `[Plugin("Name", "DeveloperId")]` attribute.
- The full plugin ID is `Name.DeveloperId`, here `HelloHelp.MAXI`. Another plugin can run it with `Application.Plugins.ExecuteAddInPlugin("HelloHelp.MAXI")`.
- `[AddInPlugin(AddInLocation.X)]` decides where the button goes:

  | Value | Where it appears in Navisworks 2026 |
  |-------|-------------------------------------|
  | `AddIn` | Ribbon tab **Tool Add-ins 1** (the tab only exists once a plugin is loaded) |
  | `Help` | Drop-down next to the **?** icon, top right of the window (no "Help" ribbon tab) |

- A dock pane overrides `CreateControlPane()` (returns a WinForms control) and `DestroyControlPane()` (disposes it), and is shown through **View → Windows**.
- A `.cs` file is source code. Visual Studio **compiles** the project into a `.dll`; Navisworks loads the `.dll`, never the `.cs`.
- The file name (`Class1.cs`) does not matter to Navisworks. Only the DLL name and the attributes in the code matter.
- A `.csproj` is the project file (XML) that tells Visual Studio how to build: target framework, references, output type, post-build steps.
- The **project** (source) and the **deployed DLL** live in different places:

  | What | Where | Why |
  |------|-------|-----|
  | Visual Studio project | `C:\Users\<me>\source\repos\…` or this repository | Where code is edited and built |
  | Compiled `Lab02.dll` | `C:\Program Files\Autodesk\Navisworks Manage 2026\Plugins\Lab02\` | Where Navisworks loads it |

  Never put the project inside `Program Files`.

## 3. Final working procedure

### 3.1 Create the project

1. Visual Studio 2022 → **File → New → Project**.
2. Search box: type `framework`.
3. Pick **Class Library (.NET Framework)** with the **C#** icon → Next.
4. Name: `Lab02`. Framework: **.NET Framework 4.8** → Create.
5. Solution Explorer must show:

   ```
   Solution 'Lab02'
    └─ Lab02
        ├─ Properties
        ├─ References
        └─ Class1.cs
   ```

### 3.2 Add the references

1. Right-click **References → Add Reference…**
2. **Browse…** → `C:\Program Files\Autodesk\Navisworks Manage 2026\Autodesk.Navisworks.Api.dll` → Add.
3. **Assemblies** tab → tick **System.Windows.Forms** and **System.Drawing** → OK.
4. Click `Autodesk.Navisworks.Api` under References → **F4** → **Copy Local = False**.

### 3.3 Deploy

1. **Close Navisworks** (it locks the DLL).
2. Open `C:\Program Files\Autodesk\Navisworks Manage 2026\Plugins\`.
3. Create a folder named exactly **`Lab02`** (accept the administrator prompt).
4. Copy `bin\Debug\Lab02.dll` into it:

   ```
   C:\Program Files\Autodesk\Navisworks Manage 2026\Plugins\Lab02\Lab02.dll
   ```

5. Start Navisworks.

### 3.4 Test

1. Ribbon → **Tool Add-ins 1** → **Hello Help** → message box. ✔
2. **View → Windows** → tick **Lab 2 Pane** → the pane appears and can be docked. ✔
3. Click **Run HelloHelp** in the pane → the same message box. ✔

## 4. Not done yet (optional)

- [ ] Automate step 3.3 with a post-build copy (requires running Visual Studio as administrator to write to `Program Files`)
- [ ] Variant from the slides: button in the Help drop-down (`AddInLocation.Help`)
- [ ] Load a plugin dynamically with `Plugins.AddPluginAssembly(path)` + `PluginRecord.LoadPlugin()`
