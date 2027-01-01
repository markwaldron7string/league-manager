export function findField(page: HTMLElement, labelText: string): HTMLInputElement {
  const label = Array.from(page.querySelectorAll('label')).find(
    (candidate) => candidate.textContent?.trim() === labelText,
  );
  if (!label) {
    throw new Error(`The "${labelText}" label was not found.`);
  }

  const field = page.querySelector<HTMLInputElement>(`#${label.htmlFor}`);
  if (!field) {
    throw new Error(`The "${labelText}" field was not found.`);
  }

  return field;
}

export function typeInto(field: HTMLInputElement, value: string): void {
  field.value = value;
  field.dispatchEvent(new Event('input'));
}

export function findButton(page: HTMLElement, text: string): HTMLButtonElement {
  const button = Array.from(page.querySelectorAll('button')).find(
    (candidate) => candidate.textContent?.trim() === text,
  );
  if (!button) {
    throw new Error(`The "${text}" button was not found.`);
  }

  return button;
}
