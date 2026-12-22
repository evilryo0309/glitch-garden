# Glitch Garden

> An unfinished Unity 2D practice project that holds the menus, the options screen and the character animations of a garden defense game.

Unity 2D 練習專案。2021 年 4 月提交到 GitHub,`.meta` 檔記錄的檔案建立時間是 2018 年 1 月到 2 月。專案停在前段,有選單、選項畫面、角色動畫,以及關卡和輸贏的場景,還沒有關卡內的遊戲邏輯腳本。

## 內容

- `LevelManager.cs` 可以設定幾秒後自動載入下一個場景 (`AutoLoadNextLevelAfter`)。Level Manager prefab 的預設值是 3 秒。
- 開始選單載入時用面板的透明度做淡入 (`FadeIn.cs`)。
- 選項畫面可以調音量和難度,並用 `PlayerPrefs` 存下來 (`OptionsController.cs`、`PlayerPrefsManager.cs`)。
- 每個場景可以指定自己的背景音樂 (`MusicManager.cs`)。
- `Assets/Animations` 內有 Cactus、Gnome、Gravestone、Lizard、Star Trophy 的動畫,以及 Fox 的 sprite 圖。

## 學到的東西

- 用 `PlayerPrefs` 保存設定,並在寫入前檢查數值範圍。
- 用 `DontDestroyOnLoad` 讓音樂管理物件跨場景存在。
- UI Slider、場景切換與 Sprite 動畫。

## 技術

Unity 2020.3.3f1、C#、Unity UI。

## 執行方式

1. 用 Unity 2020.3.3f1 開啟專案資料夾。
2. 開啟 `Assets/_Scenes/00 Splash.unity`。
3. 按 Play。

Build Settings 只啟用了 00 Splash、01a Start、01b Options、02 Level_01 四個場景。
