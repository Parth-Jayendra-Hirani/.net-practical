const $ = selector => document.querySelector(selector);
const tableBody = $('#studentRows');
const form = $('#studentForm');
let editingId = null;
let students = [];
let toastTimeout;

async function api(url, options = {}) {
  const response = await fetch(url, {
    ...options,
    headers: { 'Content-Type': 'application/json', ...(options.headers || {}) }
  });
  if (response.status === 204) return null;
  const body = await response.json();
  if (!response.ok) {
    const firstError = body.errors ? Object.values(body.errors).flat()[0] : null;
    throw new Error(firstError || body.detail || body.message || body.title || 'Request failed');
  }
  return body;
}

function toast(message, isError = false) {
  const box = $('#toast');
  box.textContent = message;
  box.style.background = isError ? '#a8364d' : '#1e3457';
  box.classList.add('show');
  clearTimeout(toastTimeout);
  toastTimeout = setTimeout(() => box.classList.remove('show'), 3600);
}

function renderTable() {
  tableBody.replaceChildren();
  if (!students.length) {
    const row = document.createElement('tr');
    const cell = document.createElement('td');
    cell.colSpan = 5;
    cell.textContent = 'No students match your search.';
    row.append(cell);
    tableBody.append(row);
    return;
  }
  for (const s of students) {
    const row = document.createElement('tr');
    const td = () => document.createElement('td');
    const person = td();
    const name = document.createElement('strong'); name.textContent = s.fullName;
    const email = document.createElement('small'); email.textContent = s.email;
    person.append(name, email); row.append(person);
    const enrollment = td(); enrollment.textContent = s.enrollmentNumber; row.append(enrollment);
    const semester = td();
    const number = document.createElement('span'); number.className = 'sem';
    number.textContent = `Sem ${s.semester}`; semester.append(number); row.append(semester);
    const statusCell = td(); const status = document.createElement('span');
    status.className = 'status' + (s.status === 'On Leave' ? ' leave' : s.status === 'Graduated' ? ' graduated' : '');
    status.textContent = s.status; statusCell.append(status); row.append(statusCell);
    const actions = td(); const group = document.createElement('div'); group.className = 'row-actions';
    const edit = document.createElement('button'); edit.className = 'icon-btn'; edit.textContent = 'Edit';
    edit.addEventListener('click', () => startEdit(s));
    const remove = document.createElement('button'); remove.className = 'icon-btn delete'; remove.textContent = 'Delete';
    remove.addEventListener('click', () => deleteStudent(s));
    group.append(edit, remove); actions.append(group); row.append(actions);
    tableBody.append(row);
  }
}

async function refresh() {
  try {
    const search = $('#search').value.trim();
    const semester = $('#semesterFilter').value;
    const params = new URLSearchParams();
    if (search) params.set('search', search);
    if (semester) params.set('semester', semester);
    const listUrl = '/api/students' + (params.toString() ? '?' + params : '');
    const [list, summary] = await Promise.all([api(listUrl), api('/api/students/summary')]);
    students = list;
    $('#totalStudents').textContent = summary.totalStudents;
    $('#activeStudents').textContent = summary.activeStudents;
    $('#departments').textContent = summary.departments;
    $('#tableNote').textContent = `Showing ${students.length} student(s) • Stored in App_Data/students.json`;
    renderTable();
  } catch (error) { toast(`Could not load students: ${error.message}`, true); }
}

function startEdit(student) {
  editingId = student.id;
  for (const field of ['enrollmentNumber', 'fullName', 'email', 'department', 'semester', 'status']) {
    form.elements[field].value = student[field];
  }
  $('#formTitle').textContent = `Edit student #${student.id}`;
  $('#formDescription').textContent = `PUT /api/students/${student.id}`;
  $('#saveButton').textContent = 'Save changes';
  $('#cancelButton').hidden = false;
  form.scrollIntoView({ behavior: 'smooth', block: 'nearest' });
}

function resetForm() {
  editingId = null;
  form.reset();
  $('#formTitle').textContent = 'Add student';
  $('#formDescription').textContent = 'POST /api/students';
  $('#saveButton').textContent = '+ Create student';
  $('#cancelButton').hidden = true;
}

async function deleteStudent(student) {
  if (!window.confirm(`Delete ${student.fullName} (${student.enrollmentNumber})?`)) return;
  try {
    await api(`/api/students/${student.id}`, { method: 'DELETE' });
    if (editingId === student.id) resetForm();
    toast(`Removed ${student.fullName}.`);
    await refresh();
  } catch (error) { toast(error.message, true); }
}

form.addEventListener('submit', async event => {
  event.preventDefault();
  const data = Object.fromEntries(new FormData(form).entries());
  data.semester = Number(data.semester);
  const id = editingId;
  try {
    const saved = await api(id === null ? '/api/students' : `/api/students/${id}`, {
      method: id === null ? 'POST' : 'PUT',
      body: JSON.stringify(data)
    });
    toast(`${saved.fullName} ${id === null ? 'created' : 'updated'} successfully.`);
    resetForm();
    await refresh();
  } catch (error) { toast(error.message, true); }
});

let searchTimer;
$('#search').addEventListener('input', () => {
  clearTimeout(searchTimer);
  searchTimer = setTimeout(refresh, 220);
});
$('#semesterFilter').addEventListener('change', refresh);
$('#refreshButton').addEventListener('click', refresh);
$('#cancelButton').addEventListener('click', resetForm);
refresh();
