# Bugs

## Open Issues

## Active Bugs

- [ ] **Global Keyboard Interception Issue** - Keys 'A' and 'L' being intercepted globally
  - **Priority**: Medium
  - **Component**: Frontend
  - **Description**: The keyboard event listeners for 'A' and 'L' keys are intercepting keypresses globally across the entire application instead of only on the game page.
  - **Reproduction Steps**: 
    1. Navigate to any page other than the game page
    2. Try to type in any text input field
    3. Press 'A' or 'L' keys
    4. Notice the keys don't register in the input field
  - **Expected Behavior**: 'A' and 'L' keys should only be intercepted when actively playing the game
  - **Actual Behavior**: Keys are intercepted on all pages, preventing normal text input
  - **Technical Notes**: Need to scope event listeners to game page only or add conditional logic to check current page context

<!-- Add new bugs here using the format above -->

<!-- Add new bugs here using the format below -->
<!-- 
- [ ] **Bug Title** - Brief description
  - **Priority**: High/Medium/Low
  - **Component**: Frontend/Backend/Both
  - **Description**: Detailed description of the issue
  - **Steps to Reproduce**: 
    1. Step 1
    2. Step 2
  - **Expected**: What should happen
  - **Actual**: What actually happens
  - **Notes**: Additional context or workarounds
-->

## Fixed Issues

## Resolved Bugs

- [x] **Modality Settings Not Persisting** - Game modality settings are not being saved (Resolved on 2025-08-17)
  - **Priority**: High
  - **Component**: Backend
  - **Description**: Changes made to modality settings (visual, audio, spatial, etc.) were not being saved and reverted to default values when the page was refreshed or user navigated away and back.
  - **Root Cause**: Application was using in-memory storage that reset on server restart or page refresh
  - **Resolution**: Implemented SQLite database integration with Entity Framework Core
    - ✅ Created persistent UserSettings table in SQLite database
    - ✅ Updated SettingsController to use database-backed repository
    - ✅ Added automatic database seeding with default settings
    - ✅ Verified settings now persist across server restarts and page refreshes
  - **Verification**: Tested via API endpoints - settings save and retrieve correctly from database
  - **Related Feature**: SQLite Database Integration (completed 2025-08-17)

<!-- Move resolved bugs here -->

---
*Last updated: 2025-08-16*