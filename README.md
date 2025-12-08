# 🏫 Campus Reservation System | 校園教室預約管理系統

![ASP.NET MVC](https://img.shields.io/badge/Backend-ASP.NET%20MVC-blue) ![Bootstrap](https://img.shields.io/badge/Frontend-Bootstrap%205-purple) ![SQL Server](https://img.shields.io/badge/Database-SQL%20Server-red) ![RWD](https://img.shields.io/badge/Design-RWD-green)

> 一套針對虎科教室管理設計的響應式 (RWD) 預約系統。整合了 **多重身分驗證**、**即時衝突偵測** 與 **視覺化狀態管理**，解決傳統人工借用流程繁瑣與資訊不透明的痛點。

---

## 🎬 Project Demo (功能展示)

### 📺 完整功能介紹 (7 min Walkthrough)

[![Campus Reservation System Demo](https://img.youtube.com/vi/WJCQZmEY8GI/maxresdefault.jpg)](https://youtu.be/WJCQZmEY8GI)

### ✨ 核心功能預覽

| **視覺化教室狀態 (首頁)** | **響應式預約介面 (RWD)** |
|:---:|:---:|
| <img src="你的圖片連結_1.gif" width="100%"> | <img src="你的圖片連結_2.gif" width="100%"> |
| 直觀顯示教室狀態（可預約/使用中），並支援關鍵字快速搜尋。 | 針對行動裝置優化，導覽列自動切換為漢堡選單，表單欄位自動排版。 |

---

## 💡 Background & Objective (開發背景)

[cite_start]校內舊有的場地借用流程多依賴紙本或僅支援電腦版網頁，造成學生查詢不便、管理員難以即時掌握教室使用狀況 [cite: 163, 164, 283]。
本專案旨在開發一套 **介面友善** 且 **管理高效** 的系統，透過 **Bootstrap Grid System** 實現跨裝置瀏覽體驗，並透過後端邏輯自動化處理預約衝突。

---

## 🚀 Key Features (系統特色)

### 🛡️ 權限與身分管理 (Role-Based Access Control)
* [cite_start]**多重身分驗證**：系統依據註冊信箱 (`@gm.nfu.edu.tw`) 自動判斷並分級使用者 [cite: 171, 172, 232]：
    * **學生 (Student)**：可預約教室、查看個人紀錄。
    * **教職員 (Staff)**：同學生權限，但具備不同識別標籤。
    * [cite_start]**管理員 (Admin)**：擁有全域權限，可查看所有歷史紀錄、強制取消預約、管理設備報修 [cite: 174, 179]。
* [cite_start]**安全性防護**：針對非登入狀態的使用者，強制導回首頁，防止未授權訪問特定功能頁面 [cite: 275]。

### 📅 智慧預約與衝突偵測 (Smart Reservation)
* [cite_start]**時段衝突自動偵測**：預約表單提交時，後端自動比對資料庫現有紀錄，若時段重疊則即時阻擋並提示使用者，防止場地重複借用 [cite: 177, 248]。
* [cite_start]**視覺化狀態燈號** [cite: 167, 217-219]：
    * 🟢 **可預約**：當前無人使用。
    * 🟡 **即將使用**：未來 3 小時內已被預約。
    * 🔴 **使用中**：當前時段已被佔用。

### 📱 RWD 響應式設計 (Responsive Design)
* [cite_start]**Bootstrap Grid System**：表單輸入框 (`col-sm-6`, `col-md-6`) 隨螢幕寬度自動調整排列 [cite: 169, 280]。
* [cite_start]**漢堡選單 (Hamburger Menu)**：當螢幕寬度小於 768px (管理員為 992px) 時，導覽列自動收折為漢堡選單，並加入翻轉動畫提升互動感 [cite: 183, 278, 279]。
* [cite_start]**表格優化**：在行動裝置模式下，自動隱藏非必要欄位，保持版面簡潔易讀 [cite: 281, 282]。

---

## 🛠️ Tech Stack (技術棧)

### Front-End
* [cite_start]**Core**: HTML5, CSS3, **JavaScript**, **jQuery** [cite: 188]
* [cite_start]**Framework**: **Bootstrap 5** (Grid System, Components) [cite: 169]
* [cite_start]**Plugins**: Owl-Carousel (輪播牆) [cite: 170, 187][cite_start], SweetAlert (美化彈跳視窗) [cite: 186][cite_start], Bootstrap-Icons [cite: 185]

### Back-End & Database
* [cite_start]**Framework**: **ASP.NET MVC (C#)** [cite: 144]
* **Architecture**: MVC Pattern (Model-View-Controller)
* **Database**: Microsoft SQL Server
* **ORM**: Entity Framework (Database First / Code First)

---

## 🔄 System Architecture & Flow (系統架構)

### 資料庫設計 (Database Schema)
[cite_start]本系統核心由三張資料表構成，確保資料關聯性與完整性 [cite: 202]：
1. `[Accounts]`: 儲存使用者帳號、密碼與身分權限 (Role)。
2. `[ReservationRecords]`: 記錄預約詳情 (借用人、時間、教室 ID、狀態)。
3. `[RepairRequests]`: 記錄設備報修單據。

### 核心功能模組
1. [cite_start]**首頁 (Index)**: 整合 Owl-Carousel 輪播與教室卡片展示，透過 CSS Grid 實現卡片式排版 [cite: 214-217]。
2. [cite_start]**查詢系統 (Query)**: 支援 **日期範圍** 與 **特定教室** 的複合篩選，並提供「反藍機制」高亮顯示今日預約 [cite: 178, 224, 225]。
3. **預約流程 (Reserve)**: 
   * [cite_start]點擊教室卡片 -> 彈出 Modal 表單 (自動帶入教室資訊) -> 填寫時間 -> 後端衝突檢查 -> 寫入資料庫 [cite: 175, 177, 251-253]。
4. [cite_start]**後台管理 (Admin)**: 具備全域歷史紀錄查詢、一鍵取消預約、設備報修單管理功能 [cite: 174, 264-267]。

---

## 👨‍💻 Developer's Note (開發心得)

[cite_start]**Role**: **Frontend Lead & Full-Stack Developer** (Contribution: ~70%) [cite: 165]

此專案為課堂期中報告，我與另外兩名組員合作完成。作為主要開發者，我負責了絕大部分的 **前端介面優化 (UI/UX)** 與 **後端邏輯整合**。

* [cite_start]**AI 協作開發**：善用生成式 AI 工具輔助撰寫 C# 後端邏輯與 SQL 查詢語句，大幅縮短開發週期 [cite: 165]。
* **UX 細節堅持**：
    * [cite_start]為按鈕與卡片加入 **微互動 (Micro-interactions)** 動畫，提升操作回饋感 [cite: 182, 222]。
    * [cite_start]在表單設計上，實作 **自動填入 (Auto-fill)** 功能，減少使用者重複輸入資訊的負擔 [cite: 181, 245]。
    * [cite_start]堅持 **RWD 優先**，針對手機版特別優化表格顯示欄位，避免資訊過載 [cite: 281]。
