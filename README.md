# 🏫 Campus Reservation System | 校園教室預約管理系統

![ASP.NET MVC](https://img.shields.io/badge/Backend-ASP.NET%20MVC-blue) ![Bootstrap](https://img.shields.io/badge/Frontend-Bootstrap%205-purple) ![SQL Server](https://img.shields.io/badge/Database-SQL%20Server-red) ![RWD](https://img.shields.io/badge/Design-RWD-green)

> 一套針對虎科教室管理設計的響應式 (RWD) 預約系統。整合了 **多重身分驗證**、**即時衝突偵測** 與 **視覺化狀態管理**，解決傳統人工借用流程繁瑣與資訊不透明的痛點。

---

## 🎬 Project Demo (功能展示)

### 📺 完整功能介紹 (7 min Walkthrough)

[![Campus Reservation System Demo](img/首頁-未登入.jpg)](https://youtu.be/WJCQZmEY8GI)

### ✨ 核心功能預覽

| **視覺化教室狀態 (首頁)** | **響應式預約介面 (RWD)** |
|:---:|:---:|
| 直觀顯示教室狀態（可預約/使用中/即將使用），並支援關鍵字快速搜尋。 | 針對行動裝置優化，導覽列自動切換為漢堡選單，表單欄位自動排版。 |

---

## 💡 Background & Objective (開發背景)

校內舊有的教室借用流程多依賴表單，造成學生查詢不便、管理員難以即時掌握教室使用狀況。
本專案旨在開發一套 **介面友善** 且 **管理高效** 的系統，透過 **Bootstrap Grid System** 實現跨裝置瀏覽體驗，並透過後端邏輯自動化處理預約衝突。

---

## 🚀 Key Features (系統特色)

### 🛡️ 權限與身分管理 (Role-Based Access Control)
* **多重身分驗證**：系統依據註冊信箱 (`@gm.nfu.edu.tw`) 自動判斷並分級使用者：
    * **學生 (Student)**：可預約教室、查看個人紀錄。
    * **教職員 (Staff)**：同學生權限，但具備不同識別標籤。
    * **管理員 (Admin)**：擁有全域權限，可查看所有歷史紀錄、強制取消預約、管理設備報修。
* **安全性防護**：針對非登入狀態的使用者，強制導回首頁，防止未授權訪問特定功能頁面。

### 📅 智慧預約與衝突偵測 (Smart Reservation)
* **時段衝突自動偵測**：預約表單提交時，後端自動比對資料庫現有紀錄，若時段重疊則即時阻擋並提示使用者，防止教室重複借用。
* **視覺化狀態燈號**：
    * 🟢 **可預約**：當前無人使用。
    * 🟡 **即將使用**：未來 3 小時內已被預約。
    * 🔴 **使用中**：當前時段已被佔用。

### 📱 RWD 響應式設計 (Responsive Design)
* **Bootstrap Grid System**：表單輸入框 (`col-sm-6`, `col-md-6`) 隨螢幕寬度自動調整排列。
* **漢堡選單 (Hamburger Menu)**：當螢幕寬度小於 768px (管理員為 992px) 時，導覽列自動收折為漢堡選單，並加入翻轉動畫提升互動感。
* **表格優化**：在行動裝置模式下，自動隱藏非必要欄位，保持版面簡潔易讀。
  
| **漢堡選單** | **表格優化** |
|:---:|:---:|
| <img src="img/RWD-漢堡列.jpg" width="100%"> | <img src="img/RWD-借用紀錄頁面.jpg" width="100%"> |

---

## 🛠️ Tech Stack (使用技術)

### Front-End
* **Core**: HTML5, CSS3, **JavaScript**, **jQuery**
* **Framework**: **Bootstrap 5** (Grid System, Components)
* **Plugins**: Owl-Carousel (輪播牆), SweetAlert (美化彈跳視窗), Bootstrap-Icons

### Back-End & Database
* **Framework**: **ASP.NET MVC (C#)**
* **Architecture**: MVC Pattern (Model-View-Controller)
* **Database**: Microsoft SQL Server
* **ORM**: Entity Framework (Database First / Code First)

---

## 🔄 System Architecture & Page Showcase (核心功能模組)

### 資料庫設計 (Database Schema)
本系統核心由三張資料表構成，確保資料關聯性與完整性：
1. `[Accounts]`: 儲存使用者帳號、密碼與身分權限 (Role)。
2. `[ReservationRecords]`: 記錄預約詳情 (借用人、時間、教室 ID、狀態)。
3. `[RepairRequests]`: 記錄設備報修單據。

### 💻 核心頁面展示

#### 1. 首頁 (Index.cshtml) - 狀態總覽與權限區分
整合 Owl-Carousel 輪播與教室卡片展示。
* **未登入狀態**：僅能瀏覽教室狀態 (可預約/使用中/即將使用) 與設備資訊，導覽列顯示登入按鈕。
* **登入狀態**：導覽列顯示使用者名稱與功能選單，點擊教室卡片即可觸發預約功能。

![首頁狀態展示](img/借用卡片.jpg)

#### 2. 查詢預約紀錄 (Query.cshtml)
支援 **日期範圍** 與 **特定教室** 的複合篩選功能，並提供「反藍機制」高亮顯示今日預約，方便使用者快速查找可租用之教室。

![查詢頁面展示](img/查詢頁面.jpg)

#### 3. 會員註冊 (Register.cshtml)
強制使用校內信箱 (`@gm.nfu.edu.tw`) 註冊，系統後端會自動依據學號規則判斷使用者身分 (學生/教職員)，強化校園安全管理。

![註冊頁面展示](img/註冊頁面.jpg)

#### 4. 一般預約頁面 (Reserve.cshtml)
完整的預約表單頁面，支援 **自動填入 (Auto-fill)** 使用者資訊，並具備即時的時段衝突偵測功能，若時段已被借用會立即阻擋提交。

![一般預約頁面展示](img/借用頁面.jpg)

#### 5. 快速彈跳預約 (Modal: _ReservationForm.cshtml)
在首頁點擊教室卡片時觸發的 **AJAX Modal**。使用者無須跳轉頁面，即可在當前畫面快速完成借用申請，大幅提升操作流暢度。

![彈跳預約視窗展示](img/借用彈跳視窗.jpg)

#### 6. 個人歷史紀錄 (History.cshtml)
學生與教職員專屬的個人紀錄頁面。可查看審核狀態 (已核准/已取消/已過期)，並提供「取消預約」按鈕讓使用者自行管理行程。

![個人紀錄頁面展示](img/個人紀錄頁面.jpg)

#### 7. 設備報修 (EquipmentRepair.cshtml)
提供設備故障回報表單，整合教室選擇與故障類型選單，提交後資料將即時傳送至後台資料庫供管理員查閱。

![設備報修頁面展示](img/設備報修歷史紀錄.jpg)

#### 8. 管理員後台 (HistoryAdmin.cshtml)
管理員專屬的權限控管頁面。具備全域權限，可查看全校所有借用紀錄，並擁有 **強制取消** 違規預約的操作權限，確保場地資源合理分配。

![管理員後台展示](img/管理員歷史紀錄.jpg)

---

## 👨‍💻 Developer's Note (開發心得)

**Role**: **Frontend Lead & Full-Stack Developer** (Contribution: ~70%)

此專案為課堂期中報告，我與另外兩名組員合作完成。作為主要開發者，我負責了大部分的 **前端介面優化 (UI/UX)**、**響應式設計(RWD)** 與 **後端邏輯整合**。

* **AI 協作開發**：善用生成式 AI 工具輔助撰寫 C# 後端邏輯與 SQL 查詢語句，大幅縮短開發週期。
* **UX 細節堅持**：
    * 為按鈕與卡片加入 **微互動 (Micro-interactions)** 動畫，提升操作回饋感。
    * 在表單設計上，實作 **自動填入 (Auto-fill)** 功能，減少使用者重複輸入資訊的負擔。
    * 堅持 **RWD 優先**，針對手機版特別優化表格顯示欄位，避免資訊過載。
