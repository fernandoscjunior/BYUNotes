console.log("Form validation loaded");

function validateField(input) {
  const message = document.getElementById(`${input.id}-error`);
  console.log("Message element:", message);
  console.log("Is valid:", input.validity.valid);
  console.log("Validation message:", input.validationMessage);
  if (!message) {
    return;
  }

  const isValid = input.validity.valid;

  message.textContent = isValid ? "" : input.validationMessage;

  input.classList.toggle("is-invalid", !isValid);
  input.setAttribute("aria-invalid", String(!isValid));
  return isValid;
}

document.addEventListener("focusout", function (event) {
  const input = event.target;

  console.log("Focus out", input);

  if (input instanceof HTMLInputElement && input.closest("[data-validate]")) {
    console.log("Validating", input.id);
    validateField(input);
  }
});
