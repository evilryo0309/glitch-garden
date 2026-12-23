# 素材清單 Assets

遊戲裡每一個不是程式碼的檔案都在這裡。`tools/test/assets.test.mjs` 會檢查這張表：少列、多列，或混進 2018 年舊專案的檔案，測試就不會過。

Every file in the game that is not code. `tools/test/assets.test.mjs` fails when a file is missing here, or when a file of the 2018 project comes back.

| 檔案 File | 用途 Use | 來源 Source | 授權 Licence |
| --- | --- | --- | --- |
| `Assets/GlitchGarden/Fonts/Anybody-ExtraBold.ttf` | 擊倒的分數 | [Anybody](https://github.com/google/fonts/tree/main/ofl/anybody)，用 `tools/fonts.py` 切出來 | [OFL 1.1](Assets/GlitchGarden/Fonts/OFL-anybody.txt) |
| `Assets/GlitchGarden/Fonts/AnybodyWide-ExtraBold.ttf` | 數字、遊戲名稱和英文標題 | [Anybody](https://github.com/google/fonts/tree/main/ofl/anybody)，用 `tools/fonts.py` 切出來 | [OFL 1.1](Assets/GlitchGarden/Fonts/OFL-anybody.txt) |
| `Assets/GlitchGarden/Fonts/NotoSerifTC-Black.ttf` | 中文標題 | [Noto Serif TC](https://github.com/google/fonts/tree/main/ofl/notoseriftc)，用 `tools/fonts.py` 切出來 | [OFL 1.1](Assets/GlitchGarden/Fonts/OFL-notoseriftc.txt) |
| `Assets/GlitchGarden/Fonts/NotoSansTC-Regular.ttf` | 小字 | [Noto Sans TC](https://github.com/google/fonts/tree/main/ofl/notosanstc)，用 `tools/fonts.py` 切出來 | [OFL 1.1](Assets/GlitchGarden/Fonts/OFL-notosanstc.txt) |
| `Assets/GlitchGarden/Fonts/OFL-anybody.txt` | Anybody 的授權全文 | 同字型 | OFL 1.1 |
| `Assets/GlitchGarden/Fonts/OFL-notoseriftc.txt` | Noto Serif TC 的授權全文 | 同字型 | OFL 1.1 |
| `Assets/GlitchGarden/Fonts/OFL-notosanstc.txt` | Noto Sans TC 的授權全文 | 同字型 | OFL 1.1 |
| `Assets/GlitchGarden/GlitchGarden.unity` | 遊戲場景 | Ian Ho 自製 | Ian Ho |
| `Assets/GlitchGarden/View/Dial/DialLook.asset` | 轉盤樣式的字型設定 | Ian Ho 自製 | Ian Ho |
| `Assets/Kit/Unity/Paint.shader` | 畫圖形和字 | Ian Ho 自製 | Ian Ho |
| `Assets/WebGLTemplates/FullPage/index.html` | 網頁外框、載入圓環、分頁圖示 | Ian Ho 自製 | Ian Ho |
| `docs/play.gif` | README 的遊戲畫面 | 用 `tools/play.mjs` 從網頁版錄下 | Ian Ho |

植物、故障、轉盤、爆炸都是程式畫的圖形，在 `Assets/GlitchGarden/View/Dial/` 和 `Assets/Kit/Unity/Dial.cs`。音效和音樂在開始時由程式合成，音符寫在 `Assets/GlitchGarden/Rules/Sounds.cs`。這兩類沒有素材檔。

The plants, the glitches, the dial and the bursts are drawn by code. The sounds and the music are synthesised by code when the game starts. Neither has a file.
