# Web GDGL
這是基於 ASP.NET Core MVC 所建立之網站  
有前後台之分  
前台為 [GDGL](https://github.com/NGUST-Project-Team/GDGL) 之產品介紹  
後台為其開發工作分派與追蹤系統  

## 規定與定義
### 共用程式碼
`site.js` `site.css` 代表多數檔案共用之 css js  
若 js css 程式碼需要給多個檔案引用才可寫在此處  

### page
每個網址頁面之 cshtml 若需要用到 css js  
都應有同檔名的 .js、.cshtml.css 各一個  
若資料、指令中寫到 `xxx page` 一詞  
則代表且僅代表 `xxx.cshtml` `xxx.cshtml.css` `wwwroot/js/xxx.js`  
是否包含 `site.js` `site.css` 則自行判斷  

### page 撰寫
cshtml css js 三者應該分檔案撰寫  
不可在 cshtml 中寫 css js  
前台與後台的頁面皆使用 Razor Pages 實做  
並且 url 路徑直接對應 `src/Web-GDGL/Pages/` 資料夾下的路徑  
能使用後端動態渲染的部份盡量使用動態方式  
一些功能性的東西如使用 post 上傳頭像等 才使用 API  
列如 `/backend/task_list` 需要 tasks 列表  
但因此處可以透過後端動態渲染  
所以不該使用 API 取得 tasks 列表  

## 網址前後台區分方式
### 前台
網址 url 中 `/` 路徑下的檔案皆為前台公開資源  
如 `https://example.com/*.html` `https://example.com/*.css` 等等  

### 後台
若為 `/backend/` 路徑之檔案與資料夾 則皆為後台隱密資源  
如 `https://example.com/backend/*.html` 等等  
需要登入才可訪問  

### API
API 之 url 不區分前後臺  
所有 API 之 url 開頭都應該為 `/api/v1`  
`v1` 為 API 版本 後續可能更動  

## 專案需求大致描述
### 容器化
使用 docker 開啟 dotnet  
並使用 docker compose 建構專案容器與 postgresql 系統    

### 登入與身份驗證系統
透過 ASP.NET Core Identity 與 postgresql 實現記錄與驗證使用者  
權限則依靠 Identity Role 實現  
使用客戶端的 HTTP-only Cookie 紀錄 token  
以下直接稱此 token 為 `身份密鑰`  
並設置 SameSite=Lax  

### 資料庫
使用 postgresql  
透過 EF Core 做 ORM 與 migration  
身份驗證相關的資料表則透過 ASP.NET Core Identity 自動建立  
每個表都應該紀錄資料建立時之 UTC 時間  

### 前台
皆為公開靜態內容  
不呼叫 API  
但 login 功能為例外 其屬於前台但需要呼叫登入 API  
需要以下 page:
- `/index` 預設頁面  
    僅須一個超連結用於前往登入界面  
    後續階段再繼續實做產品介紹  
- `/login` 登入界面  
    需要有 `名稱` `密碼` 兩個輸入框  
    與一個登入按鈕觸發登入 API  

### 後台
其 url 都以 `/backend/` 開頭  
並且需要登入才可訪問  
需要以下 page:
- `/backend/task_list`  
    成功登入後導向此頁面  
    列出 tasks 列表  
- `/backend/task`  
    指定 task 之詳細內容頁面  
- `/backend/manage`  
    僅 owner 權限可訪問  
    列出成員列表與相應權限等級  
    用於新建、刪除帳號  
    並管理帳號權限等級  
- `/backend/setting`  
    用於更改頭像、使用者名稱  
- `/backend/deny`  
    封禁頁面  
    若成功登入一個被設為 deny 的帳號  
    則導向此頁面

除了 `/backend/deny` 以外  
每個 `/backend/` 的頁面都要有一個左側邊欄  
使用 _Layout 實現共同渲染  
該欄由上到下需要有:
- 用戶頭像與名稱  
    頭像放左邊  
    名稱放右邊  
- `/backend/task_list` 之連結  
- `/backend/manage` 之連結  
    此連結僅 owner 可見  
- `/backend/setting` 之連結  
- 登出按鈕  

### 權限
由高階到低階需要以下權限等級:
- owner  
    能新建、刪除帳號  
    可以管理帳號權限等級  
    並且擁有 admin 之權限  
- admin  
    能新增、修改、指派或取消指派、關閉或重啟、刪除任務  
    並且擁有 user 之權限  
- user  
    能在被指派的任務中寫回報  
    並管理個人帳號資料  
- deny  
    被封禁的帳號  
    沒有任何權限  
    也不能訪問除 `/backend/deny` 以外之頁面  

### API
透過 API Controller 實做  
以身份密鑰確認身份  
且禁止跨站訪問  

## 詳細設計
### 容器
使用者敏感資料放在 `./data/`  
並透過 docker compose volumes 掛載在容器內部的 `/data/` 路徑下  

### 資料庫
除了身份驗證相關的資料表將透過 ASP.NET Core Identity 自動建立  
還需要以下資料表:
- tasks  
    紀錄所有任務  
    需要一個 `complete` 欄位用於紀錄是否被關閉  
- assign  
    紀錄 tasks 中的任務被指派給誰  
    一個任務可以被指派給多個使用者  
- reports  
    紀錄每個 tasks 的回報內容  
- avatars  
    紀錄用戶頭像檔案名稱  
    只記名稱 不記錄徑  

### API
目前需要以下 api:
- `/api/v1/login`  
    post 為登入  
    登入成功則回傳 200  
    並由前端 js 跳轉至 `/backend/task_list`  
    若累計登入失敗五次則將該帳號改為 deny  
    只能由 owner 恢復權限  
    若登入成功則將失敗次數重新計數  
    若 owner 因登入失敗被設為 deny  
    且沒有其他 owner  
    則只能進入 docker 內部手動修改資料庫內容  
- `/api/v1/logout`  
    登入後才可使用  
    deny 使用者可以也僅可以觸發此 API  
- `/api/v1/task`  
    登入後才可使用  
    post 為新增 task  
    put 為修改、關閉、重啟指定的 task
    delete 為刪除 task  
    僅 owner admin 可使用 post delete  
- `/api/v1/assign`  
    僅 owner admin 可使用  
    get 為取得指定的 task 被指派到的使用者之列表  
    post 為指派指定的 task 到指定的使用者  
    delete 為取消指定 task 於指定使用者的指派  
    task 可以指派給自己  
    也可以指派給 owner
- `/api/v1/report`  
    登入後才可使用  
    get 為取得指定 task 的 reports 列表  
    post 為新增 report  
- `/api/v1/user`  
    僅 owner 可使用  
    get 為取得使用者列表  
    post 為新增使用者  
    put 為修改使用者權限等級或密碼  
    delete 為刪除使用者  
- `/api/v1/user/name`  
    登入後才可使用  
    post 為改變自己的使用者名稱  
- `/api/v1/user/password`  
    登入後才可使用  
    post 為改變自己的使用者密碼  
- `/api/v1/user/avatar`  
    登入後才可使用  
    get 為取得指定帳號的 avatar  
    post 為改變自己的 avatar  
    delete 為刪除自己的 avatar  
    avatar 圖片放在 `/data/avatar/` 中  
    預設頭像圖片為 `default.jpeg`  
