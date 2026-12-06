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

    filterForCheck(flag) {
        console.log("Отфильтрованные задачи");
        const filteredTasks = this.tasks.filter(task => task.check === flag);
        for (const task of filteredTasks) {
            console.log(task);
        }
    }
}


const task1 = new Task(1, 'Выйти погулять');
const task2 = new Task(2, 'Купить продукты');
const task3 = new Task(3, 'Сделать лабораторную', true);

const toDoList1 = new Todolist(1, 'Todolist1');
toDoList1.setNewTask(task1);
toDoList1.setNewTask(task2);
toDoList1.setNewTask(task3);
task1.Check = true;
task2.Check = true;
task2.Name = 'Сделано';
console.log(`Todolist1`);
console.log(toDoList1);

toDoList1.filterForCheck(true);
toDoList1.filterForCheck(false);

const task4 = new Task(4, 'Выйти погулять');
const task5 = new Task(5, 'Купить продукты',true);
const task6 = new Task(6, 'Сделать лабораторную', true);

const toDoList2 = new Todolist(2, 'Todolist2');
toDoList2.setNewTask(task4);
toDoList2.setNewTask(task5);
toDoList2.setNewTask(task6);
task5.Name = 'Сделано';
task6.Name = 'Сделано';
task6.Check = false;
console.log(`Todolist2`);
toDoList2.Name = "NewTodoList";
console.log(toDoList2);