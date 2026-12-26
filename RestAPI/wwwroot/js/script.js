
/* Проверка состояния API */
async function checkServerStatus() {

    const indicator = document.getElementById("api-indicator");
    const statusText = document.getElementById("api-status-text");

    try {

        const response = await fetch("/api/health", {
            method: "GET",
            cache: "no-store"
        });

        if (!response.ok) {
            throw new Error("Сервер вернул ошибку");
        }

        indicator.className = "status-indicator online";
        statusText.textContent = "Сервер доступен";

    } catch (error) {

        indicator.className = "status-indicator offline";
        statusText.textContent = "Сервер недоступен";

    }
}

/* Проверка подключения к базе данных */
async function checkDatabaseStatus() {

    const indicator = document.getElementById("database-indicator");
    const statusText = document.getElementById("database-status-text");

    try {

        const response = await fetch("/api/health/database", {
            method: "GET",
            cache: "no-store"
        });

        const data = await response.json();

        if (data.status === "Connected") {

            indicator.className = "status-indicator online";
            statusText.textContent = data.message;

        } else {

            indicator.className = "status-indicator offline";
            statusText.textContent = data.message;

        }

    } catch (error) {

        indicator.className = "status-indicator offline";
        statusText.textContent = "Не удалось получить состояние базы данных";

    }
}

/* Первоначальная проверка и периодическое обновление */
checkServerStatus();
checkDatabaseStatus();

setInterval(() => {
    checkServerStatus();
    checkDatabaseStatus();
}, 15000);

/* Переключение и сохранение темы */
const themeButton = document.getElementById("theme-toggle");

/* Получение сохранённой темы */
const savedTheme = localStorage.getItem("schedule-theme");

if (savedTheme === "light") {
    document.body.classList.add("light-theme");
}

/* Обновление описания кнопки */
function updateThemeButton() {
    const isLightTheme = document.body.classList.contains("light-theme");

    themeButton.setAttribute(
        "aria-label",
        isLightTheme
            ? "Переключить на тёмную тему"
            : "Переключить на светлую тему"
    );
}

updateThemeButton();

/* Обработка переключения темы */
themeButton.addEventListener("click", () => {
    document.body.classList.toggle("light-theme");

    const currentTheme = document.body.classList.contains("light-theme")
        ? "light"
        : "dark";

    localStorage.setItem("schedule-theme", currentTheme);

    updateThemeButton();
});

/* Экспорт расписания в PDF */
const exportButton = document.getElementById("export-button");

exportButton.addEventListener("click", async () => {
    const originalText = exportButton.textContent;

    try {
        exportButton.disabled = true;
        exportButton.textContent = "Формирование PDF...";

        const response = await fetch("/api/schedule/export/pdf", {
            method: "GET"
        });

        if (!response.ok) {
            throw new Error("Не удалось сформировать PDF-файл");
        }

        const contentType = response.headers.get("Content-Type");

        if (!contentType || !contentType.includes("application/pdf")) {
            throw new Error("Сервер вернул файл в неожиданном формате");
        }

        const pdfBlob = await response.blob();
        const fileUrl = URL.createObjectURL(pdfBlob);

        const downloadLink = document.createElement("a");
        downloadLink.href = fileUrl;
        downloadLink.download = "Расписание.pdf";

        document.body.appendChild(downloadLink);
        downloadLink.click();
        downloadLink.remove();

        URL.revokeObjectURL(fileUrl);
    } catch (error) {
        console.error("Ошибка экспорта PDF:", error);
        alert("Не удалось скачать расписание. Попробуйте позже.");
    } finally {
        exportButton.disabled = false;
        exportButton.textContent = originalText;
    }
});