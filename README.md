# 🛠 User Guide: VR & PC Multiplayer Shared Environment

This guide explains the synchronization protocol between a PC Host and a Meta Quest Client.

## 🌐 Scene Architecture

* **SampleScene**: The primary shared environment. The PC Host must start here.
* **VRScene**: The initialization and waiting room. The Meta Quest starts here to establish the network handshake.

---

## 🚀 Connection Protocol

### Step 1: Initializing the PC Host

1. Open **SampleScene** in the Unity Editor (Mac/PC).
2. Enter **Play Mode**.
3. Use the on-screen Network GUI to select **"Create/Host Session"**. The PC is now broadcasting the session.

### Step 2: Joining via VR Headset

1. Launch the application on your Meta Quest (the headset should boot into **VRScene**).
2. A 3D interactable cube will appear in front of you.
3. **To Join**: Aim your VR laser at the cube and press the **Trigger**. You will be instantly synchronized and teleported into the PC's shared environment.

---

## 🎮 Controls & Interaction Matrix

### 💻 PC / Desktop Player

| Action | Key / Input |
| :--- | :--- |
| **Movement** | `W` `A` `S` `D` keys |
| **Network Cursor** | Hold `Option` (or `Alt`) + Mouse Movement |
| **Spawn Networked Cube** | Press `P` |

### 🥽 VR / Meta Quest Player

* **Interaction**: Standard Trigger and Grip buttons for object manipulation.
* **Synchronization**: Real-time tracking of head (HMD) and hand controllers is visible to the PC player.
