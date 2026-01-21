# 📱 Attendance App (React Native + ASP.NET Core)

A simple cross-platform Attendance application built using **React Native (Expo)** for mobile and **ASP.NET Core Web API** for backend.

This project demonstrates real-world mobile–backend communication and is tested on a **real iPhone device**.

---

## ✨ Features

- Mark attendance as **Present / Absent**
- View attendance list in real time
- REST API built with ASP.NET Core
- Mobile app built with React Native (Expo)
- Works on **iOS Simulator and real iPhone**
- Proper CORS & network configuration

---

## 🛠 Tech Stack

### Mobile
- React Native
- Expo
- TypeScript

### Backend
- ASP.NET Core Web API (.NET 8)
- In-memory data store
- RESTful APIs

---

## 📂 Project Structure

AttendanceApp2026/
│
├── backend/
│ └── Attendance.Api/
│
├── mobile/
│ └── AttendanceMobile/
│
├── README.md
└── .gitignore


---

## 🚀 How to Run the Project

### 1️⃣ Backend (API)

```bash
cd backend/Attendance.Api
dotnet run


http://<YOUR_LOCAL_IP>:5272/api/attendance


2️⃣ Mobile App (Expo)
cd mobile/AttendanceMobile
npx expo start


Open Expo Go on your iPhone

Scan the QR code

Make sure phone & Mac are on the same Wi-Fi

📱 Tested On

macOS (Apple Silicon M1)

iOS Simulator

Real iPhone via Expo Go

📌 Notes

localhost cannot be used on real devices

Backend is bound to 0.0.0.0 for network access

IP address must be updated in mobile app for real device testing

👨‍💻 Author

Suraj Kasar