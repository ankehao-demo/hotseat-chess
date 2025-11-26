# .NET 8 Migration Notes - Phase 1: Pre-Migration Assessment

This document contains the pre-migration assessment and preparation findings for migrating the Hotseat Chess application from .NET Framework 4.7.2 to .NET 8.

## 1. .NET 8 Windows Forms Compatibility

### Windows Forms Support in .NET 8

.NET 8 fully supports Windows Forms applications. Microsoft has continued to invest in Windows Forms as part of the .NET platform, making it a viable target for desktop application migration.

Key points:
- Windows Forms is included in the .NET 8 Windows Desktop Runtime
- The `net8.0-windows` target framework moniker (TFM) enables Windows Forms support
- SDK-style project format is required (conversion from legacy .csproj format needed)

### Windows Version Requirements

According to official Microsoft documentation (https://learn.microsoft.com/en-us/dotnet/core/install/windows), .NET 8 has the following Windows version support:

**Supported Operating Systems for .NET 8:**
- Windows 11 (24H2, 23H2, 22H2 Ent/Edu) - x64, Arm64
- Windows 10 (22H2) - x64, Arm64
- Windows Server 2025, 2022, 2019, 2016, 2012 R2, 2012 - x64, x86

**NOT Supported for .NET 8:**
- Windows 8.1
- Windows 7 SP1 (even with ESU)

### Breaking Change: Windows 7 Support Dropped

**IMPORTANT:** The current application (on .NET Framework 4.7.2) supports Windows 7 SP1 or newer. After migration to .NET 8, Windows 7 and Windows 8.1 will no longer be supported. The minimum supported Windows version will be Windows 10 version 1607 (Anniversary Update) or later.

This is a significant compatibility change that should be communicated to users before the migration.

## 2. Dependency Audit

### Control.Draggable Package

**Current Usage:**
- Package: `Control.Draggable`
- Version: 1.0.5049.269
- Target Framework: .NET Framework 3.5 Client Profile
- Purpose: Enables drag-and-drop functionality for 32 chess piece PictureBox controls
- Location in project: `Chess/Chess/Chess.csproj` (lines 35-37)

**NuGet.org Research Findings:**
- URL: https://www.nuget.org/packages/Control.Draggable
- Last Updated: October 27, 2013 (over 12 years ago)
- Only Version Available: 1.0.5049.269
- Framework Support: .NET Framework 3.5 Client Profile ONLY
- **Status: ABANDONED - No .NET 8 or .NET Standard support**

**Conclusion:** Control.Draggable is NOT compatible with .NET 8 and has no updated version available. A replacement solution is required.

### Alternative Solutions Researched

#### Option 1: FluentDragDrop (Recommended)

**Package Details:**
- Package: `FluentDragDrop`
- Current Version: 2.2.1
- URL: https://www.nuget.org/packages/FluentDragDrop
- License: MIT
- Last Updated: November 2025 (actively maintained)
- Total Downloads: 7,500+

**Framework Support:**
- net6.0-windows7.0
- net7.0-windows
- net8.0-windows (exactly what we need)
- net8.0-windows7.0
- net9.0-windows
- net10.0-windows
- net10.0-windows7.0

**Description:** "Drag&Drop in WinForms is cumbersome and error-prone. There are multiple events to handle, members to track and properties to set on at least two controls. This package brings rich Drag&Drop experience to your app, just by adding a few simple lines of code."

**Recommendation:** FluentDragDrop is a modern, actively maintained alternative that supports .NET 8 and provides similar drag-and-drop functionality for Windows Forms controls.

#### Option 2: Custom Implementation Using Built-in Windows Forms APIs

If FluentDragDrop doesn't meet the specific requirements, a custom drag-and-drop implementation can be created using built-in Windows Forms events:

- `MouseDown` - Capture the start of a drag operation
- `MouseMove` - Update the control position during drag
- `MouseUp` - Complete the drag operation

This approach requires more code but has no external dependencies.

### Migration Recommendation

**Primary Recommendation:** Replace Control.Draggable with FluentDragDrop package.

**Fallback Option:** If FluentDragDrop doesn't work well with the chess piece movement logic, implement custom drag-and-drop using built-in Windows Forms mouse events.

## 3. Project File Changes Required

The following changes will be needed during the actual migration (Phase 2):

1. **Convert to SDK-style project format** - The legacy .csproj format must be converted to the new SDK-style format
2. **Update TargetFramework** - Change from `net472` to `net8.0-windows`
3. **Add UseWindowsForms** - Set `<UseWindowsForms>true</UseWindowsForms>` in the project file
4. **Remove packages.config** - SDK-style projects use `<PackageReference>` instead
5. **Add System.Drawing.Common** - May be required as a NuGet package for System.Drawing functionality
6. **Replace Control.Draggable** - Either with FluentDragDrop or custom implementation

## 4. Functionality to Verify Post-Migration

The following functionality must be tested after the migration is complete:

### 4.1 Start Game Flow
- Player name input validation (both textBox1 and textBox2)
- "Start Game" button (button3) initializes the game correctly
- Name inputs and start button are disabled after game starts
- Initial timer values set to 15:00 for both players

### 4.2 Drag-and-Drop Functionality
- All 32 chess piece PictureBox controls (pictureBox2-33) are draggable
- Pieces can be moved freely on the chess board (pictureBox1)
- Transparent background is maintained during drag operations
- Pieces remain visible and properly positioned after dropping

### 4.3 Timer Countdown
- Player 2's timer (timer1/label1) counts down during Player 2's turn
- Player 1's timer (timer2/label4) counts down during Player 1's turn
- Timers display in "Time: MM:SS" format
- Only one timer runs at a time (mutually exclusive)

### 4.4 End Move Button Functionality
- "End Move" button for Player 2 (button1) pauses timer1 and resumes timer2
- "End Move" button for Player 1 (button2) pauses timer2 and resumes timer1
- Button enable/disable states switch correctly between turns
- Turn alternation works correctly

### 4.5 Win Conditions
- Timeout detection: When a player's time reaches 0:00, appropriate message displayed
- "White has lost" message when Player 1 times out
- "Black has lost" message when Player 2 times out
- Both timers stop after game ends
- Manual checkmate/draw declaration (if implemented)

## 5. Potential Blockers and Concerns

### 5.1 Confirmed Blockers
- **Control.Draggable incompatibility** - Must be replaced before migration can proceed

### 5.2 Potential Concerns
- **Icon resources** - The application uses embedded icon resources which may need adjustment for .NET 8
- **Chess piece images** - Image loading from resources should be verified after migration
- **Timer precision** - Windows Forms Timer behavior should be consistent but worth verifying

### 5.3 No Blockers Found
- .NET 8 fully supports Windows Forms
- System.Windows.Forms namespace is available
- System.Drawing functionality is available (may require System.Drawing.Common NuGet package)
- No other third-party dependencies identified

## 6. Migration Phases Overview

### Phase 1: Pre-Migration Assessment (This Document) - COMPLETE
- Verify .NET 8 Windows Forms support
- Audit dependencies
- Document functionality to verify
- Create backup branch

### Phase 2: Project File Migration (Next)
- Convert .csproj to SDK-style format
- Update target framework to net8.0-windows
- Replace Control.Draggable with FluentDragDrop or custom implementation
- Update any incompatible API calls

### Phase 3: Testing and Validation
- Build and resolve any compilation errors
- Test all functionality listed in Section 4
- Performance testing
- User acceptance testing

---

**Document Created:** November 26, 2025
**Branch:** devin/1764179402-dotnet8-migration-phase1
**Author:** Devin (AI Assistant)
