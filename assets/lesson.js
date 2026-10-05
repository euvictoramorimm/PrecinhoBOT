document.querySelectorAll("[data-answer]").forEach((button) => {
  button.addEventListener("click", () => {
    const quiz = button.closest(".quiz");
    const feedback = quiz.querySelector(".feedback");
    const correct = button.dataset.answer === "correct";

    feedback.textContent = correct
      ? "Certo. produto é uma instância criada a partir da classe Produto."
      : "Ainda não. Procure a variável criada com a palavra new.";
    feedback.className = correct ? "feedback success" : "feedback";
  });
});
