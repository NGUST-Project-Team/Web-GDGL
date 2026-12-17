# Web GDGL
這是基於 ASP.NET Core MVC 所建立之網站  
有前後台之分  
前台為 [GDGL](https://github.com/NGUST-Project-Team/GDGL) 之產品介紹  
後台為其開發工作分派與追蹤系統  

## 規定與定義
### page
每個網址頁面之 html 都應有同檔名的 .js、.cshtml.css 各一個  
若資料、指令中寫到 `xxx page` 一詞  
則代表且僅代表 `xxx.cshtml` `xxx.cshtml.css` `wwwroot/js/xxx.js`  
是否包含 `site.js` `site.css` 則自行判斷  

### page 撰寫
cshtml css js 三者應該分檔案撰寫  
不可在 cshtml 中寫 css js  

### 共用程式碼
`site.js` `site.css` 代表多數檔案共用之 css js  
若 js css 程式碼需要給多個檔案引用才可寫在此處  

## 網址前後台區分方式
### 前台
網址 url 中 `/` 路徑下的檔案皆為前台公開資源  
如 `https://example.com/*.html` `https://example.com/*.css` 等等  

### 後台
若為 `/backend/` 路徑之檔案與資料夾 則皆為後台隱密資源  
如 `https://example.com/backend/*.html` 等等  
需要登入才可訪問  

### API
所有 API 之 url 開頭都應該為 `/api/`  
並且功能、命名應符合 Restful API  
API 之 url 不區分前後臺  
應以 token 確認身份  

## 專案需求
### 前台
皆為靜態內容  
不呼叫 API  
但 login 功能為例外 其屬於前台但需要呼叫登入 API  
需要以下 page:
- `/index` 預設頁面
    僅一個超連結用於前往登入界面
- `/login` 登入界面
    需要有 `名稱` `密碼` 兩個輸入框  
    與一個登入按鈕觸發登入 API  

### 後台
其 url 都以 `/backend/` 開頭  
並且需要登入才可訪問  
需要以下 page:
- `/backend/task`
    暫無相應內容
- `/backend/manage`

- `/backend/setting`

每個 `/backend/` 的頁面都要有一個左側邊欄  

### 權限
由高階到低階需要以下權限等級:
- owner
    能新建、刪除帳號 並管理帳號權限  
    能新增、關閉、刪除任務  
- admin
    能管理
- user

### API
API Controller
HTTP-only Cookie

### Database
ASP.NET Core Identity
EF Core
Npgsql
