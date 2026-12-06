class Human {
    constructor(name, lastname,age, adress, yearOfBirth) {
        this._name = name;
        this._lastname = lastname;
        this._adress = adress;
        this.age = age;
        this._yearOfBirth = yearOfBirth;
        this._currentYear = 2024;
    }

    get age() {
        return this._currentYear - this._yearOfBirth;
    }

    set age(value) {
        if (value <= 0) throw new Error("Некорректный возвраст");
        this._age = value;
    }


    set adress(value) {
        this._adress = value;
    }

    set yearOfBirth(value) {
        this._yearOfBirth = value;
    }
}

class Student extends Human {
    constructor(name, lastname, adress, yearOfBirth, faculty, course, group, number) {
        super(name, lastname, adress, yearOfBirth);
        this._faculty = faculty;
        this._course = course;
        this._group = group;
        this._number = number;
    }

    set course(value) {
        if (value <= 0 || value > 5) throw new Error("Некорректный курс");
        this._course = value;
    }

    set group(value) {
        if (value <= 0) throw new Error("Некорректная группа");
        this._group = value;
    }
    getFullName() {
        return `Имя: ${this._name}, Фамилия: ${this._lastname}`;
    }
}

class Faculty {
    constructor(nameOfFaculty, countGroups, countStudents) {
        this._nameOfFaculty = nameOfFaculty;
        this._countGroups = countGroups;
        this._countStudents = countStudents;
        this._students = []; 
    }

    set countGroups(value) {
        if (value <= 0) throw new Error("Некорректное количество групп");
        this._countGroups = value;
    }

    set countStudents(value) {
        if (value <= 0) throw new Error("Некорректное количество студентов");
        this._countStudents = value;
    }

    addStudent(student) {
        this._students.push(student);
    }

    getDev() {
        const specializationID = '3'; 
        const devStudents = this._students.filter(student => student._number[1] === specializationID);
        return devStudents.length;
    }

    getGroupe(group) {
        return this._students.filter(student => student._group === group);
    }
}

const human = new Human("Dima", "Ivanov",25, "street", 1999);
console.log(human);

const student1 = new Student("Dima", "Ivanov", "street", 1999, 'FIT', 2, 7, "71201301");
const student2 = new Student("Oleg", "Petrov", "street", 2000, 'FIT', 3, 7, "73302302");
console.log(student1 instanceof Human);
console.log(student1.getFullName());

const faculty = new Faculty("FIT", 10, 300);
faculty.addStudent(student1);
faculty.addStudent(student2);

console.log("Количество студентов на специальности ДЭВИ:", faculty.getDev());
console.log("Список студентов группы 7:", faculty.getGroupe(7));
console.log(faculty);