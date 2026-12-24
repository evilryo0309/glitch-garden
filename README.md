# Glitch Garden

> A 2018 Unity practice project that stopped at its menus, finished in 2026 as a browser game: four levels of lane defence, touch controls, and a look of its own.

**[在瀏覽器裡玩](https://evilryo0309.github.io/demos/glitch-garden/)** · [Play in English](https://evilryo0309.github.io/demos/glitch-garden/?lang=en) · [作品頁 Work page](https://evilryo0309.github.io/work/glitch-garden/) · [自己跑 Run it yourself](#自己跑)

2018 年上 Unity 課時開的塔防練習，當時只做到選單，沒有能玩的關卡。2026 年把它做完：種植物擋住故障，守住家裡的三盞燈，在瀏覽器裡就能玩。

![響鐘一次打三條路，尖刺往前射，日晷賺時間，底下的轉盤記著還能花多少分鐘](docs/play.gif)

## 玩法

- 手機：先點植物，再點格子。
- 電腦：用滑鼠點，或按 1 到 4 選植物、方向鍵移動、空白鍵種下。
- 暫停：按右上角的暫停鈕，鍵盤是 Esc 或 P。可以繼續、這關重來，或回到標題。離開網頁再回來也會停在這裡。
- 手機直拿、橫拿都能玩。玩到一半轉了手機，花園會馬上換個方向，接著玩。
- 錢是時間。每秒賺一分鐘，轉盤上的大數字就是現在能花的分鐘數。
- 一個故障走到家，就滅一盞燈。三盞全滅就輸了，再試一次會從同一關開始。過關時還亮著的燈，每盞 500 分。
- 系統設定「減少動態」時，沒有震動、停格和碎片。

| 植物 | 價錢 | 做什麼 |
| --- | --- | --- |
| 日晷 | 15 | 每 8 秒多賺 5 分鐘 |
| 尖刺 | 25 | 沿著自己這條路往前射 |
| 石頭 | 20 | 不攻擊，擋得最久 |
| 響鐘 | 40 | 一次打附近三條路 |

| 故障 | 第一次出現 | 特別的地方 |
| --- | --- | --- |
| 小塊 | 第 1 關 | 一次來好幾個 |
| 大塊 | 第 2 關 | 走得慢，很耐打，一口抵三口 |
| 跳格 | 第 3 關 | 走得快，會跳過遇到的第一株植物 |

## 2018 年做到哪裡

| | 2018 | 2026 |
| --- | --- | --- |
| Unity | 2020.3.3f1 | 6000.7.1f1 (Unity 6.7 LTS) |
| 能玩的部分 | 開場、選單、音量和難度設定 | 四關，會贏也會輸 |
| 關卡 | 三個場景，第一個擺了會動的角色，但都沒有遊戲規則 | 種植物、賺分鐘、守路、計分 |
| 在哪裡玩 | Unity 編輯器 | 瀏覽器，手機和電腦 |
| 圖、字型、聲音 | 22 個檔案裡有 20 個是課程附的 | 程式畫的圖、程式合成的聲音、開放授權的字型 |
| 規則的測試 | 沒有 | 有，不用打開 Unity 編輯器的視窗 |

2018 年的專案有五支程式，管淡入、換場景、音樂和存設定。仙人掌、地精、墓碑和蜥蜴的動畫已經做好，也擺進了第一關，但沒有程式讓牠們前進、攻擊、受傷或花錢買。它留在這個 repo 的歷史裡，最後一個 commit 是 [`417fbd9`](https://github.com/evilryo0309/glitch-garden/tree/417fbd94651a19acaba421770e580c7882603471)。這個 repo 2021 年才放上 GitHub，2018 是 `.meta` 檔記下的建立時間。

## 程式怎麼分

| 資料夾 | 內容 | 用到 Unity 嗎 |
| --- | --- | --- |
| `Assets/Kit/Core` | 可以重用的規則：曲線、停格、關卡流程、暫停、分數、圖形、聲音合成 | 沒有 |
| `Assets/Kit/Unity`、`Assets/Kit/Web` | 可以重用的外層：畫圖、觸控、播放、網頁建置 | 有 |
| `Assets/GlitchGarden/Rules` | 這個遊戲的規則：植物、故障、關卡、一場遊戲 | 沒有 |
| `Assets/GlitchGarden/View` | 把規則畫到螢幕上 | 有 |
| `tools` | 測試、建置、自動試玩 | |

沒有用到 Unity 的資料夾在 `.asmdef` 設了 `noEngineReferences`，不小心用到就編譯不過。`Assets/Kit` 和轉盤的樣子來自 [Laser Defender](https://github.com/evilryo0309/laser-defender)，沒有改過。

關卡的難度也有測試：一個每半秒才動一次的模擬玩家，每關玩 20 次至少要贏 18 次，什麼都不種則每次都會輸。

## 自己跑

需要 Unity 6000.7.1f1 加 Web Build Support、Unity CLI (`winget install Unity.CLI`)、Node.js 22 以上和 Chrome。全部在背景執行，不會跳出視窗。

```sh
node tools/unity-web.mjs check .            # 需要的東西都裝好了嗎
node tools/unity-web.mjs test .             # 規則和畫面的測試
node --test "tools/test/*.test.mjs"         # 工具和素材清單的測試
node tools/unity-web.mjs build . ../web     # 做出網頁版
node tools/play.mjs ../web                  # 用觸控玩完第一關，再什麼都不種直到輸掉
node tools/play.mjs ../web --keys           # 換成滑鼠和鍵盤再玩一次
node tools/pause.mjs ../web                 # 暫停、離開網頁、轉手機，每個按鈕都按過
```

`../web` 是靜態檔案，放到任何網站的任何子路徑都能玩。網址加 `?lang=en` 會換成英文。

## In English

A 2018 practice project from a Unity course. It had a splash screen, a start menu, an options screen, music and animated characters placed in the first level. No code made them walk, attack, take damage or cost anything, so there was never a game to play. In 2026 it was finished as a new game. Plant sundials, thorns, stones and chimes, spend the minutes you earn, and keep the glitches from putting out the three lights at home. It runs in a browser on a phone or a computer. A phone works upright or sideways, and the button in the corner, Esc or P pauses the game. The art and the sound are made by code, and the rules live in assemblies that cannot reference Unity. Add `?lang=en` to the address to play in English.

## 致謝 Credits

2018 年的專案是跟著 GameDev.tv 的 [The Complete Unity Developer](http://gdev.tv/cudgithub) 課程做的。課程的授權聲明在 [CREDITS.md](CREDITS.md)，每個素材的來源和授權在 [ASSETS.md](ASSETS.md)。

The 2018 project was made while taking [The Complete Unity Developer](http://gdev.tv/cudgithub) by GameDev.tv. The course's licence notice is in [CREDITS.md](CREDITS.md), and the source and licence of every asset is in [ASSETS.md](ASSETS.md).
