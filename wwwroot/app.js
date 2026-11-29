var __awaiter = (this && this.__awaiter) || function (thisArg, _arguments, P, generator) {
    function adopt(value) { return value instanceof P ? value : new P(function (resolve) { resolve(value); }); }
    return new (P || (P = Promise))(function (resolve, reject) {
        function fulfilled(value) { try { step(generator.next(value)); } catch (e) { reject(e); } }
        function rejected(value) { try { step(generator["throw"](value)); } catch (e) { reject(e); } }
        function step(result) { result.done ? resolve(result.value) : adopt(result.value).then(fulfilled, rejected); }
        step((generator = generator.apply(thisArg, _arguments || [])).next());
    });
};
const form = document.getElementById("loginForm");
const usernameElement = document.getElementById("username");
const passwordElement = document.getElementById("password");
const addition = document.getElementById("addition");
form.addEventListener("submit", (e) => __awaiter(void 0, void 0, void 0, function* () {
    e.preventDefault();
    yield fetch("/receive-name", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({
            username: usernameElement.value,
            password: passwordElement.value
        })
    });
}));
form.addEventListener("addition", (e) => __awaiter(void 0, void 0, void 0, function* () {
    e.preventDefault();
    yield fetch("/addition", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({
            username: usernameElement.value,
        })
    });
}));
export {};
//# sourceMappingURL=app.js.map