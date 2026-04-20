# 🛰️ Sensor Telemetry Panel | Hardware-Software Integration

![C#](https://img.shields.io/badge/c%23-%23239120.svg?style=for-the-badge&logo=c-sharp&logoColor=white)
![Arduino](https://img.shields.io/badge/-Arduino-00979D?style=for-the-badge&logo=Arduino&logoColor=white)
![.Net](https://img.shields.io/badge/.NET-5C2D91?style=for-the-badge&logo=.net&logoColor=white)
![License](https://img.shields.io/badge/license-MIT-blue.svg?style=for-the-badge)

A real-time telemetry dashboard developed to bridge the gap between physical environments and high-level software. This project captures data from hardware sensors via **Serial Communication (UART)** and visualizes it through a modern, custom-designed C# Windows Forms interface.

## 🎯 Project Goal

The primary objective is to implement an asynchronous communication bridge between an **Arduino Uno** and a **C# .NET** application. It demonstrates proficiency in embedded systems, protocol handling, and event-driven UI development.

## ✨ Key Features

* **Real-Time Data Streaming:** Seamless data flow from sensors to the PC without UI lag.
* **Asynchronous Communication:** Utilizes the `SerialPort.DataReceived` event and thread-safe `Invoke` methods to ensure a responsive user experience.
* **Custom Dark UI:** A professional, flat-design dashboard built entirely via code for maximum compatibility and performance.
* **Data Parsing Logic:** Implements a custom string-based protocol (`KEY:VALUE|`) for robust data management and parsing.
* **Hardware Fail-Safe:** Integrated error handling for sensor disconnections and port availability.

## 🛠️ Tech Stack

* **Software:** C# (.NET Framework), Windows Forms, Arduino C++ (Sketch)
* **Communication:** Serial/UART (System.IO.Ports)
* **Hardware:** * Arduino Uno / Nano
    * DHT11 (Temperature & Humidity)
    * HC-SR04 (Ultrasonic Distance Sensor)

## 🔌 Hardware Configuration (Pinout)

| Component | Pin | Description |
| :--- | :--- | :--- |
| **DHT11 Data** | Digital 2 | Temperature & Humidity Data |
| **HC-SR04 Trig** | Digital 9 | Triggering Ultrasound Pulse |
| **HC-SR04 Echo** | Digital 10 | Receiving Echo Pulse |
| **VCC** | 5V | Power Supply |
| **GND** | GND | Ground Connection |

## 🚀 Getting Started

### 1. Arduino Setup
* Open the `Arduino_Code.ino` file in the Arduino IDE.
* Install the `DHT.h` library via the Library Manager.
* Upload the code to your Arduino board.

### 2. C# Desktop Application
* Open the project in Visual Studio.
* Ensure your Arduino is connected via USB.
* Run the application, select the correct **COM Port**, and click **Connect**.

## 🧠 Core Competencies Demonstrated
* **Embedded Systems:** Sensor interfacing and data serialization.
* **Software Engineering:** Event-driven programming, asynchronous task handling, and UI/UX design.
* **Protocol Design:** Structuring raw serial data into readable formats.

---
**Developed by [Efe Acer](https://github.com/efeacer)** *Computer Programming Student | Software Developer*
