class Task {
    constructor(id, name, check = false) {
        this.id = id;
        this.name = name;
        this.check = check;
    }

    set Name(value) {
        this.name = value;
    }

    set Check(value) {
        this.check = value;
    }
}

class Todolist {
    constructor(id, name) {
        this.id = id;
        this.name = name;
        this.tasks = [];
    }

    set Name(value) {
        this.name = value;
    }

    setNewTask(task) {
        this.tasks.push(task);
    }

    deleteTask(taskId) {
        this.tasks = this.tasks.filter(task => task.id !== taskId);
    }

    editTask(taskId, newName) {
        const task = this.tasks.find(task => task.id === taskId);
        if (task) task.Name = newName;
    }

    toggleTaskStatus(taskId) {
        const task = this.tasks.find(task => task.id === taskId);
        if (task) task.Check = !task.check;
    }

    filterForCheck(flag) {
        return this.tasks.filter(task => task.check === flag);
    }
}

const toDoList = new Todolist(1, "Список дел");
let taskIdCounter = 1;

const taskInput = document.getElementById("taskInput");
const taskList = document.getElementById("taskList");
const addTaskBtn = document.getElementById("addTaskBtn");
const showAllBtn = document.getElementById("showAll");
const showCompletedBtn = document.getElementById("showCompleted");
const showPendingBtn = document.getElementById("showPending");

function renderTasks(tasks) {
    taskList.innerHTML = "";
    tasks.forEach(task => {
        const taskItem = document.createElement("li");
        taskItem.className = "task-item";

        const checkbox = document.createElement("input");
        checkbox.type = "checkbox";
        checkbox.checked = task.check;
        checkbox.addEventListener("change", () => {
            toDoList.toggleTaskStatus(task.id);
            renderTasks(toDoList.tasks);
        });

        const taskName = document.createElement("p");
        taskName.textContent = task.name;

        const editBtn = document.createElement("button");
        editBtn.textContent = "Редактировать";
        editBtn.style.backgroundColor = "blue";
        editBtn.addEventListener("click", () => {
            const newName = prompt("Введите новое название задачи:", task.name);
            if (newName) {
                toDoList.editTask(task.id, newName);
                renderTasks(toDoList.tasks);
            }
        });

        const deleteBtn = document.createElement("button");
        deleteBtn.textContent = "Удалить";
        deleteBtn.style.backgroundColor = "red";
        deleteBtn.addEventListener("click", () => {
            toDoList.deleteTask(task.id);
            renderTasks(toDoList.tasks);
        });

        taskItem.appendChild(checkbox);
        taskItem.appendChild(taskName);
        taskItem.appendChild(editBtn);
        taskItem.appendChild(deleteBtn);
  
        taskList.appendChild(taskItem);
    });
}

addTaskBtn.addEventListener("click", () => {
    const taskName = taskInput.value.trim();
    if (!taskName) {
        alert("Название задачи не может быть пустым!");
        return;
    }
    const newTask = new Task(taskIdCounter++, taskName);
    toDoList.setNewTask(newTask);
    taskInput.value = "";
    renderTasks(toDoList.tasks);
});

showAllBtn.addEventListener("click", () => renderTasks(toDoList.tasks));
showCompletedBtn.addEventListener("click", () => renderTasks(toDoList.filterForCheck(true)));
showPendingBtn.addEventListener("click", () => renderTasks(toDoList.filterForCheck(false)));