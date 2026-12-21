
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

/* Переключение темы */
const themeButton = document.getElementById("theme-toggle");

themeButton.addEventListener("click", () => {
    document.body.classList.toggle("light-theme");
});
