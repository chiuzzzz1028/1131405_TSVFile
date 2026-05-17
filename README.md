# 1131405_上課練習：TSVFile 資料檔讀取

## 介面截圖

<img width="400" height="245" alt="image" src="https://github.com/user-attachments/assets/c3d5c40c-863e-4ee8-be48-3924f4b534e9" />


## 功能

1. **開啟 TSV/TXT 檔案**
   - 使用者可以透過「檔案」選單中的「開啟」功能選擇單字資料檔
   - 程式會讀取檔案中的單字、音標、音檔路徑與解釋資料
   - 讀取成功後，會將資料顯示在 ListView 清單中

     <img width="569" height="363" alt="image" src="https://github.com/user-attachments/assets/c7846107-892c-4413-bd0f-5c61fd433099" />

2. **顯示單字資料**
   - 程式會將 TSV 檔案中的資料分成四個欄位顯示：
     - 單字
     - 音標
     - 音檔路徑
     - 解釋
   - 使用者可以直接在畫面中查看所有載入的單字資料

3. **顯示載入筆數**
   - 檔案成功載入後，系統會在下方狀態列顯示成功載入的單字筆數
   - 例如：`成功載入 302 筆單字資料，檔案：WordCards.tsv`
   - 載入完成後也會跳出提示視窗提醒使用者

4. **防呆提示**
   - 如果選擇的檔案不存在，系統會跳出錯誤提示
   - 如果檔案內容是空的，系統會提醒使用者選擇有資料的檔案

     <img width="398" height="242" alt="image" src="https://github.com/user-attachments/assets/cd09f086-de0e-401d-8457-73a29e24fc91" />
     

5. **關於視窗**
   - 使用者可以透過「幫助」選單查看關於本程式的資訊
     
     <img width="399" height="245" alt="image" src="https://github.com/user-attachments/assets/7d7a19db-24be-4ac2-97f0-9b650012e272" />


6. **關閉確認**
   - 關閉程式前會跳出確認視窗，避免使用者誤關程式

    <img width="400" height="248" alt="image" src="https://github.com/user-attachments/assets/ea3970ec-24aa-4114-b26e-f9e84d4473df" />
