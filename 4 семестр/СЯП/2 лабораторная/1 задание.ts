interface task1 {
    id: number,
    name: string,
    group: number,
    marks:number[]
}

const array: task1[] = [
    { id: 1, name: 'Vasya', group: 10,marks:[1,23,3] },
    { id: 2, name: 'Ivan', group: 11,marks:[1,23,3] },
    { id: 3, name: 'Masha', group: 12,marks:[1,23,3] },
    { id: 4, name: 'Petya', group: 10,marks:[1,23,3] },
    { id: 5, name: 'Kira', group: 11,marks:[1,23,3] },
]

interface CarsType {
    manufacturer?: string,
    model?: string,
}

let car: CarsType = {}; //объект создан!
car.manufacturer = "manufacturer";
car.model = 'model';


const car1: CarsType = {}; //объект создан!
car1.manufacturer = "manufacturer";
car1.model = 'model';

const car2: CarsType = {}; //объект создан!
car2.manufacturer = "manufacturer";
car2.model = 'model';



interface ArrayCarsType {
    cars: CarsType[];
}
const arrayCars: ArrayCarsType[] = [{
    cars: [car1, car2]
}];

console.log(arrayCars);



type DoneType = boolean;
type MarkFilterType = 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 | 9 | 10;
type GroupFilterType = 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 | 9 | 10 | 11 | 12;

type MarkType = {
    subject: string,
    mark: MarkFilterType, // может принимать значения от 1 до 10
    done: DoneType,
}

type StudentType = {
    id: number,
    name: string,
    group: GroupFilterType, // может принимать значения от 1 до 12
    marks: Array<MarkType>,
}

type GroupType = {
    students: StudentType[], // массив студентов типа StudentType
    studentsFilter: (group: GroupFilterType) => Array<StudentType>, // фильтр по группе
    marksFilter: (mark: MarkFilterType) => Array<StudentType>, // фильтр по  оценке
    deleteStudent: (id: number) => void, // удалить студента по id из  исходного массива
}


class Students implements GroupType {
    students: StudentType[];

    constructor(students: StudentType[]) {
        this.students = students;
    }
    studentsFilter(group: GroupFilterType): StudentType[] {
        return this.students.filter(student => student.group === group);
    }

    marksFilter(mark: MarkFilterType): StudentType[] {
        return this.students.filter(student =>
            student.marks.every(m => m.mark === mark)
        );
    }

    deleteStudent(id: number): void {
        this.students = this.students.filter(student => student.id !== id);
    }
}

const student1: StudentType = {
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
}

const student2: StudentType = {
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
}

const student3: StudentType = {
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
}

const student4: StudentType = {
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
}

let students: Students = new Students([student1, student2, student3, student4]);
students.deleteStudent(1);
console.log("Все студенты", students);
console.log("Фильтр по оценке 5", students.marksFilter(5));
console.log("Фильтр по группе 10", students.studentsFilter(10));

console.log(students);