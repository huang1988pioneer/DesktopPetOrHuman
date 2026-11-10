# 桌寵 DesktopPetOrHuman

10 位角色可在透明桌面視窗中切換。角色會輕輕呼吸，雙擊會跳一下，睡眠時會顯示 Zzz。

## 開啟

- macOS 可雙擊 `dist/桌寵.app`。從原始碼打包請執行 `./tools/package-macos.sh`。
- 也可用 .NET 8 執行 `dotnet run --project DesktopPetOrHuman/DesktopPetOrHuman.csproj`。

## 操作

左鍵拖曳，雙擊互動。右鍵選單可切換角色、調整大小、切換置頂、睡覺或喚醒、回到右下角，以及離開。App 會記住上次的角色和大小。

## 角色素材

鋒兄、塗哥、喵布布、喵白白、牙妹、魚妹、GPT 娘、Claude 娘、鯨魚娘、咕咕嘎嘎。

- `DesktopPetOrHuman/Assets/Pets/` 存放 App 使用的透明立繪。
- `DesktopPetOrHuman/Assets/References/` 存放同一批角色的 T 姿正面、側面和背面參考圖。
- 先前的角色美術素材留在原目錄備查。

執行 `dotnet run --project tools/CharacterArtCheck/CharacterArtCheck.csproj` 可檢查嵌入的角色素材、五段縮放、素材快取及睡眠狀態。

## 發佈

推送像 `v0.2.0` 的版本標籤後，GitHub Actions 會驗證角色素材並自動發佈三個 ZIP 檔，分別適用於 Apple 晶片 Mac、Intel Mac 和 Windows 11 x64。三個版本皆已包含 .NET 執行環境。Mac 版使用臨時簽章，未經 Apple 公證。Windows 版解壓縮後開啟 `DesktopPetOrHuman.exe`。
