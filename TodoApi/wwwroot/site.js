const uri = "api/todo";
let todos = [];

const byId = id => document.getElementById(id);

async function send(url, method, body) {
    const response = await fetch(url, {
        method,
        headers: body ? { "Content-Type": "application/json" } : {},
        body: body ? JSON.stringify(body) : undefined
    });
    if (!response.ok) {
        alert("Something went wrong!");
    }
    return response.ok;
}

function showCount(count) {
    byId("counter").textContent =
        count === 0 ? "No to-do" : `${count} ${count === 1 ? "to-do" : "to-dos"}`;
}

function cell(child) {
    const td = document.createElement("td");
    td.append(child);
    return td;
}

function button(label, onClick) {
    const element = document.createElement("button");
    element.textContent = label;
    element.addEventListener("click", onClick);
    return element;
}

async function getData() {
    const response = await fetch(uri, { cache: "no-store" });
    todos = await response.json();
    showCount(todos.length);

    byId("todos").replaceChildren(...todos.map(item => {
        const done = document.createElement("input");
        done.type = "checkbox";
        done.disabled = true;
        done.checked = item.isComplete;

        const row = document.createElement("tr");
        // Names are added as text, never as HTML.
        row.append(
            cell(done),
            cell(item.name),
            cell(button("Edit", () => editItem(item.id))),
            cell(button("Delete", () => deleteItem(item.id))));
        return row;
    }));
}

async function addItem() {
    const added = await send(uri, "POST", { name: byId("add-name").value, isComplete: false });
    if (added) {
        byId("add-name").value = "";
        await getData();
    }
}

async function deleteItem(id) {
    await send(`${uri}/${id}`, "DELETE");
    await getData();
}

function editItem(id) {
    const item = todos.find(t => t.id === id);
    byId("edit-id").value = item.id;
    byId("edit-name").value = item.name;
    byId("edit-isComplete").checked = item.isComplete;
    byId("spoiler").style.display = "block";
}

function closeInput() {
    byId("spoiler").style.display = "none";
}

document.querySelector(".my-form").addEventListener("submit", async event => {
    event.preventDefault();
    const id = Number(byId("edit-id").value);
    const saved = await send(`${uri}/${id}`, "PUT", {
        id,
        name: byId("edit-name").value,
        isComplete: byId("edit-isComplete").checked
    });
    if (saved) {
        closeInput();
        await getData();
    }
});

getData();
