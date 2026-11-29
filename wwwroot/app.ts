export { };

const form = document.getElementById("loginForm") as HTMLFormElement;
const usernameElement = document.getElementById("username") as HTMLInputElement;
const passwordElement = document.getElementById("password") as HTMLInputElement;
const addition = document.getElementById("addition") as HTMLInputElement;


form.addEventListener("submit", async (e) => {
    e.preventDefault();

    await fetch("/receive-name", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({
            username: usernameElement.value,
            password: passwordElement.value
        })
    });
});

//Delete item
form.addEventListener("deleteItem", async (e) => {
    e.preventDefault();

    await fetch("/item-delete", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({
            username: usernameElement.value,
        })
    });
});

//Name change
form.addEventListener("itemNameChange", async (e) => {
    e.preventDefault();

    await fetch("/item-name-change", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({
            username: usernameElement.value,
        })
    });
});