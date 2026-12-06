var array = [
    { id: 1, name: 'Vasya', group: 10, marks: [1, 23, 3] },
    { id: 2, name: 'Ivan', group: 11, marks: [1, 23, 3] },
    { id: 3, name: 'Masha', group: 12, marks: [1, 23, 3] },
    { id: 4, name: 'Petya', group: 10, marks: [1, 23, 3] },
    { id: 5, name: 'Kira', group: 11, marks: [1, 23, 3] },
];
var car = {}; //объект создан!
car.manufacturer = "manufacturer";
car.model = 'model';
var car1 = {}; //объект создан!
car1.manufacturer = "manufacturer";
car1.model = 'model';
var car2 = {}; //объект создан!
car2.manufacturer = "manufacturer";
car2.model = 'model';
var arrayCars = [{
        cars: [car1, car2]
    }];
console.log(arrayCars);
var Students = /** @class */ (function () {
    function Students(students) {
        this.students = students;
    }
    Students.prototype.studentsFilter = function (group) {
        return this.students.filter(function (student) { return student.group === group; });
    };
    Students.prototype.marksFilter = function (mark) {
        return this.students.filter(function (student) {
            return student.marks.every(function (m) { return m.mark === mark; });
        });
    };
    Students.prototype.deleteStudent = function (id) {
        this.students = this.students.filter(function (student) { return student.id !== id; });
    };
    return Students;
}());
var student1 = {
    id: 1,
    name: 'Dima',
    group: 10,
    marks: [
        {
            subject: 'Math',
            mark: 7,
            done: true,
        },
        {
            subject: 'Phisics',
            mark: 2,
            done: false,
        }
    ]
};
var student2 = {
    id: 2,
    name: 'Sasha',
    group: 5,
    marks: [
        {
            subject: 'Math',
            mark: 5,
            done: true,
        },
        {
            subject: 'Phisics',
            mark: 5,
            done: true,
        }
    ]
};
var student3 = {
    id: 3,
    name: 'Anton',
    group: 10,
    marks: [
        {
            subject: 'Math',
            mark: 6,
            done: true,
        },
        {
            subject: 'Phisics',
            mark: 3,
            done: false,
        }
    ]
};
var student4 = {
    id: 4,
    name: 'Lesha',
    group: 10,
    marks: [
        {
            subject: 'Math',
            mark: 5,
            done: true,
        },
        {
            subject: 'Phisics',
            mark: 9,
            done: true,
        }
    ]
};
var students = new Students([student1, student2, student3, student4]);
students.deleteStudent(1);
console.log("Все студенты", students);
console.log("Фильтр по оценке 5", students.marksFilter(5));
console.log("Фильтр по группе 10", students.studentsFilter(10));
console.log(students);
