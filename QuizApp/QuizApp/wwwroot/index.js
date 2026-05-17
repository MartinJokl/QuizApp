async function copyToClipboard() {
  let feedbackText = document.querySelector("#clipboard-feedback");
  await navigator.clipboard.writeText(document.URL);

  feedbackText.classList.remove("invisible");
  feedbackText.textContent = "Link copied to clipboard";

  setTimeout(() => {
    feedbackText.classList.add("invisible");
  }, 2_000);

}