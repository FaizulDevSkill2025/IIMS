// Moves a task by submitting its status form, from the dropdown or by dragging the card.
let dragged = null;

for (const card of document.querySelectorAll('.card')) {
  card.querySelector('select').addEventListener('change', (event) => event.target.form.submit());
  card.addEventListener('dragstart', (event) => {
    dragged = card;
    event.dataTransfer.effectAllowed = 'move';
    event.dataTransfer.setData('text/plain', '');
    card.classList.add('dragging');
  });
  card.addEventListener('dragend', () => {
    dragged = null;
    card.classList.remove('dragging');
  });
}

for (const column of document.querySelectorAll('.column')) {
  column.addEventListener('dragover', (event) => {
    if (!dragged) return;
    event.preventDefault();
    column.classList.add('over');
  });
  column.addEventListener('dragleave', (event) => {
    if (!column.contains(event.relatedTarget)) column.classList.remove('over');
  });
  column.addEventListener('drop', (event) => {
    column.classList.remove('over');
    if (!dragged) return;
    event.preventDefault();
    if (dragged.closest('.column') === column) return;
    const select = dragged.querySelector('select');
    select.value = column.dataset.status;
    select.form.submit();
  });
}
