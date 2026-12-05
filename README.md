<div align="center">

# BatIDE

**Редактор командних файлів `.bat` для Windows, Linux і macOS.**

![.NET 10](https://img.shields.io/badge/.NET-10-512BD4)
![Avalonia UI](https://img.shields.io/badge/UI-Avalonia-7141B1)
![Windows, Linux і macOS](https://img.shields.io/badge/Platforms-Windows%20%7C%20Linux%20%7C%20macOS-555)

[**Збірка з вихідного коду**](#збірка-з-вихідного-коду) · [Релізи](#завантаження) · [Повідомити про проблему](https://github.com/WER-CORE/BatIDERelesed/issues)

</div>

---

## Про проєкт

BatIDE об’єднує редагування, пошук і запуск командних файлів `.bat` в одному вікні. Поточна версія працює на .NET 10 і Avalonia UI та зберігає знайомий вигляд оригінального редактора.

## Можливості

- **Робота з файлами.** Створюйте, відкривайте й зберігайте `.bat`. Список праворуч дає змогу перемикатися між відкритими файлами.
- **Автодоповнення.** Редактор пропонує шаблони типових команд, зокрема `echo`, `set`, `if` і `for`. Довідник доступний через кнопку **Documentation**. [Команди Windows на Microsoft Learn](https://learn.microsoft.com/en-us/windows-server/administration/windows-commands/windows-commands)
- **Пошук і навігація.** Пошук (`Ctrl+F`), заміна (`Ctrl+H`) і перехід до рядка (`Ctrl+G`). Пошук підтримує регулярні вирази, урахування регістру та збіг цілих слів.
- **Редагування.** Нумерація рядків, коментування виділеного тексту через `::`, скасування й повторення змін.
- **Власний фон.** Зображення для редактора можна вибрати через **Setting → Background Editor Code**.
- **Запуск скриптів.** Кнопка **Test** запускає збережений файл. У Windows запуском керує система, а в Linux і macOS використовується Wine.

## Скриншот

<div align="center">

<img src="docs/screenshots/batide-editor.png" width="920" alt="Редактор BatIDE з відкритим файлом hello.bat, списком файлів праворуч і панеллю команд внизу" />

</div>

## Платформи та технології

| Компонент | Технологія |
| --- | --- |
| Мова і платформа | C# / .NET 10 |
| Інтерфейс | [Avalonia UI](https://avaloniaui.net/) |
| Редактор коду | [AvaloniaEdit](https://github.com/AvaloniaUI/AvaloniaEdit) |
| Шрифт | Source Code Pro ([ліцензія OFL](BatIDE/Fonts/OFL.txt)) |

| Платформа | Як працює **Test** |
| --- | --- |
| Windows | Система запускає збережений `.bat`. |
| Linux | Файл відкривається в консолі Wine. Запуск перевірено на Linux. |
| macOS | Файл відкривається в консолі Wine. Для Apple Silicon перевірено збірку. |

На Linux і macOS BatIDE шукає `wine` або `wine64` у `PATH` і типових каталогах встановлення. Скрипт запускається з папки, у якій він збережений. Для редагування Wine не потрібен.

## Завантаження

Архівний реліз **1.0.0** містить `BatIDE.exe` для первісної версії на WinForms. [Реліз 1.0.0 для Windows](https://github.com/WER-CORE/BatIDERelesed/releases/tag/Relesed)

Актуальну версію на Avalonia можна [зібрати з вихідного коду](#збірка-з-вихідного-коду).

## Збірка з вихідного коду

Для збірки потрібні Git та .NET 10 SDK. [Завантажити .NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)

```bash
git clone https://github.com/WER-CORE/BatIDERelesed.git
cd BatIDERelesed
dotnet build BatIDE.sln -c Release
dotnet run --project BatIDE/BatIDE.csproj -c Release --no-build
```

### Як запустити файл `.bat`

1. Відкрийте файл через **Open** або створіть новий через **Create**.
2. Виберіть файл у списку праворуч і натисніть **Save**, щоб зберегти зміни.
3. Натисніть **Test**. На Linux і macOS для цього потрібен встановлений Wine.

## Участь у розробці

Пропозиції та звіти про помилки можна залишати в GitHub Issues. До звіту додайте версію BatIDE або SHA коміту, операційну систему й кроки для відтворення. Якщо помилка стосується **Test** на Linux або macOS, вкажіть також версію Wine. [Проблеми та пропозиції](https://github.com/WER-CORE/BatIDERelesed/issues)

---

<div align="center">

Початковий проєкт — **WER, 2023**.

</div>
