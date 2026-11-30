const api = "/api/shopping-items";
const list = document.querySelector("#items");
const form = document.querySelector("#add-form");
const newName = document.querySelector("#new-name");
const errorBox = document.querySelector("#error");
const token = form.elements["__RequestVerificationToken"].value;

async function request(method, url, data) {
    const options = { method, headers: {} };
    if (method !== "GET") {
        // Сервер сверит токен страницы с cookie этого браузера.
        options.headers["X-CSRF-TOKEN"] = token;
    }
    if (data !== undefined) {
        options.headers["Content-Type"] = "application/json";
        options.body = JSON.stringify(data);
    }

    const response = await fetch(url, options);
    if (!response.ok) {
        const problem = await response.json().catch(() => ({}));
        const messages = Object.values(problem.errors || {}).flat();
        const fallback = {
            400: "Проверьте данные или обновите страницу.",
            401: "Войдите в аккаунт снова.",
            403: "Нет доступа к этой покупке.",
            404: "Покупка не найдена.",
            500: "Ошибка сервера. Попробуйте позже."
        };
        throw new Error(messages[0] || fallback[response.status] || problem.title || "Ошибка запроса.");
    }
    if (response.status === 204) return;
    return response.json();
}

async function run(action) {
    errorBox.textContent = "";
    try {
        await action();
    } catch (error) {
        errorBox.textContent = error instanceof TypeError ? "Не удалось связаться с сервером." : error.message;
    }
}

function showEmptyState() {
    document.querySelector("#empty").hidden = list.children.length > 0;
}

function addRow(item) {
    const row = document.querySelector("#item-template").content.firstElementChild.cloneNode(true);
    const name = row.querySelector(".item-name");
    const checkbox = row.querySelector("input[type=checkbox]");
    const url = api + "/" + item.id;
    name.value = item.name;
    checkbox.checked = item.isPurchased;

    async function save() {
        const updated = await request("PUT", url, { name: name.value, isPurchased: checkbox.checked });
        item = updated;
        name.value = updated.name;
    }

    async function edit(action) {
        const controls = row.querySelectorAll("input, button");
        controls.forEach(control => control.disabled = true);
        try {
            await action();
        } finally {
            checkbox.checked = item.isPurchased;
            controls.forEach(control => control.disabled = false);
        }
    }

    row.querySelector(".save").onclick = () => run(() => edit(save));
    checkbox.onchange = () => run(() => edit(save));
    row.querySelector(".remove").onclick = () => run(() => edit(async () => {
        await request("DELETE", url);
        row.remove();
        showEmptyState();
    }));
    list.append(row);
}

form.onsubmit = event => {
    event.preventDefault();
    run(async () => {
        const button = form.querySelector("button");
        button.disabled = true;
        newName.readOnly = true;
        try {
            const item = await request("POST", api, { name: newName.value });
            addRow(item);
            newName.value = "";
            showEmptyState();
            newName.focus();
        } finally {
            button.disabled = false;
            newName.readOnly = false;
        }
    });
};

async function loadList() {
    const items = await request("GET", api);
    items.forEach(addRow);
    showEmptyState();
}

form.querySelector("button").disabled = true;
run(loadList).finally(() => form.querySelector("button").disabled = false);
