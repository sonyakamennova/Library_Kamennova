# Проект Library_Kamennova — Информационная система «Библиотека»

- **ФИО:** Каменнова Софья Игоревна
- **Группа:** ИСП-242
- **Дата:** 04.12.2026

## Описание проекта
`Library_Kamennova` — учебный full-stack проект, объединяющий работу с командной строкой, системой контроля версий Git, документацией на Markdown и LaTeX, клиентской вёрсткой (HTML) и серверной логикой на C# (.NET) с применением принципов инкапсуляции, коллекций и конечных автоматов состояний.

## Содержание
- [Описание проекта](#описание-проекта)
- [Структура проекта](#структура-проекта)
- [Примеры Markdown](#примеры-markdown)
- [Примеры LaTeX](#примеры-latex)
- [Ссылка на репозиторий](#ссылка-на-репозиторий)
- [Скриншоты работы](#скриншоты-работы)
- [Заключение](#заключение)

## Структура проекта
```text
Library_Kamennova/
├── client/
│   ├── about.html
│   └── index.html
├── docs/
│   ├── latex_examples.md
│   └── markdown_examples.md
├── repo/
│   ├── backend_Kamennova.png
│   ├── browser_Kamennova.png
│   ├── git_Kamennova.png
│   └── terminal_Kamennova.png
├── server/
│   ├── Book.cs
│   ├── Library.cs
│   ├── Loan.cs
│   ├── LoanStatus.cs
│   ├── Program.cs
│   └── server.csproj
├── terminal_practice/
│   ├── data/
│   │   └── text.txt
│   ├── logs/
│   │   └── app.log
│   ├── data.txt
│   └── logs.txt
└── README.md
```

## Примеры Markdown
### Демонстрация синтаксиса
Основные возможности оформления:
- **Полужирный текст** и *курсив*
- Встроенный код: `dotnet run`

```csharp
Book book = new Book("Мастер и Маргарита", "Михаил Булгаков", 1967, 480);
Console.WriteLine(book.GetBookInfo());
```

## Примеры LaTeX
- **Inline LaTeX:** формула площади круга S = π r².
- **Block LaTeX:**
\[\sum_{i=1}^n i = \frac{n(n+1)}{2}\]

## Ссылка на репозиторий
[Репозиторий проекта Library_Kamennova на GitHub](https://github.com)

## Скриншоты работы
### 1. Frontend в браузере
![Открытая страница index.html](repo/browser_Kamennova.png)

### 2. Backend в терминале
![Работа консольного приложения C#](repo/backend_Kamennova.png)

### 3. Структура папок проекта
![Структура директорий](repo/terminal_Kamennova.png)

### 4. История коммитов на GitHub
![История из 16 коммитов](repo/git_Kamennova.png)

## Заключение
В рамках проекта `Library_Kamennova` была организована многокомпонентная структура репозитория, отработаны команды терминала и история из 16 коммитов в Git, реализованы клиентская и серверная части системы «Библиотека», а также оформлена техническая документация в Markdown и LaTeX.
