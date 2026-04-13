# MueblesAR - Setup Verification Checklist

## Scene Selection
- [ ] Open **Assets/Prefabs/Scenes/MainSence.unity** (note: main scene is spelled "Sence" not "Scene")
- [ ] This should be the main AR scene with all game objects

---

## 1. AR Foundation Setup

### AR Session
- [ ] Exists in scene hierarchy
- [ ] Has **ARSession** component
- [ ] Is active and running

### XR Origin / AR Session Origin  
- [ ] Exists in scene
- [ ] Contains the AR Camera as a child
- [ ] Camera component present and configured

### ARRaycastManager
- [ ] Exists as separate GameObject
- [ ] Has **ARRaycastManager** component from ARFoundation
- [ ] Is NOT disabled

---

## 2. Core Managers

### GameManager
- [ ] Exists in scene (singleton pattern)
- [ ] Has **GameManager** script
- [ ] Check Console for: `GameManager.instance is null` error

### ARInteractionsManager
- [ ] Exists in scene
- [ ] Has **ARInteractionsManager** script
- [ ] **HAS EXACTLY ONE CHILD** (the AR pointer)
  - [ ] Child should be a visual indicator (sphere, cylinder, etc.)
  - [ ] Child should be named something like "Pointer" or "ARPointer"
- [ ] Inspector: **aRCamera** field is assigned (drag Main Camera here)
- [ ] Check Console for error: "ARInteractionsManager NO tiene hijo"

### DataManager
- [ ] Exists in scene
- [ ] Has **DataManager** script
- [ ] Inspector fields assigned:
  - [ ] **Items** list is NOT empty
  - [ ] **Button Container** assigned (any container transform)
  - [ ] **Item Button Manager** assigned (the button prefab)

### UIManager
- [ ] Exists in scene
- [ ] Has **UIManager** script
- [ ] Inspector fields assigned:
  - [ ] **Main Menu Canvas** assigned
  - [ ] **Items Menu Canvas** assigned
  - [ ] **ARPosition Canvas** assigned

---

## 3. UI Canvas & Buttons

### Main Menu Canvas
- [ ] Canvas exists
- [ ] Has **Canvas** component
- [ ] First child: **Items Button** (button that goes to items menu)
- [ ] EventSystem exists (usually auto-created with Canvas)

### Items Menu Canvas
- [ ] Canvas exists
- [ ] Has container for dynamic buttons
- [ ] Container is assigned to **DataManager > Button Container**

### Prefabs

#### itemButtonManager Prefab
- [ ] Located in **Assets/Prefabs/**
- [ ] Contains **Button** component
- [ ] Has **THREE CHILD OBJECTS** with exact names:
  - [ ] "ItemName" (TextMeshPro component)
  - [ ] "ItemDescription" (TextMeshPro component)  
  - [ ] "ItemImage" (RawImage component)
- [ ] **ItemButtonManager** script attached

---

## 4. Item ScriptableObjects

### Item Assets
- [ ] Located in **Assets/ScriptableObjects/**
- [ ] Each Item has:
  - [ ] **Item Name** filled
  - [ ] **Item Description** filled
  - [ ] **Item Image** assigned (Sprite)
  - [ ] **Item 3D Model** assigned (Prefab) - **CRITICAL: Cannot be empty**

---

## 5. 3D Model Prefabs

### Each Item's 3D Model Prefab
- [ ] Has **Collider** component (BoxCollider, MeshCollider, etc.)
- [ ] Has **Tag: "Item"** assigned
  - [ ] To assign: Inspector > Tag dropdown > Select "Item"
  - [ ] If "Item" tag doesn't exist, create it: Add Tag > New Tag > "Item"
- [ ] Is in **Assets/3DModels/** or **Assets/Prefabs/**

---

## 6. Common Error Diagnosis

### If you see: "ARInteractionsManager NO encontrado"
- [ ] ARInteractionsManager script is in scene
- [ ] Script class name matches exactly: `public class ARInteractionsManager`

### If you see: "ARRaycastManager NO encontrado"
- [ ] ARRaycastManager component exists
- [ ] AR Session is running
- [ ] Device is detecting planes (AR environments need planar surfaces)

### If buttons don't create models
- [ ] DataManager has Items assigned
- [ ] Each Item has Item3DModel prefab assigned (not null)
- [ ] Check Console for: "item3DModel está vacío"

### If models don't appear
- [ ] Item prefab has collider
- [ ] Item prefab has **Tag: "Item"**
- [ ] 3D model dimensions are reasonable (not too small/large)
- [ ] aRCamera field in ARInteractionsManager is assigned

### If models don't move when touching
- [ ] Device is detecting planes (AR prerequisite)
- [ ] aRPointer child exists and is enabled
- [ ] Raycast is hitting planes (`aRRaycastManager.Raycast()`)

---

## 7. Execution Steps

1. Open MainSence.unity
2. Verify all items in this checklist
3. Look in **Console** for error messages
4. **Fix items according to errors shown**
5. Try running on device or in Editor with AR Simulator

---

## Quick Test in Editor

If you have AR Simulator:
- [ ] Play scene in Editor
- [ ] Check console for setup errors
- [ ] Try clicking the Items button (should show menu)
- [ ] Try clicking an item button (should create 3D model)
- [ ] Try touching the model (should be selectable)

---

## Debug Log Locations

These debug messages help identify what's failing:

```
Console Messages to Look For:
- "ARInteractionsManager NO encontrado" → ARInteractionsManager missing
- "ARInteractionsManager NO tiene hijo" → AR pointer not configured
- "ARRaycastManager NO encontrado" → Raycast component missing
- "ARCamera no asignada en el Inspector" → Inspector field not assigned
- "GameManager.instance es null" → GameManager missing
- "item3DModel está vacío" → Item prefab not assigned
- "itemSelect es null" → Raycast didn't hit model (probably missing "Item" tag)
```
