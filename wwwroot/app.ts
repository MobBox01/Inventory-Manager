export { };

const form = document.getElementById("loginForm") as HTMLFormElement;
const usernameElement = document.getElementById("username") as HTMLInputElement;
const passwordElement = document.getElementById("password") as HTMLInputElement;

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