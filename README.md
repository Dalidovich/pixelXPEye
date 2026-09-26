# pixelXPEye

Маленькое окно в стиле Windows XP с чёрно-белым пиксельным глазом, который следит за курсором мыши — по всем мониторам сразу.

![pixelXPEye](docs/screenshots/01-classic.png)

## Возможности

- Глаз смотрит на курсор, где бы тот ни был: на любом мониторе, за пределами окна.
- 13 стилей отрисовки — клик по глазу переключает на следующий.
- Окно без системной рамки: заголовок, кнопки и панели нарисованы вручную в духе Windows XP.
- Блок **TRACKING** показывает координаты курсора, монитор под ним, направление взгляда и положение окна.
- Кнопка **Help** показывает название и описание текущего стиля.
- Портативность: один `.exe`, все файлы — рядом с ним, ничего не пишется в реестр и профиль пользователя.

## Стили

| | | |
|:---:|:---:|:---:|
| ![Classic](docs/screenshots/01-classic.png)<br>**Classic** — упорядоченный дизеринг Bayer 4×4 | ![Line screen](docs/screenshots/02-line-screen.png)<br>**Line screen** — горизонтальные линии, как в газете или на ТВ | ![Woodcut](docs/screenshots/03-woodcut.png)<br>**Woodcut** — гравюра: штрихи по векам и радиальные насечки на радужке |
| ![Anime](docs/screenshots/04-anime.png)<br>**Anime** — высокая глянцевая радужка, жирная подводка, ресницы | ![Terrified](docs/screenshots/05-terrified.png)<br>**Terrified** — широко раскрытые веки, крошечная радужка, лопнувшие сосуды | ![3D eyeball](docs/screenshots/06-eyeball.png)<br>**3D eyeball** — освещённое глазное яблоко, дизеринг Floyd–Steinberg |
| ![Many eyes](docs/screenshots/07-many-eyes.png)<br>**Many eyes** — толпа глаз в темноте, все смотрят на курсор | ![Night eyeshine](docs/screenshots/08-night.png)<br>**Night eyeshine** — в темноте светится только зрачок | ![Glitch](docs/screenshots/09-glitch.png)<br>**Glitch** — классический глаз со сбоящим сигналом |
| ![ASCII art](docs/screenshots/10-ascii.png)<br>**ASCII art** — яркость символами от `' '` до `'@'` | ![LED matrix](docs/screenshots/11-led-matrix.png)<br>**LED matrix** — круглые светодиоды на чёрной панели | ![Pixel art](docs/screenshots/12-pixel-art.png)<br>**Pixel art** — крупные пиксели в трёх тонах |
| ![Tiny icon](docs/screenshots/13-tiny-icon.png)<br>**Tiny icon** — около 32 блоков в ширину, дизеринг 2×2 | ![Help](docs/screenshots/00-help.png)<br>**Help** — описание текущего стиля | |

## Управление

| Действие | Результат |
|---|---|
| Клик по глазу | Следующий стиль |
| Перетаскивание за заголовок | Перемещение окна |
| **Help** | Переключение между блоком TRACKING и описанием стиля |
| **×** в заголовке, `Alt+F4` | Выход |

Кнопки **OK** и **Cancel** декоративные.

## Требования

- Windows 10/11 x64.
- Для сборки — .NET 9 SDK. Для запуска готового `.exe` ничего устанавливать не нужно: сборка self-contained.

## Сборка

Запуск из исходников:

```powershell
dotnet run --project src\pixelXPEye
```

Портативная сборка в один файл:

```powershell
.\build-single-exe.ps1 -OutputDir "D:\dist\pixelXPEye"
```

Флаг `-Launch` запускает приложение сразу после сборки.

> **Внимание:** скрипт полностью очищает `-OutputDir` перед копированием. Указывайте отдельную папку.

## Первый запуск

1. Первый запуск распаковывает рядом с `.exe` папку `runtime\` (нативные библиотеки CSFML) и файл `settings.json`, после чего **завершается**.
2. Со второго запуска открывается окно.

Если при работе произошла ошибка, она записывается в `crash.log` рядом с `.exe`.

## Настройки

Файл `settings.json` рядом с `.exe`:

```json
{
  "WindowWidth": 320,
  "WindowHeight": 320,
  "AlwaysOnTop": true,
  "FrameRateLimit": 60,
  "GazeSmoothingSeconds": 0.25
}
```

| Параметр | Описание | Ограничения |
|---|---|---|
| `WindowWidth`, `WindowHeight` | Размер окна в пикселях. Во время работы изменить нельзя. | Не меньше минимального размера интерфейса, не больше рабочей области основного монитора |
| `AlwaysOnTop` | Окно поверх остальных | `true` / `false` |
| `FrameRateLimit` | Ограничение FPS | 15–144 |
| `GazeSmoothingSeconds` | Плавность движения взгляда | 0.05–1.0 |

Значения вне диапазона приводятся к ближайшей границе. Если файл повреждён, он перезаписывается значениями по умолчанию; если папка недоступна для записи, приложение работает с настройками по умолчанию и показывает строку `Settings: read-only`.

## Структура проекта

```
src/pixelXPEye/
├── App/        точка входа приложения, распаковка runtime, перетаскивание окна
├── Chrome/     отрисовка оформления в стиле Windows XP
├── Eye/        геометрия глаза, шейдинг и стили
├── Platform/   WinAPI: мониторы, z-order окна
├── Rendering/  пиксельный холст и вывод через SFML
├── Settings/   загрузка и валидация settings.json
└── Text/       встроенный bitmap-шрифт
```

Стек: .NET 9, [SFML.Net](https://www.sfml-dev.org/download/sfml.net/) 2.6.
