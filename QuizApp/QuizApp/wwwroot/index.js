async function copyUrlToClipboard() {
  await navigator.clipboard.writeText(document.URL);
}